using Mannschaftskasse.Models;

namespace Mannschaftskasse.Services;

public interface IPlayerService
{
    Task<IReadOnlyList<PlayerSummary>> GetAllSummariesAsync(string? season = null);
    Task<PlayerDetail> GetDetailAsync(int playerId);
    Task SetActiveAsync(int playerId, bool isActive);
    Task MarkDueAsPaidAsync(int dueId, DateTime paymentDate);
    Task MarkPunishmentAsPaidAsync(int punishmentId, DateTime paidDate);
    Task MarkAllOpenAsPaidAsync(int playerId, DateTime paymentDate);
    Task SaveNotesAsync(int playerId, string? notes);
    Task AddPunishmentAsync(int playerId, string reason, int amountCent, DateTime date);
    Task AddDirectPaymentAsync(int playerId, int amountCent, DateTime date, string subject);
    Task SaveReminderAsync(int playerId, DateTime date, string channel);
    Task<List<string>> GetDistinctReasonsAsync();
}
