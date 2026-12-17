using Microsoft.AspNetCore.Authorization;
using Polestar.Domain.Enums;

namespace Polestar.Api.Security;

public static class Policies
{
    /// <summary>Kräver rollen Servicerådgivare och att användaren tillhör en verkstad.</summary>
    public const string Workshop = "Workshop";
    public const string Handler = "Handler";
    public const string TeamLeader = "TeamLeader";

    /// <summary>Handläggare och teamledare.</summary>
    public const string PolestarStaff = "PolestarStaff";

    /// <summary>Servicerådgivare och handläggare får skriva kommentarer.</summary>
    public const string Commenter = "Commenter";

    public static AuthorizationBuilder AddPolestarPolicies(this AuthorizationBuilder builder) => builder
        .AddPolicy(Workshop, policy => policy
            .RequireRole(RoleNames.Serviceradgivare)
            .RequireClaim(CurrentUserClaims.WorkshopId))
        .AddPolicy(Handler, policy => policy.RequireRole(RoleNames.Handlaggare))
        .AddPolicy(TeamLeader, policy => policy.RequireRole(RoleNames.Teamledare))
        .AddPolicy(PolestarStaff, policy => policy.RequireRole(RoleNames.Handlaggare, RoleNames.Teamledare))
        .AddPolicy(Commenter, policy => policy.RequireRole(RoleNames.Serviceradgivare, RoleNames.Handlaggare));
}
