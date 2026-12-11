using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.DTOs.Courses;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Features.Courses.Queries.GetAllCourses;

public record GetAllCoursesQuery() : IQuery<IReadOnlyList<CourseResponseDto>>;

public class GetAllCoursesQueryHandler : IQueryHandler<GetAllCoursesQuery, IReadOnlyList<CourseResponseDto>>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GetAllCoursesQueryHandler> _logger;
    private const string CoursesCacheKey = "all_courses_list";

    public GetAllCoursesQueryHandler(
        ICourseRepository courseRepository,
        IMemoryCache cache,
        ILogger<GetAllCoursesQueryHandler> logger)
    {
        _courseRepository = courseRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CourseResponseDto>> HandleAsync(GetAllCoursesQuery query, CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CoursesCacheKey, out IReadOnlyList<CourseResponseDto>? cachedCourses) && cachedCourses is not null)
        {
            _logger.LogInformation("Cache HIT: Returning courses from memory.");
            return cachedCourses;
        }

        _logger.LogInformation("Cache MISS: Fetching courses from PostgreSQL.");
        var courses = await _courseRepository.GetAllAsync(cancellationToken);
        var dtos = courses.Select(c => new CourseResponseDto(c.Id, c.Title, c.Code, c.Credits)).ToList();

        _cache.Set(CoursesCacheKey, dtos, new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
            .SetSlidingExpiration(TimeSpan.FromMinutes(2)));

        return dtos;
    }
}
