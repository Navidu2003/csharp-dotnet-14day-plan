using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.DTOs.Courses;
using StudentManagement.Application.Features.Courses.Commands.CreateCourse;
using StudentManagement.Application.Features.Courses.Queries.GetAllCourses;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICommandHandler<CreateCourseCommand, CourseResponseDto> _createHandler;
    private readonly IQueryHandler<GetAllCoursesQuery, IReadOnlyList<CourseResponseDto>> _getAllHandler;

    public CoursesController(
        ICommandHandler<CreateCourseCommand, CourseResponseDto> createHandler,
        IQueryHandler<GetAllCoursesQuery, IReadOnlyList<CourseResponseDto>> getAllHandler)
    {
        _createHandler = createHandler;
        _getAllHandler = getAllHandler;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var courses = await _getAllHandler.HandleAsync(new GetAllCoursesQuery(), cancellationToken);
        return Ok(courses);
    }

    [HttpPost]
    public async Task<ActionResult<CourseResponseDto>> Create(
        [FromBody] CreateCourseDto dto,
        CancellationToken cancellationToken)
    {
        var command = new CreateCourseCommand(dto.Title, dto.Code, dto.Credits);
        var created = await _createHandler.HandleAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
