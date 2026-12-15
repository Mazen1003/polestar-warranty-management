using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Cases;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-1.2 – Behörighet och MB-1 – Obehörig åtkomst till ärenden.</summary>
public sealed class CaseAccessEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    [Theory]
    [InlineData("/api/auth/me")]
    [InlineData("/api/cases")]
    [InlineData("/api/cases/1")]
    public async Task ProtectedEndpoint_WithoutLogin_ReturnsUnauthorized(string url)
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("radgivare.a@example.com", "TEST-VIN-001,TEST-VIN-003")]
    [InlineData("radgivare.b@example.com", "TEST-VIN-002,TEST-VIN-004")]
    [InlineData("handlaggare@example.com", "TEST-VIN-001,TEST-VIN-002")]
    [InlineData("teamledare@example.com", "TEST-VIN-001,TEST-VIN-002,TEST-VIN-003,TEST-VIN-004")]
    public async Task CaseList_ShowsOnlyCasesAllowedForRole(string email, string expectedVins)
    {
        using var client = await factory.LoginAsync(email);
        var cases = await client.GetFromJsonAsync<CaseListItem[]>("/api/cases");
        Assert.Equal(expectedVins.Split(','), cases!.Select(c => c.Vin).Order());
    }

    [Fact]
    public async Task Case_FromOtherWorkshop_IsNotAccessible()
    {
        using var advisorB = await factory.LoginAsync("radgivare.b@example.com");
        var otherCase = (await advisorB.GetFromJsonAsync<CaseListItem[]>("/api/cases"))!.First();

        using var advisorA = await factory.LoginAsync("radgivare.a@example.com");
        var response = await advisorA.GetAsync($"/api/cases/{otherCase.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
