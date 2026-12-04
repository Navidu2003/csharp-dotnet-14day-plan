using StudentManagement.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace StudentManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAcademicService, AcademicService>();
        return services;
    }
}
