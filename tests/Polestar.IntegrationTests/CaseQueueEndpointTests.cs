using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Cases;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-3.1 – Ärendekö.</summary>
public sealed class CaseQueueEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    [Fact]
    public async Task Queue_ShowsVehiclesAtWorkshopFirst_ThenOldestFirst()
    {
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        await advisor.CreateCaseAsync("NY-NORMAL", vehicleAtWorkshop: false, submit: true);
        await advisor.CreateCaseAsync("NY-BIL-KVAR", vehicleAtWorkshop: true, submit: true);
        await advisor.CreateCaseAsync("UTKAST", vehicleAtWorkshop: true, submit: false);

        using var handler = await factory.LoginAsync("handlaggare@example.com");
        var queue = await handler.GetFromJsonAsync<CaseListItem[]>("/api/cases/queue");

        // TEST-VIN-001 (bil kvar) och TEST-VIN-002 (normal) är äldre testärenden.
        Assert.Equal(
            new[] { "TEST-VIN-001", "NY-BIL-KVAR", "TEST-VIN-002", "NY-NORMAL" },
            queue!.Select(c => c.Vin!).ToArray());
    }

    [Fact]
    public async Task Queue_ForServiceradgivare_IsForbidden()
    {
        using var client = await factory.LoginAsync("radgivare.a@example.com");
        var response = await client.GetAsync("/api/cases/queue");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}

public sealed class TakeCaseEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    [Fact]
    public async Task Take_AssignsHandlerAndRemovesCaseFromQueue()
    {
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        var id = await advisor.CreateCaseAsync("TA-ARENDE", vehicleAtWorkshop: false, submit: true);

        using var handler = await factory.LoginAsync("handlaggare@example.com");
        var first = await handler.PatchAsync($"/api/cases/{id}/assign", null);
        var second = await handler.PatchAsync($"/api/cases/{id}/assign", null);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("Handläggare A", (await first.Content.ReadFromJsonAsync<CaseDetails>())!.HandlerName);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var queue = await handler.GetFromJsonAsync<CaseListItem[]>("/api/cases/queue");
        Assert.Empty(queue!.Where(c => c.Id == id));
    }

    [Theory]
    [InlineData("radgivare.a@example.com")]
    [InlineData("teamledare@example.com")]
    public async Task Take_WithOtherRole_IsForbidden(string email)
    {
        using var client = await factory.LoginAsync(email);
        var response = await client.PatchAsync("/api/cases/1/assign", null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
