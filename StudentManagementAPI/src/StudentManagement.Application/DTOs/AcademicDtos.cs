using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Application.DTOs;

public record CreateCourseRequest(
    [Required, MaxLength(20)] string Code,
    [Required, MaxLength(120)] string Name,
    [Range(1, 10)] int Credits);

public record UpdateCourseRequest(
    [Required, MaxLength(20)] string Code,
    [Required, MaxLength(120)] string Name,
    [Range(1, 10)] int Credits);

public record CourseResponseDto(
    int Id,
    string Code,
    string Name,
    int Credits,
    DateTime CreatedAtUtc);

public record CreateStudentRequest(
    [Required, MaxLength(100)] string Name,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Range(0, 100)] double Marks,
    [Range(1, int.MaxValue)] int CourseId);

public record UpdateStudentRequest(
    [Required, MaxLength(100)] string Name,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Range(0, 100)] double Marks,
    [Range(1, int.MaxValue)] int CourseId);

public record PatchStudentMarksRequest(
    [Range(0, 100)] double Marks);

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
    DateTime UpdatedAtUtc);
