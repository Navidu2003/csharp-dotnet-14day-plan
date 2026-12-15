using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTaskById;

public record GetTaskByIdQuery(int TaskId) : IQuery<TaskResponseDto>;

public class GetTaskByIdQueryHandler(ITaskRepository taskRepo)
    : IQueryHandler<GetTaskByIdQuery, TaskResponseDto>
{
    public async Task<TaskResponseDto> HandleAsync(GetTaskByIdQuery query, CancellationToken ct = default)
    {
        var task = await taskRepo.GetByIdAsync(query.TaskId, ct)
            ?? throw new NotFoundException($"Task with ID {query.TaskId} was not found.");

        return new TaskResponseDto(
            task.Id,
            task.Title,
            task.Description,
            task.Priority.ToString(),
            task.Status.ToString(),
            task.DueDateUtc,
            task.ProjectId,
            task.Project.Name,
            task.AssignedUserId,
            task.AssignedUser?.FullName,
            task.CreatedAtUtc);
    }
}
