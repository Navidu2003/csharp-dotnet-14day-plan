using Microsoft.Extensions.Logging;
using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.DTOs.Students;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Features.Students.Queries.GetStudents;

public record GetStudentsQuery(StudentQueryParameters Parameters) : IQuery<PagedResult<StudentResponseDto>>;

public class GetStudentsQueryHandler : IQueryHandler<GetStudentsQuery, PagedResult<StudentResponseDto>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILogger<GetStudentsQueryHandler> _logger;

    public GetStudentsQueryHandler(
        IStudentRepository studentRepository,
        ILogger<GetStudentsQueryHandler> logger)
    {
        _studentRepository = studentRepository;
        _logger = logger;
    }

    public async Task<PagedResult<StudentResponseDto>> HandleAsync(GetStudentsQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("CQRS Query: Fetching students page {PageNumber}", query.Parameters.PageNumber);
        var (items, totalCount) = await _studentRepository.GetPagedAsync(query.Parameters, cancellationToken);

        var dtos = items.Select(s => new StudentResponseDto(
            s.Id,
            s.FullName,
            s.Email,
            s.DateOfBirth,
            s.CourseId,
            s.Course?.Title ?? string.Empty)).ToList();

        return new PagedResult<StudentResponseDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = query.Parameters.PageNumber,
            PageSize = query.Parameters.PageSize
        };
    }
}
