using System.Net.Http.Json;
using Polestar.Application.Cases;
using Polestar.Domain.Enums;

namespace Polestar.IntegrationTests;

internal static class CaseTestHelpers
{
    /// <summary>Skapar ett komplett ärende som den inloggade servicerådgivaren och returnerar dess id.</summary>
    public static async Task<int> CreateCaseAsync(this HttpClient advisor, string vin, bool vehicleAtWorkshop, bool submit)
    {
        var input = new CaseInput(vin, null, null, 45_000, "Fel i laddsystem", 12_000m, CaseTypes.Garanti, vehicleAtWorkshop);
        var response = await advisor.PostAsJsonAsync("/api/cases", input);
        response.EnsureSuccessStatusCode();
        var id = (await response.Content.ReadFromJsonAsync<CaseDetails>())!.Id;
        if (submit) (await advisor.PostAsync($"/api/cases/{id}/submit", null)).EnsureSuccessStatusCode();
        return id;
    }
}
