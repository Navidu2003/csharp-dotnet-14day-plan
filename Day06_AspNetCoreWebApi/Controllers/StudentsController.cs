using Day06_AspNetCoreWebApi.Dtos;
using Day06_AspNetCoreWebApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Day06_AspNetCoreWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly IStudentApiService _studentService;

    public StudentsController(IStudentApiService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StudentResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StudentResponseDto>>> GetAll(
        [FromQuery] string? course,
        [FromQuery] bool? passedOnly,
        CancellationToken ct)
    {
        var students = await _studentService.GetAllAsync(course, passedOnly, ct);
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id, CancellationToken ct)
    {
        var student = await _studentService.GetByIdAsync(id, ct);
        return student is null
            ? NotFound(new { message = $"Student with ID {id} was not found." })
            : Ok(student);
    }

    [HttpGet("analytics")]
    [ProducesResponseType(typeof(IReadOnlyList<CourseAnalyticsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CourseAnalyticsDto>>> GetAnalytics(CancellationToken ct)
    {
        var report = await _studentService.GetCourseAnalyticsAsync(ct);
        return Ok(report);
    }

    [HttpPost]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentResponseDto>> Create([FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        var (created, error, data) = await _studentService.CreateAsync(request, ct);
        if (!created)
            return Conflict(new { message = error });

        return CreatedAtAction(nameof(GetById), new { id = data!.Id }, data);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponseDto>> Update(int id, [FromBody] UpdateStudentRequest request, CancellationToken ct)
    {
        var updated = await _studentService.UpdateAsync(id, request, ct);
        return updated is null
            ? NotFound(new { message = $"Student with ID {id} was not found." })
            : Ok(updated);
    }

    [HttpPatch("{id:int}/marks")]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponseDto>> PatchMarks(int id, [FromBody] PatchMarksRequest request, CancellationToken ct)
    {
        var updated = await _studentService.UpdateMarksAsync(id, request.Marks, ct);
        return updated is null
            ? NotFound(new { message = $"Student with ID {id} was not found." })
            : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _studentService.DeleteAsync(id, ct);
        return deleted
            ? NoContent()
            : NotFound(new { message = $"Student with ID {id} was not found." });
    }

    [HttpGet("simulate-error")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public IActionResult SimulateError()
    {
        throw new InvalidOperationException("Simulated database connection failure for middleware testing.");
    }
}
