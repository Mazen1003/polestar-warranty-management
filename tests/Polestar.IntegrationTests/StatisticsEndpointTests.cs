using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Cases;
using Polestar.Application.Statistics;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-3.5 – Beslutstid och statistik och MB-3 – Obehörig åtkomst till statistik.</summary>
public sealed class StatisticsEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    [Theory]
    [InlineData("decision-time")]
    [InlineData("approval-rate")]
    [InlineData("case-types")]
    [InlineData("workshops")]
    [InlineData("vehicle-models")]
    [InlineData("handlers")]
    public async Task Statistics_AreForbiddenForWorkshop_AndAvailableForTeamLeader(string path)
    {
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        using var leader = await factory.LoginAsync("teamledare@example.com");

        Assert.Equal(HttpStatusCode.Forbidden, (await advisor.GetAsync($"/api/statistics/{path}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await leader.GetAsync($"/api/statistics/{path}")).StatusCode);
    }

    [Fact]
    public async Task Handler_SeesOverallStatistics_ButNotPerHandler()
    {
        using var handler = await factory.LoginAsync("handlaggare@example.com");
        Assert.Equal(HttpStatusCode.OK, (await handler.GetAsync("/api/statistics/decision-time")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await handler.GetAsync("/api/statistics/handlers")).StatusCode);
    }

    [Fact]
    public async Task DecidedCase_IsIncludedInStatistics()
    {
        using var handler = await factory.LoginAsync("handlaggare@example.com");
        using var leader = await factory.LoginAsync("teamledare@example.com");
        var before = await leader.GetFromJsonAsync<DecisionTimeStatistics>("/api/statistics/decision-time");
        Assert.Equal(0, before!.DecidedCases);
        Assert.True(before.AverageWorkingDays is null);

        var id = await factory.CreateTakenCaseAsync(handler);
        await handler.PostAsJsonAsync($"/api/cases/{id}/decision",
            new DecisionInput(CaseTypes.Garanti, DecisionOutcomes.Godkant, null, "Felet omfattas av garantin."));

        var after = await leader.GetFromJsonAsync<DecisionTimeStatistics>("/api/statistics/decision-time");
        var handlers = await leader.GetFromJsonAsync<HandlerStatistics[]>("/api/statistics/handlers");
        Assert.Equal(1, after!.DecidedCases);
        Assert.Equal(100.0, after.WithinTargetPercent!.Value, 6);
        Assert.Equal("Handläggare A", handlers!.Single().HandlerName);
    }
}
