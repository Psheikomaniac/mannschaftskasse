namespace Mannschaftskasse.Services;

public sealed class ImportResult
{
    public int RecordsImported { get; init; }
    public int RecordsSkipped { get; init; }
    public int PlayersCreated { get; init; }
    public string FileType { get; init; } = string.Empty;
}
