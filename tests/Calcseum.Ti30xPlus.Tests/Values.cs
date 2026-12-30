using System.Globalization;
using System.Numerics;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// Values for the tests of the mathematics, written as <c>1/2</c>, <c>-√3/2</c>, <c>5π/6</c>; one with a point or an E is
/// a decimal number.
/// </summary>
internal static class Values
{
    public static void AssertError(Ti30xError expected, Action action) =>
        Assert.Equal(expected, Assert.Throws<Ti30xException>(action).Error);

    /// <summary>The kind of the value and its 13 digits, or its fraction.</summary>
    public static void AssertSame(Value expected, Value actual)
    {
        Assert.Equal(expected.Number, actual.Number);
        Assert.Equal(expected.IsDecimal, actual.IsDecimal);
        Assert.Equal(expected.Form?.GetType(), actual.Form?.GetType());
    }

    public static Value Parse(string text)
    {
        if (text.Contains('.') || text.Contains('E'))
        {
            return Value.Decimal(ParseDecimal(text));
        }

        var parts = text.Split('/');
        var denominator = parts.Length > 1 ? ParseWhole(parts[1]) : BigInteger.One;
        var sign = parts[0].IndexOfAny(['√', 'π']);
        if (sign < 0)
        {
            return Value.Exact(Rational.Create(ParseWhole(parts[0]), denominator));
        }

        var factor = Rational.Create(ParseWhole(parts[0][..sign] is "" or "-" ? $"{parts[0][..sign]}1" : parts[0][..sign]), denominator);
        return parts[0][sign] == 'π'
            ? Value.OfPi(factor)
            : Value.Of(Surd.Create([(ParseWhole(parts[0][(sign + 1)..]), factor)]));
    }

    public static Rational ParseDecimal(string text)
    {
        var parts = text.Split('E');
        var digits = parts[0].Split('.');
        var places = digits.Length > 1 ? digits[1].Length : 0;
        var exponent = parts.Length > 1 ? int.Parse(parts[1], CultureInfo.InvariantCulture) : 0;
        return Rational.FromInteger(ParseWhole(string.Concat(digits))) * Rational.PowerOfTen(exponent - places);
    }

    private static BigInteger ParseWhole(string text) => BigInteger.Parse(text, CultureInfo.InvariantCulture);
}
