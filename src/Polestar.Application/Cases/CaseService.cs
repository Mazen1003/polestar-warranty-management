using Polestar.Application.Auth;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;

namespace Polestar.Application.Cases;

/// <summary>Verkstadens del av flödet: skapa, skicka in och komplettera ärenden.</summary>
public sealed class CaseService(ICaseRepository cases)
{
    public async Task<CaseResult> CreateDraftAsync(CaseInput input, CurrentUser user, CancellationToken cancellationToken)
    {
        var errors = CaseValidator.ValidateDraft(input);
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        var warrantyCase = new WarrantyCase
        {
            WorkshopId = user.WorkshopId ?? throw new InvalidOperationException("Användaren saknar verkstad."),
            CreatedById = user.Id,
            Status = CaseStatuses.Utkast,
            CreatedAt = DateTime.UtcNow
        };
        Apply(input, warrantyCase);
        cases.Add(warrantyCase);
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.NotDraft, cancellationToken);
    }

    /// <summary>Uppgifterna får bara ändras i ett utkast eller när ärendet behöver kompletteras.</summary>
    public async Task<CaseResult> UpdateAsync(int id, CaseInput input, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        var isComplement = warrantyCase.Status == CaseStatuses.BehoverMerInformation;
        if (warrantyCase.Status != CaseStatuses.Utkast && !isComplement) return new CaseResult(CaseOutcome.NotDraft);

        var errors = CaseValidator.ValidateDraft(input);
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        Apply(input, warrantyCase);
        if (isComplement)
        {
            // Ärendet är redan inskickat, så det måste förbli komplett och ändringen ska synas.
            errors = CaseValidator.ValidateForSubmit(warrantyCase);
            if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);
            warrantyCase.ChangeStatus(warrantyCase.Status, "Ärendets uppgifter ändrade vid komplettering", user.Id, DateTime.UtcNow);
        }
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.NotDraft, cancellationToken);
    }

    public async Task<CaseResult> SubmitAsync(int id, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.Utkast) return new CaseResult(CaseOutcome.NotDraft);

        var errors = CaseValidator.ValidateForSubmit(warrantyCase);
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        var now = DateTime.UtcNow;
        warrantyCase.SubmittedAt = now;
        warrantyCase.ChangeStatus(CaseStatuses.Inskickat, "Ärende inskickat", user.Id, now);
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.NotDraft, cancellationToken);
    }

    /// <summary>Verkstaden lämnar komplettering och skickar tillbaka ärendet (US-3.2).</summary>
    public async Task<CaseResult> ComplementAsync(int id, MessageInput input, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.BehoverMerInformation) return new CaseResult(CaseOutcome.WrongStatus);

        var errors = CaseValidator.ValidateMessage(input, "Beskriv kompletteringen.");
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        // SubmittedAt ändras inte: beslutstiden räknas från den första inskickningen.
        warrantyCase.ChangeStatus(CaseStatuses.Inskickat, $"Komplettering lämnad: {input.Message!.Trim()}", user.Id, DateTime.UtcNow);
        return await cases.SaveAsync(warrantyCase, user, CaseOutcome.WrongStatus, cancellationToken);
    }

    private static void Apply(CaseInput input, WarrantyCase warrantyCase)
    {
        warrantyCase.VIN = Clean(input.Vin)?.ToUpperInvariant();
        warrantyCase.VehicleModel = Clean(input.VehicleModel);
        warrantyCase.FirstRegistrationDate = input.FirstRegistrationDate?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        warrantyCase.Mileage = input.Mileage;
        warrantyCase.FaultDescription = Clean(input.FaultDescription);
        warrantyCase.EstimatedCost = input.EstimatedCost;
        warrantyCase.RequestedType = Clean(input.RequestedType);
        warrantyCase.VehicleAtWorkshop = input.VehicleAtWorkshop;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
