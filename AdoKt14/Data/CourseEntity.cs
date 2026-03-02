using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt14.Data;

[Table("courses")]
[PrimaryKey(nameof(Id))]
public class CourseEntity
{
	[Column("id")]
	public int Id { get; set; }

	[Required(ErrorMessage = "Course title is required")]
	[StringLength(200)]
	[Column("title")]
	public string Title { get; set; } = string.Empty;

	[StringLength(1000)]
	[Column("description")]
	public string? Description { get; set; }

	[Column("credits")]
	[Range(1, 20)]
	public int Credits { get; set; }

	[Required]
	[Column("fk_teacher_id")]
	public int FkTeacherId { get; set; }

	public TeacherEntity? Teacher { get; set; }

	public ICollection<StudentEntity> Students { get; set; } = new List<StudentEntity>();
	public ICollection<StudentCourseEntity> StudentCourses { get; set; } = new List<StudentCourseEntity>();
}
