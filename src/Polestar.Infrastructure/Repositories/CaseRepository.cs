using Microsoft.EntityFrameworkCore;
using Polestar.Application.Auth;
using Polestar.Application.Cases;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;
using Polestar.Infrastructure.Persistence;

namespace Polestar.Infrastructure.Repositories;

public sealed class CaseRepository(PolestarDbContext db) : ICaseRepository
{
    public async Task<IReadOnlyList<CaseListItem>> ListAsync(CurrentUser user, CancellationToken cancellationToken) =>
        await ToListItems(VisibleCases(user).OrderBy(c => c.Id), user).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CaseListItem>> ListQueueAsync(CurrentUser user, CancellationToken cancellationToken) =>
        await ToListItems(
            VisibleCases(user)
                .Where(c => c.Status == CaseStatuses.Inskickat && c.AssignedHandlerId == null)
                .OrderByDescending(c => c.VehicleAtWorkshop)
                .ThenBy(c => c.SubmittedAt)
                .ThenBy(c => c.Id),
            user).ToListAsync(cancellationToken);

    public Task<CaseDetails?> FindAsync(int id, CurrentUser user, CancellationToken cancellationToken)
    {
        var showNames = CaseAccess.CanSeeHandlerNames(user);
        var showUnfinished = CaseAccess.CanSeeUnfinishedDecisions(user);
        return VisibleCases(user)
            .Where(c => c.Id == id)
            .Select(c => new CaseDetails(
                c.Id, c.VIN, c.VehicleModel, c.FirstRegistrationDate, c.Mileage, c.FaultDescription,
                c.EstimatedCost, c.RequestedType, c.Status, c.VehicleAtWorkshop, c.Workshop.Name,
                c.CreatedAt, c.SubmittedAt, c.AssignedHandlerId != null, c.AssignedHandlerId == user.Id,
                showNames && c.AssignedHandler != null ? c.AssignedHandler.Name : null,
                c.Decisions
                    .Where(d => showUnfinished || d.FinalizedAt != null)
                    .OrderByDescending(d => d.Id)
                    .Select(d => new DecisionItem(
                        d.CaseType, d.Outcome, d.ApprovedAmount, d.Motivation, d.ApprovalStatus, d.DecidedAt, d.FinalizedAt))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CaseHistoryItem>?> ListHistoryAsync(int id, CurrentUser user, CancellationToken cancellationToken)
    {
        if (!await VisibleCases(user).AnyAsync(c => c.Id == id, cancellationToken)) return null;

        var showNames = CaseAccess.CanSeeHandlerNames(user);
        return await db.CaseHistory.AsNoTracking()
            .Where(h => h.WarrantyCaseId == id)
            .OrderBy(h => h.Id)
            .Select(h => new CaseHistoryItem(
                h.Description, h.PreviousStatus, h.NewStatus, h.User.Role.Name,
                showNames || h.User.Role.Name == RoleNames.Serviceradgivare ? h.User.Name : null, h.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public Task<WarrantyCase?> FindForUpdateAsync(int id, CurrentUser user, CancellationToken cancellationToken) =>
        db.WarrantyCases
            .Include(c => c.Decisions)
            .Where(CaseAccess.VisibleTo(user))
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public void Add(WarrantyCase warrantyCase) => db.WarrantyCases.Add(warrantyCase);

    public async Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    private IQueryable<WarrantyCase> VisibleCases(CurrentUser user) =>
        db.WarrantyCases.AsNoTracking().Where(CaseAccess.VisibleTo(user));

    private static IQueryable<CaseListItem> ToListItems(IQueryable<WarrantyCase> cases, CurrentUser user)
    {
        var showNames = CaseAccess.CanSeeHandlerNames(user);
        return cases.Select(c => new CaseListItem(
            c.Id, c.VIN, c.RequestedType, c.Status, c.EstimatedCost, c.VehicleAtWorkshop, c.Workshop.Name,
            showNames && c.AssignedHandler != null ? c.AssignedHandler.Name : null));
    }
}
