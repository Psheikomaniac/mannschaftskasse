using Mannschaftskasse.Models;
using System.Globalization;
using System.Windows.Data;

namespace Mannschaftskasse.Converters;

[ValueConversion(typeof(PaymentStatus), typeof(string))]
public sealed class PaymentStatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is PaymentStatus status ? status switch
        {
            PaymentStatus.Paid => "Bezahlt",
            PaymentStatus.Exempt => "Befreit",
            _ => "Offen"
        } : "Offen";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
