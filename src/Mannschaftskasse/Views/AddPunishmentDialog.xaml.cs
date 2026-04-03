using System.Globalization;
using System.Windows;

namespace Mannschaftskasse.Views;

public partial class AddPunishmentDialog : Window
{
    public string Reason { get; private set; } = string.Empty;
    public int AmountCent { get; private set; }
    public DateTime Date { get; private set; }

    public AddPunishmentDialog(IEnumerable<string> knownReasons)
    {
        InitializeComponent();
        foreach (var reason in knownReasons)
            ReasonComboBox.Items.Add(reason);
        DatePickerControl.SelectedDate = DateTime.Today;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var reason = ReasonComboBox.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(reason))
        {
            MessageBox.Show("Bitte einen Grund angeben.", "Pflichtfeld", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var amountText = AmountTextBox.Text.Replace(',', '.').Trim();
        if (!decimal.TryParse(amountText, NumberStyles.Any, CultureInfo.InvariantCulture, out var amountEuro) || amountEuro <= 0)
        {
            MessageBox.Show("Bitte einen gültigen Betrag größer 0 eingeben.", "Ungültiger Betrag", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Reason = reason;
        AmountCent = (int)(amountEuro * 100);
        Date = DatePickerControl.SelectedDate ?? DateTime.Today;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
