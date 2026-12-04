using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces;

public interface ICourseRepository
{
    Task<IReadOnlyList<Course>> GetAllWithStudentsAsync(CancellationToken ct = default);
    Task<Course?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);
    Task AddAsync(Course course, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllWithCourseAsync(CancellationToken ct = default);
    Task<Student?> GetByIdWithCourseAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(Student student, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
