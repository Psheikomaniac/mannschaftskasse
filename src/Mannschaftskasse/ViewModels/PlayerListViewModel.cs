using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mannschaftskasse.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace Mannschaftskasse.ViewModels;

public sealed partial class PlayerListViewModel : ObservableObject
{
    private readonly IPlayerService _playerService;
    private List<PlayerSummary> _allPlayers = [];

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
        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            _allPlayers = [.. await _playerService.GetAllSummariesAsync().ConfigureAwait(true)];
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
}
