using Microsoft.AspNetCore.Authorization;
using StudentManagement.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Services;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class StudentsController : ControllerBase
{
    private readonly IAcademicService _service;

    public StudentsController(IAcademicService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentResponseDto>>> GetAll(
        [FromQuery] Guid? courseId, [FromQuery] bool? passedOnly, CancellationToken ct) =>
        Ok(await _service.GetStudentsAsync(courseId, passedOnly, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(Guid id, CancellationToken ct)
    {
        var student = await _service.GetStudentByIdAsync(id, ct);
        return student is null ? NotFound(new { message = $"Student '{id}' not found." }) : Ok(student);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<StudentResponseDto>> Create(CreateStudentRequest request, CancellationToken ct)
    {
        var created = await _service.CreateStudentAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<StudentResponseDto>> Update(Guid id, UpdateStudentRequest request, CancellationToken ct)
    {
        var updated = await _service.UpdateStudentAsync(id, request, ct);
        return updated is null ? NotFound(new { message = $"Student '{id}' not found." }) : Ok(updated);
    }

    [HttpPatch("{id:guid}/marks")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<StudentResponseDto>> PatchMarks(Guid id, PatchStudentMarksRequest request, CancellationToken ct)
    {
        var updated = await _service.PatchStudentMarksAsync(id, request, ct);
        return updated is null ? NotFound(new { message = $"Student '{id}' not found." }) : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await _service.DeleteStudentAsync(id, ct);
        return deleted ? NoContent() : NotFound(new { message = $"Student '{id}' not found." });
    }
}

