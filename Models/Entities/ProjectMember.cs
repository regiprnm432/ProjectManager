using System.ComponentModel.DataAnnotations;

namespace ProjectManager.Api.Models.Entities;

public class ProjectMember
{
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(20)]
    public string Role { get; set; } = "member"; // 'owner' or 'member'

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
