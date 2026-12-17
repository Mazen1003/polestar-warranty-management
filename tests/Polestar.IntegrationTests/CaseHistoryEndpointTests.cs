using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Cases;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-2.3 – Följa ärende och historik.</summary>
public sealed class CaseHistoryEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    [Fact]
    public async Task History_ShowsWhoDidWhat_AndHidesHandlerNameFromWorkshop()
    {
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        var id = await advisor.CreateCaseAsync("HISTORIK", vehicleAtWorkshop: false, submit: true);
        using var handler = await factory.LoginAsync("handlaggare@example.com");
        await handler.PatchAsync($"/api/cases/{id}/assign", null);

        var forHandler = await handler.GetFromJsonAsync<CaseHistoryItem[]>($"/api/cases/{id}/history");
        var forAdvisor = await advisor.GetFromJsonAsync<CaseHistoryItem[]>($"/api/cases/{id}/history");

        Assert.Equal(new[] { "Servicerådgivare A", "Handläggare A" }, forHandler!.Select(h => h.UserName!).ToArray());
        Assert.Equal(CaseStatuses.Utkast, forHandler![0].PreviousStatus);
        Assert.Equal(CaseStatuses.Inskickat, forHandler[0].NewStatus);
        Assert.Equal(2, forAdvisor!.Length);
        Assert.Equal(RoleNames.Handlaggare, forAdvisor[1].UserRole);
        Assert.True(forAdvisor[1].UserName is null);
    }

    [Fact]
    public async Task History_FromOtherWorkshop_IsNotAccessible()
    {
        using var advisorA = await factory.LoginAsync("radgivare.a@example.com");
        var id = await advisorA.CreateCaseAsync("ANNAN-VERKSTAD", vehicleAtWorkshop: false, submit: true);

        using var advisorB = await factory.LoginAsync("radgivare.b@example.com");
        var response = await advisorB.GetAsync($"/api/cases/{id}/history");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
