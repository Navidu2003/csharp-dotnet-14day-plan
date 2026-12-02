using System.ComponentModel.DataAnnotations;

namespace Day06_AspNetCoreWebApi.Dtos;

public record StudentResponseDto(
    int Id,
    string Name,
    string CourseName,
    double Marks,
    string Grade,
    bool IsPassed,
    string ContactEmail,
    DateTime UpdatedAtUtc
);

public record CreateStudentRequest(
    [Required, Range(1, int.MaxValue, ErrorMessage = "Student ID must be greater than 0.")] int Id,
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, StringLength(100, MinimumLength = 2)] string CourseName,
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")] double Marks,
    [EmailAddress(ErrorMessage = "Invalid email format.")] string? Email
);

public record UpdateStudentRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, StringLength(100, MinimumLength = 2)] string CourseName,
    [Range(0, 100)] double Marks,
    [EmailAddress] string? Email
);

public record PatchMarksRequest(
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")] double Marks
);

public record CourseAnalyticsDto(
    string CourseName,
    int StudentCount,
    double AverageMarks,
    double HighestMarks,
    int PassedCount
);
