using System.Security.Claims;

namespace GoblinMode.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetAspNetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
}