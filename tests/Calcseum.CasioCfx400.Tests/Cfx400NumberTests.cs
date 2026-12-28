namespace Calcseum.CasioCfx400.Tests;

/// <summary>The numbers of the engine. Decided 2026-12-28: 12 digits inside, rounded with ties away from zero; 8 shown and cut.</summary>
public class Cfx400NumberTests
{
    /// <summary>Source: own choice, decided 2026-12-28: 12 digits, a tie away from zero.</summary>
    [Theory]
    [InlineData(1234567890125, 1234567890130)] // A tie of the 13th digit goes away from zero.
    [InlineData(-1234567890125, -1234567890130)]
    [InlineData(1234567890124, 1234567890120)]
    [InlineData(9999999999995, 10000000000000)]
    public void RoundsTo12DigitsWithTiesAwayFromZero(long value, long expected)
    {
        Assert.Equal(Cfx400Number.FromInteger(expected), Cfx400Number.FromInteger(value));
    }

    /// <summary>Source: own choice, decided 2026-12-28: each result is rounded to 12 digits; <c>2÷3×3=</c> shows <c>2.</c>.</summary>
    [Fact]
    public void RoundsAFractionOnce()
    {
        // 2 ÷ 3 = 0.666666666667, and × 3 gives 2.000000000001, which is 2 with 12 digits.
        var twoThirds = Cfx400Number.Round(2, 3);
        Assert.Equal(Cfx400Number.Create(666_666_666_667, -12), twoThirds);
        Assert.Equal(Cfx400Number.FromInteger(2), twoThirds * Cfx400Number.FromInteger(3));
    }

    /// <summary>Source: own choice: from 10^100 on an error, below 10^-99 zero.</summary>
    [Fact]
    public void RangeEndsAt10To100()
    {
        Assert.Throws<OverflowException>(() => Cfx400Number.Create(1, 100));
        Assert.Throws<OverflowException>(() => Cfx400Number.Create(-1, 100));
        Assert.Throws<OverflowException>(() => Cfx400Number.Create(999_999_999_999, 88) * Cfx400Number.FromInteger(10));
        Assert.Equal(99, Cfx400Number.Create(999_999_999_999, 88).Magnitude);
        Assert.Equal(Cfx400Number.Zero, Cfx400Number.Create(9, -100));
        Assert.Equal(-99, Cfx400Number.Create(1, -99).Magnitude);
        Assert.Throws<DivideByZeroException>(() => Cfx400Number.One / Cfx400Number.Zero);
    }

    /// <summary>Source: manual A p. 9: normal from 10^-2 to below 10^8; else 8 digits and an exponent. Own choice: 0.01 is normal; decided 2026-12-28: cut, not rounded.</summary>
    [Theory]
    [InlineData(0, 0, "0.", "")]
    [InlineData(1, -2, "0.01", "")]
    [InlineData(99_999_999_999, -13, "9.9999999", "-03")]
    [InlineData(999_999_999_999, -4, "99999999.", "")]
    [InlineData(1, 8, "1.", "08")]
    [InlineData(-123_456_789_012, 88, "-1.2345678", "99")]
    [InlineData(1, -99, "1.", "-99")]
    [InlineData(-5, -1, "-0.5", "")]
    public void FormatsForTheDisplay(long mantissa, int exponent, string digits, string shownExponent)
    {
        Assert.Equal((digits, shownExponent), Cfx400Number.Create(mantissa, exponent).Format());
    }
}
