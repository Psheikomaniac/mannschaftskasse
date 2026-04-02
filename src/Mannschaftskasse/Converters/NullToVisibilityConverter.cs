using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Mannschaftskasse.Converters;

/// null → Visible (Button sichtbar), not-null → Collapsed (bereits bezahlt)
[ValueConversion(typeof(object), typeof(Visibility))]
public sealed class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is null ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
