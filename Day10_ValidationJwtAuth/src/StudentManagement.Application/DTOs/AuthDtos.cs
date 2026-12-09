using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Application.DTOs;

public record RegisterRequest(
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 120 characters.")]
    string FullName,

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(180)]
    string Email,

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
    string Password,

    [RegularExpression(@"^(Admin|Student)$", ErrorMessage = "Role must be either 'Admin' or 'Student'.")]
    string Role = "Student"
);

public record LoginRequest(
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    string Email,

    [Required(ErrorMessage = "Password is required.")]
    string Password
);

public record AuthResponseDto(
    Guid UserId,
    string FullName,
    string Email,
    string Role,
    string AccessToken,
    DateTime ExpiresAtUtc
);
