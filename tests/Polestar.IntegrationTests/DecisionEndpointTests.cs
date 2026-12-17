using System.Net;
using System.Net.Http.Json;
using Polestar.Application.Cases;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.IntegrationTests;

/// <summary>US-3.3 – Fatta beslut, US-3.4 – Godkänna stora belopp och MB-2 – Ändra beslut och historik.</summary>
public sealed class DecisionEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    private const string Handler = "handlaggare@example.com";
    private const string TeamLeader = "teamledare@example.com";
    private static readonly DecisionInput Approved = new(CaseTypes.Garanti, DecisionOutcomes.Godkant, null, "Felet omfattas av garantin.");

    [Theory]
    [InlineData(20_000, CaseStatuses.Beslutat)]
    [InlineData(20_001, CaseStatuses.VantarPaTeamledare)]
    public async Task Decide_Approved_RequiresTeamLeaderOnlyAboveLimit(int cost, string expectedStatus)
    {
        using var handler = await factory.LoginAsync(Handler);
        var id = await factory.CreateTakenCaseAsync(handler, cost);
        await handler.PostAsJsonAsync($"/api/cases/{id}/decision", Approved);

        var decided = await handler.GetCaseAsync(id);
        Assert.Equal(expectedStatus, decided.Status);
        Assert.Equal((decimal)cost, decided.Decisions[0].ApprovedAmount);
    }

    [Fact]
    public async Task Decide_PartlyApproved_UsesEnteredAmount_AndHandlerChoosesType()
    {
        using var handler = await factory.LoginAsync(Handler);
        var id = await factory.CreateTakenCaseAsync(handler, 30_000m);
        var input = new DecisionInput(CaseTypes.Goodwill, DecisionOutcomes.DelvisGodkant, 15_000m, "Delad kostnad.");
        await handler.PostAsJsonAsync($"/api/cases/{id}/decision", input);

        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        var decided = await advisor.GetCaseAsync(id);
        Assert.Equal(CaseStatuses.Beslutat, decided.Status);
        Assert.Equal(15_000m, decided.Decisions[0].ApprovedAmount);
        Assert.Equal(CaseTypes.Goodwill, decided.Decisions[0].CaseType);
        Assert.Equal("Delad kostnad.", decided.Decisions[0].Motivation);
    }

    [Theory]
    [InlineData(DecisionOutcomes.Godkant, null, "")]
    [InlineData(DecisionOutcomes.DelvisGodkant, null, "Motivering")]
    [InlineData(DecisionOutcomes.DelvisGodkant, 12_000, "Motivering")]
    [InlineData("Okänt", null, "Motivering")]
    public async Task Decide_WithInvalidInput_IsRejected(string outcome, int? amount, string motivation)
    {
        using var handler = await factory.LoginAsync(Handler);
        var id = await factory.CreateTakenCaseAsync(handler);
        var response = await handler.PostAsJsonAsync(
            $"/api/cases/{id}/decision", new DecisionInput(CaseTypes.Garanti, outcome, amount, motivation));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(CaseStatuses.Inskickat, (await handler.GetCaseAsync(id)).Status);
    }

    [Fact]
    public async Task Decide_WithoutTakingCase_IsRejected()
    {
        using var handler = await factory.LoginAsync(Handler);
        var response = await handler.PostAsJsonAsync("/api/cases/1/decision", Approved);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Approve_FinalizesDecision_WithoutChangingMotivation()
    {
        using var handler = await factory.LoginAsync(Handler);
        using var leader = await factory.LoginAsync(TeamLeader);
        using var advisor = await factory.LoginAsync("radgivare.a@example.com");
        var id = await factory.CreateTakenCaseAsync(handler, 25_000m);
        await handler.PostAsJsonAsync($"/api/cases/{id}/decision", Approved);
        Assert.Empty((await advisor.GetCaseAsync(id)).Decisions);

        var response = await leader.PostAsync($"/api/cases/{id}/approve", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var decided = await advisor.GetCaseAsync(id);
        Assert.Equal(CaseStatuses.Beslutat, decided.Status);
        Assert.Equal(Approved.Motivation, decided.Decisions[0].Motivation);
        Assert.True(decided.Decisions[0].FinalizedAt.HasValue);
    }

    [Fact]
    public async Task Reject_ReturnsCaseToHandler_AndKeepsPreviousDecision()
    {
        using var handler = await factory.LoginAsync(Handler);
        using var leader = await factory.LoginAsync(TeamLeader);
        var id = await factory.CreateTakenCaseAsync(handler, 25_000m);
        await handler.PostAsJsonAsync($"/api/cases/{id}/decision", Approved);

        await leader.PostAsync($"/api/cases/{id}/reject", null);
        Assert.Equal(CaseStatuses.Inskickat, (await handler.GetCaseAsync(id)).Status);

        await handler.PostAsJsonAsync($"/api/cases/{id}/decision", Approved with { Outcome = DecisionOutcomes.Avslaget });
        var decided = await handler.GetCaseAsync(id);
        Assert.Equal(CaseStatuses.Beslutat, decided.Status);
        Assert.Equal(
            new[] { DecisionOutcomes.Avslaget, DecisionOutcomes.Godkant }, decided.Decisions.Select(d => d.Outcome).ToArray());
        Assert.Equal(ApprovalStatuses.Avslagen, decided.Decisions[1].ApprovalStatus);
    }

    [Fact]
    public async Task DecidedCase_CannotBeChangedOrDeleted()
    {
        using var handler = await factory.LoginAsync(Handler);
        var id = await factory.CreateTakenCaseAsync(handler);
        await handler.PostAsJsonAsync($"/api/cases/{id}/decision", Approved);

        var change = await handler.PostAsJsonAsync($"/api/cases/{id}/decision", Approved with { Motivation = "Ändrad" });
        var delete = await handler.DeleteAsync($"/api/cases/{id}");

        Assert.Equal(HttpStatusCode.Conflict, change.StatusCode);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, delete.StatusCode);
        Assert.Equal(Approved.Motivation, (await handler.GetCaseAsync(id)).Decisions.Single().Motivation);
    }

    [Theory]
    [InlineData("radgivare.a@example.com", "decision")]
    [InlineData(TeamLeader, "decision")]
    [InlineData("radgivare.a@example.com", "approve")]
    [InlineData(Handler, "approve")]
    [InlineData(Handler, "reject")]
    public async Task Action_WithWrongRole_IsForbidden(string email, string action)
    {
        using var client = await factory.LoginAsync(email);
        var response = await client.PostAsJsonAsync($"/api/cases/1/{action}", Approved);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
