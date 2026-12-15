using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.DTOs.Auth;

public record RegisterRequestDto([Required, MaxLength(100)] string FullName, [Required, EmailAddress, MaxLength(150)] string Email, [Required, MinLength(6)] string Password, string Role = "User");
public record LoginRequestDto([Required, EmailAddress] string Email, [Required] string Password);
public record AuthResponseDto(int UserId, string FullName, string Email, string Role, string Token);
