using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Persistence;

namespace StudentManagement.Infrastructure.Repositories;

public sealed class EfStudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;

    public EfStudentRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Student>> GetFilteredAsync(
        int? courseId, bool? passedOnly, double passMark, CancellationToken ct = default)
    {
        IQueryable<Student> query = _db.Students
            .AsNoTracking()
            .Include(s => s.Course);

        if (courseId.HasValue)
            query = query.Where(s => s.CourseId == courseId.Value);

        if (passedOnly.HasValue)
            query = passedOnly.Value
                ? query.Where(s => s.Marks >= passMark)
                : query.Where(s => s.Marks < passMark);

        return await query.OrderBy(s => s.Id).ToListAsync(ct);
    }

    public async Task<Student?> GetByIdWithCourseAsync(int id, bool trackChanges = false, CancellationToken ct = default)
    {
        IQueryable<Student> query = _db.Students.Include(s => s.Course);
        if (!trackChanges) query = query.AsNoTracking();
        return await query.FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<bool> ExistsByEmailAsync(string email, int? excludeId = null, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await _db.Students.AnyAsync(
            s => s.Email == normalized && (!excludeId.HasValue || s.Id != excludeId.Value), ct);
    }

    public async Task AddAsync(Student student, CancellationToken ct = default) =>
        await _db.Students.AddAsync(student, ct);

    public void Remove(Student student) => _db.Students.Remove(student);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
