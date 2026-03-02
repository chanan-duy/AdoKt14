using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt14.Data;

[Table("student_courses")]
[PrimaryKey(nameof(FkStudentId), nameof(FkCourseId))]
public class StudentCourseEntity
{
	[Column("fk_student_id")]
	public int FkStudentId { get; set; }

	[Column("fk_course_id")]
	public int FkCourseId { get; set; }

	public StudentEntity? Student { get; set; }
	public CourseEntity? Course { get; set; }
}
