using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Mannschaftskasse.Converters;

/// Wandelt PaidDate (DateTime?) in "dd.MM.yyyy" oder "Offen" um
[ValueConversion(typeof(DateTime?), typeof(string))]
public sealed class PaidDateToTextConverter : IValueConverter
{
    private static readonly CultureInfo GermanCulture = new("de-DE");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is DateTime date ? date.ToString("dd.MM.yyyy", GermanCulture) : "Offen";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// Wandelt PaidDate (DateTime?) in grüne oder rote Farbe um
[ValueConversion(typeof(DateTime?), typeof(Brush))]
public sealed class PaidDateToColorConverter : IValueConverter
{
    private static readonly SolidColorBrush PaidBrush = new(Color.FromRgb(72, 187, 120));
    private static readonly SolidColorBrush UnpaidBrush = new(Color.FromRgb(245, 101, 101));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is DateTime ? PaidBrush : UnpaidBrush;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
