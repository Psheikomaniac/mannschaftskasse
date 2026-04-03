using System.Globalization;
using System.Windows;

namespace Mannschaftskasse.Views;

public partial class AddDirectPaymentDialog : Window
{
    public int AmountCent { get; private set; }
    public DateTime Date { get; private set; }
    public string Subject { get; private set; } = string.Empty;

    public AddDirectPaymentDialog()
    {
        InitializeComponent();
        DatePickerControl.SelectedDate = DateTime.Today;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var amountText = AmountTextBox.Text.Replace(',', '.').Trim();
        if (!decimal.TryParse(amountText, NumberStyles.Any, CultureInfo.InvariantCulture, out var amountEuro) || amountEuro <= 0)
        {
            MessageBox.Show("Bitte einen gültigen Betrag größer 0 eingeben.", "Ungültiger Betrag", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        AmountCent = (int)(amountEuro * 100);
        Date = DatePickerControl.SelectedDate ?? DateTime.Today;
        Subject = string.IsNullOrWhiteSpace(SubjectTextBox.Text) ? "Direktzahlung" : SubjectTextBox.Text.Trim();
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
