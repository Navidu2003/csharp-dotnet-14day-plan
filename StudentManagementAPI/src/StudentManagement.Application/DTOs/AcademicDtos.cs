using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Application.DTOs;

public record CreateCourseRequest(
    [Required, StringLength(20, MinimumLength = 2)] string Code,
    [Required, StringLength(100, MinimumLength = 3)] string Name,
    [Range(1, 10)] int Credits
);

public record CourseResponseDto(
    int Id,
    string Code,
    string Name,
    int Credits,
    int EnrolledStudentsCount
);

public record CreateStudentRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, EmailAddress, StringLength(150)] string Email,
    [Range(0, 100)] double Marks,
    [Range(1, int.MaxValue)] int CourseId
);

public record StudentResponseDto(
    int Id,
    string Name,
    string Email,
    double Marks,
    string Grade,
    bool IsPassed,
    int CourseId,
    string CourseCode,
    string CourseName,
    string Institution,
    DateTime EnrolledAtUtc
);
