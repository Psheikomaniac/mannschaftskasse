using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mannschaftskasse.Services;
using System.Collections.ObjectModel;

namespace Mannschaftskasse.ViewModels;

public sealed partial class PunishmentStatsViewModel : ObservableObject
{
    private readonly IPunishmentStatsService _statsService;

    [ObservableProperty] private bool _isLoading;

    public ObservableCollection<PunishmentStat> Stats { get; } = [];

    public PunishmentStatsViewModel(IPunishmentStatsService statsService)
    {
        _statsService = statsService;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var stats = await _statsService.GetStatsAsync().ConfigureAwait(true);
            Stats.Clear();
            foreach (var s in stats)
                Stats.Add(s);
        }
        finally
        {
            IsLoading = false;
        }
    }
}
