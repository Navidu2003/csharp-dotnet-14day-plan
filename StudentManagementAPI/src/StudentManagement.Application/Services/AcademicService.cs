using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Options;
using StudentManagement.Domain.Entities;
using Microsoft.Extensions.Options;

namespace StudentManagement.Application.Services;

public interface IAcademicService
{
    Task<IReadOnlyList<CourseResponseDto>> GetCoursesAsync(CancellationToken ct = default);
    Task<(bool Created, string? Error, CourseResponseDto? Data)> CreateCourseAsync(CreateCourseRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<StudentResponseDto>> GetStudentsAsync(CancellationToken ct = default);
    Task<StudentResponseDto?> GetStudentByIdAsync(int id, CancellationToken ct = default);
    Task<(bool Created, string? Error, StudentResponseDto? Data)> CreateStudentAsync(CreateStudentRequest request, CancellationToken ct = default);
}

public class AcademicService : IAcademicService
{
    private readonly ICourseRepository _courseRepo;
    private readonly IStudentRepository _studentRepo;
    private readonly AcademicSettings _settings;

    public AcademicService(
        ICourseRepository courseRepo,
        IStudentRepository studentRepo,
        IOptions<AcademicSettings> options)
    {
        _courseRepo = courseRepo;
        _studentRepo = studentRepo;
        _settings = options.Value;
    }

    public async Task<IReadOnlyList<CourseResponseDto>> GetCoursesAsync(CancellationToken ct = default)
    {
        var courses = await _courseRepo.GetAllWithStudentsAsync(ct);
        return courses.Select(c => new CourseResponseDto(c.Id, c.Code, c.Name, c.Credits, c.Students.Count)).ToList();
    }

    public async Task<(bool Created, string? Error, CourseResponseDto? Data)> CreateCourseAsync(CreateCourseRequest request, CancellationToken ct = default)
    {
        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        if (await _courseRepo.ExistsByCodeAsync(normalizedCode, ct))
            return (false, $"Course code '{normalizedCode}' already exists.", null);

        var course = new Course(normalizedCode, request.Name, request.Credits);
        await _courseRepo.AddAsync(course, ct);
        await _courseRepo.SaveChangesAsync(ct);

        return (true, null, new CourseResponseDto(course.Id, course.Code, course.Name, course.Credits, 0));
    }

    public async Task<IReadOnlyList<StudentResponseDto>> GetStudentsAsync(CancellationToken ct = default)
    {
        var students = await _studentRepo.GetAllWithCourseAsync(ct);
        return students.OrderByDescending(s => s.Marks).Select(MapToDto).ToList();
    }

    public async Task<StudentResponseDto?> GetStudentByIdAsync(int id, CancellationToken ct = default)
    {
        var student = await _studentRepo.GetByIdWithCourseAsync(id, ct);
        return student is null ? null : MapToDto(student);
    }

    public async Task<(bool Created, string? Error, StudentResponseDto? Data)> CreateStudentAsync(CreateStudentRequest request, CancellationToken ct = default)
    {
        var course = await _courseRepo.GetByIdAsync(request.CourseId, ct);
        if (course is null)
            return (false, $"Course with ID {request.CourseId} does not exist.", null);

        if (await _studentRepo.ExistsByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct))
            return (false, $"Student with email '{request.Email}' is already registered.", null);

        var student = new Student(request.Name, request.Email, request.Marks, request.CourseId);
        await _studentRepo.AddAsync(student, ct);
        await _studentRepo.SaveChangesAsync(ct);

        var saved = await _studentRepo.GetByIdWithCourseAsync(student.Id, ct);
        return (true, null, MapToDto(saved!));
    }

    private StudentResponseDto MapToDto(Student s) => new(
        s.Id,
        s.Name,
        s.Email,
        s.Marks,
        s.GetGrade(_settings.PassMark),
        s.IsPassed(_settings.PassMark),
        s.CourseId,
        s.Course?.Code ?? "N/A",
        s.Course?.Name ?? "Unassigned",
        _settings.InstitutionName,
        s.EnrolledAtUtc
    );
}
