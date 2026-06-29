using Severino.Mobile.Converters;

namespace Severino.Mobile.Tests.Converters;

public class StringConvertersTests
{
    [Theory]
    [InlineData("abc", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void StringToBoolConverter_returns_true_only_for_non_empty_strings(string? value, bool expected)
    {
        var converter = new StringToBoolConverter();

        var result = converter.Convert(value, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("value", true)]
    [InlineData(null, false)]
    public void NullToBoolConverter_returns_true_only_for_non_null_values(object? value, bool expected)
    {
        var converter = new NullToBoolConverter();

        var result = converter.Convert(value, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(null, true)]
    public void InvertedBoolConverter_inverts_bool_values_and_defaults_to_true(object? value, bool expected)
    {
        var converter = new InvertedBoolConverter();

        var result = converter.Convert(value, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(null, false)]
    public void InvertedBoolConverter_convert_back_inverts_bool_values_and_defaults_to_false(object? value, bool expected)
    {
        var converter = new InvertedBoolConverter();

        var result = converter.ConvertBack(value, typeof(bool), null, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expected, result);
    }
}