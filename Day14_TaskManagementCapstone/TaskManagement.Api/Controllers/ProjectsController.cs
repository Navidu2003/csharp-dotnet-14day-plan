using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.DTOs.Projects;
using TaskManagement.Application.Features.Projects.Commands.CreateProject;
using TaskManagement.Application.Features.Projects.Queries.GetAllProjects;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController(
    IQueryHandler<GetAllProjectsQuery, IReadOnlyList<ProjectResponseDto>> getAllHandler,
    ICommandHandler<CreateProjectCommand, ProjectResponseDto> createHandler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectResponseDto>>> GetAll(CancellationToken ct)
    {
        var projects = await getAllHandler.HandleAsync(new GetAllProjectsQuery(), ct);
        return Ok(projects);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProjectResponseDto>> Create([FromBody] CreateProjectDto dto, CancellationToken ct)
    {
        var created = await createHandler.HandleAsync(new CreateProjectCommand(dto.Name, dto.Description), ct);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
