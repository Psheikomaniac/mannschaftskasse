namespace Mannschaftskasse.Models;

public sealed class Due
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public string DueName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int AmountCent { get; set; }
    public string Currency { get; set; } = "EUR";
    public bool IsArchived { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DateTime? PaymentDate { get; set; }
}
