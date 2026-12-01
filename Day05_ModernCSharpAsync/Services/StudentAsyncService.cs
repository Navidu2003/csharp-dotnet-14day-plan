using Day05_ModernCSharpAsync.Exceptions;
using Day05_ModernCSharpAsync.Interfaces;
using Day05_ModernCSharpAsync.Models;
using Day05_ModernCSharpAsync.Records;

namespace Day05_ModernCSharpAsync.Services;

public class StudentAsyncService : IStudentAsyncService
{
    private readonly IRepository<int, Student> _repository;

    public StudentAsyncService(IRepository<int, Student> repository)
    {
        _repository = repository;
    }

    // Helper mapping Entity -> Immutable Record with null-coalescing
    private static StudentDto MapToDto(Student s) => new(
        Id: s.Id,
        Name: s.Name,
        CourseName: s.CourseName,
        Marks: s.Marks,
        Grade: s.GetGrade(),
        IsPassed: s.IsPassed(),
        ContactEmail: s.Email ?? "N/A (No email provided)"
    );

    public async Task<OperationResult<StudentDto>> RegisterStudentAsync(Student student, CancellationToken ct = default)
    {
        if (await _repository.ExistsAsync(student.Id, ct))
            throw new DuplicateStudentException(student.Id);

        await _repository.AddAsync(student.Id, student, ct);
        return new OperationResult<StudentDto>(true, "Student registered asynchronously.", MapToDto(student));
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

    // Demonstrates Task.WhenAll running parallel async tasks per course
    public async Task<IReadOnlyList<CourseAnalyticsRecord>> GenerateParallelCourseAnalyticsAsync(CancellationToken ct = default)
    {
        var allStudents = await _repository.GetAllAsync(ct);

        var courseTasks = allStudents
            .GroupBy(s => s.CourseName)
            .Select(async group =>
            {
                await Task.Delay(60, ct); // Simulated parallel report generation per course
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
