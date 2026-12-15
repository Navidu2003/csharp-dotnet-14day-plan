using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.CQRS;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Features.Auth.Commands.LoginUser;
using TaskManagement.Application.Features.Auth.Commands.RegisterUser;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    ICommandHandler<RegisterUserCommand, AuthResponseDto> registerHandler,
    ICommandHandler<LoginUserCommand, AuthResponseDto> loginHandler) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto dto, CancellationToken ct)
    {
        var result = await registerHandler.HandleAsync(
            new RegisterUserCommand(dto.FullName, dto.Email, dto.Password, dto.Role), ct);
        return Created(string.Empty, result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
    {
        var result = await loginHandler.HandleAsync(new LoginUserCommand(dto.Email, dto.Password), ct);
        return Ok(result);
    }
}
