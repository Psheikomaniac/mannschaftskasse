using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CsvHelper;
using CsvHelper.Configuration;
using Mannschaftskasse.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows;

namespace Mannschaftskasse.ViewModels;

public sealed partial class PlayerListViewModel : ObservableObject
{
    private readonly IPlayerService _playerService;
    private List<PlayerSummary> _allPlayers = [];
    private string? _currentSeason;

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private string _playerCountText = string.Empty;

    public ObservableCollection<PlayerSummary> Players { get; } = [];
    public ObservableCollection<PlayerSummary> InactivePlayers { get; } = [];

    public PlayerListViewModel(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter(value);

    [RelayCommand]
    public async Task LoadAsync()
    {
        await LoadWithSeasonAsync(_currentSeason).ConfigureAwait(true);
    }

    public async Task LoadWithSeasonAsync(string? season)
    {
        _currentSeason = season;
        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            _allPlayers = [.. await _playerService.GetAllSummariesAsync(season).ConfigureAwait(true)];
            ApplyFilter(SearchText);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Fehler beim Laden: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ApplyFilter(string filter)
    {
        var activePlayers = _allPlayers.Where(p => p.IsActive).ToList();
        var filtered = string.IsNullOrWhiteSpace(filter)
            ? activePlayers
            : activePlayers.Where(p => p.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

        Players.Clear();
        foreach (var p in filtered)
            Players.Add(p);

        InactivePlayers.Clear();
        foreach (var p in _allPlayers.Where(p => !p.IsActive))
            InactivePlayers.Add(p);

        PlayerCountText = activePlayers.Count == filtered.Count
            ? $"{activePlayers.Count} Spieler"
            : $"{filtered.Count} / {activePlayers.Count} Spieler";
    }

    [RelayCommand]
    private async Task SetInactiveAsync(PlayerSummary? player)
    {
        if (player is null) return;
        await _playerService.SetActiveAsync(player.PlayerId, false).ConfigureAwait(true);
        await LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task SetActiveAsync(PlayerSummary? player)
    {
        if (player is null) return;
        await _playerService.SetActiveAsync(player.PlayerId, true).ConfigureAwait(true);
        await LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private void ExportOpenItems()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"offene_posten_{DateTime.Now:yyyyMMdd}.csv"
        };
        if (dialog.ShowDialog() != true) return;

        var rows = _allPlayers
            .Where(p => p.IsActive && p.TotalOpenCent > 0)
            .OrderByDescending(p => p.TotalOpenCent)
            .Select(p => new
            {
                Name = p.Name,
                OffenBeitraege = CentToEuro(p.OpenDuesCent),
                OffenStrafen = CentToEuro(p.OpenPunishmentsCent),
                Guthaben = CentToEuro(p.OpenCreditCent),
                GesamtOffen = CentToEuro(p.TotalOpenCent)
            })
            .ToList();

        var config = new CsvConfiguration(new CultureInfo("de-DE")) { Delimiter = ";" };
        using var writer = new StreamWriter(dialog.FileName, append: false, encoding: System.Text.Encoding.UTF8);
        using var csv = new CsvWriter(writer, config);
        csv.WriteRecords(rows);
    }

    private static string CentToEuro(int cent) =>
        (cent / 100m).ToString("0.00", new CultureInfo("de-DE"));
}
