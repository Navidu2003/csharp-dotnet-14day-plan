using Microsoft.Extensions.Caching.Memory;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.DTOs.Projects;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(string Name, string Description) : ICommand<ProjectResponseDto>;

public class CreateProjectCommandHandler(
    IProjectRepository projectRepo,
    IMemoryCache cache) : ICommandHandler<CreateProjectCommand, ProjectResponseDto>
{
    public async Task<ProjectResponseDto> HandleAsync(CreateProjectCommand command, CancellationToken ct = default)
    {
        var project = new Project
        {
            Name = command.Name.Trim(),
            Description = command.Description.Trim()
        };

        var created = await projectRepo.AddAsync(project, ct);
        cache.Remove("projects:all");

        return new ProjectResponseDto(created.Id, created.Name, created.Description, 0, created.CreatedAtUtc);
    }
}
