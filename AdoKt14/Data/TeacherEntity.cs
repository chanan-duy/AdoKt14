using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt14.Data;

[Table("teachers")]
[PrimaryKey(nameof(Id))]
public class TeacherEntity
{
	[Column("id")]
	public int Id { get; set; }

	[Required(ErrorMessage = "Teacher first name is required")]
	[StringLength(100)]
	[Column("first_name")]
	public string FirstName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Teacher last name is required")]
	[StringLength(100)]
	[Column("last_name")]
	public string LastName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Teacher email is required")]
	[StringLength(200)]
	[EmailAddress]
	[Column("email")]
	public string Email { get; set; } = string.Empty;

	public ICollection<CourseEntity> Courses { get; set; } = new List<CourseEntity>();
}
