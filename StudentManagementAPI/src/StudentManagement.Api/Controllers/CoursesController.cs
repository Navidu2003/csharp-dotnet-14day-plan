using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Services;
using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IAcademicService _service;
    public CoursesController(IAcademicService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseResponseDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetCoursesAsync(ct));

    [HttpPost]
    public async Task<ActionResult<CourseResponseDto>> Create([FromBody] CreateCourseRequest request, CancellationToken ct)
    {
        try
        {
            var (created, error, data) = await _service.CreateCourseAsync(request, ct);
            if (!created) return Conflict(new { message = error });
            return CreatedAtAction(nameof(GetAll), new { id = data!.Id }, data);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
