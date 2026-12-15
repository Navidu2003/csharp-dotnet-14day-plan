using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Features.Auth.Commands.LoginUser;

public record LoginUserCommand(string Email, string Password) : ICommand<AuthResponseDto>;

public class LoginUserCommandHandler(
    IUserRepository userRepo,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtGenerator) : ICommandHandler<LoginUserCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> HandleAsync(LoginUserCommand command, CancellationToken ct = default)
    {
        var user = await userRepo.GetByEmailAsync(command.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        var token = jwtGenerator.GenerateToken(user);
        return new AuthResponseDto(user.Id, user.FullName, user.Email, user.Role, token);
    }
}
