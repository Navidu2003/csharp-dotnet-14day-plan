using System.Collections.Concurrent;
using Day07.Application.Interfaces;
using Day07.Domain.Entities;

namespace Day07.Infrastructure.Repositories;

public class InMemoryStudentRepository : IStudentRepository
{
    private readonly ConcurrentDictionary<int, Student> _store = new();

    public InMemoryStudentRepository()
    {
        Seed(new Student(101, "Navidu", "Computer Engineering", 92, "navidu@univ.jfn.ac.lk"));
        Seed(new Student(102, "Kamal", "Software Engineering", 76, "kamal@univ.jfn.ac.lk"));
        Seed(new Student(103, "Nimal", "Computer Engineering", 38, "nimal@univ.jfn.ac.lk"));
    }

    private void Seed(Student s) => _store.TryAdd(s.Id, s);

    public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Student>>(_store.Values.ToList());

    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        _store.TryGetValue(id, out var student);
        return Task.FromResult(student);
    }

    public Task<bool> AddAsync(Student student, CancellationToken ct = default)
        => Task.FromResult(_store.TryAdd(student.Id, student));

    public Task<bool> UpdateAsync(Student student, CancellationToken ct = default)
    {
        _store[student.Id] = student;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_store.TryRemove(id, out _));

    public Task<int> CountAsync(CancellationToken ct = default)
        => Task.FromResult(_store.Count);
}
