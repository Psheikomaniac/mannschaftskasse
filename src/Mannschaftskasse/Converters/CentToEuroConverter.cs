using System.Globalization;
using System.Windows.Data;

namespace Mannschaftskasse.Converters;

[ValueConversion(typeof(int), typeof(string))]
public sealed class CentToEuroConverter : IValueConverter
{
    private static readonly CultureInfo GermanCulture = new("de-DE");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not int cent) return "0,00 €";
        return (cent / 100m).ToString("N2", GermanCulture) + " €";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
