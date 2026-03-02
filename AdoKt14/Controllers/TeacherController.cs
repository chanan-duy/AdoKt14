using AdoKt14.Data;
using AdoKt14.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdoKt14.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeacherController : ControllerBase
{
	private readonly AppDbContext _context;

	public TeacherController(AppDbContext context)
	{
		_context = context;
	}

	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<TeacherDto>), 200)]
	public async Task<ActionResult<IEnumerable<TeacherDto>>> GetTeachers()
	{
		var teachers = await _context.Teachers
			.AsNoTracking()
			.Include(t => t.Courses)
			.Select(t => new TeacherDto
			{
				Id = t.Id,
				FirstName = t.FirstName,
				LastName = t.LastName,
				Email = t.Email,
				Courses = t.Courses.Select(c => new CourseShortDto
				{
					Id = c.Id,
					Title = c.Title,
				}).ToList(),
			})
			.ToListAsync();

		return Ok(teachers);
	}

	[HttpGet("{id:int}")]
	[ProducesResponseType(404)]
	[ProducesResponseType(typeof(TeacherDto), 200)]
	public async Task<ActionResult<TeacherDto>> GetTeacher(int id)
	{
		var teacher = await _context.Teachers
			.AsNoTracking()
			.Include(t => t.Courses)
			.Where(t => t.Id == id)
			.Select(t => new TeacherDto
			{
				Id = t.Id,
				FirstName = t.FirstName,
				LastName = t.LastName,
				Email = t.Email,
				Courses = t.Courses.Select(c => new CourseShortDto
				{
					Id = c.Id,
					Title = c.Title,
				}).ToList(),
			})
			.FirstOrDefaultAsync();

		if (teacher == null)
		{
			return NotFound("Teacher not found");
		}

		return Ok(teacher);
	}

	[HttpPost]
	[ProducesResponseType(typeof(TeacherDto), 201)]
	[ProducesResponseType(400)]
	public async Task<ActionResult<TeacherDto>> CreateTeacher(TeacherCreateUpdateDto teacherDto)
	{
		if (await _context.Teachers.AnyAsync(t => t.Email == teacherDto.Email))
		{
			return BadRequest("Teacher email already exists");
		}

		var teacher = new TeacherEntity
		{
			FirstName = teacherDto.FirstName,
			LastName = teacherDto.LastName,
			Email = teacherDto.Email,
		};

		_context.Teachers.Add(teacher);
		await _context.SaveChangesAsync();

		var createdTeacher = new TeacherDto
		{
			Id = teacher.Id,
			FirstName = teacher.FirstName,
			LastName = teacher.LastName,
			Email = teacher.Email,
			Courses = [],
		};

		return CreatedAtAction(nameof(GetTeacher), new { id = teacher.Id }, createdTeacher);
	}

	[HttpPut("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(400)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> UpdateTeacher(int id, TeacherCreateUpdateDto teacherDto)
	{
		var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);

		if (teacher == null)
		{
			return NotFound("Teacher not found");
		}

		if (await _context.Teachers.AnyAsync(t => t.Email == teacherDto.Email && t.Id != id))
		{
			return BadRequest("Teacher email already exists");
		}

		teacher.FirstName = teacherDto.FirstName;
		teacher.LastName = teacherDto.LastName;
		teacher.Email = teacherDto.Email;

		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpDelete("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> DeleteTeacher(int id)
	{
		var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);
		if (teacher == null)
		{
			return NotFound("Teacher not found");
		}

		_context.Teachers.Remove(teacher);
		await _context.SaveChangesAsync();

		return NoContent();
	}
}
