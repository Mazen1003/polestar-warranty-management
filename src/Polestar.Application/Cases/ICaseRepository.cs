using Polestar.Application.Auth;
using Polestar.Domain.Entities;

namespace Polestar.Application.Cases;

public interface ICaseRepository
{
    Task<IReadOnlyList<CaseListItem>> ListAsync(CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Returnerar null både när ärendet saknas och när användaren inte får se det.</summary>
    Task<CaseDetails?> FindAsync(int id, CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Som FindAsync, men hämtar entiteten så att den kan ändras och sparas.</summary>
    Task<WarrantyCase?> FindForUpdateAsync(int id, CurrentUser user, CancellationToken cancellationToken);

    void Add(WarrantyCase warrantyCase);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
