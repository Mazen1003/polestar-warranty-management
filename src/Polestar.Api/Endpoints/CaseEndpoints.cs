using System.Security.Claims;
using Polestar.Api.Security;
using Polestar.Application.Cases;

namespace Polestar.Api.Endpoints;

public static class CaseEndpoints
{
    /// <summary>Kräver rollen Servicerådgivare och att användaren tillhör en verkstad.</summary>
    public const string WorkshopPolicy = "Workshop";
    public const string HandlerPolicy = "Handler";
    public const string TeamLeaderPolicy = "TeamLeader";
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
            ToResponse(await service.UpdateAsync(id, input, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(WorkshopPolicy);

        group.MapPost("/{id:int}/submit", async (int id, ClaimsPrincipal principal, CaseService service, CancellationToken cancellationToken) =>
            ToResponse(await service.SubmitAsync(id, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(WorkshopPolicy);

        group.MapPatch("/{id:int}/assign", async (int id, ClaimsPrincipal principal, CaseHandlingService service, CancellationToken cancellationToken) =>
            ToResponse(await service.TakeAsync(id, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(HandlerPolicy);

        group.MapPost("/{id:int}/request-information", async (int id, MessageInput input, ClaimsPrincipal principal, CaseHandlingService service, CancellationToken cancellationToken) =>
            ToResponse(await service.RequestInformationAsync(id, input, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(HandlerPolicy);

        group.MapPost("/{id:int}/complement", async (int id, MessageInput input, ClaimsPrincipal principal, CaseService service, CancellationToken cancellationToken) =>
            ToResponse(await service.ComplementAsync(id, input, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(WorkshopPolicy);

        group.MapPost("/{id:int}/decision", async (int id, DecisionInput input, ClaimsPrincipal principal, CaseHandlingService service, CancellationToken cancellationToken) =>
            ToResponse(await service.DecideAsync(id, input, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(HandlerPolicy);

        group.MapPost("/{id:int}/approve", async (int id, ClaimsPrincipal principal, CaseHandlingService service, CancellationToken cancellationToken) =>
            ToResponse(await service.ReviewAmountAsync(id, approve: true, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(TeamLeaderPolicy);

        group.MapPost("/{id:int}/reject", async (int id, ClaimsPrincipal principal, CaseHandlingService service, CancellationToken cancellationToken) =>
            ToResponse(await service.ReviewAmountAsync(id, approve: false, principal.ToCurrentUser(), cancellationToken)))
            .RequireAuthorization(TeamLeaderPolicy);
    }

    private static IResult ToResponse(CaseResult result) => result.Outcome switch
    {
        CaseOutcome.Success => Results.Ok(result.Case),
        CaseOutcome.NotFound => Results.NotFound(),
        CaseOutcome.NotDraft => Conflict("Ärendet är redan inskickat."),
        CaseOutcome.NotInQueue => Conflict("Ärendet finns inte längre i kön."),
        CaseOutcome.NotAssignedToUser => Conflict("Du måste ha tagit ärendet för att kunna handlägga det."),
        CaseOutcome.WrongStatus => Conflict("Ärendets status har ändrats. Ladda om ärendet."),
        CaseOutcome.Invalid => Results.ValidationProblem(result.Errors!),
        _ => throw new InvalidOperationException($"Okänt utfall: {result.Outcome}")
    };

    private static IResult Conflict(string title) => Results.Problem(title: title, statusCode: StatusCodes.Status409Conflict);
}
