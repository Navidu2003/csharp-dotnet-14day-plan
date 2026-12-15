using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.DTOs.Projects;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Features.Auth.Commands.LoginUser;
using TaskManagement.Application.Features.Auth.Commands.RegisterUser;
using TaskManagement.Application.Features.Projects.Commands.CreateProject;
using TaskManagement.Application.Features.Projects.Queries.GetAllProjects;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Features.Tasks.Commands.DeleteTask;
using TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;
using TaskManagement.Application.Features.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Features.Tasks.Queries.GetTasks;

namespace TaskManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<RegisterUserCommand, AuthResponseDto>, RegisterUserCommandHandler>();
        services.AddScoped<ICommandHandler<LoginUserCommand, AuthResponseDto>, LoginUserCommandHandler>();

        services.AddScoped<ICommandHandler<CreateProjectCommand, ProjectResponseDto>, CreateProjectCommandHandler>();
        services.AddScoped<IQueryHandler<GetAllProjectsQuery, IReadOnlyList<ProjectResponseDto>>, GetAllProjectsQueryHandler>();

        services.AddScoped<ICommandHandler<CreateTaskCommand, TaskResponseDto>, CreateTaskCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateTaskStatusCommand, TaskResponseDto>, UpdateTaskStatusCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteTaskCommand, bool>, DeleteTaskCommandHandler>();
        services.AddScoped<IQueryHandler<GetTasksQuery, PagedResult<TaskResponseDto>>, GetTasksQueryHandler>();
        services.AddScoped<IQueryHandler<GetTaskByIdQuery, TaskResponseDto>, GetTaskByIdQueryHandler>();

        return services;
    }
}
