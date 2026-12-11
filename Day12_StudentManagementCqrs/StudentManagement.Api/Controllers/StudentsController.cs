using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.DTOs.Students;
using StudentManagement.Application.Features.Students.Commands.CreateStudent;
using StudentManagement.Application.Features.Students.Queries.GetStudentById;
using StudentManagement.Application.Features.Students.Queries.GetStudents;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ICommandHandler<CreateStudentCommand, StudentResponseDto> _createHandler;
    private readonly IQueryHandler<GetStudentsQuery, PagedResult<StudentResponseDto>> _getPagedHandler;
    private readonly IQueryHandler<GetStudentByIdQuery, StudentResponseDto> _getByIdHandler;
    private readonly IStudentService _studentService;

    public StudentsController(
        ICommandHandler<CreateStudentCommand, StudentResponseDto> createHandler,
        IQueryHandler<GetStudentsQuery, PagedResult<StudentResponseDto>> getPagedHandler,
        IQueryHandler<GetStudentByIdQuery, StudentResponseDto> getByIdHandler,
        IStudentService studentService)
    {
        _createHandler = createHandler;
        _getPagedHandler = getPagedHandler;
        _getByIdHandler = getByIdHandler;
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentResponseDto>>> GetPaged(
        [FromQuery] StudentQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await _getPagedHandler.HandleAsync(new GetStudentsQuery(parameters), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var student = await _getByIdHandler.HandleAsync(new GetStudentByIdQuery(id), cancellationToken);
        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create(
        [FromBody] CreateStudentDto dto,
        CancellationToken cancellationToken)
    {
        var command = new CreateStudentCommand(dto.FullName, dto.Email, dto.DateOfBirth, dto.CourseId);
        var created = await _createHandler.HandleAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateStudentDto dto,
        CancellationToken cancellationToken)
    {
        await _studentService.UpdateAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _studentService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
