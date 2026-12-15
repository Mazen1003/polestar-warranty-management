namespace Polestar.Application.Cases;

/// <summary>Uppgifterna i ärendeformuläret. Alla får saknas så länge ärendet är ett utkast.</summary>
public sealed record CaseInput(
    string? Vin, string? VehicleModel, DateOnly? FirstRegistrationDate, int? Mileage, string? FaultDescription,
    decimal? EstimatedCost, string? RequestedType, bool VehicleAtWorkshop);
