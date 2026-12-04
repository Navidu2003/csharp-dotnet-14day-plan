using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Services;
using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IAcademicService _service;
    public StudentsController(IAcademicService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentResponseDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetStudentsAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id, CancellationToken ct)
    {
        var student = await _service.GetStudentByIdAsync(id, ct);
        return student is null ? NotFound(new { message = $"Student {id} not found." }) : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create([FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        try
        {
            var (created, error, data) = await _service.CreateStudentAsync(request, ct);
            if (!created) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = data!.Id }, data);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
