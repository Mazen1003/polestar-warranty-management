namespace Polestar.Application.Cases;

public sealed record CaseListItem(
    int Id, string? Vin, string? RequestedType, string Status, decimal? EstimatedCost, bool VehicleAtWorkshop, string WorkshopName);

public sealed record CaseDetails(
    int Id, string? Vin, string? VehicleModel, DateTime? FirstRegistrationDate, int? Mileage, string? FaultDescription,
    decimal? EstimatedCost, string? RequestedType, string Status, bool VehicleAtWorkshop, string WorkshopName,
    DateTime CreatedAt, DateTime? SubmittedAt);
