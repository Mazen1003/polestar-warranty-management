using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Polestar.Api.Security;
using Polestar.Application.Auth;

namespace Polestar.Api.Endpoints;

public sealed record LoginRequest(string? Email, string? Password);

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/login", async (LoginRequest request, AuthService auth, CancellationToken cancellationToken) =>
        {
            var user = await auth.LoginAsync(request.Email, request.Password, cancellationToken);
            return user is null
                ? Results.Problem(title: "Fel e-postadress eller lösenord.", statusCode: StatusCodes.Status401Unauthorized)
                : Results.SignIn(
                    user.ToPrincipal(BearerTokenDefaults.AuthenticationScheme),
                    authenticationScheme: BearerTokenDefaults.AuthenticationScheme);
        }).AllowAnonymous();

        group.MapGet("/me", (ClaimsPrincipal principal) => principal.ToCurrentUser());
    }
}
