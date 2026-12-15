using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.DTOs.Projects;

public record CreateProjectDto([Required, MaxLength(120)] string Name, [MaxLength(500)] string Description);
public record ProjectResponseDto(int Id, string Name, string Description, int TaskCount, DateTime CreatedAtUtc);
