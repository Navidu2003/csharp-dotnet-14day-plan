using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces;

public interface ICourseRepository
{
    Task<IReadOnlyList<Course>> GetAllWithStudentsAsync(CancellationToken ct = default);
    Task<Course?> GetByIdAsync(Guid id, bool trackChanges = false, CancellationToken ct = default);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Course course, CancellationToken ct = default);
    void Remove(Course course);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetFilteredAsync(Guid? courseId, bool? passedOnly, double passMark, CancellationToken ct = default);
    Task<Student?> GetByIdWithCourseAsync(Guid id, bool trackChanges = false, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Student student, CancellationToken ct = default);
    void Remove(Student student);
    Task SaveChangesAsync(CancellationToken ct = default);
}
