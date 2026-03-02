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
	public DbSet<StudentCourseEntity> StudentCourses { get; set; }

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
			.UsingEntity<StudentCourseEntity>(
				right => right
					.HasOne(sc => sc.Student)
					.WithMany(s => s.StudentCourses)
					.HasForeignKey(sc => sc.FkStudentId)
					.OnDelete(DeleteBehavior.Cascade),
				left => left
					.HasOne(sc => sc.Course)
					.WithMany(c => c.StudentCourses)
					.HasForeignKey(sc => sc.FkCourseId)
					.OnDelete(DeleteBehavior.Cascade),
				join =>
				{
					join.ToTable("student_courses");
					join.HasKey(sc => new { sc.FkStudentId, sc.FkCourseId });
				});

		modelBuilder.Entity<TeacherEntity>()
			.HasIndex(t => t.Email)
			.IsUnique();

		modelBuilder.Entity<StudentEntity>()
			.HasIndex(s => s.Email)
			.IsUnique();
	}
}
