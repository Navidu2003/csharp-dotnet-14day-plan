using Microsoft.Extensions.Logging;
using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.Common.Exceptions;
using StudentManagement.Application.DTOs.Students;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Features.Students.Commands.CreateStudent;

public record CreateStudentCommand(
    string FullName,
    string Email,
    DateTime DateOfBirth,
    Guid CourseId) : ICommand<StudentResponseDto>;

public class CreateStudentCommandHandler : ICommandHandler<CreateStudentCommand, StudentResponseDto>
{
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILogger<CreateStudentCommandHandler> _logger;

    public CreateStudentCommandHandler(
        IStudentRepository studentRepository,
        ICourseRepository courseRepository,
        ILogger<CreateStudentCommandHandler> logger)
    {
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _logger = logger;
    }

    public async Task<StudentResponseDto> HandleAsync(CreateStudentCommand command, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        if (await _studentRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            throw new BadRequestException($"A student with email '{normalizedEmail}' already exists.");
        }

        var course = await _courseRepository.GetByIdAsync(command.CourseId, cancellationToken);
        if (course is null)
        {
            throw new NotFoundException("Course", command.CourseId);
        }

        var student = new Student
        {
            FullName = command.FullName.Trim(),
            Email = normalizedEmail,
            DateOfBirth = DateTime.SpecifyKind(command.DateOfBirth, DateTimeKind.Utc),
            CourseId = course.Id
        };

        await _studentRepository.AddAsync(student, cancellationToken);
        _logger.LogInformation("CQRS Command: Created student {StudentId} in course {CourseId}", student.Id, course.Id);

        return new StudentResponseDto(
            student.Id,
            student.FullName,
            student.Email,
            student.DateOfBirth,
            course.Id,
            course.Title);
    }
}
