using System.Globalization;

namespace Project26.Converters
{
    internal class BoolToConnctivityIcon : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return (bool)value! ? General.Icons.Sensors : General.Icons.Sensors_off;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
