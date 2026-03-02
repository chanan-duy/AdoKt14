using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt14.Data;

[Table("students")]
[PrimaryKey(nameof(Id))]
public class StudentEntity
{
	[Column("id")]
	public int Id { get; set; }

	[Required(ErrorMessage = "Student first name is required")]
	[StringLength(100)]
	[Column("first_name")]
	public string FirstName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Student last name is required")]
	[StringLength(100)]
	[Column("last_name")]
	public string LastName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Student email is required")]
	[StringLength(200)]
	[EmailAddress]
	[Column("email")]
	public string Email { get; set; } = string.Empty;

	[Column("enrollment_date")]
	public DateTime EnrollmentDate { get; set; }

	public ICollection<CourseEntity> Courses { get; set; } = new List<CourseEntity>();
	public ICollection<StudentCourseEntity> StudentCourses { get; set; } = new List<StudentCourseEntity>();
}
