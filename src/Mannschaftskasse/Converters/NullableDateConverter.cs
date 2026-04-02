using System.Globalization;
using System.Windows.Data;

namespace Mannschaftskasse.Converters;

[ValueConversion(typeof(DateTime?), typeof(string))]
public sealed class NullableDateConverter : IValueConverter
{
    private static readonly CultureInfo GermanCulture = new("de-DE");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is DateTime date ? date.ToString("dd.MM.yyyy", GermanCulture) : "—";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
