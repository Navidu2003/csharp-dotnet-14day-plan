using System.ComponentModel.DataAnnotations;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

public record CreateTaskDto([Required, MaxLength(150)] string Title, [MaxLength(1000)] string Description, TaskPriority Priority, DateTime? DueDateUtc, [Required] int ProjectId, int? AssignedUserId);
public record UpdateTaskStatusDto([Required] TaskItemStatus Status);
public record TaskResponseDto(int Id, string Title, string Description, string Priority, string Status, DateTime? DueDateUtc, int ProjectId, string ProjectName, int? AssignedUserId, string? AssignedUserName, DateTime CreatedAtUtc);
public record TaskFilterParams(int? ProjectId = null, TaskItemStatus? Status = null, TaskPriority? Priority = null, string? Search = null, int PageNumber = 1, int PageSize = 10);
