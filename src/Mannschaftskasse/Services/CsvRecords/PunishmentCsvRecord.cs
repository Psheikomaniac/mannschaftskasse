namespace Mannschaftskasse.Services.CsvRecords;

// ACHTUNG: SpielerPlus schreibt konsequent "penatly" statt "penalty" - das ist kein Tippfehler hier!
public sealed class PunishmentCsvRecord
{
    public string TeamId { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string PenatlyCreated { get; set; } = string.Empty;
    public string PenatlyUser { get; set; } = string.Empty;
    public string PenatlyReason { get; set; } = string.Empty;
    public string PenatlyArchived { get; set; } = string.Empty;
    public string PenatlyPaid { get; set; } = string.Empty;
    public string PenatlyAmount { get; set; } = string.Empty;
    public string PenatlyCurrentcy { get; set; } = string.Empty; // Spaltenname in CSV: penatly_currency
}
