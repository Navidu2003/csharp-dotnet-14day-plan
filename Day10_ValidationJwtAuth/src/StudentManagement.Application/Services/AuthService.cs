using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Application.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken ct = default);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenGenerator _jwtGenerator;

    public AuthService(
        IUserRepository userRepo,
        IPasswordHasherService passwordHasher,
        IJwtTokenGenerator jwtGenerator)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _userRepo.EmailExistsAsync(request.Email, ct))
            throw new DomainException($"Email '{request.Email}' is already registered.");

        var tempUser = new AppUser(request.FullName, request.Email, "TEMP_HASH", request.Role);
        var hashedPassword = _passwordHasher.HashPassword(tempUser, request.Password);
        var user = new AppUser(request.FullName, request.Email, hashedPassword, request.Role);

        await _userRepo.AddAsync(user, ct);
        await _userRepo.SaveChangesAsync(ct);

        var (token, expiresAtUtc) = _jwtGenerator.GenerateToken(user);
        return new AuthResponseDto(user.Id, user.FullName, user.Email, user.Role, token, expiresAtUtc);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email, ct);
        if (user is null || !_passwordHasher.VerifyPassword(user, user.PasswordHash, request.Password))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var (token, expiresAtUtc) = _jwtGenerator.GenerateToken(user);
        return new AuthResponseDto(user.Id, user.FullName, user.Email, user.Role, token, expiresAtUtc);
    }
}
