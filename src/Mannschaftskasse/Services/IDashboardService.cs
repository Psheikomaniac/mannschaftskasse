namespace Mannschaftskasse.Services;

public interface IDashboardService
{
    Task<DashboardStats> GetStatsAsync(string? season = null);
}
