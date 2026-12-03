using Day07.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Day07.Infrastructure.BackgroundJobs;

public class StudentHealthMonitorWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<StudentHealthMonitorWorker> _logger;

    public StudentHealthMonitorWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<StudentHealthMonitorWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Singleton ඇතුළේ Scoped service එකක් ආරක්ෂිතව resolve කිරීම
            using var scope = _scopeFactory.CreateScope();
            var studentService = scope.ServiceProvider.GetRequiredService<IStudentService>();
            var allStudents = await studentService.GetAllAsync(null, null, stoppingToken);

            _logger.LogInformation(
                "[ScopeFactory Monitor] Active Students Count: {Count} (Checked at {Time:HH:mm:ss})",
                allStudents.Count,
                DateTime.Now);

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
