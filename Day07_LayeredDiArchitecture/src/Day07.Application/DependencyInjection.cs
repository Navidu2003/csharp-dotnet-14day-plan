using Day07.Application.Interfaces;
using Day07.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Day07.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IStudentService, StudentService>();
        return services;
    }
}
