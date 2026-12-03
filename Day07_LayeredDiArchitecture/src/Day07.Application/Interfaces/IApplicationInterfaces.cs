using Day07.Domain.Entities;

namespace Day07.Application.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default);
    Task<Student?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> AddAsync(Student student, CancellationToken ct = default);
    Task<bool> UpdateAsync(Student student, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
}

public interface INotificationService
{
    string Channel { get; }
    Task SendAsync(string recipient, string message, CancellationToken ct = default);
}
