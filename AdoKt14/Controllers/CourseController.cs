using AdoKt14.Data;
using AdoKt14.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdoKt14.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
	private readonly AppDbContext _context;

	public CourseController(AppDbContext context)
	{
		_context = context;
	}

	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<CourseDto>), 200)]
	public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
	{
		var courses = await _context.Courses
			.AsNoTracking()
			.Include(c => c.Teacher)
			.Include(c => c.Students)
			.Select(c => new CourseDto
			{
				Id = c.Id,
				Title = c.Title,
				Description = c.Description,
				Credits = c.Credits,
				FkTeacherId = c.FkTeacherId,
				TeacherFullName = c.Teacher != null ? $"{c.Teacher.FirstName} {c.Teacher.LastName}" : null,
				Students = c.Students.Select(s => new StudentShortDto
				{
					Id = s.Id,
					FirstName = s.FirstName,
					LastName = s.LastName,
				}).ToList(),
			})
			.ToListAsync();

		return Ok(courses);
	}

	[HttpGet("{id:int}")]
	[ProducesResponseType(404)]
	[ProducesResponseType(typeof(CourseDto), 200)]
	public async Task<ActionResult<CourseDto>> GetCourse(int id)
	{
		var course = await _context.Courses
			.AsNoTracking()
			.Include(c => c.Teacher)
			.Include(c => c.Students)
			.Where(c => c.Id == id)
			.Select(c => new CourseDto
			{
				Id = c.Id,
				Title = c.Title,
				Description = c.Description,
				Credits = c.Credits,
				FkTeacherId = c.FkTeacherId,
				TeacherFullName = c.Teacher != null ? $"{c.Teacher.FirstName} {c.Teacher.LastName}" : null,
				Students = c.Students.Select(s => new StudentShortDto
				{
					Id = s.Id,
					FirstName = s.FirstName,
					LastName = s.LastName,
				}).ToList(),
			})
			.FirstOrDefaultAsync();

		if (course == null)
		{
			return NotFound("Course not found");
		}

		return Ok(course);
	}

	[HttpPost]
	[ProducesResponseType(typeof(CourseDto), 201)]
	[ProducesResponseType(400)]
	public async Task<ActionResult<CourseDto>> CreateCourse(CourseCreateUpdateDto courseDto)
	{
		var teacherExists = await _context.Teachers.AnyAsync(t => t.Id == courseDto.FkTeacherId);
		if (!teacherExists)
		{
			return BadRequest("Teacher does not exist");
		}

		var course = new CourseEntity
		{
			Title = courseDto.Title,
			Description = courseDto.Description,
			Credits = courseDto.Credits,
			FkTeacherId = courseDto.FkTeacherId,
		};

		_context.Courses.Add(course);
		await _context.SaveChangesAsync();

		var createdCourse = await _context.Courses
			.AsNoTracking()
			.Include(c => c.Teacher)
			.Where(c => c.Id == course.Id)
			.Select(c => new CourseDto
			{
				Id = c.Id,
				Title = c.Title,
				Description = c.Description,
				Credits = c.Credits,
				FkTeacherId = c.FkTeacherId,
				TeacherFullName = c.Teacher != null ? $"{c.Teacher.FirstName} {c.Teacher.LastName}" : null,
				Students = new List<StudentShortDto>(),
			})
			.FirstAsync();

		return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, createdCourse);
	}

	[HttpPut("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(400)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> UpdateCourse(int id, CourseCreateUpdateDto courseDto)
	{
		var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);

		if (course == null)
		{
			return NotFound("Course not found");
		}

		var teacherExists = await _context.Teachers.AnyAsync(t => t.Id == courseDto.FkTeacherId);
		if (!teacherExists)
		{
			return BadRequest("Teacher does not exist");
		}

		course.Title = courseDto.Title;
		course.Description = courseDto.Description;
		course.Credits = courseDto.Credits;
		course.FkTeacherId = courseDto.FkTeacherId;

		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpPut("{courseId:int}/teacher/{teacherId:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> AssignTeacher(int courseId, int teacherId)
	{
		var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
		if (course == null)
		{
			return NotFound("Course not found");
		}

		var teacherExists = await _context.Teachers.AnyAsync(t => t.Id == teacherId);
		if (!teacherExists)
		{
			return NotFound("Teacher not found");
		}

		course.FkTeacherId = teacherId;
		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpPost("{courseId:int}/students/{studentId:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	[ProducesResponseType(409)]
	public async Task<IActionResult> AddStudentToCourse(int courseId, int studentId)
	{
		var course = await _context.Courses
			.Include(c => c.Students)
			.FirstOrDefaultAsync(c => c.Id == courseId);
		if (course == null)
		{
			return NotFound("Course not found");
		}

		var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == studentId);
		if (student == null)
		{
			return NotFound("Student not found");
		}

		if (course.Students.Any(s => s.Id == studentId))
		{
			return Conflict("Student is already enrolled in this course");
		}

		course.Students.Add(student);
		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpDelete("{courseId:int}/students/{studentId:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> RemoveStudentFromCourse(int courseId, int studentId)
	{
		var course = await _context.Courses
			.Include(c => c.Students)
			.FirstOrDefaultAsync(c => c.Id == courseId);
		if (course == null)
		{
			return NotFound("Course not found");
		}

		var student = course.Students.FirstOrDefault(s => s.Id == studentId);
		if (student == null)
		{
			return NotFound("Student enrollment not found");
		}

		course.Students.Remove(student);
		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpDelete("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> DeleteCourse(int id)
	{
		var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
		if (course == null)
		{
			return NotFound("Course not found");
		}

		_context.Courses.Remove(course);
		await _context.SaveChangesAsync();

		return NoContent();
	}
}
