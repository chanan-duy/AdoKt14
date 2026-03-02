using System.ComponentModel.DataAnnotations;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt14.Dto;

public class TeacherDto
{
	public int Id { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public List<CourseShortDto> Courses { get; set; } = [];
}

public class TeacherCreateUpdateDto
{
	[Required(ErrorMessage = "Teacher first name is required")]
	[StringLength(100)]
	public string FirstName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Teacher last name is required")]
	[StringLength(100)]
	public string LastName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Teacher email is required")]
	[StringLength(200)]
	[EmailAddress]
	public string Email { get; set; } = string.Empty;
}

public class CourseShortDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
}
