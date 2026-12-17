using System.Security.Claims;
using Polestar.Api.Security;
using Polestar.Application.Cases;

namespace Polestar.Api.Endpoints;

public static class CaseEndpoints
{
    /// <summary>Kräver rollen Servicerådgivare och att användaren tillhör en verkstad.</summary>
    public const string WorkshopPolicy = "Workshop";
    public const string HandlerPolicy = "Handler";
    public const string QueuePolicy = "Queue";

    public static void MapCaseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cases");

        group.MapGet("/", (ClaimsPrincipal principal, ICaseRepository cases, CancellationToken cancellationToken) =>
            cases.ListAsync(principal.ToCurrentUser(), cancellationToken));

        group.MapGet("/queue", (ClaimsPrincipal principal, ICaseRepository cases, CancellationToken cancellationToken) =>
            cases.ListQueueAsync(principal.ToCurrentUser(), cancellationToken))
            .RequireAuthorization(QueuePolicy);

        // 404 även för ärenden som användaren inte får se, så att svaret inte avslöjar att de finns.
        group.MapGet("/{id:int}", async (int id, ClaimsPrincipal principal, ICaseRepository cases, CancellationToken cancellationToken) =>
            await cases.FindAsync(id, principal.ToCurrentUser(), cancellationToken) is { } details
                ? Results.Ok(details)
                : Results.NotFound());

        group.MapGet("/{id:int}/history", async (int id, ClaimsPrincipal principal, ICaseRepository cases, CancellationToken cancellationToken) =>
            await cases.ListHistoryAsync(id, principal.ToCurrentUser(), cancellationToken) is { } history
                ? Results.Ok(history)
                : Results.NotFound());

        group.MapPost("/", async (CaseInput input, ClaimsPrincipal principal, CaseService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateDraftAsync(input, principal.ToCurrentUser(), cancellationToken);
            return result.Outcome == CaseOutcome.Success
                ? Results.Created($"/api/cases/{result.Case!.Id}", result.Case)
                : ToResponse(result);
        }).RequireAuthorization(WorkshopPolicy);

        group.MapPut("/{id:int}", async (int id, CaseInput input, ClaimsPrincipal principal, CaseService service, CancellationToken cancellationToken) =>
            ToResponse(await service.UpdateDraftAsync(id, input, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(WorkshopPolicy);

        group.MapPost("/{id:int}/submit", async (int id, ClaimsPrincipal principal, CaseService service, CancellationToken cancellationToken) =>
            ToResponse(await service.SubmitAsync(id, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(WorkshopPolicy);

        group.MapPatch("/{id:int}/assign", async (int id, ClaimsPrincipal principal, CaseService service, CancellationToken cancellationToken) =>
            ToResponse(await service.TakeAsync(id, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(HandlerPolicy);
    }

    private static IResult ToResponse(CaseResult result) => result.Outcome switch
    {
        CaseOutcome.Success => Results.Ok(result.Case),
        CaseOutcome.NotFound => Results.NotFound(),
        CaseOutcome.NotDraft => Results.Problem(title: "Ärendet är redan inskickat.", statusCode: StatusCodes.Status409Conflict),
        CaseOutcome.NotInQueue => Results.Problem(title: "Ärendet finns inte längre i kön.", statusCode: StatusCodes.Status409Conflict),
        CaseOutcome.Invalid => Results.ValidationProblem(result.Errors!),
        _ => throw new InvalidOperationException($"Okänt utfall: {result.Outcome}")
    };
}
