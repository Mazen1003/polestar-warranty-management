using Polestar.Application.Auth;
using Polestar.Domain.Entities;

namespace Polestar.Application.Cases;

public interface ICaseRepository
{
    Task<IReadOnlyList<CaseListItem>> ListAsync(CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Inskickade ärenden som ingen har tagit: bilar kvar på verkstaden först, därefter äldst först.</summary>
    Task<IReadOnlyList<CaseListItem>> ListQueueAsync(CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Returnerar null både när ärendet saknas och när användaren inte får se det.</summary>
    Task<CaseDetails?> FindAsync(int id, CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Ärendets händelser i tidsordning, eller null om användaren inte får se ärendet.</summary>
    Task<IReadOnlyList<CaseHistoryItem>?> ListHistoryAsync(int id, CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Som FindAsync, men hämtar entiteten så att den kan ändras och sparas.</summary>
    Task<WarrantyCase?> FindForUpdateAsync(int id, CurrentUser user, CancellationToken cancellationToken);

    void Add(WarrantyCase warrantyCase);

    /// <summary>Returnerar false om någon annan hann ändra ärendet först.</summary>
    Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken);
}
