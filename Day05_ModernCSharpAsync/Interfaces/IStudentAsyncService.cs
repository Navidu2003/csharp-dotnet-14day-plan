// ============================================================================
// 7. ASYNC SERVICE INTERFACE (Interfaces/IStudentAsyncService.cs)
// Concepts: Abstraction layer for async business operations
// ============================================================================
using Day05_ModernCSharpAsync.Models;
using Day05_ModernCSharpAsync.Records;

namespace Day05_ModernCSharpAsync.Interfaces;

public interface IStudentAsyncService
{
    Task<OperationResult<StudentDto>> RegisterStudentAsync(Student student, CancellationToken ct = default);
    Task<StudentDto> GetStudentDtoByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<StudentDto>> GetAllStudentsAsync(CancellationToken ct = default);
    Task<OperationResult<StudentDto>> UpdateMarksAsync(int id, double newMarks, CancellationToken ct = default);
    Task<OperationResult<bool>> RemoveStudentAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<CourseAnalyticsRecord>> GenerateParallelCourseAnalyticsAsync(CancellationToken ct = default);
}
