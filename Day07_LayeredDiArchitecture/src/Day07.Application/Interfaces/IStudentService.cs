using Day07.Application.DTOs;

namespace Day07.Application.Interfaces;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponseDto>> GetAllAsync(string? course, bool? passedOnly, CancellationToken ct = default);
    Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<(bool Created, string? Error, StudentResponseDto? Data)> CreateAsync(CreateStudentRequest request, string notifyChannel = "email", CancellationToken ct = default);
    Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken ct = default);
    Task<StudentResponseDto?> PatchMarksAsync(int id, double newMarks, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
