namespace Mannschaftskasse.Services;

public sealed class PlayerSummary
{
    public int PlayerId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int OpenDuesCent { get; init; }
    public int PaidDuesCent { get; init; }
    public int ExemptDuesCent { get; init; }
    public int OpenPunishmentsCent { get; init; }
    public int PaidPunishmentsCent { get; init; }
    public int OpenCreditCent { get; init; }
    public bool IsActive { get; init; }
    public DateTime? LastReminderDate { get; init; }
    public int TotalOpenCent => OpenDuesCent + OpenPunishmentsCent;
    public int TotalPaidCent => PaidDuesCent + PaidPunishmentsCent;
    public bool NeedsReminder => TotalOpenCent > 0 && (LastReminderDate == null || (DateTime.Today - LastReminderDate.Value).TotalDays > 14);
}
