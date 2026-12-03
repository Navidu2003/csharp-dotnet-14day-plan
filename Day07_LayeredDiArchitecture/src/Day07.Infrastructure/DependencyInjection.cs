using Day07.Application.Interfaces;
using Day07.Infrastructure.BackgroundJobs;
using Day07.Infrastructure.Notifications;
using Day07.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Day07.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IStudentRepository, InMemoryStudentRepository>();

        // .NET 8+ Keyed Services Registration
        services.AddKeyedScoped<INotificationService, EmailNotificationService>("email");
        services.AddKeyedScoped<INotificationService, SmsNotificationService>("sms");

        // Singleton Background Worker using IServiceScopeFactory
        services.AddHostedService<StudentHealthMonitorWorker>();

        return services;
    }
}
