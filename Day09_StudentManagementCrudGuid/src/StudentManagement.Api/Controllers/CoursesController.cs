using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Services;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CoursesController : ControllerBase
{
    private readonly IAcademicService _service;

    public CoursesController(IAcademicService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseResponseDto>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetCoursesAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CourseResponseDto>> GetById(Guid id, CancellationToken ct)
    {
        var course = await _service.GetCourseByIdAsync(id, ct);
        return course is null ? NotFound(new { message = $"Course '{id}' not found." }) : Ok(course);
    }

    [HttpPost]
    public async Task<ActionResult<CourseResponseDto>> Create(CreateCourseRequest request, CancellationToken ct)
    {
        var created = await _service.CreateCourseAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CourseResponseDto>> Update(Guid id, UpdateCourseRequest request, CancellationToken ct)
    {
        var updated = await _service.UpdateCourseAsync(id, request, ct);
        return updated is null ? NotFound(new { message = $"Course '{id}' not found." }) : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await _service.DeleteCourseAsync(id, ct);
        return deleted ? NoContent() : NotFound(new { message = $"Course '{id}' not found." });
    }
}
