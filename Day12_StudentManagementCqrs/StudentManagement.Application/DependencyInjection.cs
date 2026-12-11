using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.DTOs.Courses;
using StudentManagement.Application.DTOs.Students;
using StudentManagement.Application.Features.Courses.Commands.CreateCourse;
using StudentManagement.Application.Features.Courses.Queries.GetAllCourses;
using StudentManagement.Application.Features.Students.Commands.CreateStudent;
using StudentManagement.Application.Features.Students.Queries.GetStudentById;
using StudentManagement.Application.Features.Students.Queries.GetStudents;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Services;

namespace StudentManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Legacy Services (kept if needed for update/delete)
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<ICourseService, CourseService>();

        // CQRS Command & Query Handlers
        services.AddScoped<ICommandHandler<CreateStudentCommand, StudentResponseDto>, CreateStudentCommandHandler>();
        services.AddScoped<IQueryHandler<GetStudentsQuery, PagedResult<StudentResponseDto>>, GetStudentsQueryHandler>();
        services.AddScoped<IQueryHandler<GetStudentByIdQuery, StudentResponseDto>, GetStudentByIdQueryHandler>();
        services.AddScoped<ICommandHandler<CreateCourseCommand, CourseResponseDto>, CreateCourseCommandHandler>();
        services.AddScoped<IQueryHandler<GetAllCoursesQuery, IReadOnlyList<CourseResponseDto>>, GetAllCoursesQueryHandler>();

        return services;
    }
}
