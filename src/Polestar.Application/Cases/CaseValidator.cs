using Polestar.Domain.Entities;
using Polestar.Domain.Enums;

namespace Polestar.Application.Cases;

public static class CaseValidator
{
    private const decimal MaxCost = 1_000_000_000m;

    /// <summary>Kontrollerar ifyllda värden. Saknade uppgifter är tillåtna i ett utkast.</summary>
    public static Dictionary<string, string[]> ValidateDraft(CaseInput input)
    {
        var errors = new Dictionary<string, string[]>();
        if (input.Mileage < 0) errors["mileage"] = ["Mätarställningen får inte vara negativ."];
        if (input.EstimatedCost is < 0 or > MaxCost) errors["estimatedCost"] = ["Ange en giltig kostnad."];
        if (!string.IsNullOrWhiteSpace(input.RequestedType) && !CaseTypes.All.Contains(input.RequestedType))
            errors["requestedType"] = ["Välj Garanti eller Goodwill."];
        if (input.FirstRegistrationDate > DateOnly.FromDateTime(DateTime.Today))
            errors["firstRegistrationDate"] = ["Datumet får inte ligga i framtiden."];
        return errors;
    }

    /// <summary>Kontrollerar att de uppgifter som kunden kräver är ifyllda (US-2.2).</summary>
    public static Dictionary<string, string[]> ValidateForSubmit(WarrantyCase warrantyCase)
    {
        var errors = new Dictionary<string, string[]>();
        if (warrantyCase.VIN is null) errors["vin"] = ["Ange chassinummer."];
        if (warrantyCase.Mileage is null) errors["mileage"] = ["Ange mätarställning."];
        if (warrantyCase.FaultDescription is null) errors["faultDescription"] = ["Beskriv felet."];
        if (warrantyCase.EstimatedCost is null) errors["estimatedCost"] = ["Ange uppskattad kostnad."];
        if (warrantyCase.RequestedType is null) errors["requestedType"] = ["Välj Garanti eller Goodwill."];
        return errors;
    }
}
