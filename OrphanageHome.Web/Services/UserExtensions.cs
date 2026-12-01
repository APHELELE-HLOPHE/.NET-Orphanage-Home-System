using System.Security.Claims;

namespace OrphanageHome.Web.Services;

public static class UserExtensions
{
    public static string DisplayName(this ClaimsPrincipal user) =>
        user.FindFirst(ClaimTypes.GivenName)?.Value
        ?? user.FindFirst(ClaimTypes.Email)?.Value
        ?? "there";
}