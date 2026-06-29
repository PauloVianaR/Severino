using Severino.Mobile.Converters;

namespace Severino.Mobile.Tests.Converters;

public class HexToColorConverterTests
{
    [Theory]
    [InlineData("#112233", 17, 34, 51, 255)]
    [InlineData("112233", 17, 34, 51, 255)]
    [InlineData("#80112233", 17, 34, 51, 128)]
    [InlineData("#abc", 170, 187, 204, 255)]
    public void Convert_parses_supported_hex_formats(string value, byte red, byte green, byte blue, byte alpha)
    {
        var converter = new HexToColorConverter();

        var result = converter.Convert(value, typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture);

        var color = Assert.IsType<Color>(result);
        Assert.Equal(red, (byte)Math.Round(color.Red * 255));
        Assert.Equal(green, (byte)Math.Round(color.Green * 255));
        Assert.Equal(blue, (byte)Math.Round(color.Blue * 255));
        Assert.Equal(alpha, (byte)Math.Round(color.Alpha * 255));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-color")]
    public void Convert_returns_transparent_for_invalid_values(string? value)
    {
        var converter = new HexToColorConverter();

        var result = converter.Convert(value, typeof(Color), null, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(Colors.Transparent, result);
    }
}