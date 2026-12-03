using System.ComponentModel.DataAnnotations;

namespace Day07.Application.DTOs;

public record CreateStudentRequest(
    [Range(1, int.MaxValue)] int Id,
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, StringLength(100)] string CourseName,
    [Range(0, 100)] double Marks,
    [Required, EmailAddress] string Email
);

public record UpdateStudentRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, StringLength(100)] string CourseName,
    [Range(0, 100)] double Marks,
    [Required, EmailAddress] string Email
);

public record PatchMarksRequest(
    [Range(0, 100)] double Marks
);

public record StudentResponseDto(
    int Id,
    string Name,
    string CourseName,
    double Marks,
    string Grade,
    bool IsPassed,
    string ContactEmail,
    string Institution,
    DateTime UpdatedAtUtc
);
