namespace Polestar.Application.Statistics;

public interface IStatisticsRepository
{
    /// <summary>Alla inskickade ärenden. Utkast ingår inte i statistiken.</summary>
    Task<IReadOnlyList<CaseStatisticsRow>> ListAsync(CancellationToken cancellationToken);
}
