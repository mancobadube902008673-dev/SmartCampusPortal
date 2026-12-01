using System.Security.Claims;
using SmartCampusPortal.Exceptions;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Security;

/// <summary>The signed-in user, read from the JWT claims.</summary>
public record CurrentUser(int Id, string Role)
{
    public bool IsAdmin => Role == Roles.Admin;
    public bool IsStaff => Role == Roles.Admin || Role == Roles.Staff;
}

public static class ClaimsPrincipalExtensions
{
    public static CurrentUser GetCurrentUser(this ClaimsPrincipal principal)
    {
        var idText = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? principal.FindFirst("sub")?.Value;
        var role = principal.FindFirst(ClaimTypes.Role)?.Value
                   ?? principal.FindFirst("role")?.Value
                   ?? string.Empty;

        if (!int.TryParse(idText, out var id))
            throw new AuthenticationFailedException("Invalid token.");

        return new CurrentUser(id, role);
    }
}
