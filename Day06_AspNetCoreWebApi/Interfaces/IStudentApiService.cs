using Day06_AspNetCoreWebApi.Dtos;

namespace Day06_AspNetCoreWebApi.Interfaces;

public interface IStudentApiService
{
    Task<IReadOnlyList<StudentResponseDto>> GetAllAsync(string? course = null, bool? passedOnly = null, CancellationToken ct = default);
    Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<(bool Created, string Error, StudentResponseDto? Data)> CreateAsync(CreateStudentRequest request, CancellationToken ct = default);
    Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken ct = default);
    Task<StudentResponseDto?> UpdateMarksAsync(int id, double marks, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<CourseAnalyticsDto>> GetCourseAnalyticsAsync(CancellationToken ct = default);
}

public interface IRequestAuditService
{
    Guid InstanceId { get; }
    void LogAction(string action);
}
