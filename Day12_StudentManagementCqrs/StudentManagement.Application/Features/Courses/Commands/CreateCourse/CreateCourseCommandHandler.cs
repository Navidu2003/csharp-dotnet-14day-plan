using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.DTOs.Courses;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Features.Courses.Commands.CreateCourse;

public record CreateCourseCommand(string Title, string Code, int Credits) : ICommand<CourseResponseDto>;

public class CreateCourseCommandHandler : ICommandHandler<CreateCourseCommand, CourseResponseDto>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CreateCourseCommandHandler> _logger;
    private const string CoursesCacheKey = "all_courses_list";

    public CreateCourseCommandHandler(
        ICourseRepository courseRepository,
        IMemoryCache cache,
        ILogger<CreateCourseCommandHandler> logger)
    {
        _courseRepository = courseRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<CourseResponseDto> HandleAsync(CreateCourseCommand command, CancellationToken cancellationToken = default)
    {
        var course = new Course
        {
            Title = command.Title.Trim(),
            Code = command.Code.Trim().ToUpperInvariant(),
            Credits = command.Credits
        };

        await _courseRepository.AddAsync(course, cancellationToken);
        _cache.Remove(CoursesCacheKey);
        _logger.LogInformation("CQRS Command: Created course {CourseCode} and invalidated cache.", course.Code);

        return new CourseResponseDto(course.Id, course.Title, course.Code, course.Credits);
    }
}
