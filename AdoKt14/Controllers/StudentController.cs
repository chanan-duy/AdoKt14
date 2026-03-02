using AdoKt14.Data;
using AdoKt14.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdoKt14.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
	private readonly AppDbContext _context;

	public StudentController(AppDbContext context)
	{
		_context = context;
	}

	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<StudentDto>), 200)]
	public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
	{
		var students = await _context.Students
			.AsNoTracking()
			.Include(s => s.Courses)
			.Select(s => new StudentDto
			{
				Id = s.Id,
				FirstName = s.FirstName,
				LastName = s.LastName,
				Email = s.Email,
				EnrollmentDate = s.EnrollmentDate,
				Courses = s.Courses.Select(c => new CourseShortDto
				{
					Id = c.Id,
					Title = c.Title,
				}).ToList(),
			})
			.ToListAsync();

		return Ok(students);
	}

	[HttpGet("{id:int}")]
	[ProducesResponseType(404)]
	[ProducesResponseType(typeof(StudentDto), 200)]
	public async Task<ActionResult<StudentDto>> GetStudent(int id)
	{
		var student = await _context.Students
			.AsNoTracking()
			.Include(s => s.Courses)
			.Where(s => s.Id == id)
			.Select(s => new StudentDto
			{
				Id = s.Id,
				FirstName = s.FirstName,
				LastName = s.LastName,
				Email = s.Email,
				EnrollmentDate = s.EnrollmentDate,
				Courses = s.Courses.Select(c => new CourseShortDto
				{
					Id = c.Id,
					Title = c.Title,
				}).ToList(),
			})
			.FirstOrDefaultAsync();

		if (student == null)
		{
			return NotFound("Student not found");
		}

		return Ok(student);
	}

	[HttpPost]
	[ProducesResponseType(typeof(StudentDto), 201)]
	[ProducesResponseType(400)]
	public async Task<ActionResult<StudentDto>> CreateStudent(StudentCreateUpdateDto studentDto)
	{
		if (await _context.Students.AnyAsync(s => s.Email == studentDto.Email))
		{
			return BadRequest("Student email already exists");
		}

		var student = new StudentEntity
		{
			FirstName = studentDto.FirstName,
			LastName = studentDto.LastName,
			Email = studentDto.Email,
			EnrollmentDate = studentDto.EnrollmentDate,
		};

		_context.Students.Add(student);
		await _context.SaveChangesAsync();

		var createdStudent = new StudentDto
		{
			Id = student.Id,
			FirstName = student.FirstName,
			LastName = student.LastName,
			Email = student.Email,
			EnrollmentDate = student.EnrollmentDate,
			Courses = [],
		};

		return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, createdStudent);
	}

	[HttpPut("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(400)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> UpdateStudent(int id, StudentCreateUpdateDto studentDto)
	{
		var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);

		if (student == null)
		{
			return NotFound("Student not found");
		}

		if (await _context.Students.AnyAsync(s => s.Email == studentDto.Email && s.Id != id))
		{
			return BadRequest("Student email already exists");
		}

		student.FirstName = studentDto.FirstName;
		student.LastName = studentDto.LastName;
		student.Email = studentDto.Email;
		student.EnrollmentDate = studentDto.EnrollmentDate;

		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpDelete("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> DeleteStudent(int id)
	{
		var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
		if (student == null)
		{
			return NotFound("Student not found");
		}

		_context.Students.Remove(student);
		await _context.SaveChangesAsync();

		return NoContent();
	}
}
