using System.Security.Claims;

namespace ProjectManager.Api.Auth;

public static class CurrentUser
{
    public static Guid? GetUserId(ClaimsPrincipal p)
    {
        var sub = p.FindFirstValue("sub") ?? p.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var id) ? id : null;
    }
}
