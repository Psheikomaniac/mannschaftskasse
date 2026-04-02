namespace Mannschaftskasse.Models;

public sealed class Punishment
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public DateTime CreatedDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTime? PaidDate { get; set; }
    public int AmountCent { get; set; }
    public string Currency { get; set; } = "EUR";
}
