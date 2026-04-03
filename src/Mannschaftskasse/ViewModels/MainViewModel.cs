using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mannschaftskasse.Data;
using Mannschaftskasse.Models;
using Mannschaftskasse.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Mannschaftskasse.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider _services;
    private List<PlayerSummary> _allPlayers = [];

    [ObservableProperty] private ObservableObject? _currentView;
    [ObservableProperty] private string _currentViewTitle = "Dashboard";

    // Statusbar (E3)
    [ObservableProperty] private string _statusBarLastImport = "—";
    [ObservableProperty] private string _statusBarPlayerCount = "—";
    [ObservableProperty] private string _statusBarOpenCount = "—";
    [ObservableProperty] private string _statusBarTotalOpen = "—";

    // Schnellsuche (E1)
    [ObservableProperty] private string _quickSearchText = string.Empty;
    [ObservableProperty] private bool _quickSearchPopupOpen;
    public ObservableCollection<PlayerSummary> QuickSearchResults { get; } = [];

    partial void OnQuickSearchTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            QuickSearchResults.Clear();
            QuickSearchPopupOpen = false;
            return;
        }

        var results = _allPlayers
            .Where(p => p.IsActive && p.Name.Contains(value, StringComparison.OrdinalIgnoreCase))
            .Take(8)
            .ToList();

        QuickSearchResults.Clear();
        foreach (var p in results)
            QuickSearchResults.Add(p);

        QuickSearchPopupOpen = results.Count > 0;
    }

    // Saisonfilter (C1)
    [ObservableProperty] private string? _selectedSeason;
    public ObservableCollection<string> Seasons { get; } = [];

    partial void OnSelectedSeasonChanged(string? value) => _ = ReloadCurrentViewWithSeasonAsync(value);

    public MainViewModel(IServiceProvider services)
    {
        _services = services;
    }

    public async Task InitializeAsync()
    {
        await LoadSeasonsAsync().ConfigureAwait(true);
        await LoadStatusBarAsync().ConfigureAwait(true);
        await LoadQuickSearchPlayersAsync().ConfigureAwait(true);
        await NavigateToDashboardAsync().ConfigureAwait(true);
    }

    private async Task LoadSeasonsAsync()
    {
        using var db = _services.GetRequiredService<AppDbContext>();
        var seasons = await db.Dues
            .AsNoTracking()
            .Where(d => d.DueName.StartsWith("Saison"))
            .Select(d => d.DueName)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync()
            .ConfigureAwait(true);

        Seasons.Clear();
        Seasons.Add("Alle");
        foreach (var s in seasons)
            Seasons.Add(s);
    }

    public async Task LoadStatusBarAsync()
    {
        using var db = _services.GetRequiredService<AppDbContext>();

        var lastImport = await db.ImportLogs
            .AsNoTracking()
            .OrderByDescending(l => l.ImportedAt)
            .Select(l => (DateTime?)l.ImportedAt)
            .FirstOrDefaultAsync()
            .ConfigureAwait(true);

        var playerCount = await db.Players.CountAsync(p => p.IsActive).ConfigureAwait(true);

        var openPlayerCount = await db.Players
            .Where(p => p.IsActive)
            .CountAsync(p =>
                p.Dues.Any(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Unpaid) ||
                p.Punishments.Any(pu => pu.PaidDate == null && pu.Reason != "Guthaben" && pu.Reason != "Guthaben Rest"))
            .ConfigureAwait(true);

        var totalOpenDues = await db.Dues
            .Where(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Unpaid && d.Player.IsActive)
            .SumAsync(d => d.AmountCent)
            .ConfigureAwait(true);

        var totalOpenPunishments = await db.Punishments
            .Where(p => p.PaidDate == null && p.Reason != "Guthaben" && p.Reason != "Guthaben Rest" && p.Player.IsActive)
            .SumAsync(p => p.AmountCent)
            .ConfigureAwait(true);

        StatusBarLastImport = lastImport.HasValue ? lastImport.Value.ToString("dd.MM.yyyy HH:mm") : "Noch kein Import";
        StatusBarPlayerCount = $"{playerCount} aktive Spieler";
        StatusBarOpenCount = $"{openPlayerCount} offene Posten";
        StatusBarTotalOpen = $"Gesamt offen: {((totalOpenDues + totalOpenPunishments) / 100m).ToString("N2", new CultureInfo("de-DE"))} €";
    }

    private async Task LoadQuickSearchPlayersAsync()
    {
        using var scope = _services.CreateScope();
        var playerService = scope.ServiceProvider.GetRequiredService<IPlayerService>();
        _allPlayers = [.. await playerService.GetAllSummariesAsync().ConfigureAwait(true)];
    }

    [RelayCommand]
    public async Task QuickSearchSelectAsync(PlayerSummary? player)
    {
        if (player is null) return;
        QuickSearchText = string.Empty;
        QuickSearchPopupOpen = false;
        QuickSearchResults.Clear();
        await NavigateToPlayerDetailAsync(player.PlayerId).ConfigureAwait(true);
    }

    private async Task ReloadCurrentViewWithSeasonAsync(string? season)
    {
        var effectiveSeason = season == "Alle" ? null : season;
        if (CurrentView is DashboardViewModel dvm)
            await dvm.LoadWithSeasonAsync(effectiveSeason).ConfigureAwait(true);
        else if (CurrentView is PlayerListViewModel plvm)
            await plvm.LoadWithSeasonAsync(effectiveSeason).ConfigureAwait(true);
    }

    private string? GetEffectiveSeason() => SelectedSeason == "Alle" ? null : SelectedSeason;

    [RelayCommand]
    private async Task NavigateToDashboardAsync()
    {
        CurrentViewTitle = "Dashboard";
        var vm = _services.GetRequiredService<DashboardViewModel>();
        CurrentView = vm;
        await vm.LoadWithSeasonAsync(GetEffectiveSeason()).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task NavigateToPlayersAsync()
    {
        CurrentViewTitle = "Spieler";
        var vm = _services.GetRequiredService<PlayerListViewModel>();
        CurrentView = vm;
        await vm.LoadWithSeasonAsync(GetEffectiveSeason()).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task NavigateToImportAsync()
    {
        CurrentViewTitle = "Import";
        var vm = _services.GetRequiredService<ImportViewModel>();
        vm.ImportSucceededCallback = async () =>
        {
            await LoadStatusBarAsync().ConfigureAwait(true);
            await LoadQuickSearchPlayersAsync().ConfigureAwait(true);
            await LoadSeasonsAsync().ConfigureAwait(true);
        };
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

    [RelayCommand]
    private async Task NavigateToPunishmentStatsAsync()
    {
        CurrentViewTitle = "Strafenstatistik";
        var vm = _services.GetRequiredService<PunishmentStatsViewModel>();
        CurrentView = vm;
        await vm.LoadAsync().ConfigureAwait(true);
    }
}
