using Polestar.Application.Auth;
using Polestar.Domain.Entities;

namespace Polestar.Application.Cases;

internal static class CaseRepositoryExtensions
{
    /// <param name="conflictOutcome">Utfallet om någon annan hann ändra ärendet först.</param>
    public static async Task<CaseResult> SaveAsync(
        this ICaseRepository cases, WarrantyCase warrantyCase, CurrentUser user, CaseOutcome conflictOutcome,
        CancellationToken cancellationToken) =>
        await cases.TrySaveChangesAsync(cancellationToken)
            ? new CaseResult(CaseOutcome.Success, await cases.FindAsync(warrantyCase.Id, user, cancellationToken))
            : new CaseResult(conflictOutcome);
}
