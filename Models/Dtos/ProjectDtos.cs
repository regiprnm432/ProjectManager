using System.ComponentModel.DataAnnotations;

namespace ProjectManager.Api.Models.Dtos;

public record ProjectCreateRequest([Required] string Name, string? Description);
public record ProjectResponse(Guid Id, string Name, string? Description, Guid OwnerId);
public record InviteMemberRequest([Required] Guid UserId);
public record MemberResponse(Guid UserId, string Role);
