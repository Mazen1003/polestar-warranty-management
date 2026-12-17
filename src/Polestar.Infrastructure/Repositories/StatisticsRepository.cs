using Microsoft.EntityFrameworkCore;
using Polestar.Application.Statistics;
using Polestar.Domain.Enums;
using Polestar.Infrastructure.Persistence;

namespace Polestar.Infrastructure.Repositories;

public sealed class StatisticsRepository(PolestarDbContext db) : IStatisticsRepository
{
    public async Task<IReadOnlyList<CaseStatisticsRow>> ListAsync(CancellationToken cancellationToken) =>
        await db.WarrantyCases.AsNoTracking()
            .Where(c => c.Status != CaseStatuses.Utkast)
            .OrderBy(c => c.Id)
            .Select(c => new CaseStatisticsRow(
                c.Workshop.Name, c.VehicleModel, c.FaultDescription, c.RequestedType, c.SubmittedAt,
                c.Decisions
                    .Where(d => c.Status == CaseStatuses.Beslutat && d.FinalizedAt != null)
                    .OrderByDescending(d => d.Id)
                    .Select(d => new FinalDecision(d.CaseType, d.Outcome, d.FinalizedAt, d.DecidedById, d.DecidedBy.Name))
                    .FirstOrDefault(),
                c.History
                    .Where(h => h.PreviousStatus != h.NewStatus)
                    .OrderBy(h => h.Id)
                    .Select(h => new StatusChange(h.PreviousStatus, h.NewStatus, h.CreatedAt))
                    .ToList()))
            .ToListAsync(cancellationToken);
}
