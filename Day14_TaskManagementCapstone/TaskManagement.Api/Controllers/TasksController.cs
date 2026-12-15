using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Features.Tasks.Commands.DeleteTask;
using TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;
using TaskManagement.Application.Features.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Features.Tasks.Queries.GetTasks;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController(
    IQueryHandler<GetTasksQuery, PagedResult<TaskResponseDto>> getTasksHandler,
    IQueryHandler<GetTaskByIdQuery, TaskResponseDto> getByIdHandler,
    ICommandHandler<CreateTaskCommand, TaskResponseDto> createHandler,
    ICommandHandler<UpdateTaskStatusCommand, TaskResponseDto> updateStatusHandler,
    ICommandHandler<DeleteTaskCommand, bool> deleteHandler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<TaskResponseDto>>> GetTasks(
        [FromQuery] int? projectId,
        [FromQuery] TaskItemStatus? status,
        [FromQuery] TaskPriority? priority,
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var filter = new TaskFilterParams(projectId, status, priority, search, pageNumber, pageSize);
        var result = await getTasksHandler.HandleAsync(new GetTasksQuery(filter), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(int id, CancellationToken ct)
    {
        var task = await getByIdHandler.HandleAsync(new GetTaskByIdQuery(id), ct);
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponseDto>> Create([FromBody] CreateTaskDto dto, CancellationToken ct)
    {
        var command = new CreateTaskCommand(
            dto.Title,
            dto.Description,
            dto.Priority,
            dto.DueDateUtc,
            dto.ProjectId,
            dto.AssignedUserId);

        var created = await createHandler.HandleAsync(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TaskResponseDto>> UpdateStatus(
        int id,
        [FromBody] UpdateTaskStatusDto dto,
        CancellationToken ct)
    {
        var updated = await updateStatusHandler.HandleAsync(new UpdateTaskStatusCommand(id, dto.Status), ct);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await deleteHandler.HandleAsync(new DeleteTaskCommand(id), ct);
        return NoContent();
    }
}
