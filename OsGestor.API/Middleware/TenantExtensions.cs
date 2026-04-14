using System.Security.Claims;

namespace OsGestor.API.Middleware;

public static class TenantExtensions
{
    public static Guid GetTenantId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirst("tenantId")?.Value;
        return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
    }
}
