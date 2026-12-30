using System.Globalization;
using System.Numerics;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>REQ-11: the forms of SCI, ENG, and FIX, and what the modes leave as it is.</summary>
public class ModeTests
{
    /// <summary>Section Modes (p. 5, 13) and the own choices SCI, ENG, and Rounding.</summary>
    [Theory]
    [InlineData("12345", "1.2345E4", "12.345E3")]
    [InlineData("0", "0E0", "0E0")]
    [InlineData("5", "5E0", "5E0")]
    [InlineData("100", "1E2", "100E0")]
    [InlineData("1000", "1E3", "1E3")]
    [InlineData("2/3", "6.666666667E-1", "666.6666667E-3")]
    [InlineData("-2/3", "-6.666666667E-1", "-666.6666667E-3")]
    [InlineData("12/100000", "1.2E-4", "120E-6")]
    [InlineData("1/1000", "1E-3", "1E-3")]
    [InlineData("99999999999999/100000000000", "1E3", "1E3")]
    [InlineData("-99999999999999/100000000000", "-1E3", "-1E3")]
    [InlineData("99999999995/10000000000", "1E1", "10E0")]
    [InlineData("99999999994/10000000000", "9.999999999E0", "9.999999999E0")]
    [InlineData("12345678905", "1.234567891E10", "12.34567891E9")]
    [InlineData("-12345678905", "-1.234567891E10", "-12.34567891E9")]
    public void ExponentFollowsTheNotation(string value, string scientific, string engineering)
    {
        Assert.Equal(scientific, new NumberFormat(Notation.Scientific, null).Format(Parse(value)));
        Assert.Equal(engineering, new NumberFormat(Notation.Engineering, null).Format(Parse(value)));
    }

    /// <summary>The own choices FIX and Rounding: zeros fill the decimals, and at most 10 digits are shown.</summary>
    [Theory]
    [InlineData("5", 2, "5.00")]
    [InlineData("5", 0, "5")]
    [InlineData("0", 2, "0.00")]
    [InlineData("5/2", 0, "3")]
    [InlineData("-5/2", 0, "-3")]
    [InlineData("1005/1000", 2, "1.01")]
    [InlineData("-1005/1000", 2, "-1.01")]
    [InlineData("1/1000", 2, "0.00")]
    [InlineData("-1/1000", 2, "0.00")]
    [InlineData("-5/1000", 2, "-0.01")]
    [InlineData("2/3", 9, "0.666666667")]
    [InlineData("9999/10000", 2, "1.00")]
    [InlineData("12345678/1000", 9, "12345.67800")]
    [InlineData("999999999999/10000000", 9, "100000.0000")]
    [InlineData("1234567890", 2, "1234567890")]
    [InlineData("99999999994/10", 2, "9999999999")]
    [InlineData("99999999995/10", 2, "1.00E10")]
    [InlineData("-99999999995/10", 2, "-1.00E10")]
    [InlineData("1000000000000", 2, "1.00E12")]
    [InlineData("1/1000000000000", 3, "0.000")]
    public void FixShowsItsDecimals(string value, int decimals, string text) =>
        Assert.Equal(text, new NumberFormat(Notation.Normal, decimals).Format(Parse(value)));

    /// <summary>Own choice: with an exponent, FIX counts the decimals before the E.</summary>
    [Theory]
    [InlineData("12345", 2, "1.23E4", "12.35E3")]
    [InlineData("-12345", 2, "-1.23E4", "-12.35E3")]
    [InlineData("0", 2, "0.00E0", "0.00E0")]
    [InlineData("999999/1000", 2, "1.00E3", "1.00E3")]
    [InlineData("-999999/1000", 0, "-1E3", "-1E3")]
    [InlineData("99999/1000", 2, "1.00E2", "100.00E0")]
    [InlineData("123456", 9, "1.234560000E5", "123.4560000E3")]
    [InlineData("999999999999/10000000000", 9, "1.000000000E2", "100.0000000E0")]
    [InlineData("1/1000", 2, "1.00E-3", "1.00E-3")]
    public void FixWorksWithAnExponent(string value, int decimals, string scientific, string engineering)
    {
        Assert.Equal(scientific, new NumberFormat(Notation.Scientific, decimals).Format(Parse(value)));
        Assert.Equal(engineering, new NumberFormat(Notation.Engineering, decimals).Format(Parse(value)));
    }

    /// <summary>NORMAL and FLOAT are the default, and their form is that of the stories before.</summary>
    [Theory]
    [InlineData("2/3")]
    [InlineData("-5/8")]
    [InlineData("10000000000")]
    [InlineData("0")]
    public void DefaultIsNormalAndFloat(string value) =>
        Assert.Equal(Ti30xResult.FormatDecimal(Parse(value)), default(NumberFormat).Format(Parse(value)));

    /// <summary>REQ-11: i, a fraction, a root, and a multiple of π keep their form in every mode.</summary>
    [Theory]
    [InlineData("π π π", "i")]
    [InlineData("n/d 2 ▼ 6", "{1/3}")]
    [InlineData("2nd √ 8", "2√{2}")]
    [InlineData("1000 π", "1000π")]
    public void ExactResultsStay(string keys, string result)
    {
        foreach (var mode in new[] { "▼ ▶ enter", "▼ ▶ ▶ enter", "▼ ▼ ▶ ▶ ▶ enter", "▼ ▶ enter ▼ ▶ ▶ enter" })
        {
            var calculator = new Ti30xCalculator();
            Keys.Press(calculator, $"mode {mode} clear {keys} enter");
            Assert.EndsWith($"|{result}", Keys.ReadNewestPair(calculator.Screen));
        }
    }

    /// <summary>INV-3: each calculator has its own modes.</summary>
    [Fact]
    public void CalculatorsKeepTheirOwnModes()
    {
        var first = Keys.Check("G p. 5", "mode ▶ enter ▼ ▶ enter clear {SCI RAD}");
        Keys.Check("G p. 4: the defaults", "{DEG} 5 enter [5|5]");
        Keys.Check(first, "Own choice: SCI", "5 enter [5|5E0]");
    }

    private static Rational Parse(string text)
    {
        var parts = text.Split('/');
        return Rational.Create(
            BigInteger.Parse(parts[0], CultureInfo.InvariantCulture),
            parts.Length > 1 ? BigInteger.Parse(parts[1], CultureInfo.InvariantCulture) : BigInteger.One);
    }
}
