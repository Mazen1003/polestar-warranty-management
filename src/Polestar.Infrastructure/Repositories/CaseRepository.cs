using Microsoft.EntityFrameworkCore;
using Polestar.Application.Auth;
using Polestar.Application.Cases;
using Polestar.Domain.Entities;
using Polestar.Infrastructure.Persistence;

namespace Polestar.Infrastructure.Repositories;

public sealed class CaseRepository(PolestarDbContext db) : ICaseRepository
{
    public async Task<IReadOnlyList<CaseListItem>> ListAsync(CurrentUser user, CancellationToken cancellationToken) =>
        await db.WarrantyCases.AsNoTracking()
            .Where(CaseAccess.VisibleTo(user))
            .OrderBy(c => c.Id)
            .Select(c => new CaseListItem(
                c.Id, c.VIN, c.RequestedType, c.Status, c.EstimatedCost, c.VehicleAtWorkshop, c.Workshop.Name))
            .ToListAsync(cancellationToken);

    public Task<CaseDetails?> FindAsync(int id, CurrentUser user, CancellationToken cancellationToken) =>
        db.WarrantyCases.AsNoTracking()
            .Where(CaseAccess.VisibleTo(user))
            .Where(c => c.Id == id)
            .Select(c => new CaseDetails(
                c.Id, c.VIN, c.VehicleModel, c.FirstRegistrationDate, c.Mileage, c.FaultDescription,
                c.EstimatedCost, c.RequestedType, c.Status, c.VehicleAtWorkshop, c.Workshop.Name,
                c.CreatedAt, c.SubmittedAt))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<WarrantyCase?> FindForUpdateAsync(int id, CurrentUser user, CancellationToken cancellationToken) =>
        db.WarrantyCases
            .Where(CaseAccess.VisibleTo(user))
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public void Add(WarrantyCase warrantyCase) => db.WarrantyCases.Add(warrantyCase);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
