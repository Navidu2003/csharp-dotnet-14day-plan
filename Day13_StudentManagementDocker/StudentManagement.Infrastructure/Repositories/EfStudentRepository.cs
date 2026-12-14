using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.DTOs.Students;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Persistence;

namespace StudentManagement.Infrastructure.Repositories;

public class EfStudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public EfStudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<Student> Items, int TotalCount)> GetPagedAsync(
        StudentQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Student> query = _context.Students
            .AsNoTracking()
            .Include(s => s.Course);

        if (parameters.CourseId.HasValue)
        {
            query = query.Where(s => s.CourseId == parameters.CourseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            var term = $"%{parameters.SearchTerm.Trim()}%";
            query = query.Where(s =>
                EF.Functions.ILike(s.FullName, term) ||
                EF.Functions.ILike(s.Email, term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = parameters.SortBy?.ToLowerInvariant() switch
        {
            "email" => parameters.IsDescending ? query.OrderByDescending(s => s.Email) : query.OrderBy(s => s.Email),
            "dob" => parameters.IsDescending ? query.OrderByDescending(s => s.DateOfBirth) : query.OrderBy(s => s.DateOfBirth),
            "created" => parameters.IsDescending ? query.OrderByDescending(s => s.CreatedAtUtc) : query.OrderBy(s => s.CreatedAtUtc),
            _ => parameters.IsDescending ? query.OrderByDescending(s => s.FullName) : query.OrderBy(s => s.FullName)
        };

        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Students.AnyAsync(s => s.Email == email, cancellationToken);
    }

    public async Task AddAsync(Student student, CancellationToken cancellationToken = default)
    {
        await _context.Students.AddAsync(student, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Student student, CancellationToken cancellationToken = default)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Student student, CancellationToken cancellationToken = default)
    {
        _context.Students.Remove(student);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
