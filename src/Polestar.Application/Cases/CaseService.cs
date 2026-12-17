using Polestar.Application.Auth;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;

namespace Polestar.Application.Cases;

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
        return await SaveAsync(warrantyCase, user, CaseOutcome.NotDraft, cancellationToken);
    }

    public async Task<CaseResult> UpdateDraftAsync(int id, CaseInput input, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.Utkast) return new CaseResult(CaseOutcome.NotDraft);

        var errors = CaseValidator.ValidateDraft(input);
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        Apply(input, warrantyCase);
        return await SaveAsync(warrantyCase, user, CaseOutcome.NotDraft, cancellationToken);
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
        ChangeStatus(warrantyCase, CaseStatuses.Inskickat, "Ärende inskickat", user, now);
        return await SaveAsync(warrantyCase, user, CaseOutcome.NotDraft, cancellationToken);
    }

    /// <summary>Handläggaren tar ett ärende från den gemensamma kön (US-3.1).</summary>
    public async Task<CaseResult> TakeAsync(int id, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.Inskickat || warrantyCase.AssignedHandlerId is not null)
            return new CaseResult(CaseOutcome.NotInQueue);

        warrantyCase.AssignedHandlerId = user.Id;
        ChangeStatus(warrantyCase, warrantyCase.Status, "Handläggare har tagit ärendet", user, DateTime.UtcNow);
        return await SaveAsync(warrantyCase, user, CaseOutcome.NotInQueue, cancellationToken);
    }

    /// <summary>Ändrar status och registrerar vem som gjorde det och när. Statusen ska aldrig ändras på annat sätt.</summary>
    private static void ChangeStatus(WarrantyCase warrantyCase, string newStatus, string description, CurrentUser user, DateTime now)
    {
        warrantyCase.History.Add(new CaseHistory
        {
            UserId = user.Id,
            PreviousStatus = warrantyCase.Status,
            NewStatus = newStatus,
            Description = description,
            CreatedAt = now
        });
        warrantyCase.Status = newStatus;
    }

    /// <param name="conflictOutcome">Utfallet om någon annan hann ändra ärendet först.</param>
    private async Task<CaseResult> SaveAsync(
        WarrantyCase warrantyCase, CurrentUser user, CaseOutcome conflictOutcome, CancellationToken cancellationToken) =>
        await cases.TrySaveChangesAsync(cancellationToken)
            ? new CaseResult(CaseOutcome.Success, await cases.FindAsync(warrantyCase.Id, user, cancellationToken))
            : new CaseResult(conflictOutcome);

    private static void Apply(CaseInput input, WarrantyCase warrantyCase)
    {
        warrantyCase.VIN = Clean(input.Vin)?.ToUpperInvariant();
        warrantyCase.VehicleModel = Clean(input.VehicleModel);
        warrantyCase.FirstRegistrationDate = input.FirstRegistrationDate?.ToDateTime(TimeOnly.MinValue);
        warrantyCase.Mileage = input.Mileage;
        warrantyCase.FaultDescription = Clean(input.FaultDescription);
        warrantyCase.EstimatedCost = input.EstimatedCost;
        warrantyCase.RequestedType = Clean(input.RequestedType);
        warrantyCase.VehicleAtWorkshop = input.VehicleAtWorkshop;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
