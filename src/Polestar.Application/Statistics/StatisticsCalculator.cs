using Polestar.Domain.Enums;

namespace Polestar.Application.Statistics;

public static class StatisticsCalculator
{
    /// <summary>Kundens mål: beslut inom två arbetsdagar.</summary>
    public const double TargetWorkingDays = 2;

    /// <summary>Tiden från inskickning till slutgiltigt beslut, utan väntetiden hos verkstaden.</summary>
    public static double DecisionTime(CaseStatisticsRow row)
    {
        var total = WorkingTime.DaysBetween(row.SubmittedAt!.Value, row.Decision!.FinalizedAt!.Value);
        DateTime? waitingSince = null;
        foreach (var change in row.StatusChanges)
        {
            if (change.NewStatus == CaseStatuses.BehoverMerInformation)
                waitingSince = change.CreatedAt;
            else if (waitingSince is DateTime start)
            {
                total -= WorkingTime.DaysBetween(start, change.CreatedAt);
                waitingSince = null;
            }
        }
        return total;
    }

    public static DecisionTimeStatistics DecisionTimes(IEnumerable<CaseStatisticsRow> rows)
    {
        var times = Decided(rows).Select(DecisionTime).ToList();
        return times.Count == 0
            ? new DecisionTimeStatistics(0, null, null)
            : new DecisionTimeStatistics(times.Count, times.Average(), Percent(times.Count(t => t <= TargetWorkingDays), times.Count));
    }

    public static IReadOnlyList<HandlerStatistics> ByHandler(IEnumerable<CaseStatisticsRow> rows) =>
        Decided(rows)
            .GroupBy(r => (r.Decision!.HandlerId, r.Decision.HandlerName))
            .Select(g => new HandlerStatistics(g.Key.HandlerName, g.Count(), g.Average(DecisionTime)))
            .OrderBy(h => h.HandlerName)
            .ToList();

    public static ApprovalStatistics Approvals(IEnumerable<CaseStatisticsRow> rows)
    {
        var outcomes = Decided(rows).Select(r => r.Decision!.Outcome).ToList();
        var approved = outcomes.Count(o => o == DecisionOutcomes.Godkant);
        return new ApprovalStatistics(
            outcomes.Count,
            approved,
            outcomes.Count(o => o == DecisionOutcomes.DelvisGodkant),
            outcomes.Count(o => o == DecisionOutcomes.Avslaget),
            outcomes.Count == 0 ? null : Percent(approved, outcomes.Count));
    }

    /// <summary>Använder handläggarens fastställda typ, eller verkstadens förslag tills ärendet är beslutat.</summary>
    public static IReadOnlyList<CaseTypeStatistics> ByCaseType(IReadOnlyCollection<CaseStatisticsRow> rows) =>
        CaseTypes.All
            .Select(type => (Type: type, Rows: rows.Where(r => (r.Decision?.CaseType ?? r.RequestedType) == type).ToList()))
            .Select(x => new CaseTypeStatistics(x.Type, x.Rows.Count, Approvals(x.Rows)))
            .ToList();

    public static IReadOnlyList<WorkshopStatistics> ByWorkshop(IEnumerable<CaseStatisticsRow> rows) =>
        rows.GroupBy(r => r.WorkshopName)
            .Select(g => new WorkshopStatistics(g.Key, g.Count()))
            .OrderByDescending(w => w.Cases).ThenBy(w => w.WorkshopName)
            .ToList();

    /// <summary>Minst två ärenden med samma bilmodell och samma felbeskrivning, oavsett stora och små bokstäver.</summary>
    public static IReadOnlyList<RecurringFault> RecurringFaults(IEnumerable<CaseStatisticsRow> rows) =>
        rows.Where(r => r.VehicleModel is not null && r.FaultDescription is not null)
            .GroupBy(r => (r.VehicleModel!.ToUpperInvariant(), r.FaultDescription!.ToUpperInvariant()))
            .Where(g => g.Count() > 1)
            .Select(g => new RecurringFault(g.First().VehicleModel!, g.First().FaultDescription!, g.Count()))
            .OrderByDescending(f => f.Cases).ThenBy(f => f.VehicleModel)
            .ToList();

    private static IEnumerable<CaseStatisticsRow> Decided(IEnumerable<CaseStatisticsRow> rows) =>
        rows.Where(r => r.Decision is not null);

    private static double Percent(int part, int total) => 100.0 * part / total;
}
