using Microsoft.EntityFrameworkCore;

namespace AdoKt14.Data;

public static class AppDbSeeder
{
	public static async Task SeedAsync(AppDbContext dbContext)
	{
		if (await dbContext.Teachers.AnyAsync() || await dbContext.Students.AnyAsync() || await dbContext.Courses.AnyAsync())
		{
			return;
		}

		var teachers = new[]
		{
			new TeacherEntity
			{
				FirstName = "John",
				LastName = "Smith",
				Email = "john.smith@email.ru",
			},
			new TeacherEntity
			{
				FirstName = "Smith",
				LastName = "John2",
				Email = "smith.john2@email.ru",
			},
		};

		await dbContext.Teachers.AddRangeAsync(teachers);
		await dbContext.SaveChangesAsync();

		var students = new[]
		{
			new StudentEntity
			{
				FirstName = "Alex",
				LastName = "Brown",
				Email = "alex.brown@email.ru",
				EnrollmentDate = DateTime.UtcNow.Date,
			},
			new StudentEntity
			{
				FirstName = "Sasha",
				LastName = "White",
				Email = "sasha.white@email.ru",
				EnrollmentDate = DateTime.UtcNow.Date,
			},
			new StudentEntity
			{
				FirstName = "Noah",
				LastName = "Boat",
				Email = "noah.boat@email.ru",
				EnrollmentDate = DateTime.UtcNow.Date,
			},
		};

		await dbContext.Students.AddRangeAsync(students);
		await dbContext.SaveChangesAsync();

		var courses = new[]
		{
			new CourseEntity
			{
				Title = "ef core",
				Description = "ef core basic",
				Credits = 4,
				FkTeacherId = teachers[0].Id,
			},
			new CourseEntity
			{
				Title = "web dev",
				Description = "backend asp.net",
				Credits = 5,
				FkTeacherId = teachers[1].Id,
			},
		};

		courses[0].Students.Add(students[0]);
		courses[0].Students.Add(students[1]);
		courses[1].Students.Add(students[1]);
		courses[1].Students.Add(students[2]);

		await dbContext.Courses.AddRangeAsync(courses);
		await dbContext.SaveChangesAsync();
	}
}
