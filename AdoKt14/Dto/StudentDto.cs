using System.ComponentModel.DataAnnotations;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt14.Dto;

public class StudentDto
{
	public int Id { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public DateTime EnrollmentDate { get; set; }
	public List<CourseShortDto> Courses { get; set; } = [];
}

public class StudentCreateUpdateDto
{
	[Required(ErrorMessage = "Student first name is required")]
	[StringLength(100)]
	public string FirstName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Student last name is required")]
	[StringLength(100)]
	public string LastName { get; set; } = string.Empty;

	[Required(ErrorMessage = "Student email is required")]
	[StringLength(200)]
	[EmailAddress]
	public string Email { get; set; } = string.Empty;

	public DateTime EnrollmentDate { get; set; }
}
