using System.Security.Claims;
using BookingApi.Domain.Entity;

namespace BookingApi.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        return Guid.Parse(user.FindFirst("sub")!.Value);
    }

    public static bool IsAdmin(this ClaimsPrincipal user)
    {
        return user.IsInRole(RoleNames.Admin);
    }
}
