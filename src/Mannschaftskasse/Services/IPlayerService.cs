using Mannschaftskasse.Models;

namespace Mannschaftskasse.Services;

public interface IPlayerService
{
    Task<IReadOnlyList<PlayerSummary>> GetAllSummariesAsync();
    Task<PlayerDetail> GetDetailAsync(int playerId);
}
