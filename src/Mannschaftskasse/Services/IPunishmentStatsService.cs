namespace Mannschaftskasse.Services;

public interface IPunishmentStatsService
{
    Task<List<PunishmentStat>> GetStatsAsync();
}
