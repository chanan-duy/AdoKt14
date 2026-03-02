using AdoKt14.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace AdoKt14;

public abstract class Program
{
	public static async Task Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddAuthorization();

		var corsOrigins = builder.Configuration.GetSection("CorsOrigins").Get<string[]>()
		                  ?? throw new InvalidOperationException("String 'CorsOrigins' not found.");
		builder.Services.AddCors(options =>
		{
			options.AddDefaultPolicy(policy =>
			{
				policy.WithOrigins(corsOrigins)
					.AllowAnyHeader()
					.AllowAnyMethod()
					.AllowCredentials();
			});
		});

		builder.Services.AddOpenApi();

		builder.Services.AddDbContext<AppDbContext>(options =>
		{
			options.UseSqlite(builder.Configuration.GetConnectionString("AppDbContext")
			                  ?? throw new InvalidOperationException("Connection string 'AppDbContext' not found."));
		});

		builder.Services.AddControllers();

		var app = builder.Build();

		if (app.Environment.IsDevelopment())
		{
			app.MapOpenApi();
			app.MapScalarApiReference();
			app.MapGet("/", () => Results.Redirect("/scalar"));

			using var scope = app.Services.CreateScope();
			var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
			await dbContext.Database.EnsureCreatedAsync();
			await AppDbSeeder.SeedAsync(dbContext);
		}

		app.UseHttpsRedirection();

		app.UseCors();
		app.UseAuthorization();

		app.MapControllers();

		await app.RunAsync();
	}
}
