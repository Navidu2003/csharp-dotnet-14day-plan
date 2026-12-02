using Day06_AspNetCoreWebApi.Dtos;
using Day06_AspNetCoreWebApi.Interfaces;
using Day06_AspNetCoreWebApi.Models;

namespace Day06_AspNetCoreWebApi.Services;

public class StudentApiService : IStudentApiService
{
    private readonly IRepository<int, Student> _repository;
    private readonly IRequestAuditService _audit;

    public StudentApiService(IRepository<int, Student> repository, IRequestAuditService audit)
    {
        _repository = repository;
        _audit = audit;
    }

    private static StudentResponseDto MapToDto(Student s) => new(
        Id: s.Id,
        Name: s.Name,
        CourseName: s.CourseName,
        Marks: s.Marks,
        Grade: s.GetGrade(),
        IsPassed: s.IsPassed(),
        ContactEmail: string.IsNullOrWhiteSpace(s.Email) ? "N/A" : s.Email.Trim(),
        UpdatedAtUtc: s.UpdatedAtUtc
    );

    public async Task<IReadOnlyList<StudentResponseDto>> GetAllAsync(string? course = null, bool? passedOnly = null, CancellationToken ct = default)
    {
        _audit.LogAction($"Fetching students (course={course ?? "ALL"}, passedOnly={passedOnly?.ToString() ?? "ALL"})");
        var students = await _repository.GetAllAsync(ct);

        IEnumerable<Student> query = students;

        if (!string.IsNullOrWhiteSpace(course))
            query = query.Where(s => s.CourseName.Contains(course.Trim(), StringComparison.OrdinalIgnoreCase));

        if (passedOnly.HasValue)
            query = query.Where(s => s.IsPassed() == passedOnly.Value);

        return query.OrderByDescending(s => s.Marks).Select(MapToDto).ToList().AsReadOnly();
    }

    public async Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        _audit.LogAction($"Fetching student ID {id}");
        var student = await _repository.GetByIdAsync(id, ct);
        return student is null ? null : MapToDto(student);
    }

    public async Task<(bool Created, string Error, StudentResponseDto? Data)> CreateAsync(CreateStudentRequest request, CancellationToken ct = default)
    {
        if (await _repository.ExistsAsync(request.Id, ct))
            return (false, $"Student with ID {request.Id} already exists.", null);

        var student = new Student
        {
            Id = request.Id,
            Name = request.Name.Trim(),
            CourseName = request.CourseName.Trim(),
            Marks = request.Marks,
            Email = request.Email,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await _repository.AddAsync(student.Id, student, ct);
        _audit.LogAction($"Created student ID {student.Id} ({student.Name})");
        return (true, string.Empty, MapToDto(student));
    }

    public async Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken ct = default)
    {
        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null) return null;

        existing.Name = request.Name.Trim();
        existing.CourseName = request.CourseName.Trim();
        existing.Marks = request.Marks;
        existing.Email = request.Email;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _repository.UpdateAsync(id, existing, ct);
        _audit.LogAction($"Updated full record for student ID {id}");
        return MapToDto(existing);
    }

    public async Task<StudentResponseDto?> UpdateMarksAsync(int id, double marks, CancellationToken ct = default)
    {
        var student = await _repository.GetByIdAsync(id, ct);
        if (student is null) return null;

        student.Marks = marks;
        student.UpdatedAtUtc = DateTime.UtcNow;
        await _repository.UpdateAsync(id, student, ct);
        _audit.LogAction($"Patched marks for student ID {id} to {marks}");
        return MapToDto(student);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var deleted = await _repository.DeleteAsync(id, ct);
        if (deleted) _audit.LogAction($"Deleted student ID {id}");
        return deleted;
    }

    public async Task<IReadOnlyList<CourseAnalyticsDto>> GetCourseAnalyticsAsync(CancellationToken ct = default)
    {
        _audit.LogAction("Generating course analytics report");
        var students = await _repository.GetAllAsync(ct);

        return students
            .GroupBy(s => s.CourseName)
            .Select(g => new CourseAnalyticsDto(
                CourseName: g.Key,
                StudentCount: g.Count(),
                AverageMarks: Math.Round(g.Average(s => s.Marks), 2),
                HighestMarks: g.Max(s => s.Marks),
                PassedCount: g.Count(s => s.IsPassed())
            ))
            .OrderByDescending(c => c.AverageMarks)
            .ToList()
            .AsReadOnly();
    }
}
