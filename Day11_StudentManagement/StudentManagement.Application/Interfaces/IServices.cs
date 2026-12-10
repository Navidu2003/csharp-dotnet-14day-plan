using StudentManagement.Application.Common.Models;
using StudentManagement.Application.DTOs.Courses;
using StudentManagement.Application.DTOs.Students;

namespace StudentManagement.Application.Interfaces;

public interface IStudentService
{
    Task<PagedResult<StudentResponseDto>> GetPagedAsync(StudentQueryParameters parameters, CancellationToken cancellationToken = default);
    Task<StudentResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StudentResponseDto> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateStudentDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ICourseService
{
    Task<IReadOnlyList<CourseResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CourseResponseDto> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default);
}
