using Polestar.Api.Security;
using Polestar.Application.Statistics;

namespace Polestar.Api.Endpoints;

public static class StatisticsEndpoints
{
    public static void MapStatisticsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/statistics").RequireAuthorization(Policies.PolestarStaff);

        group.MapGet("/decision-time", async (IStatisticsRepository statistics, CancellationToken cancellationToken) =>
            StatisticsCalculator.DecisionTimes(await statistics.ListAsync(cancellationToken)));

        group.MapGet("/approval-rate", async (IStatisticsRepository statistics, CancellationToken cancellationToken) =>
            StatisticsCalculator.Approvals(await statistics.ListAsync(cancellationToken)));

        group.MapGet("/case-types", async (IStatisticsRepository statistics, CancellationToken cancellationToken) =>
            StatisticsCalculator.ByCaseType(await statistics.ListAsync(cancellationToken)));

        group.MapGet("/workshops", async (IStatisticsRepository statistics, CancellationToken cancellationToken) =>
            StatisticsCalculator.ByWorkshop(await statistics.ListAsync(cancellationToken)));

        group.MapGet("/vehicle-models", async (IStatisticsRepository statistics, CancellationToken cancellationToken) =>
            StatisticsCalculator.RecurringFaults(await statistics.ListAsync(cancellationToken)));

        // Kundens krav: endast teamledaren får se beslutstid per handläggare.
        group.MapGet("/handlers", async (IStatisticsRepository statistics, CancellationToken cancellationToken) =>
            StatisticsCalculator.ByHandler(await statistics.ListAsync(cancellationToken)))
            .RequireAuthorization(Policies.TeamLeader);
    }
}
