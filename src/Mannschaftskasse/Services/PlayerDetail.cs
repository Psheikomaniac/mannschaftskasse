using Mannschaftskasse.Models;

namespace Mannschaftskasse.Services;

public sealed class PlayerDetail
{
    public int PlayerId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int TotalOpenCent { get; init; }
    public int TotalPaidCent { get; init; }
    public int GuthabenCent { get; init; }
    public bool IsActive { get; init; }
    public string? Notes { get; init; }
    public DateTime? LastReminderDate { get; init; }
    public string? LastReminderChannel { get; init; }
    public IReadOnlyList<Due> Dues { get; init; } = [];
    public IReadOnlyList<Punishment> Punishments { get; init; } = [];
    public IReadOnlyList<Transaction> Transactions { get; init; } = [];
}
