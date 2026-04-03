namespace Mannschaftskasse.Models;

public sealed class Transaction
{
    public int Id { get; set; }
    public int? PlayerId { get; set; }
    public Player? Player { get; set; }

    public DateTime TransactionDate { get; set; }
    public int AmountCent { get; set; }
    public string Currency { get; set; } = "EUR";
    public string Subject { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public bool IsManual { get; set; }
    public string? ReferenceName { get; set; }
    public string? ReferenceReason { get; set; }
    public int BalanceTotal { get; set; }
}
