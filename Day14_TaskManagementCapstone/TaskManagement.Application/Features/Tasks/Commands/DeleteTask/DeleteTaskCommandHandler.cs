using Microsoft.Extensions.Caching.Memory;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Features.Tasks.Commands.DeleteTask;

public record DeleteTaskCommand(int TaskId) : ICommand<bool>;

public class DeleteTaskCommandHandler(
    ITaskRepository taskRepo,
    IMemoryCache cache) : ICommandHandler<DeleteTaskCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteTaskCommand command, CancellationToken ct = default)
    {
        var task = await taskRepo.GetByIdAsync(command.TaskId, ct)
            ?? throw new NotFoundException($"Task with ID {command.TaskId} was not found.");

        await taskRepo.DeleteAsync(task, ct);
        cache.Remove("projects:all");
        return true;
    }
}
