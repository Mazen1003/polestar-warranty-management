using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Cases;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-3.2 – Komplettering.</summary>
public sealed class ComplementEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    private static readonly MessageInput Message = new("Bifoga felkod.");

    [Fact]
    public async Task Complement_ReturnsCaseToSameHandler_AndKeepsSubmittedAt()
    {
        using var handler = await factory.LoginAsync("handlaggare@example.com");
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        var id = await factory.CreateTakenCaseAsync(handler);
        var submittedAt = (await handler.GetCaseAsync(id)).SubmittedAt;

        var request = await handler.PostAsJsonAsync($"/api/cases/{id}/request-information", Message);
        Assert.Equal(HttpStatusCode.OK, request.StatusCode);
        Assert.Equal(CaseStatuses.BehoverMerInformation, (await advisor.GetCaseAsync(id)).Status);

        var complement = await advisor.PostAsJsonAsync($"/api/cases/{id}/complement", new MessageInput("Felkod 42."));
        Assert.Equal(HttpStatusCode.OK, complement.StatusCode);

        var returned = await handler.GetCaseAsync(id);
        Assert.Equal(CaseStatuses.Inskickat, returned.Status);
        Assert.True(returned.IsAssignedToMe);
        Assert.Equal(submittedAt, returned.SubmittedAt);
        var history = await handler.GetFromJsonAsync<CaseHistoryItem[]>($"/api/cases/{id}/history");
        Assert.Equal("Komplettering lämnad: Felkod 42.", history!.Last().Description);
    }

    [Fact]
    public async Task Update_DuringComplement_MustKeepRequiredInformation()
    {
        using var handler = await factory.LoginAsync("handlaggare@example.com");
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        var id = await factory.CreateTakenCaseAsync(handler);
        await handler.PostAsJsonAsync($"/api/cases/{id}/request-information", Message);
        var complete = new CaseInput("NY-VIN", null, null, 50_000, "Mer information", 13_000m, CaseTypes.Garanti, false);

        var invalid = await advisor.PutAsJsonAsync($"/api/cases/{id}", complete with { Vin = null });
        var valid = await advisor.PutAsJsonAsync($"/api/cases/{id}", complete);

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
        Assert.Equal("NY-VIN", (await handler.GetCaseAsync(id)).Vin);
    }

    [Fact]
    public async Task Complement_FromOtherWorkshop_IsNotAccessible()
    {
        using var handler = await factory.LoginAsync("handlaggare@example.com");
        var id = await factory.CreateTakenCaseAsync(handler);
        await handler.PostAsJsonAsync($"/api/cases/{id}/request-information", Message);

        using var advisorB = await factory.LoginAsync("radgivare.b@example.com");
        var response = await advisorB.PostAsJsonAsync($"/api/cases/{id}/complement", Message);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RequestInformation_WithoutMessage_ReturnsBadRequest()
    {
        using var handler = await factory.LoginAsync("handlaggare@example.com");
        var id = await factory.CreateTakenCaseAsync(handler);
        var response = await handler.PostAsJsonAsync($"/api/cases/{id}/request-information", new MessageInput(" "));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
