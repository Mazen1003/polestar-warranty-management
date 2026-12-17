using Polestar.Application.Statistics;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.UnitTests;

public sealed class StatisticsCalculatorTests
{
    // Måndag 2026-12-07 kl. 09.00 svensk tid (UTC+1).
    private static readonly DateTime Monday = new(2026, 12, 7, 8, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(0, 1, 1)]    // måndag till tisdag
    [InlineData(4, 7, 1)]    // fredag till måndag: helgen räknas inte
    [InlineData(5, 6, 0)]    // lördag till söndag
    [InlineData(0, 7, 5)]    // en hel vecka
    public void DaysBetween_ExcludesWeekends(int fromDay, int toDay, double expected) =>
        Assert.Equal(expected, WorkingTime.DaysBetween(Monday.AddDays(fromDay), Monday.AddDays(toDay)), 6);

    [Fact]
    public void DecisionTime_ExcludesTimeWaitingForWorkshop()
    {
        var row = Row(decidedAfterDays: 4, changes:
        [
            new(CaseStatuses.Inskickat, CaseStatuses.BehoverMerInformation, Monday.AddDays(1)),
            new(CaseStatuses.BehoverMerInformation, CaseStatuses.Inskickat, Monday.AddDays(3)),
            new(CaseStatuses.Inskickat, CaseStatuses.Beslutat, Monday.AddDays(4))
        ]);
        Assert.Equal(2.0, StatisticsCalculator.DecisionTime(row), 6);
    }

    [Fact]
    public void DecisionTimes_ComparesWithTargetOfTwoWorkingDays()
    {
        var result = StatisticsCalculator.DecisionTimes([Row(1), Row(2), Row(3), Row(decidedAfterDays: null)]);
        Assert.Equal(3, result.DecidedCases);
        Assert.Equal(2.0, result.AverageWorkingDays!.Value, 6);
        Assert.Equal(66.67, result.WithinTargetPercent!.Value, 2);
    }

    [Fact]
    public void WithoutDecidedCases_AveragesAndPercentagesAreMissing()
    {
        CaseStatisticsRow[] rows = [Row(decidedAfterDays: null)];
        Assert.True(StatisticsCalculator.DecisionTimes(rows).AverageWorkingDays is null);
        Assert.True(StatisticsCalculator.DecisionTimes(rows).WithinTargetPercent is null);
        Assert.True(StatisticsCalculator.Approvals(rows).ApprovedPercent is null);
        Assert.Empty(StatisticsCalculator.ByHandler(rows));
    }

    [Fact]
    public void Approvals_CountPartlyApprovedSeparately()
    {
        var result = StatisticsCalculator.Approvals(
            [Row(1), Row(1), Row(1, DecisionOutcomes.DelvisGodkant), Row(1, DecisionOutcomes.Avslaget)]);
        Assert.Equal(new ApprovalStatistics(4, 2, 1, 1, 50), result);
    }

    [Fact]
    public void ByCaseType_UsesTypeChosenByHandler()
    {
        var row = Row(1) with { RequestedType = CaseTypes.Goodwill };
        var result = StatisticsCalculator.ByCaseType([row]);
        Assert.Equal(1, result.Single(t => t.CaseType == CaseTypes.Garanti).Cases);
        Assert.Equal(0, result.Single(t => t.CaseType == CaseTypes.Goodwill).Cases);
    }

    [Fact]
    public void RecurringFaults_RequireSameModelAndFault()
    {
        var result = StatisticsCalculator.RecurringFaults(
        [
            Row(1), Row(1) with { FaultDescription = "FEL I LADDSYSTEM" }, Row(1) with { VehicleModel = "Annan modell" },
            Row(1) with { FaultDescription = "Annat fel" }, Row(1) with { VehicleModel = null }
        ]);
        Assert.Equal(new RecurringFault("Testmodell", "Fel i laddsystem", 2), result.Single());
    }

    private static CaseStatisticsRow Row(
        int? decidedAfterDays, string outcome = DecisionOutcomes.Godkant, StatusChange[]? changes = null) => new(
        "Verkstad A", "Testmodell", "Fel i laddsystem", CaseTypes.Garanti, Monday,
        decidedAfterDays is int days ? new FinalDecision(CaseTypes.Garanti, outcome, Monday.AddDays(days), 1, "Handläggare A") : null,
        changes ?? []);
}
