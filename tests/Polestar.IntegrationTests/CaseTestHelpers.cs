using System.Net.Http.Json;
using Polestar.Application.Cases;
using Polestar.Domain.Enums;

namespace Polestar.IntegrationTests;

internal static class CaseTestHelpers
{
    /// <summary>Skapar ett komplett ärende som den inloggade servicerådgivaren och returnerar dess id.</summary>
    public static async Task<int> CreateCaseAsync(this HttpClient advisor, string vin, bool vehicleAtWorkshop, bool submit, decimal estimatedCost = 12_000m)
    {
        var input = new CaseInput(vin, null, null, 45_000, "Fel i laddsystem", estimatedCost, CaseTypes.Garanti, vehicleAtWorkshop);
        var response = await advisor.PostAsJsonAsync("/api/cases", input);
        response.EnsureSuccessStatusCode();
        var id = (await response.Content.ReadFromJsonAsync<CaseDetails>())!.Id;
        if (submit) (await advisor.PostAsync($"/api/cases/{id}/submit", null)).EnsureSuccessStatusCode();
        return id;
    }

    /// <summary>Skapar ett inskickat ärende som handläggaren har tagit.</summary>
    public static async Task<int> CreateTakenCaseAsync(
        this PolestarApiFactory factory, HttpClient handler, decimal estimatedCost = 12_000m)
    {
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        var id = await advisor.CreateCaseAsync("TEST-VIN-200", vehicleAtWorkshop: false, submit: true, estimatedCost);
        (await handler.PatchAsync($"/api/cases/{id}/assign", null)).EnsureSuccessStatusCode();
        return id;
    }

    public static async Task<CaseDetails> GetCaseAsync(this HttpClient client, int id) =>
        (await client.GetFromJsonAsync<CaseDetails>($"/api/cases/{id}"))!;
}
