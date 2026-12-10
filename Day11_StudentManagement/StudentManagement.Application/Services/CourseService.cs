using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StudentManagement.Application.DTOs.Courses;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CourseService> _logger;
    private const string CoursesCacheKey = "all_courses_list";

    public CourseService(
        ICourseRepository courseRepository,
        IMemoryCache cache,
        ILogger<CourseService> logger)
    {
        _courseRepository = courseRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CourseResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CoursesCacheKey, out IReadOnlyList<CourseResponseDto>? cachedCourses) && cachedCourses is not null)
        {
            _logger.LogInformation("Cache HIT: Returning courses from in-memory cache.");
            return cachedCourses;
        }

        _logger.LogInformation("Cache MISS: Fetching courses from PostgreSQL database.");
        var courses = await _courseRepository.GetAllAsync(cancellationToken);
        var dtos = courses.Select(c => new CourseResponseDto(c.Id, c.Title, c.Code, c.Credits)).ToList();

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
            .SetSlidingExpiration(TimeSpan.FromMinutes(2));

        _cache.Set(CoursesCacheKey, dtos, cacheOptions);

        return dtos;
    }

    public async Task<CourseResponseDto> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default)
    {
        var course = new Course
        {
            Title = dto.Title.Trim(),
            Code = dto.Code.Trim().ToUpperInvariant(),
            Credits = dto.Credits
        };

        await _courseRepository.AddAsync(course, cancellationToken);

        // Cache Invalidation: අලුත් course එකක් add වූ නිසා පැරණි cache එක ඉවත් කරයි
        _cache.Remove(CoursesCacheKey);
        _logger.LogInformation("Created new course {CourseCode} ({CourseId}) and invalidated cache.", course.Code, course.Id);

        return new CourseResponseDto(course.Id, course.Title, course.Code, course.Credits);
    }
}
