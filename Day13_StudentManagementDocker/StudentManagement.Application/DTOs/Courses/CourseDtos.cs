using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Application.DTOs.Courses;

public record CreateCourseDto(
    [Required]
    [StringLength(100, MinimumLength = 2)]
    string Title,

    [Required]
    [StringLength(20, MinimumLength = 2)]
    string Code,

    [Range(1, 10)]
    int Credits
);

public record CourseResponseDto(
    Guid Id,
    string Title,
    string Code,
    int Credits
);
