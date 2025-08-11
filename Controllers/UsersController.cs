using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManager.Api.Auth;
using ProjectManager.Api.Data;

namespace ProjectManager.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<object>> Me()
    {
        var uid = CurrentUser.GetUserId(User);
        if (uid is null) return Unauthorized();

        var u = await db.Users
            .Where(x => x.Id == uid)
            .Select(x => new { x.Id, x.Name, x.Email, x.CreatedAt, x.UpdatedAt })
            .FirstOrDefaultAsync();

        return u is null ? NotFound() : Ok(u);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] string name)
    {
        var uid = CurrentUser.GetUserId(User);
        if (uid is null) return Unauthorized();

        var u = await db.Users.FindAsync(uid.Value);
        if (u is null) return NotFound();

        u.Name = name;
        u.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
