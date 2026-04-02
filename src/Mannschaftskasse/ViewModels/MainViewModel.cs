using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace Mannschaftskasse.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider _services;

    [ObservableProperty] private ObservableObject? _currentView;
    [ObservableProperty] private string _currentViewTitle = "Dashboard";

    public MainViewModel(IServiceProvider services)
    {
        _services = services;
    }

    public async Task InitializeAsync()
    {
        await NavigateToDashboardAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task NavigateToDashboardAsync()
    {
        CurrentViewTitle = "Dashboard";
        var vm = _services.GetRequiredService<DashboardViewModel>();
        CurrentView = vm;
        await vm.LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task NavigateToPlayersAsync()
    {
        CurrentViewTitle = "Spieler";
        var vm = _services.GetRequiredService<PlayerListViewModel>();
        CurrentView = vm;
        await vm.LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task NavigateToImportAsync()
    {
        CurrentViewTitle = "Import";
        var vm = _services.GetRequiredService<ImportViewModel>();
        CurrentView = vm;
        await vm.LoadHistoryAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    public async Task NavigateToPlayerDetailAsync(int playerId)
    {
        CurrentViewTitle = "Spieler-Detail";
        var vm = _services.GetRequiredService<PlayerDetailViewModel>();
        CurrentView = vm;
        await vm.LoadAsync(playerId).ConfigureAwait(true);
    }
}
