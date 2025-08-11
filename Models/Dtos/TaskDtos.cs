using System.ComponentModel.DataAnnotations;

using TaskStatus = ProjectManager.Api.Models.Entities.Enums.TaskStatus;

namespace ProjectManager.Api.Models.Dtos;

public record TaskCreateRequest(
    [Required] string Title,
    string? Description,
    TaskStatus Status = TaskStatus.Todo,
    Guid? AssigneeId = null
);

public record TaskUpdateRequest(
    string? Title,
    string? Description,
    TaskStatus? Status,
    Guid? AssigneeId,
    int? Position
);

public record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    TaskStatus Status,
    int Position,
    Guid? AssigneeId,
    Guid ProjectId
);
