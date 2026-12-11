using Microsoft.Extensions.Logging;
using StudentManagement.Application.Common.Exceptions;
using StudentManagement.Application.Common.Models;
using StudentManagement.Application.DTOs.Students;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILogger<StudentService> _logger;

    public StudentService(
        IStudentRepository studentRepository,
        ICourseRepository courseRepository,
        ILogger<StudentService> logger)
    {
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _logger = logger;
    }

    public async Task<PagedResult<StudentResponseDto>> GetPagedAsync(
        StudentQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Retrieving students page {PageNumber} (Size: {PageSize}, Search: {SearchTerm}, SortBy: {SortBy})",
            parameters.PageNumber, parameters.PageSize, parameters.SearchTerm, parameters.SortBy);

        var (students, totalCount) = await _studentRepository.GetPagedAsync(parameters, cancellationToken);

        var items = students.Select(s => new StudentResponseDto(
            s.Id,
            s.FullName,
            s.Email,
            s.DateOfBirth,
            s.CourseId,
            s.Course?.Title)).ToList();

        return new PagedResult<StudentResponseDto>
        {
            Items = items,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<StudentResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepository.GetByIdAsync(id, cancellationToken);
        if (student is null)
        {
            _logger.LogWarning("Student with ID {StudentId} was not found.", id);
            throw new NotFoundException(nameof(Student), id);
        }

        return new StudentResponseDto(
            student.Id,
            student.FullName,
            student.Email,
            student.DateOfBirth,
            student.CourseId,
            student.Course?.Title);
    }

    public async Task<StudentResponseDto> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await _studentRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            throw new BadRequestException($"A student with email '{normalizedEmail}' already exists.");
        }

        var course = await _courseRepository.GetByIdAsync(dto.CourseId, cancellationToken);
        if (course is null)
        {
            throw new NotFoundException(nameof(Course), dto.CourseId);
        }

        var student = new Student
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            DateOfBirth = DateTime.SpecifyKind(dto.DateOfBirth, DateTimeKind.Utc),
            CourseId = dto.CourseId
        };

        await _studentRepository.AddAsync(student, cancellationToken);
        _logger.LogInformation("Created student {StudentId} enrolled in course {CourseId}", student.Id, course.Id);

        return new StudentResponseDto(
            student.Id,
            student.FullName,
            student.Email,
            student.DateOfBirth,
            student.CourseId,
            course.Title);
    }

    public async Task UpdateAsync(Guid id, UpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepository.GetByIdAsync(id, cancellationToken);
        if (student is null)
        {
            throw new NotFoundException(nameof(Student), id);
        }

        if (!await _courseRepository.ExistsAsync(dto.CourseId, cancellationToken))
        {
            throw new NotFoundException(nameof(Course), dto.CourseId);
        }

        student.FullName = dto.FullName.Trim();
        student.Email = dto.Email.Trim().ToLowerInvariant();
        student.DateOfBirth = DateTime.SpecifyKind(dto.DateOfBirth, DateTimeKind.Utc);
        student.CourseId = dto.CourseId;

        await _studentRepository.UpdateAsync(student, cancellationToken);
        _logger.LogInformation("Updated student {StudentId}", id);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepository.GetByIdAsync(id, cancellationToken);
        if (student is null)
        {
            throw new NotFoundException(nameof(Student), id);
        }

        await _studentRepository.DeleteAsync(student, cancellationToken);
        _logger.LogInformation("Deleted student {StudentId}", id);
    }
}
