using Mannschaftskasse.Models;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Mannschaftskasse.Converters;

/// PaymentStatus.Unpaid → Visible (Button sichtbar), sonst → Collapsed
[ValueConversion(typeof(PaymentStatus), typeof(Visibility))]
public sealed class UnpaidToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is PaymentStatus.Unpaid ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
