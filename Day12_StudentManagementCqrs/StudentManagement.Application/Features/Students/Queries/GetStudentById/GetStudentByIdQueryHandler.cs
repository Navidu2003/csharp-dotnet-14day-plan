using StudentManagement.Application.Common.CQRS;
using StudentManagement.Application.Common.Exceptions;
using StudentManagement.Application.DTOs.Students;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.Application.Features.Students.Queries.GetStudentById;

public record GetStudentByIdQuery(Guid Id) : IQuery<StudentResponseDto>;

public class GetStudentByIdQueryHandler : IQueryHandler<GetStudentByIdQuery, StudentResponseDto>
{
    private readonly IStudentRepository _studentRepository;

    public GetStudentByIdQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<StudentResponseDto> HandleAsync(GetStudentByIdQuery query, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepository.GetByIdAsync(query.Id, cancellationToken);
        if (student is null)
        {
            throw new NotFoundException("Student", query.Id);
        }

        return new StudentResponseDto(
            student.Id,
            student.FullName,
            student.Email,
            student.DateOfBirth,
            student.CourseId,
            student.Course?.Title ?? string.Empty);
    }
}
