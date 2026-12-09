using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Application.DTOs;

public record CreateCourseRequest(
    [Required(ErrorMessage = "Course code is required.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Course code must be between 2 and 20 characters.")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Course code can only contain letters, numbers, and hyphens.")]
    string Code,

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Course name must be between 3 and 150 characters.")]
    string Name,

    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
    int Credits
);

public record UpdateCourseRequest(
    [Required(ErrorMessage = "Course code is required.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Course code must be between 2 and 20 characters.")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Course code can only contain letters, numbers, and hyphens.")]
    string Code,

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Course name must be between 3 and 150 characters.")]
    string Name,

    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
    int Credits
);

public record CourseResponseDto(
    Guid Id,
    string Code,
    string Name,
    int Credits,
    DateTime CreatedAtUtc
);

public record CreateStudentRequest(
    [Required(ErrorMessage = "Student name is required.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Student name must be between 2 and 120 characters.")]
    string Name,

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(180)]
    string Email,

    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")]
    double Marks,

    [Required(ErrorMessage = "CourseId is required.")]
    Guid CourseId
);

public record UpdateStudentRequest(
    [Required(ErrorMessage = "Student name is required.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Student name must be between 2 and 120 characters.")]
    string Name,

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(180)]
    string Email,

    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")]
    double Marks,

    [Required(ErrorMessage = "CourseId is required.")]
    Guid CourseId
);

public record PatchStudentMarksRequest(
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")]
    double Marks
);

public record StudentResponseDto(
    Guid Id,
    string Name,
    string Email,
    double Marks,
    string Grade,
    bool IsPassed,
    Guid CourseId,
    string CourseCode,
    string CourseName,
    DateTime UpdatedAtUtc
);
