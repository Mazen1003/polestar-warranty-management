namespace Polestar.Application.Cases;

public sealed record CaseListItem(
    int Id, string? Vin, string? RequestedType, string Status, decimal? EstimatedCost, bool VehicleAtWorkshop, string WorkshopName,
    string? HandlerName);

public sealed record CaseDetails(
    int Id, string? Vin, string? VehicleModel, DateTime? FirstRegistrationDate, int? Mileage, string? FaultDescription,
    decimal? EstimatedCost, string? RequestedType, string Status, bool VehicleAtWorkshop, string WorkshopName,
    DateTime CreatedAt, DateTime? SubmittedAt, bool IsAssigned, bool IsAssignedToMe, string? HandlerName,
    IReadOnlyList<DecisionItem> Decisions)
{
    public GoodwillAssessment Goodwill => GoodwillGuideline.Assess(FirstRegistrationDate, Mileage, DateTime.Today);
}

public sealed record DecisionItem(
    string CaseType, string Outcome, decimal ApprovedAmount, string Motivation, string ApprovalStatus,
    DateTime DecidedAt, DateTime? FinalizedAt);

public sealed record CaseHistoryItem(
    string Description, string PreviousStatus, string NewStatus, string UserRole, string? UserName, DateTime CreatedAt);
