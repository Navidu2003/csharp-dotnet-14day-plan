using Day07.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Day07.Infrastructure.Notifications;

public class EmailNotificationService : INotificationService
{
    private readonly ILogger<EmailNotificationService> _logger;
    public string Channel => "email";

    public EmailNotificationService(ILogger<EmailNotificationService> logger) => _logger = logger;

    public Task SendAsync(string recipient, string message, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL SENT] To: {Recipient} | Message: {Message}", recipient, message);
        return Task.CompletedTask;
    }
}

public class SmsNotificationService : INotificationService
{
    private readonly ILogger<SmsNotificationService> _logger;
    public string Channel => "sms";

    public SmsNotificationService(ILogger<SmsNotificationService> logger) => _logger = logger;

    public Task SendAsync(string recipient, string message, CancellationToken ct = default)
    {
        _logger.LogInformation("[SMS SENT] To: {Recipient} | Message: {Message}", recipient, message);
        return Task.CompletedTask;
    }
}
