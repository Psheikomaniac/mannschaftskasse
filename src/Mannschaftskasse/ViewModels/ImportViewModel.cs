using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mannschaftskasse.Data;
using Mannschaftskasse.Models;
using Mannschaftskasse.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Collections.ObjectModel;

namespace Mannschaftskasse.ViewModels;

public sealed partial class ImportViewModel : ObservableObject
{
    private readonly ICsvImportService _importService;
    private readonly AppDbContext _db;

    [ObservableProperty] private string? _selectedFilePath;
    [ObservableProperty] private string _detectedFileType = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isImporting;
    [ObservableProperty] private bool _canImport;

    // Wenn CanImport sich ändert muss das Command seine CanExecute-Auswertung neu anstoßen
    partial void OnCanImportChanged(bool value) => ImportCommand.NotifyCanExecuteChanged();

    public ObservableCollection<ImportLog> ImportHistory { get; } = [];

    public ImportViewModel(ICsvImportService importService, AppDbContext db)
    {
        _importService = importService;
        _db = db;
    }

    [RelayCommand]
    private void SelectFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = "CSV-Datei auswählen",
            Filter = "CSV-Dateien (*.csv)|*.csv|Alle Dateien (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog() != true) return;

        SelectedFilePath = dialog.FileName;
        StatusMessage = string.Empty;

        try
        {
            var fileType = _importService.DetectFileType(SelectedFilePath);
            DetectedFileType = fileType switch
            {
                Models.CsvFileType.Dues => "Beiträge",
                Models.CsvFileType.Punishments => "Strafen",
                Models.CsvFileType.Transactions => "Transaktionen",
                _ => "Unbekannt"
            };
            CanImport = true;
        }
        catch
        {
            DetectedFileType = "Unbekannter Dateityp";
            CanImport = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
    {
        if (SelectedFilePath is null) return;

        IsImporting = true;
        CanImport = false;
        StatusMessage = "Import läuft...";

        try
        {
            var progress = new Progress<string>(msg => StatusMessage = msg);
            var result = await _importService.ImportAsync(SelectedFilePath, progress).ConfigureAwait(true);

            StatusMessage = $"✓ {result.RecordsImported} Datensätze importiert." +
                            (result.PlayersCreated > 0 ? $" {result.PlayersCreated} neue Spieler angelegt." : string.Empty) +
                            (result.RecordsSkipped > 0 ? $" {result.RecordsSkipped} übersprungen." : string.Empty);

            await LoadHistoryAsync().ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fehler: {ex.Message}";
        }
        finally
        {
            IsImporting = false;
            CanImport = SelectedFilePath is not null;
        }
    }

    [RelayCommand]
    public async Task LoadHistoryAsync()
    {
        var logs = await _db.ImportLogs
            .AsNoTracking()
            .OrderByDescending(l => l.ImportedAt)
            .ToListAsync()
            .ConfigureAwait(true);

        ImportHistory.Clear();
        foreach (var log in logs)
            ImportHistory.Add(log);
    }
}
