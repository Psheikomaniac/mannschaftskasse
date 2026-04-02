using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mannschaftskasse.Models;
using Mannschaftskasse.Services;
using System.Collections.ObjectModel;

namespace Mannschaftskasse.ViewModels;

public sealed partial class PlayerDetailViewModel : ObservableObject
{
    private readonly IPlayerService _playerService;

    [ObservableProperty] private string _playerName = string.Empty;
    [ObservableProperty] private int _totalOpenCent;
    [ObservableProperty] private int _totalPaidCent;
    [ObservableProperty] private int _guthabenCent;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public ObservableCollection<Due> Dues { get; } = [];
    public ObservableCollection<Punishment> Punishments { get; } = [];
    public ObservableCollection<Transaction> Transactions { get; } = [];

    public string DuesHeader => $"Beiträge ({Dues.Count})";
    public string PunishmentsHeader => $"Strafen ({Punishments.Count})";
    public string TransactionsHeader => $"Transaktionen ({Transactions.Count})";

    public PlayerDetailViewModel(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    [RelayCommand]
    public async Task LoadAsync(int playerId)
    {
        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            var detail = await _playerService.GetDetailAsync(playerId).ConfigureAwait(true);
            PlayerName = detail.Name;
            TotalOpenCent = detail.TotalOpenCent;
            TotalPaidCent = detail.TotalPaidCent;
            GuthabenCent = detail.GuthabenCent;

            Dues.Clear();
            foreach (var d in detail.Dues) Dues.Add(d);

            Punishments.Clear();
            foreach (var p in detail.Punishments) Punishments.Add(p);

            Transactions.Clear();
            foreach (var t in detail.Transactions) Transactions.Add(t);

            OnPropertyChanged(nameof(DuesHeader));
            OnPropertyChanged(nameof(PunishmentsHeader));
            OnPropertyChanged(nameof(TransactionsHeader));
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
