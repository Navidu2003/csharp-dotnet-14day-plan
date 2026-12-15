using Microsoft.Extensions.Caching.Memory;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    string Title,
    string Description,
    TaskPriority Priority,
    DateTime? DueDateUtc,
    int ProjectId,
    int? AssignedUserId) : ICommand<TaskResponseDto>;

public class CreateTaskCommandHandler(
    ITaskRepository taskRepo,
    IProjectRepository projectRepo,
    IUserRepository userRepo,
    IMemoryCache cache) : ICommandHandler<CreateTaskCommand, TaskResponseDto>
{
    public async Task<TaskResponseDto> HandleAsync(CreateTaskCommand command, CancellationToken ct = default)
    {
        var project = await projectRepo.GetByIdAsync(command.ProjectId, ct)
            ?? throw new NotFoundException($"Project with ID {command.ProjectId} was not found.");

        AppUser? assignedUser = null;
        if (command.AssignedUserId.HasValue)
        {
            assignedUser = await userRepo.GetByIdAsync(command.AssignedUserId.Value, ct)
                ?? throw new NotFoundException($"Assigned user with ID {command.AssignedUserId.Value} was not found.");
        }

        var task = new TaskItem
        {
            Title = command.Title.Trim(),
            Description = command.Description.Trim(),
            Priority = command.Priority,
            Status = TaskItemStatus.Todo,
            DueDateUtc = command.DueDateUtc,
            ProjectId = project.Id,
            AssignedUserId = assignedUser?.Id
        };

        var created = await taskRepo.AddAsync(task, ct);
        cache.Remove("projects:all");

        return new TaskResponseDto(
            created.Id,
            created.Title,
            created.Description,
            created.Priority.ToString(),
            created.Status.ToString(),
            created.DueDateUtc,
            project.Id,
            project.Name,
            assignedUser?.Id,
            assignedUser?.FullName,
            created.CreatedAtUtc);
    }
}
