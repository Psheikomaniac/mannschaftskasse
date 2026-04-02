namespace Mannschaftskasse.Services.CsvRecords;

public sealed class DueCsvRecord
{
    public string TeamId { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string DueName { get; set; } = string.Empty;
    public string DueCreated { get; set; } = string.Empty;
    public string DueAmount { get; set; } = string.Empty;
    public string DueCurrency { get; set; } = string.Empty;
    public string DueArchived { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string UserPaid { get; set; } = string.Empty;
    public string UserPaymentDate { get; set; } = string.Empty;
}
