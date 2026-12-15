using System.Security.Claims;
using Polestar.Api.Security;
using Polestar.Application.Cases;

namespace Polestar.Api.Endpoints;

public static class CaseEndpoints
{
    public static void MapCaseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cases");

        group.MapGet("/", (ClaimsPrincipal principal, ICaseRepository cases, CancellationToken cancellationToken) =>
            cases.ListAsync(principal.ToCurrentUser(), cancellationToken));

        // 404 även för ärenden som användaren inte får se, så att svaret inte avslöjar att de finns.
        group.MapGet("/{id:int}", async (int id, ClaimsPrincipal principal, ICaseRepository cases, CancellationToken cancellationToken) =>
            await cases.FindAsync(id, principal.ToCurrentUser(), cancellationToken) is { } details
                ? Results.Ok(details)
                : Results.NotFound());
    }
}
