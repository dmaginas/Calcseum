using System.Numerics;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>The numbers of part A: 13 digits, the range, and the result text (sections Digits and Fractions).</summary>
public class NumberTests
{
    /// <summary>D8: ans keeps 13 digits, rounded with ties away from zero (own choice).</summary>
    [Theory]
    [InlineData(2, 3, "6666666666667", -13)]
    [InlineData(-2, 3, "-6666666666667", -13)]
    [InlineData(1, 8, "125", -3)]
    [InlineData(5, 1, "5", 0)]
    public void NumberKeeps13Digits(long numerator, long denominator, string mantissa, int exponent)
    {
        var number = Ti30xNumber.FromRational(Rational.Create(numerator, denominator));

        Assert.Equal(BigInteger.Parse(mantissa, System.Globalization.CultureInfo.InvariantCulture), number.Mantissa);
        Assert.Equal(exponent, number.Exponent);
    }

    /// <summary>D10 and the own choice beside D9: below 1E-99 is 0, from 1E100 on an overflow.</summary>
    [Fact]
    public void NumberHasItsRange()
    {
        Assert.True(Ti30xNumber.FromRational(Rational.PowerOfTen(-100)).IsZero);
        Assert.False(Ti30xNumber.FromRational(Rational.PowerOfTen(-99)).IsZero);
        Assert.Equal(99, Ti30xNumber.FromRational(Rational.PowerOfTen(100) - Rational.PowerOfTen(87)).FirstExponent);
        var error = Assert.Throws<Ti30xException>(() => Ti30xNumber.FromRational(Rational.PowerOfTen(100)));
        Assert.Equal(Ti30xError.Overflow, error.Error);
    }

    /// <summary>Section Digits (p. 4, 8, 9; D7, D8); the scientific notation of small numbers is an own choice.</summary>
    [Theory]
    [InlineData("2/3", "0.666666667")]
    [InlineData("1/3000", "0.000333333")]
    [InlineData("1/30000", "0.000033333")]
    [InlineData("1/1000", "0.001")]
    [InlineData("10000000000", "1E10")]
    [InlineData("9999999999", "9999999999")]
    [InlineData("99999999995/10", "1E10")]
    [InlineData("-5/8", "-0.625")]
    [InlineData("667/10000000000000", "6.67E-11")]
    [InlineData("1/1000000000", "0.000000001")]
    [InlineData("1/10000000000", "1E-10")]
    [InlineData("0", "0")]
    public void ResultHasAtMostTenDigits(string value, string text)
    {
        var parts = value.Split('/');
        var number = Rational.Create(
            BigInteger.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture),
            parts.Length > 1 ? BigInteger.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture) : BigInteger.One);

        Assert.Equal(text, Ti30xResult.FormatDecimal(Ti30xNumber.FromRational(number).ToRational()));
    }

    /// <summary>Exact powers and roots stay rational; others get 13 digits (section Order of operations, Errors).</summary>
    [Theory]
    [InlineData("4", "1/2", "2", false)]
    [InlineData("8/27", "1/3", "2/3", false)]
    [InlineData("-8", "1/3", "-2", false)]
    [InlineData("2", "-2", "1/4", false)]
    [InlineData("2", "1/2", "1414213562373/1000000000000", true)]
    [InlineData("2", "3/2", "2828427124746/1000000000000", true)]
    public void PowerIsExactWherePossible(string @base, string exponent, string result, bool isDecimal)
    {
        var power = Powers.Power(Value.Exact(Parse(@base)), Value.Exact(Parse(exponent)));

        Assert.Equal(Parse(result), power.Number);
        Assert.Equal(isDecimal, power.IsDecimal);
    }

    [Theory]
    [InlineData("0", "0", Ti30xError.Domain)]
    [InlineData("0", "-1", Ti30xError.DivisionByZero)]
    [InlineData("-8", "1/2", Ti30xError.Domain)]
    [InlineData("10", "100", Ti30xError.Overflow)]
    [InlineData("2", "65536", Ti30xError.Overflow)]
    public void PowerHasItsErrors(string @base, string exponent, Ti30xError error)
    {
        var exception = Assert.Throws<Ti30xException>(() => Powers.Power(Value.Exact(Parse(@base)), Value.Exact(Parse(exponent))));

        Assert.Equal(error, exception.Error);
    }

    /// <summary>A very small power is 0 (D10), and ³√ of a decimal number stays decimal.</summary>
    [Fact]
    public void PowerReachesTheEndsOfTheRange()
    {
        Assert.True(Powers.Power(Value.Exact(Parse("1/2")), Value.Exact(Parse("100000"))).Number.IsZero);
        var root = Powers.Root(Value.Exact(Parse("3")), Value.Decimal(Parse("27")));
        Assert.Equal((Parse("3"), true), (root.Number, root.IsDecimal));
    }

    private static Rational Parse(string text)
    {
        var parts = text.Split('/');
        return Rational.Create(
            BigInteger.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture),
            parts.Length > 1 ? BigInteger.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture) : BigInteger.One);
    }
}
