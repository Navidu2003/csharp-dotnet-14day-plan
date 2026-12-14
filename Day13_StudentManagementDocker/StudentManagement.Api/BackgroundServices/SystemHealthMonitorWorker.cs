namespace StudentManagement.Api.BackgroundServices;

public class SystemHealthMonitorWorker : BackgroundService
{
    private readonly ILogger<SystemHealthMonitorWorker> _logger;

    public SystemHealthMonitorWorker(ILogger<SystemHealthMonitorWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Background Worker started at: {Time}", DateTimeOffset.UtcNow);

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Background Heartbeat: StudentManagement API is healthy at {Time}", DateTimeOffset.UtcNow);
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
