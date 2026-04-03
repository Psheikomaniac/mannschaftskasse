namespace Mannschaftskasse.Models;

public sealed class Player
{
    public int Id { get; set; }
    public string? ExternalUserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    public DateTime? LastReminderDate { get; set; }
    public string? LastReminderChannel { get; set; }

    public ICollection<Due> Dues { get; set; } = new List<Due>();
    public ICollection<Punishment> Punishments { get; set; } = new List<Punishment>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
