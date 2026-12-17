namespace Polestar.Application.Statistics;

/// <summary>Underlag för ett inskickat ärende. Decision är null tills ärendet är slutgiltigt beslutat.</summary>
public sealed record CaseStatisticsRow(
    string WorkshopName, string? VehicleModel, string? FaultDescription, string? RequestedType, DateTime? SubmittedAt,
    FinalDecision? Decision, IReadOnlyList<StatusChange> StatusChanges);

public sealed record FinalDecision(string CaseType, string Outcome, DateTime? FinalizedAt, int HandlerId, string HandlerName);

public sealed record StatusChange(string PreviousStatus, string NewStatus, DateTime CreatedAt);

// Genomsnitt och andelar är null när det saknas slutgiltigt beslutade ärenden att räkna på.
public sealed record DecisionTimeStatistics(int DecidedCases, double? AverageWorkingDays, double? WithinTargetPercent);
public sealed record HandlerStatistics(string HandlerName, int DecidedCases, double AverageWorkingDays);
public sealed record ApprovalStatistics(int DecidedCases, int Approved, int PartlyApproved, int Rejected, double? ApprovedPercent);
public sealed record CaseTypeStatistics(string CaseType, int Cases, ApprovalStatistics Decisions);
public sealed record WorkshopStatistics(string WorkshopName, int Cases);
public sealed record RecurringFault(string VehicleModel, string FaultDescription, int Cases);
