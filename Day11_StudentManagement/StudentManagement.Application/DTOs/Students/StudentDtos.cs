using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Application.DTOs.Students;

public class StudentQueryParameters
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public int PageNumber { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
    }

    public string? SearchTerm { get; set; }
    public Guid? CourseId { get; set; }
    public string? SortBy { get; set; } = "name";
    public bool IsDescending { get; set; } = false;
}

public record CreateStudentDto(
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2)]
    string FullName,

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress]
    string Email,

    [Required]
    DateTime DateOfBirth,

    [Required]
    Guid CourseId
);

public record UpdateStudentDto(
    [Required]
    [StringLength(150, MinimumLength = 2)]
    string FullName,

    [Required]
    [EmailAddress]
    string Email,

    [Required]
    DateTime DateOfBirth,

    [Required]
    Guid CourseId
);

public record StudentResponseDto(
    Guid Id,
    string FullName,
    string Email,
    DateTime DateOfBirth,
    Guid CourseId,
    string? CourseTitle
);
