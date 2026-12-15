using Microsoft.Extensions.Caching.Memory;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Features.Projects.Queries.GetAllProjects;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Security;

namespace TaskManagement.UnitTests;

public class TaskHandlersUnitTests
{
    [Fact]
    public void PasswordHasher_ShouldHashAndVerifyCorrectly()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("StrongPass@2026");

        Assert.NotEqual("StrongPass@2026", hash);
        Assert.True(hasher.Verify("StrongPass@2026", hash));
        Assert.False(hasher.Verify("WrongPassword", hash));
    }

    [Fact]
    public async Task CreateTaskHandler_WhenProjectNotFound_ShouldThrowNotFoundException()
    {
        var taskRepo = new FakeTaskRepository();
        var projectRepo = new FakeProjectRepository();
        var userRepo = new FakeUserRepository();
        var cache = new MemoryCache(new MemoryCacheOptions());

        var handler = new CreateTaskCommandHandler(taskRepo, projectRepo, userRepo, cache);
        var command = new CreateTaskCommand("Deploy API", "Run Docker stack", TaskPriority.High, null, 999, null);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.HandleAsync(command));
    }

    [Fact]
    public async Task CreateTaskHandler_WithValidProject_ShouldCreateTodoTaskAndInvalidateCache()
    {
        var project = new Project { Id = 1, Name = "Capstone" };
        var taskRepo = new FakeTaskRepository();
        var projectRepo = new FakeProjectRepository([project]);
        var userRepo = new FakeUserRepository();
        var cache = new MemoryCache(new MemoryCacheOptions());
        cache.Set("projects:all", new List<object>());

        var handler = new CreateTaskCommandHandler(taskRepo, projectRepo, userRepo, cache);
        var command = new CreateTaskCommand("Write Tests", "Add xUnit suite", TaskPriority.Critical, null, 1, null);

        var result = await handler.HandleAsync(command);

        Assert.Equal("Write Tests", result.Title);
        Assert.Equal("Todo", result.Status);
        Assert.Equal("Critical", result.Priority);
        Assert.False(cache.TryGetValue("projects:all", out _));
    }

    [Fact]
    public async Task GetAllProjectsHandler_ShouldCacheResultAfterFirstCall()
    {
        var projectRepo = new FakeProjectRepository([new Project { Id = 1, Name = "Cached Project" }]);
        var cache = new MemoryCache(new MemoryCacheOptions());
        var handler = new GetAllProjectsQueryHandler(projectRepo, cache);

        var first = await handler.HandleAsync(new GetAllProjectsQuery());
        var second = await handler.HandleAsync(new GetAllProjectsQuery());

        Assert.Single(first);
        Assert.Single(second);
        Assert.Equal(1, projectRepo.GetAllCallCount);
    }

    private sealed class FakeProjectRepository(List<Project>? seed = null) : IProjectRepository
    {
        private readonly List<Project> _projects = seed ?? [];
        public int GetAllCallCount { get; private set; }

        public Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken ct = default)
        {
            GetAllCallCount++;
            return Task.FromResult<IReadOnlyList<Project>>(_projects);
        }

        public Task<Project?> GetByIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));

        public Task<Project> AddAsync(Project project, CancellationToken ct = default)
        {
            project.Id = _projects.Count + 1;
            _projects.Add(project);
            return Task.FromResult(project);
        }
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default) => Task.FromResult<AppUser?>(null);
        public Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default) => Task.FromResult<AppUser?>(null);
        public Task<AppUser> AddAsync(AppUser user, CancellationToken ct = default) => Task.FromResult(user);
    }

    private sealed class FakeTaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = [];
        public Task<PagedResult<TaskItem>> GetPagedAsync(TaskFilterParams filter, CancellationToken ct = default) =>
            Task.FromResult(new PagedResult<TaskItem>(_tasks, _tasks.Count, 1, 10));
        public Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(_tasks.FirstOrDefault(t => t.Id == id));
        public Task<TaskItem> AddAsync(TaskItem task, CancellationToken ct = default)
        {
            task.Id = _tasks.Count + 1;
            _tasks.Add(task);
            return Task.FromResult(task);
        }
        public Task UpdateAsync(TaskItem task, CancellationToken ct = default) => Task.CompletedTask;
        public Task DeleteAsync(TaskItem task, CancellationToken ct = default) => Task.CompletedTask;
    }
}
