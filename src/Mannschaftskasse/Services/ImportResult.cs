namespace Mannschaftskasse.Services;

public sealed class ImportError
{
    public int LineNumber { get; init; }
    public string RawValue { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}

public sealed class ImportResult
{
    public int RecordsImported { get; init; }
    public int RecordsSkipped { get; init; }
    public int PlayersCreated { get; init; }
    public string FileType { get; init; } = string.Empty;
    public List<ImportError> Errors { get; init; } = [];
}
