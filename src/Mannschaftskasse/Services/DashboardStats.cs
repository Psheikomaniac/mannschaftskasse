namespace Mannschaftskasse.Services;

public sealed class DashboardStats
{
    public int TotalOpenCent { get; init; }
    public int TotalPaidCent { get; init; }
    public int TotalExemptCent { get; init; }
    public int OpenDuesCent { get; init; }
    public int PaidDuesCent { get; init; }
    public int ExemptDuesCent { get; init; }
    public int OpenPunishmentsCent { get; init; }
    public int PaidPunishmentsCent { get; init; }
    public int OpenCreditCent { get; init; }
    public int PlayerCount { get; init; }
    public IReadOnlyList<PlayerSummary> TopDebtors { get; init; } = [];
}
