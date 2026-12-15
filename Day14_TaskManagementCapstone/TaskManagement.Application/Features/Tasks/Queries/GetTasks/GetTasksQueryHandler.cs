using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasks;

public record GetTasksQuery(TaskFilterParams Filter) : IQuery<PagedResult<TaskResponseDto>>;

public class GetTasksQueryHandler(ITaskRepository taskRepo)
    : IQueryHandler<GetTasksQuery, PagedResult<TaskResponseDto>>
{
    public async Task<PagedResult<TaskResponseDto>> HandleAsync(GetTasksQuery query, CancellationToken ct = default)
    {
        var paged = await taskRepo.GetPagedAsync(query.Filter, ct);

        var items = paged.Items.Select(t => new TaskResponseDto(
            t.Id,
            t.Title,
            t.Description,
            t.Priority.ToString(),
            t.Status.ToString(),
            t.DueDateUtc,
            t.ProjectId,
            t.Project.Name,
            t.AssignedUserId,
            t.AssignedUser?.FullName,
            t.CreatedAtUtc)).ToList();

        return new PagedResult<TaskResponseDto>(items, paged.TotalCount, paged.PageNumber, paged.PageSize);
    }
}
