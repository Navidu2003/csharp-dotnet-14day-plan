using Microsoft.Extensions.Options;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Options;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services;

public interface IAcademicService
{
    Task<IReadOnlyList<CourseResponseDto>> GetCoursesAsync(CancellationToken ct = default);
    Task<CourseResponseDto?> GetCourseByIdAsync(Guid id, CancellationToken ct = default);
    Task<CourseResponseDto> CreateCourseAsync(CreateCourseRequest request, CancellationToken ct = default);
    Task<CourseResponseDto?> UpdateCourseAsync(Guid id, UpdateCourseRequest request, CancellationToken ct = default);
    Task<bool> DeleteCourseAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<StudentResponseDto>> GetStudentsAsync(Guid? courseId = null, bool? passedOnly = null, CancellationToken ct = default);
    Task<StudentResponseDto?> GetStudentByIdAsync(Guid id, CancellationToken ct = default);
    Task<StudentResponseDto> CreateStudentAsync(CreateStudentRequest request, CancellationToken ct = default);
    Task<StudentResponseDto?> UpdateStudentAsync(Guid id, UpdateStudentRequest request, CancellationToken ct = default);
    Task<StudentResponseDto?> PatchStudentMarksAsync(Guid id, PatchStudentMarksRequest request, CancellationToken ct = default);
    Task<bool> DeleteStudentAsync(Guid id, CancellationToken ct = default);
}

public sealed class AcademicService : IAcademicService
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
        return courses.Select(MapToCourseDto).ToList();
    }

    public async Task<CourseResponseDto?> GetCourseByIdAsync(Guid id, CancellationToken ct = default)
    {
        var course = await _courseRepo.GetByIdAsync(id, trackChanges: false, ct);
        return course is null ? null : MapToCourseDto(course);
    }

    public async Task<CourseResponseDto> CreateCourseAsync(CreateCourseRequest request, CancellationToken ct = default)
    {
        if (await _courseRepo.ExistsByCodeAsync(request.Code, null, ct))
            throw new InvalidOperationException($"Course code '{request.Code.Trim().ToUpperInvariant()}' already exists.");

        var course = new Course(request.Code, request.Name, request.Credits);
        await _courseRepo.AddAsync(course, ct);
        await _courseRepo.SaveChangesAsync(ct);

        return MapToCourseDto(course);
    }

    public async Task<CourseResponseDto?> UpdateCourseAsync(Guid id, UpdateCourseRequest request, CancellationToken ct = default)
    {
        var course = await _courseRepo.GetByIdAsync(id, trackChanges: true, ct);
        if (course is null) return null;

        if (await _courseRepo.ExistsByCodeAsync(request.Code, excludeId: id, ct))
            throw new InvalidOperationException($"Course code '{request.Code.Trim().ToUpperInvariant()}' is already used by another course.");

        course.UpdateDetails(request.Code, request.Name, request.Credits);
        await _courseRepo.SaveChangesAsync(ct);

        return MapToCourseDto(course);
    }

    public async Task<bool> DeleteCourseAsync(Guid id, CancellationToken ct = default)
    {
        var course = await _courseRepo.GetByIdAsync(id, trackChanges: true, ct);
        if (course is null) return false;

        _courseRepo.Remove(course);
        await _courseRepo.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<StudentResponseDto>> GetStudentsAsync(
        Guid? courseId = null, bool? passedOnly = null, CancellationToken ct = default)
    {
        var students = await _studentRepo.GetFilteredAsync(courseId, passedOnly, _settings.PassMark, ct);
        return students.Select(s => MapToStudentDto(s)).ToList();
    }

    public async Task<StudentResponseDto?> GetStudentByIdAsync(Guid id, CancellationToken ct = default)
    {
        var student = await _studentRepo.GetByIdWithCourseAsync(id, trackChanges: false, ct);
        return student is null ? null : MapToStudentDto(student);
    }

    public async Task<StudentResponseDto> CreateStudentAsync(CreateStudentRequest request, CancellationToken ct = default)
    {
        var course = await _courseRepo.GetByIdAsync(request.CourseId, trackChanges: false, ct)
            ?? throw new KeyNotFoundException($"Course with ID '{request.CourseId}' was not found.");

        if (await _studentRepo.ExistsByEmailAsync(request.Email, null, ct))
            throw new InvalidOperationException($"Email '{request.Email.Trim().ToLowerInvariant()}' is already registered.");

        var student = new Student(request.Name, request.Email, request.Marks, request.CourseId);
        await _studentRepo.AddAsync(student, ct);
        await _studentRepo.SaveChangesAsync(ct);

        return MapToStudentDto(student, course);
    }

    public async Task<StudentResponseDto?> UpdateStudentAsync(Guid id, UpdateStudentRequest request, CancellationToken ct = default)
    {
        var student = await _studentRepo.GetByIdWithCourseAsync(id, trackChanges: true, ct);
        if (student is null) return null;

        var course = await _courseRepo.GetByIdAsync(request.CourseId, trackChanges: false, ct)
            ?? throw new KeyNotFoundException($"Course with ID '{request.CourseId}' was not found.");

        if (await _studentRepo.ExistsByEmailAsync(request.Email, excludeId: id, ct))
            throw new InvalidOperationException($"Email '{request.Email.Trim().ToLowerInvariant()}' is already registered to another student.");

        student.UpdateDetails(request.Name, request.Email, request.Marks, request.CourseId);
        await _studentRepo.SaveChangesAsync(ct);

        return MapToStudentDto(student, course);
    }

    public async Task<StudentResponseDto?> PatchStudentMarksAsync(Guid id, PatchStudentMarksRequest request, CancellationToken ct = default)
    {
        var student = await _studentRepo.GetByIdWithCourseAsync(id, trackChanges: true, ct);
        if (student is null) return null;

        student.UpdateMarks(request.Marks);
        await _studentRepo.SaveChangesAsync(ct);

        return MapToStudentDto(student);
    }

    public async Task<bool> DeleteStudentAsync(Guid id, CancellationToken ct = default)
    {
        var student = await _studentRepo.GetByIdWithCourseAsync(id, trackChanges: true, ct);
        if (student is null) return false;

        _studentRepo.Remove(student);
        await _studentRepo.SaveChangesAsync(ct);
        return true;
    }

    private static CourseResponseDto MapToCourseDto(Course c) =>
        new(c.Id, c.Code, c.Name, c.Credits, c.CreatedAtUtc);

    private StudentResponseDto MapToStudentDto(Student s, Course? loadedCourse = null)
    {
        var course = loadedCourse ?? s.Course;
        return new StudentResponseDto(
            s.Id,
            s.Name,
            s.Email,
            s.Marks,
            s.GetGrade(),
            s.IsPassed(_settings.PassMark),
            s.CourseId,
            course?.Code ?? "N/A",
            course?.Name ?? "Unassigned",
            s.UpdatedAtUtc);
    }
}
