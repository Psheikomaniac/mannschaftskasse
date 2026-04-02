using Mannschaftskasse.Models;

namespace Mannschaftskasse.Services;

public interface ICsvImportService
{
    CsvFileType DetectFileType(string filePath);
    Task<ImportResult> ImportAsync(string filePath, IProgress<string>? progress = null);
}
