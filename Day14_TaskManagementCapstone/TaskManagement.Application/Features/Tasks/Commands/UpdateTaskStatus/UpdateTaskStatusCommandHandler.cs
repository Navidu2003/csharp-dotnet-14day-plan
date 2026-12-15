using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusCommand(int TaskId, TaskItemStatus Status) : ICommand<TaskResponseDto>;

public class UpdateTaskStatusCommandHandler(ITaskRepository taskRepo)
    : ICommandHandler<UpdateTaskStatusCommand, TaskResponseDto>
{
    public async Task<TaskResponseDto> HandleAsync(UpdateTaskStatusCommand command, CancellationToken ct = default)
    {
        var task = await taskRepo.GetByIdAsync(command.TaskId, ct)
            ?? throw new NotFoundException($"Task with ID {command.TaskId} was not found.");

        task.Status = command.Status;
        await taskRepo.UpdateAsync(task, ct);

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
