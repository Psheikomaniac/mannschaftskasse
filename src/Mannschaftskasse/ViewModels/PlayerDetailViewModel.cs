using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mannschaftskasse.Models;
using Mannschaftskasse.Services;
using Mannschaftskasse.Views;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;

namespace Mannschaftskasse.ViewModels;

public sealed partial class PlayerDetailViewModel : ObservableObject
{
    private readonly IPlayerService _playerService;

    [ObservableProperty] private string _playerName = string.Empty;
    [ObservableProperty] private int _totalOpenCent;
    [ObservableProperty] private int _totalPaidCent;
    [ObservableProperty] private int _guthabenCent;
    [ObservableProperty] private bool _isActive;
    [ObservableProperty] private string? _notes;
    [ObservableProperty] private DateTime? _lastReminderDate;
    [ObservableProperty] private string? _lastReminderChannel;

    private int _currentPlayerId;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public ObservableCollection<Due> Dues { get; } = [];
    public ObservableCollection<Punishment> Punishments { get; } = [];
    public ObservableCollection<Transaction> Transactions { get; } = [];

    public string DuesHeader => $"Beiträge ({Dues.Count})";
    public string PunishmentsHeader => $"Strafen ({Punishments.Count})";
    public string TransactionsHeader => $"Transaktionen ({Transactions.Count})";

    public string LastReminderText => LastReminderDate.HasValue
        ? $"{LastReminderChannel} am {LastReminderDate.Value:dd.MM.yyyy}"
        : "Noch nie erinnert";

    public Visibility InvoiceButtonVisibility => TotalOpenCent > 0 ? Visibility.Visible : Visibility.Collapsed;

    partial void OnTotalOpenCentChanged(int value) => OnPropertyChanged(nameof(InvoiceButtonVisibility));

    public PlayerDetailViewModel(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    [RelayCommand]
    public async Task LoadAsync(int playerId)
    {
        _currentPlayerId = playerId;
        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            var detail = await _playerService.GetDetailAsync(playerId).ConfigureAwait(true);
            PlayerName = detail.Name;
            TotalOpenCent = detail.TotalOpenCent;
            TotalPaidCent = detail.TotalPaidCent;
            GuthabenCent = detail.GuthabenCent;
            IsActive = detail.IsActive;
            Notes = detail.Notes;
            LastReminderDate = detail.LastReminderDate;
            LastReminderChannel = detail.LastReminderChannel;

            Dues.Clear();
            foreach (var d in detail.Dues) Dues.Add(d);

            Punishments.Clear();
            foreach (var p in detail.Punishments) Punishments.Add(p);

            Transactions.Clear();
            foreach (var t in detail.Transactions) Transactions.Add(t);

            OnPropertyChanged(nameof(DuesHeader));
            OnPropertyChanged(nameof(PunishmentsHeader));
            OnPropertyChanged(nameof(TransactionsHeader));
            OnPropertyChanged(nameof(LastReminderText));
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

    [RelayCommand]
    private async Task ToggleActiveAsync()
    {
        await _playerService.SetActiveAsync(_currentPlayerId, !IsActive).ConfigureAwait(true);
        await LoadAsync(_currentPlayerId).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task MarkDueAsPaidAsync(int dueId)
    {
        var dialog = new DatePickerDialog(DateTime.Today) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true) return;
        await _playerService.MarkDueAsPaidAsync(dueId, dialog.SelectedDate!.Value).ConfigureAwait(true);
        await LoadAsync(_currentPlayerId).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task MarkPunishmentAsPaidAsync(int punishmentId)
    {
        var dialog = new DatePickerDialog(DateTime.Today) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true) return;
        await _playerService.MarkPunishmentAsPaidAsync(punishmentId, dialog.SelectedDate!.Value).ConfigureAwait(true);
        await LoadAsync(_currentPlayerId).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task MarkAllOpenAsPaidAsync()
    {
        var dialog = new DatePickerDialog(DateTime.Today) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true) return;
        await _playerService.MarkAllOpenAsPaidAsync(_currentPlayerId, dialog.SelectedDate!.Value).ConfigureAwait(true);
        await LoadAsync(_currentPlayerId).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task SaveNotesAsync()
    {
        await _playerService.SaveNotesAsync(_currentPlayerId, Notes).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task AddPunishmentAsync()
    {
        var reasons = await _playerService.GetDistinctReasonsAsync().ConfigureAwait(true);
        var dialog = new AddPunishmentDialog(reasons) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true) return;
        await _playerService.AddPunishmentAsync(_currentPlayerId, dialog.Reason, dialog.AmountCent, dialog.Date).ConfigureAwait(true);
        await LoadAsync(_currentPlayerId).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task AddDirectPaymentAsync()
    {
        var dialog = new AddDirectPaymentDialog { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true) return;
        await _playerService.AddDirectPaymentAsync(_currentPlayerId, dialog.AmountCent, dialog.Date, dialog.Subject).ConfigureAwait(true);
        await LoadAsync(_currentPlayerId).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task SaveReminderAsync(string channel)
    {
        await _playerService.SaveReminderAsync(_currentPlayerId, DateTime.Today, channel).ConfigureAwait(true);
        LastReminderDate = DateTime.Today;
        LastReminderChannel = channel;
        OnPropertyChanged(nameof(LastReminderText));
    }

    [RelayCommand]
    private void CopyInvoice()
    {
        var openDues = Dues
            .Where(d => d.PaymentStatus == PaymentStatus.Unpaid)
            .OrderBy(d => d.DueName)
            .ToList();

        var openPunishments = Punishments
            .Where(p => p.PaidDate == null && p.Reason != "Guthaben" && p.Reason != "Guthaben Rest")
            .OrderBy(p => p.CreatedDate)
            .ToList();

        var lines = new System.Text.StringBuilder();
        lines.AppendLine($"Hallo {PlayerName},");
        lines.AppendLine();
        lines.AppendLine("dein aktueller Schuldenstand in der Mannschaftskasse:");
        lines.AppendLine();

        if (openDues.Count > 0)
        {
            lines.AppendLine("Offene Beiträge:");
            foreach (var d in openDues)
                lines.AppendLine($"  {d.DueName}: {FormatEuro(d.AmountCent)}");
            lines.AppendLine();
        }

        if (openPunishments.Count > 0)
        {
            lines.AppendLine("Offene Strafen:");
            foreach (var p in openPunishments)
                lines.AppendLine($"  {p.CreatedDate:dd.MM.yyyy} – {p.Reason}: {FormatEuro(p.AmountCent)}");
            lines.AppendLine();
        }

        lines.AppendLine($"Gesamt offen: {FormatEuro(TotalOpenCent)}");
        lines.AppendLine();
        lines.AppendLine("Bitte überweise den Betrag oder gib ihn beim nächsten Training ab.");
        lines.AppendLine();
        lines.AppendLine("Viele Grüße");
        lines.Append("Kassenwart");

        Clipboard.SetText(lines.ToString());
        MessageBox.Show("Rechnung wurde in die Zwischenablage kopiert.", "Rechnung kopiert",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private static string FormatEuro(int cent) =>
        (cent / 100m).ToString("N2", new CultureInfo("de-DE")) + " €";
}
