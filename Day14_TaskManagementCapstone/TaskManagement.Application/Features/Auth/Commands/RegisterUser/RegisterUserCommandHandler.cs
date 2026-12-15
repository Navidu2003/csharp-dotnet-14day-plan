using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Auth.Commands.RegisterUser;

public record RegisterUserCommand(string FullName, string Email, string Password, string Role) : ICommand<AuthResponseDto>;

public class RegisterUserCommandHandler(
    IUserRepository userRepo,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtGenerator) : ICommandHandler<RegisterUserCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> HandleAsync(RegisterUserCommand command, CancellationToken ct = default)
    {
        var existing = await userRepo.GetByEmailAsync(command.Email.Trim().ToLowerInvariant(), ct);
        if (existing is not null)
            throw new BadRequestException($"Email '{command.Email}' is already registered.");

        var normalizedRole = command.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User";

        var user = new AppUser
        {
            FullName = command.FullName.Trim(),
            Email = command.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(command.Password),
            Role = normalizedRole
        };

        var created = await userRepo.AddAsync(user, ct);
        var token = jwtGenerator.GenerateToken(created);

        return new AuthResponseDto(created.Id, created.FullName, created.Email, created.Role, token);
    }
}
