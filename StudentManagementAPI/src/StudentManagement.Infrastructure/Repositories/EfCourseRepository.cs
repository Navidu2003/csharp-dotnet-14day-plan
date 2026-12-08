using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Persistence;

namespace StudentManagement.Infrastructure.Repositories;

public sealed class EfCourseRepository : ICourseRepository
{
    private readonly AppDbContext _db;

    public EfCourseRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Course>> GetAllWithStudentsAsync(CancellationToken ct = default) =>
        await _db.Courses.AsNoTracking().Include(c => c.Students).OrderBy(c => c.Id).ToListAsync(ct);

    public async Task<Course?> GetByIdAsync(int id, bool trackChanges = false, CancellationToken ct = default)
    {
        IQueryable<Course> query = _db.Courses;
        if (!trackChanges) query = query.AsNoTracking();
        return await query.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<bool> ExistsByCodeAsync(string code, int? excludeId = null, CancellationToken ct = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _db.Courses.AnyAsync(
            c => c.Code == normalized && (!excludeId.HasValue || c.Id != excludeId.Value), ct);
    }

    public async Task AddAsync(Course course, CancellationToken ct = default) =>
        await _db.Courses.AddAsync(course, ct);

    public void Remove(Course course) => _db.Courses.Remove(course);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
