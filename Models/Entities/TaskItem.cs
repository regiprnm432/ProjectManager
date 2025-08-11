using System.ComponentModel.DataAnnotations;
using TaskStatus = ProjectManager.Api.Models.Entities.Enums.TaskStatus;

namespace ProjectManager.Api.Models.Entities;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(200)]
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Todo; // ← pakai alias
    public int Position { get; set; } = 0;

    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public Guid? AssigneeId { get; set; }
    public User? Assignee { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
