using System.Security.Claims;

namespace QueueFlow.Common.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return Guid.TryParse(value, out var userId) ? userId : null;
    }

    public static Guid? GetActorId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("actorId");
        return Guid.TryParse(value, out var actorId) ? actorId : null;
    }

    public static string? GetRole(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Role);
    }
}
