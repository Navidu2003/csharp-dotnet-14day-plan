using Microsoft.Extensions.Caching.Memory;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.DTOs.Projects;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Features.Projects.Queries.GetAllProjects;

public record GetAllProjectsQuery() : IQuery<IReadOnlyList<ProjectResponseDto>>;

public class GetAllProjectsQueryHandler(
    IProjectRepository projectRepo,
    IMemoryCache cache) : IQueryHandler<GetAllProjectsQuery, IReadOnlyList<ProjectResponseDto>>
{
    private const string CacheKey = "projects:all";

    public async Task<IReadOnlyList<ProjectResponseDto>> HandleAsync(GetAllProjectsQuery query, CancellationToken ct = default)
    {
        if (cache.TryGetValue(CacheKey, out IReadOnlyList<ProjectResponseDto>? cached) && cached is not null)
            return cached;

        var projects = await projectRepo.GetAllAsync(ct);
        var result = projects
            .Select(p => new ProjectResponseDto(p.Id, p.Name, p.Description, p.Tasks.Count, p.CreatedAtUtc))
            .ToList();

        cache.Set(CacheKey, result, TimeSpan.FromMinutes(2));
        return result;
    }
}
