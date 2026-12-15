using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.DTOs.Projects;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.UnitTests;

public class ApiIntegrationTests : IClassFixture<ApiIntegrationTests.CustomWebAppFactory>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(CustomWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthEndpoint_ShouldReturnHealthy()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ProjectsEndpoint_WithoutToken_ShouldReturnUnauthorized()
    {
        var response = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RbacAndTaskWorkflow_ShouldEnforceRolesAndPersistData()
    {
        // 1. Login as seeded standard User
        var userLogin = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto("navidu@taskflow.local", "User@123"));
        userLogin.EnsureSuccessStatusCode();
        var userAuth = await userLogin.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(userAuth);

        // 2. Standard User attempting Admin-only Create Project -> 403 Forbidden
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userAuth.Token);
        var forbiddenProject = await _client.PostAsJsonAsync("/api/projects",
            new CreateProjectDto("Unauthorized Project", "Should fail"));
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenProject.StatusCode);

        // 3. Login as seeded Admin
        var adminLogin = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto("admin@taskflow.local", "Admin@123"));
        adminLogin.EnsureSuccessStatusCode();
        var adminAuth = await adminLogin.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(adminAuth);

        // 4. Admin creates a Project -> 201 Created
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.Token);
        var createProjectRes = await _client.PostAsJsonAsync("/api/projects",
            new CreateProjectDto("Integration Sprint", "End-to-end verified project"));
        Assert.Equal(HttpStatusCode.Created, createProjectRes.StatusCode);
        var createdProject = await createProjectRes.Content.ReadFromJsonAsync<ProjectResponseDto>();
        Assert.NotNull(createdProject);

        // 5. Create a Task inside the Project -> 201 Created
        var createTaskRes = await _client.PostAsJsonAsync("/api/tasks",
            new CreateTaskDto("Verify CI/CD", "Ensure tests pass in Docker", TaskPriority.Critical, null, createdProject.Id, adminAuth.UserId));
        Assert.Equal(HttpStatusCode.Created, createTaskRes.StatusCode);
        var createdTask = await createTaskRes.Content.ReadFromJsonAsync<TaskResponseDto>();
        Assert.NotNull(createdTask);

        // 6. Delete Task as Admin -> 204 NoContent
        var deleteRes = await _client.DeleteAsync($"/api/tasks/{createdTask.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteRes.StatusCode);
    }

    public sealed class CustomWebAppFactory : WebApplicationFactory<Program>, IDisposable
    {
        private readonly SqliteConnection _connection = new("DataSource=:memory:");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            _connection.Open();
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) _connection.Dispose();
        }
    }
}
