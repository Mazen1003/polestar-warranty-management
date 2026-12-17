using System.Security.Claims;
using Polestar.Api.Security;
using Polestar.Application.Comments;

namespace Polestar.Api.Endpoints;

public static class CommentEndpoints
{
    public static void MapCommentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cases/{id:int}/comments");

        group.MapGet("/", async (int id, ClaimsPrincipal principal, ICommentRepository comments, CancellationToken cancellationToken) =>
            ToResponse(await comments.ListAsync(id, principal.ToCurrentUser(), cancellationToken)));

        // Svarar med den uppdaterade kommentarstråden.
        group.MapPost("/", async (int id, CommentInput input, ClaimsPrincipal principal, ICommentRepository comments, CancellationToken cancellationToken) =>
        {
            var user = principal.ToCurrentUser();
            if (input.IsInternal && !CommentAccess.CanWriteInternal(user)) return Results.Forbid();
            if (string.IsNullOrWhiteSpace(input.Message))
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["message"] = ["Skriv en kommentar."] });

            return await comments.AddAsync(id, input.Message.Trim(), input.IsInternal, user, cancellationToken)
                ? ToResponse(await comments.ListAsync(id, user, cancellationToken))
                : Results.NotFound();
        }).RequireAuthorization(Policies.Commenter);
    }

    private static IResult ToResponse(IReadOnlyList<CommentItem>? comments) =>
        comments is null ? Results.NotFound() : Results.Ok(comments);
}
