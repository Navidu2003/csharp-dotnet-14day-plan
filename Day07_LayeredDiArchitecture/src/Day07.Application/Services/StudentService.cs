using Day07.Application.DTOs;
using Day07.Application.Interfaces;
using Day07.Application.Options;
using Day07.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Day07.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IServiceProvider _serviceProvider;
    private readonly AcademicSettings _settings;

    public StudentService(
        IStudentRepository repository,
        IServiceProvider serviceProvider,
        IOptions<AcademicSettings> options)
    {
        _repository = repository;
        _serviceProvider = serviceProvider;
        _settings = options.Value;
    }

    public async Task<IReadOnlyList<StudentResponseDto>> GetAllAsync(string? course, bool? passedOnly, CancellationToken ct = default)
    {
        var students = await _repository.GetAllAsync(ct);
        IEnumerable<Student> query = students;

        if (!string.IsNullOrWhiteSpace(course))
            query = query.Where(s => s.CourseName.Contains(course.Trim(), StringComparison.OrdinalIgnoreCase));

        if (passedOnly.HasValue)
            query = query.Where(s => s.IsPassed(_settings.PassMark) == passedOnly.Value);

        return query.OrderByDescending(s => s.Marks).Select(MapToDto).ToList();
    }

    public async Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var student = await _repository.GetByIdAsync(id, ct);
        return student is null ? null : MapToDto(student);
    }

    public async Task<(bool Created, string? Error, StudentResponseDto? Data)> CreateAsync(
        CreateStudentRequest request,
        string notifyChannel = "email",
        CancellationToken ct = default)
    {
        var student = new Student(request.Id, request.Name, request.CourseName, request.Marks, request.Email);
        var added = await _repository.AddAsync(student, ct);
        if (!added)
            return (false, $"Student with ID {request.Id} already exists.", null);

        // Keyed DI Service resolve කිරීම ("email" හෝ "sms")
        var notifier = _serviceProvider.GetKeyedService<INotificationService>(notifyChannel.ToLowerInvariant());
        if (notifier is not null)
        {
            await notifier.SendAsync(
                student.Email,
                $"Welcome {student.Name}! Enrolled in {student.CourseName} at {_settings.InstitutionName}.",
                ct);
        }

        return (true, null, MapToDto(student));
    }

    public async Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken ct = default)
    {
        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null) return null;

        existing.UpdateDetails(request.Name, request.CourseName, request.Marks, request.Email);
        await _repository.UpdateAsync(existing, ct);
        return MapToDto(existing);
    }

    public async Task<StudentResponseDto?> PatchMarksAsync(int id, double newMarks, CancellationToken ct = default)
    {
        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null) return null;

        existing.UpdateMarks(newMarks);
        await _repository.UpdateAsync(existing, ct);
        return MapToDto(existing);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default) => _repository.DeleteAsync(id, ct);

    private StudentResponseDto MapToDto(Student s) => new(
        s.Id,
        s.Name,
        s.CourseName,
        s.Marks,
        s.GetGrade(_settings.PassMark),
        s.IsPassed(_settings.PassMark),
        s.Email,
        _settings.InstitutionName,
        s.UpdatedAtUtc
    );
}
