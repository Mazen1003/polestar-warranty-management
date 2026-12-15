using System.Security.Claims;
using Polestar.Application.Auth;

namespace Polestar.Api.Security;

/// <summary>Översätter mellan den inloggade användaren och uppgifterna i inloggningsbeviset.</summary>
public static class CurrentUserClaims
{
    private const string WorkshopId = "workshop_id";
    private const string WorkshopName = "workshop_name";

    public static ClaimsPrincipal ToPrincipal(this CurrentUser user, string scheme)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        if (user.WorkshopId is int id) claims.Add(new Claim(WorkshopId, id.ToString()));
        if (user.WorkshopName is not null) claims.Add(new Claim(WorkshopName, user.WorkshopName));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, scheme));
    }

    public static CurrentUser ToCurrentUser(this ClaimsPrincipal principal) => new(
        int.Parse(Required(principal, ClaimTypes.NameIdentifier)),
        Required(principal, ClaimTypes.Name),
        Required(principal, ClaimTypes.Email),
        Required(principal, ClaimTypes.Role),
        principal.FindFirstValue(WorkshopId) is string id ? int.Parse(id) : null,
        principal.FindFirstValue(WorkshopName));

    private static string Required(ClaimsPrincipal principal, string type) =>
        principal.FindFirstValue(type) ?? throw new InvalidOperationException($"Uppgiften {type} saknas för användaren.");
}
