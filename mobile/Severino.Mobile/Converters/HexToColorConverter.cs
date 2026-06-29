using System.Globalization;
using System.Text.RegularExpressions;

namespace Severino.Mobile.Converters;

public partial class HexToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string hex || string.IsNullOrWhiteSpace(hex))
            return Colors.Transparent;

        hex = hex.Trim().TrimStart('#');
        if (hex.Length == 6)
        {
            if (byte.TryParse(hex.Substring(0, 2), NumberStyles.HexNumber, culture, out byte r) &&
                byte.TryParse(hex.Substring(2, 2), NumberStyles.HexNumber, culture, out byte g) &&
                byte.TryParse(hex.Substring(4, 2), NumberStyles.HexNumber, culture, out byte b))
            {
                return Color.FromRgb(r, g, b);
            }
        }
        else if (hex.Length == 8)
        {
            if (byte.TryParse(hex.Substring(0, 2), NumberStyles.HexNumber, culture, out byte a) &&
                byte.TryParse(hex.Substring(2, 2), NumberStyles.HexNumber, culture, out byte r) &&
                byte.TryParse(hex.Substring(4, 2), NumberStyles.HexNumber, culture, out byte g) &&
                byte.TryParse(hex.Substring(6, 2), NumberStyles.HexNumber, culture, out byte b))
            {
                return Color.FromRgba(r, g, b, a);
            }
        }
        else if (hex.Length == 3)
        {
            if (byte.TryParse(new string(hex[0], 2), NumberStyles.HexNumber, culture, out byte r) &&
                byte.TryParse(new string(hex[1], 2), NumberStyles.HexNumber, culture, out byte g) &&
                byte.TryParse(new string(hex[2], 2), NumberStyles.HexNumber, culture, out byte b))
            {
                return Color.FromRgb(r, g, b);
            }
        }

        return Colors.Transparent;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
