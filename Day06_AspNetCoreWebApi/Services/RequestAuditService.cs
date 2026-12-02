using Day06_AspNetCoreWebApi.Interfaces;

namespace Day06_AspNetCoreWebApi.Services;

public class RequestAuditService : IRequestAuditService
{
    private readonly ILogger<RequestAuditService> _logger;
    public Guid InstanceId { get; } = Guid.NewGuid();

    public RequestAuditService(ILogger<RequestAuditService> logger)
    {
        _logger = logger;
    }

    public void LogAction(string action)
    {
        _logger.LogInformation("[Audit:{InstanceId}] {Action}", InstanceId.ToString()[..8], action);
    }
}
