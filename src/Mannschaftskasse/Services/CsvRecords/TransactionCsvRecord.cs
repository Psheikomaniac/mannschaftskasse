namespace Mannschaftskasse.Services.CsvRecords;

public sealed class TransactionCsvRecord
{
    public string TeamId { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string TransactionDate { get; set; } = string.Empty;
    public string TransactionAmount { get; set; } = string.Empty;
    public string TransactionCurrency { get; set; } = string.Empty;
    public string TransactionSubject { get; set; } = string.Empty;
    public string BalanceTotal { get; set; } = string.Empty;
}
