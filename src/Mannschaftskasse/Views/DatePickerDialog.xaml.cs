using System.Windows;

namespace Mannschaftskasse.Views;

public partial class DatePickerDialog : Window
{
    public DateTime? SelectedDate { get; private set; }

    public DatePickerDialog(DateTime initialDate)
    {
        InitializeComponent();
        DatePickerControl.SelectedDate = initialDate;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedDate = DatePickerControl.SelectedDate ?? DateTime.Today;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
