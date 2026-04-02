using Mannschaftskasse.Models;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Mannschaftskasse.Converters;

[ValueConversion(typeof(PaymentStatus), typeof(Brush))]
public sealed class PaymentStatusToColorConverter : IValueConverter
{
    private static readonly SolidColorBrush PaidBrush = new(Color.FromRgb(72, 187, 120));
    private static readonly SolidColorBrush UnpaidBrush = new(Color.FromRgb(245, 101, 101));
    private static readonly SolidColorBrush ExemptBrush = new(Color.FromRgb(160, 174, 192));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is PaymentStatus status ? status switch
        {
            PaymentStatus.Paid => PaidBrush,
            PaymentStatus.Exempt => ExemptBrush,
            _ => UnpaidBrush
        } : UnpaidBrush;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
