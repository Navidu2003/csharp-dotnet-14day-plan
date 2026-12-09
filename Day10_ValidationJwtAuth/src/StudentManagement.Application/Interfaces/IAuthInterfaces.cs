using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces;

public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddAsync(AppUser user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(AppUser user);
}

public interface IPasswordHasherService
{
    string HashPassword(AppUser user, string password);
    bool VerifyPassword(AppUser user, string hashedPassword, string providedPassword);
}
