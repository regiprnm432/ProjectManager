using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManager.Api.Auth;
using ProjectManager.Api.Data;
using ProjectManager.Api.Models.Dtos;
using ProjectManager.Api.Models.Entities;

namespace ProjectManager.Api.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
public class ProjectsController(AppDbContext db) : ControllerBase
{
    private async Task<bool> IsOwner(Guid projectId, Guid userId)
        => await db.Projects.AnyAsync(p => p.Id == projectId && p.OwnerId == userId);

    private async Task<bool> IsOwnerOrMember(Guid projectId, Guid userId)
        => await db.Projects.AnyAsync(p => p.Id == projectId && (p.OwnerId == userId || p.Members.Any(m => m.UserId == userId)));

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create(ProjectCreateRequest req)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;

        var p = new Project { Name = req.Name, Description = req.Description, OwnerId = uid };
        db.Projects.Add(p);
        db.ProjectMembers.Add(new ProjectMember { Project = p, UserId = uid, Role = "owner" });
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { projectId = p.Id }, new ProjectResponse(p.Id, p.Name, p.Description, p.OwnerId));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectResponse>>> MyProjects()
    {
        var uid = CurrentUser.GetUserId(User)!.Value;

        var list = await db.Projects
            .Where(p => p.OwnerId == uid || p.Members.Any(m => m.UserId == uid))
            .Select(p => new ProjectResponse(p.Id, p.Name, p.Description, p.OwnerId))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{projectId:guid}")]
    public async Task<ActionResult<ProjectResponse>> GetById(Guid projectId)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwnerOrMember(projectId, uid)) return Forbid();

        var p = await db.Projects
            .Where(x => x.Id == projectId)
            .Select(p => new ProjectResponse(p.Id, p.Name, p.Description, p.OwnerId))
            .FirstOrDefaultAsync();

        return p is null ? NotFound() : Ok(p);
    }

    [HttpPut("{projectId:guid}")]
    public async Task<IActionResult> Update(Guid projectId, ProjectCreateRequest req)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwner(projectId, uid)) return Forbid();

        var p = await db.Projects.FindAsync(projectId);
        if (p is null) return NotFound();

        p.Name = req.Name;
        p.Description = req.Description;
        p.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{projectId:guid}")]
    public async Task<IActionResult> Delete(Guid projectId)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwner(projectId, uid)) return Forbid();

        var p = await db.Projects.FindAsync(projectId);
        if (p is null) return NotFound();

        db.Projects.Remove(p);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{projectId:guid}/members")]
    public async Task<ActionResult<MemberResponse>> Invite(Guid projectId, InviteMemberRequest req)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwner(projectId, uid)) return Forbid();

        var exists = await db.ProjectMembers.FindAsync(projectId, req.UserId);
        if (exists is not null) return Conflict("User already a member.");

        var userExists = await db.Users.AnyAsync(u => u.Id == req.UserId);
        if (!userExists) return NotFound("User not found.");

        db.ProjectMembers.Add(new ProjectMember { ProjectId = projectId, UserId = req.UserId, Role = "member" });
        await db.SaveChangesAsync();

        return Ok(new MemberResponse(req.UserId, "member"));
    }

    [HttpGet("{projectId:guid}/members")]
    public async Task<ActionResult<IEnumerable<MemberResponse>>> Members(Guid projectId)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwnerOrMember(projectId, uid)) return Forbid();

        var list = await db.ProjectMembers
            .Where(m => m.ProjectId == projectId)
            .Select(m => new MemberResponse(m.UserId, m.Role))
            .ToListAsync();

        return Ok(list);
    }

    [HttpDelete("{projectId:guid}/members/{userId:guid}")]
    public async Task<IActionResult> RemoveMember(Guid projectId, Guid userId)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwner(projectId, uid)) return Forbid();

        var m = await db.ProjectMembers.FindAsync(projectId, userId);
        if (m is null) return NotFound();

        db.ProjectMembers.Remove(m);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
