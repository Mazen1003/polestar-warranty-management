using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Auth;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-1.1 – Inloggning.</summary>
public sealed class AuthEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    [Theory]
    [InlineData("radgivare.a@example.com", RoleNames.Serviceradgivare)]
    [InlineData("handlaggare@example.com", RoleNames.Handlaggare)]
    [InlineData("teamledare@example.com", RoleNames.Teamledare)]
    public async Task Login_WithValidCredentials_LogsInWithCorrectRole(string email, string expectedRole)
    {
        using var client = await factory.LoginAsync(email);
        var user = await client.GetFromJsonAsync<CurrentUser>("/api/auth/me");
        Assert.Equal(expectedRole, user!.Role);
    }

    [Theory]
    [InlineData("radgivare.a@example.com", "fel-losenord")]
    [InlineData("finns.inte@example.com", PolestarApiFactory.Password)]
    [InlineData("", "")]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized(string email, string password)
    {
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
