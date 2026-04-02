namespace Mannschaftskasse.Models;

public sealed class ImportLog
{
    public int Id { get; set; }
    public DateTime ImportedAt { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public int RecordsImported { get; set; }
    public int RecordsSkipped { get; set; }
}
