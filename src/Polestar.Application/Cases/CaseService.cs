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
        return await SaveAsync(warrantyCase, user, cancellationToken);
    }

    public async Task<CaseResult> UpdateDraftAsync(int id, CaseInput input, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.Utkast) return new CaseResult(CaseOutcome.NotDraft);

        var errors = CaseValidator.ValidateDraft(input);
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        Apply(input, warrantyCase);
        return await SaveAsync(warrantyCase, user, cancellationToken);
    }

    public async Task<CaseResult> SubmitAsync(int id, CurrentUser user, CancellationToken cancellationToken)
    {
        var warrantyCase = await cases.FindForUpdateAsync(id, user, cancellationToken);
        if (warrantyCase is null) return new CaseResult(CaseOutcome.NotFound);
        if (warrantyCase.Status != CaseStatuses.Utkast) return new CaseResult(CaseOutcome.NotDraft);

        var errors = CaseValidator.ValidateForSubmit(warrantyCase);
        if (errors.Count > 0) return new CaseResult(CaseOutcome.Invalid, Errors: errors);

        warrantyCase.Status = CaseStatuses.Inskickat;
        warrantyCase.SubmittedAt = DateTime.UtcNow;
        return await SaveAsync(warrantyCase, user, cancellationToken);
    }

    private async Task<CaseResult> SaveAsync(WarrantyCase warrantyCase, CurrentUser user, CancellationToken cancellationToken)
    {
        await cases.SaveChangesAsync(cancellationToken);
        return new CaseResult(CaseOutcome.Success, await cases.FindAsync(warrantyCase.Id, user, cancellationToken));
    }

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
