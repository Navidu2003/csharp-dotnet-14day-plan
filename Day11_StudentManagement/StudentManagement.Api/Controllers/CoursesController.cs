using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs.Courses;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var courses = await _courseService.GetAllAsync(cancellationToken);
        return Ok(courses);
    }

    [HttpPost]
    public async Task<ActionResult<CourseResponseDto>> Create([FromBody] CreateCourseDto dto, CancellationToken cancellationToken)
    {
        var created = await _courseService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
