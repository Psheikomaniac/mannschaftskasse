using Mannschaftskasse.Models;

namespace Mannschaftskasse.Services;

public interface IPlayerService
{
    Task<IReadOnlyList<PlayerSummary>> GetAllSummariesAsync();
    Task<PlayerDetail> GetDetailAsync(int playerId);
    Task SetActiveAsync(int playerId, bool isActive);
    Task MarkDueAsPaidAsync(int dueId);
    Task MarkPunishmentAsPaidAsync(int punishmentId);
    Task MarkAllOpenAsPaidAsync(int playerId);
}
