using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mannschaftskasse.Services;
using System.Collections.ObjectModel;

namespace Mannschaftskasse.ViewModels;

public sealed partial class DashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;
    private string? _currentSeason;

    [ObservableProperty] private int _totalOpenCent;
    [ObservableProperty] private int _totalPaidCent;
    [ObservableProperty] private int _totalExemptCent;
    [ObservableProperty] private int _openDuesCent;
    [ObservableProperty] private int _paidDuesCent;
    [ObservableProperty] private int _exemptDuesCent;
    [ObservableProperty] private int _openPunishmentsCent;
    [ObservableProperty] private int _paidPunishmentsCent;
    [ObservableProperty] private int _openCreditCent;
    [ObservableProperty] private int _playerCount;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public ObservableCollection<PlayerSummary> TopDebtors { get; } = [];

    public DashboardViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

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
            var stats = await _dashboardService.GetStatsAsync(season).ConfigureAwait(true);
            TotalOpenCent = stats.TotalOpenCent;
            TotalPaidCent = stats.TotalPaidCent;
            TotalExemptCent = stats.TotalExemptCent;
            OpenDuesCent = stats.OpenDuesCent;
            PaidDuesCent = stats.PaidDuesCent;
            ExemptDuesCent = stats.ExemptDuesCent;
            OpenPunishmentsCent = stats.OpenPunishmentsCent;
            PaidPunishmentsCent = stats.PaidPunishmentsCent;
            OpenCreditCent = stats.OpenCreditCent;
            PlayerCount = stats.PlayerCount;

            TopDebtors.Clear();
            foreach (var p in stats.TopDebtors)
                TopDebtors.Add(p);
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
}
