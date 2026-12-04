using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Persistence;

namespace StudentManagement.Infrastructure.Repositories;

public class EfCourseRepository : ICourseRepository
{
    private readonly AppDbContext _context;
    public EfCourseRepository(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<Course>> GetAllWithStudentsAsync(CancellationToken ct = default)
        => await _context.Courses.AsNoTracking().Include(c => c.Students).ToListAsync(ct);

    public async Task<Course?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Courses.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        => await _context.Courses.AnyAsync(c => c.Code == code, ct);

    public async Task AddAsync(Course course, CancellationToken ct = default)
        => await _context.Courses.AddAsync(course, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}

public class EfStudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;
    public EfStudentRepository(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<Student>> GetAllWithCourseAsync(CancellationToken ct = default)
        => await _context.Students.AsNoTracking().Include(s => s.Course).ToListAsync(ct);

    public async Task<Student?> GetByIdWithCourseAsync(int id, CancellationToken ct = default)
        => await _context.Students.AsNoTracking().Include(s => s.Course).FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        => await _context.Students.AnyAsync(s => s.Email == email, ct);

    public async Task AddAsync(Student student, CancellationToken ct = default)
        => await _context.Students.AddAsync(student, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
