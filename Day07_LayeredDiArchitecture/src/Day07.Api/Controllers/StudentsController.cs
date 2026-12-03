using Day07.Application.DTOs;
using Day07.Application.Interfaces;
using Day07.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Day07.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentResponseDto>>> GetAll(
        [FromQuery] string? course,
        [FromQuery] bool? passedOnly,
        CancellationToken ct)
    {
        var results = await _studentService.GetAllAsync(course, passedOnly, ct);
        return Ok(results);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id, CancellationToken ct)
    {
        var student = await _studentService.GetByIdAsync(id, ct);
        return student is null ? NotFound(new { message = $"Student {id} not found." }) : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create(
        [FromBody] CreateStudentRequest request,
        [FromQuery] string notifyChannel = "email",
        CancellationToken ct = default)
    {
        try
        {
            var (created, error, data) = await _studentService.CreateAsync(request, notifyChannel, ct);
            if (!created) return Conflict(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = data!.Id }, data);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> Update(
        int id,
        [FromBody] UpdateStudentRequest request,
        CancellationToken ct)
    {
        var updated = await _studentService.UpdateAsync(id, request, ct);
        return updated is null ? NotFound(new { message = $"Student {id} not found." }) : Ok(updated);
    }

    [HttpPatch("{id:int}/marks")]
    public async Task<ActionResult<StudentResponseDto>> PatchMarks(
        int id,
        [FromBody] PatchMarksRequest request,
        CancellationToken ct)
    {
        var updated = await _studentService.PatchMarksAsync(id, request.Marks, ct);
        return updated is null ? NotFound(new { message = $"Student {id} not found." }) : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _studentService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound(new { message = $"Student {id} not found." });
    }
}
