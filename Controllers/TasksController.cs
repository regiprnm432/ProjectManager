using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManager.Api.Auth;
using ProjectManager.Api.Data;
using ProjectManager.Api.Models.Dtos;
using ProjectManager.Api.Models.Entities;

namespace ProjectManager.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:guid}/tasks")]
[Authorize]
public class TasksController(AppDbContext db) : ControllerBase
{
    private async Task<bool> IsOwnerOrMember(Guid projectId, Guid userId)
        => await db.Projects.AnyAsync(p => p.Id == projectId && (p.OwnerId == userId || p.Members.Any(m => m.UserId == userId)));

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskResponse>>> List(Guid projectId)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwnerOrMember(projectId, uid)) return Forbid();

        var list = await db.Tasks
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.Status).ThenBy(t => t.Position)
            .Select(t => new TaskResponse(t.Id, t.Title, t.Description, t.Status, t.Position, t.AssigneeId, t.ProjectId))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponse>> Create(Guid projectId, TaskCreateRequest req)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwnerOrMember(projectId, uid)) return Forbid();

        if (req.AssigneeId.HasValue)
        {
            var isMember = await db.ProjectMembers.AnyAsync(m => m.ProjectId == projectId && m.UserId == req.AssigneeId);
            if (!isMember) return BadRequest("Assignee must be a project member.");
        }

        var maxPos = await db.Tasks
            .Where(t => t.ProjectId == projectId && t.Status == req.Status)
            .MaxAsync(t => (int?)t.Position) ?? 0;

        var t = new TaskItem
        {
            Title = req.Title,
            Description = req.Description,
            Status = req.Status,
            Position = maxPos + 1,
            ProjectId = projectId,
            AssigneeId = req.AssigneeId
        };

        db.Tasks.Add(t);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { projectId, taskId = t.Id },
            new TaskResponse(t.Id, t.Title, t.Description, t.Status, t.Position, t.AssigneeId, t.ProjectId));
    }

    [HttpGet("{taskId:guid}")]
    public async Task<ActionResult<TaskResponse>> Get(Guid projectId, Guid taskId)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwnerOrMember(projectId, uid)) return Forbid();

        var t = await db.Tasks.FirstOrDefaultAsync(x => x.Id == taskId && x.ProjectId == projectId);
        return t is null ? NotFound() : Ok(new TaskResponse(t.Id, t.Title, t.Description, t.Status, t.Position, t.AssigneeId, t.ProjectId));
    }

    [HttpPut("{taskId:guid}")]
    public async Task<IActionResult> Update(Guid projectId, Guid taskId, TaskUpdateRequest req)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwnerOrMember(projectId, uid)) return Forbid();

        var t = await db.Tasks.FirstOrDefaultAsync(x => x.Id == taskId && x.ProjectId == projectId);
        if (t is null) return NotFound();

        if (req.AssigneeId.HasValue)
        {
            var isMember = await db.ProjectMembers.AnyAsync(m => m.ProjectId == projectId && m.UserId == req.AssigneeId);
            if (!isMember) return BadRequest("Assignee must be a project member.");
        }

        if (req.Title is not null) t.Title = req.Title;
        if (req.Description is not null) t.Description = req.Description;

        if (req.Status.HasValue && req.Status.Value != t.Status)
        {
            var maxPos = await db.Tasks
                .Where(x => x.ProjectId == projectId && x.Status == req.Status)
                .MaxAsync(x => (int?)x.Position) ?? 0;
            t.Status = req.Status.Value;
            t.Position = maxPos + 1;
        }

        if (req.Position.HasValue) t.Position = req.Position.Value;
        if (req.AssigneeId.HasValue) t.AssigneeId = req.AssigneeId;

        t.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{taskId:guid}")]
    public async Task<IActionResult> Delete(Guid projectId, Guid taskId)
    {
        var uid = CurrentUser.GetUserId(User)!.Value;
        if (!await IsOwnerOrMember(projectId, uid)) return Forbid();

        var t = await db.Tasks.FirstOrDefaultAsync(x => x.Id == taskId && x.ProjectId == projectId);
        if (t is null) return NotFound();

        db.Tasks.Remove(t);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
