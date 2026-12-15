using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Polestar.Application.Cases;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-2.1 – Skapa utkast, US-2.2 – Skicka in ärende och MB-1 – Obehörig åtkomst till ärenden.</summary>
public sealed class CreateCaseEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    private const string AdvisorA = "radgivare.a@example.com";
    private const string AdvisorB = "radgivare.b@example.com";

    private static readonly CaseInput EmptyInput = new(null, null, null, null, null, null, null, false);
    private static readonly CaseInput CompleteInput = new(
        "TEST-VIN-100", "Testmodell", new DateOnly(2024, 1, 15), 45_000, "Fel i laddsystem", 12_000m, CaseTypes.Garanti, true);

    [Fact]
    public async Task Create_WithIncompleteInformation_SavesDraft()
    {
        using var client = await factory.LoginAsync(AdvisorA);
        var response = await client.PostAsJsonAsync("/api/cases", EmptyInput);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CaseDetails>();
        Assert.Equal(CaseStatuses.Utkast, created!.Status);
    }

    [Fact]
    public async Task Update_Draft_SavesChanges()
    {
        using var client = await factory.LoginAsync(AdvisorA);
        var id = await CreateAsync(client, EmptyInput);

        var response = await client.PutAsJsonAsync($"/api/cases/{id}", CompleteInput);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var saved = await client.GetFromJsonAsync<CaseDetails>($"/api/cases/{id}");
        Assert.Equal(CompleteInput.Vin, saved!.Vin);
        Assert.Equal(CompleteInput.EstimatedCost, saved.EstimatedCost);
        Assert.Equal(CaseStatuses.Utkast, saved.Status);
    }

    [Fact]
    public async Task Create_WithInvalidValue_ReturnsBadRequest()
    {
        using var client = await factory.LoginAsync(AdvisorA);
        var response = await client.PostAsJsonAsync("/api/cases", CompleteInput with { Mileage = -1 });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Submit_CompleteDraft_IsVisibleToHandler()
    {
        using var advisor = await factory.LoginAsync(AdvisorA);
        var id = await CreateAsync(advisor, CompleteInput);
        var response = await advisor.PostAsync($"/api/cases/{id}/submit", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var handler = await factory.LoginAsync("handlaggare@example.com");
        var submitted = await handler.GetFromJsonAsync<CaseDetails>($"/api/cases/{id}");
        Assert.Equal(CaseStatuses.Inskickat, submitted!.Status);
        Assert.True(submitted.SubmittedAt.HasValue);
    }

    [Fact]
    public async Task Submit_WithMissingInformation_IsRejectedAndRemainsDraft()
    {
        using var client = await factory.LoginAsync(AdvisorA);
        var id = await CreateAsync(client, CompleteInput with { Vin = " ", EstimatedCost = null });
        var response = await client.PostAsync($"/api/cases/{id}/submit", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("vin", out _));
        Assert.True(errors.TryGetProperty("estimatedCost", out _));
        var saved = await client.GetFromJsonAsync<CaseDetails>($"/api/cases/{id}");
        Assert.Equal(CaseStatuses.Utkast, saved!.Status);
    }

    [Fact]
    public async Task SubmittedCase_CannotBeChangedOrSubmittedAgain()
    {
        using var client = await factory.LoginAsync(AdvisorA);
        var id = await CreateAsync(client, CompleteInput);
        await client.PostAsync($"/api/cases/{id}/submit", null);

        var update = await client.PutAsJsonAsync($"/api/cases/{id}", EmptyInput);
        var submit = await client.PostAsync($"/api/cases/{id}/submit", null);

        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, submit.StatusCode);
    }

    [Fact]
    public async Task Case_FromOtherWorkshop_CannotBeChangedOrSubmitted()
    {
        using var advisorA = await factory.LoginAsync(AdvisorA);
        var id = await CreateAsync(advisorA, CompleteInput);

        using var advisorB = await factory.LoginAsync(AdvisorB);
        var update = await advisorB.PutAsJsonAsync($"/api/cases/{id}", EmptyInput);
        var submit = await advisorB.PostAsync($"/api/cases/{id}/submit", null);

        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, submit.StatusCode);
    }

    [Theory]
    [InlineData("handlaggare@example.com")]
    [InlineData("teamledare@example.com")]
    public async Task Create_WithOtherRole_IsForbidden(string email)
    {
        using var client = await factory.LoginAsync(email);
        var response = await client.PostAsJsonAsync("/api/cases", CompleteInput);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static async Task<int> CreateAsync(HttpClient client, CaseInput input)
    {
        var response = await client.PostAsJsonAsync("/api/cases", input);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CaseDetails>())!.Id;
    }
}
