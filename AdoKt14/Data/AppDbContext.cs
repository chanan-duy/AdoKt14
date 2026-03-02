using Microsoft.EntityFrameworkCore;

namespace AdoKt14.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	public DbSet<TeacherEntity> Teachers { get; set; }
	public DbSet<StudentEntity> Students { get; set; }
	public DbSet<CourseEntity> Courses { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<TeacherEntity>()
			.HasMany(t => t.Courses)
			.WithOne(c => c.Teacher)
			.HasForeignKey(c => c.FkTeacherId)
			.OnDelete(DeleteBehavior.Cascade);

		modelBuilder.Entity<CourseEntity>()
			.HasMany(c => c.Students)
			.WithMany(s => s.Courses)
			.UsingEntity<Dictionary<string, object>>(
				"student_courses",
				right => right
					.HasOne<StudentEntity>()
					.WithMany()
					.HasForeignKey("fk_student_id")
					.OnDelete(DeleteBehavior.Cascade),
				left => left
					.HasOne<CourseEntity>()
					.WithMany()
					.HasForeignKey("fk_course_id")
					.OnDelete(DeleteBehavior.Cascade),
				join => { join.HasKey("fk_student_id", "fk_course_id"); });

		modelBuilder.Entity<TeacherEntity>()
			.HasIndex(t => t.Email)
			.IsUnique();

		modelBuilder.Entity<StudentEntity>()
			.HasIndex(s => s.Email)
			.IsUnique();
	}
}
