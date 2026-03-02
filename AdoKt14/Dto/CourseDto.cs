using System.ComponentModel.DataAnnotations;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt14.Dto;

public class CourseDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string? Description { get; set; }
	public int Credits { get; set; }
	public int FkTeacherId { get; set; }
	public string? TeacherFullName { get; set; }
	public List<StudentShortDto> Students { get; set; } = [];
}

public class CourseCreateUpdateDto
{
	[Required(ErrorMessage = "Course title is required")]
	[StringLength(200)]
	public string Title { get; set; } = string.Empty;

	[StringLength(1000)]
	public string? Description { get; set; }

	[Range(1, 20)]
	public int Credits { get; set; }

	[Required] public int FkTeacherId { get; set; }
}

public class StudentShortDto
{
	public int Id { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
}
