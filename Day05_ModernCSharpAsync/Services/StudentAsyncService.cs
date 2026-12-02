// ============================================================================
// 8. ASYNC SERVICE IMPLEMENTATION (Services/StudentAsyncService.cs)
// Concepts: Delegate Events (Action<T>), Extension usage, LINQ Lambdas, Task.WhenAll
// ============================================================================
using Day05_ModernCSharpAsync.Exceptions;
using Day05_ModernCSharpAsync.Extensions;
using Day05_ModernCSharpAsync.Interfaces;
using Day05_ModernCSharpAsync.Models;
using Day05_ModernCSharpAsync.Records;

namespace Day05_ModernCSharpAsync.Services;

public class StudentAsyncService : IStudentAsyncService
{
    private readonly IRepository<int, Student> _repository;

    public event Action<StudentDto>? StudentRegistered;

    public StudentAsyncService(IRepository<int, Student> repository)
    {
        _repository = repository;
    }

    private static StudentDto MapToDto(Student s) => new(
        Id: s.Id,
        Name: s.Name,
        CourseName: s.CourseName,
        Marks: s.Marks,
        Grade: s.GetGrade(),
        IsPassed: s.IsPassed(),
        ContactEmail: s.Email.ToDisplayName()
    );

    public async Task<OperationResult<StudentDto>> RegisterStudentAsync(Student student, CancellationToken ct = default)
    {
        if (await _repository.ExistsAsync(student.Id, ct))
            throw new DuplicateStudentException(student.Id);

        await _repository.AddAsync(student.Id, student, ct);

        var dto = MapToDto(student);
        StudentRegistered?.Invoke(dto);
        return new OperationResult<StudentDto>(true, "Student registered asynchronously.", dto);
    }

    public async Task<StudentDto> GetStudentDtoByIdAsync(int id, CancellationToken ct = default)
    {
        Student? student = await _repository.GetByIdAsync(id, ct);
        if (student is null)
            throw new StudentNotFoundException(id);

        return MapToDto(student);
    }

    public async Task<IReadOnlyList<StudentDto>> GetAllStudentsAsync(CancellationToken ct = default)
    {
        var students = await _repository.GetAllAsync(ct);
        return students
            .OrderByDescending(s => s.Marks)
            .Select(MapToDto)
            .ToList()
            .AsReadOnly();
    }

    public async Task<OperationResult<StudentDto>> UpdateMarksAsync(int id, double newMarks, CancellationToken ct = default)
    {
        Student? student = await _repository.GetByIdAsync(id, ct);
        if (student is null)
            throw new StudentNotFoundException(id);

        student.Marks = newMarks;
        return new OperationResult<StudentDto>(true, "Marks updated asynchronously.", MapToDto(student));
    }

    public async Task<OperationResult<bool>> RemoveStudentAsync(int id, CancellationToken ct = default)
    {
        bool deleted = await _repository.DeleteAsync(id, ct);
        if (!deleted)
            throw new StudentNotFoundException(id);

        return new OperationResult<bool>(true, $"Student {id} removed.", true);
    }

    public async Task<IReadOnlyList<CourseAnalyticsRecord>> GenerateParallelCourseAnalyticsAsync(CancellationToken ct = default)
    {
        var allStudents = await _repository.GetAllAsync(ct);

        var courseTasks = allStudents
            .GroupBy(s => s.CourseName)
            .Select(async group =>
            {
                await Task.Delay(60, ct);
                return new CourseAnalyticsRecord(
                    CourseName: group.Key,
                    StudentCount: group.Count(),
                    AverageMarks: Math.Round(group.Average(s => s.Marks), 2),
                    HighestMarks: group.Max(s => s.Marks)
                );
            });

        CourseAnalyticsRecord[] results = await Task.WhenAll(courseTasks);
        return results.OrderByDescending(r => r.AverageMarks).ToList().AsReadOnly();
    }
}
