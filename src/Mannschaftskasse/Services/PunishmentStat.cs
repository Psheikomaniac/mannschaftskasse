namespace Mannschaftskasse.Services;

public sealed class PunishmentStat
{
    public string Reason { get; init; } = string.Empty;
    public int Count { get; init; }
    public int TotalCent { get; init; }
    public int OpenCent { get; init; }
}
