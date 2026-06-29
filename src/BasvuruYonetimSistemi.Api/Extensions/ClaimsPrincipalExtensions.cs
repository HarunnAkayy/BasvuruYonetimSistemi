using System.Security.Claims;
using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(id, out var userId) ? userId : Guid.Empty;
    }

    public static UserRole GetUserRole(this ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        return Enum.TryParse<UserRole>(role, out var userRole) ? userRole : UserRole.Citizen;
    }

    public static Guid? GetCitizenId(this ClaimsPrincipal user)
    {
        var citizenId = user.FindFirstValue("citizenId");
        return Guid.TryParse(citizenId, out var id) ? id : null;
    }
}
