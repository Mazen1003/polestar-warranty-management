using Polestar.Application.Auth;

namespace Polestar.Application.Cases;

public interface ICaseRepository
{
    Task<IReadOnlyList<CaseListItem>> ListAsync(CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Returnerar null både när ärendet saknas och när användaren inte får se det.</summary>
    Task<CaseDetails?> FindAsync(int id, CurrentUser user, CancellationToken cancellationToken);
}
