using System.Numerics;

namespace Calcseum.Hp35.Tests;

/// <summary>
/// Arithmetic rule of the plan, not behaviour of the original: exact, then rounded to 10 digits, ties away from zero.
/// </summary>
public class Hp35NumberTests
{
    [Theory]
    [InlineData("12345678904", 1_234_567_890)]
    [InlineData("12345678905", 1_234_567_891)]
    [InlineData("-12345678905", 1_234_567_891)]
    [InlineData("123456789049999999999", 1_234_567_890)]
    [InlineData("123456789050000000001", 1_234_567_891)]
    public void CreateRoundsTiesAwayFromZero(string significand, long mantissa) =>
        Assert.Equal(mantissa, Hp35Number.Create(BigInteger.Parse(significand), 0).Mantissa);

    [Fact]
    public void RoundingUpToTheNextPowerOfTenRaisesTheExponent()
    {
        var number = Hp35Number.Create(99_999_999_995, 0);
        Assert.Equal((1_000_000_000, 11), (number.Mantissa, number.Exponent));
    }

    [Theory]
    [InlineData(1, 3, 3_333_333_333, -1)]
    [InlineData(2, 3, 6_666_666_667, -1)]
    [InlineData(-2, 3, 6_666_666_667, -1)]
    [InlineData(3, 2, 1_500_000_000, 0)]
    public void DivisionRoundsTheExactQuotient(int left, int right, long mantissa, int exponent)
    {
        var quotient = Hp35Number.Create(left, 0) / Hp35Number.Create(right, 0);
        Assert.Equal((left < 0, mantissa, exponent), (quotient.IsNegative, quotient.Mantissa, quotient.Exponent));
    }

    [Fact]
    public void AdditionRoundsTheExactSum()
    {
        // 1.000000001 + 5E-10 is a tie, and 1 - 5E-11 too. The other operands miss the tie by their last digit.
        var number = Hp35Number.Create(1_000_000_001, -9);
        Assert.Equal(1_000_000_002, (number + Hp35Number.Create(5, -10)).Mantissa);
        Assert.Equal(1_000_000_001, (number + Hp35Number.Create(4_999_999_999, -19)).Mantissa);

        var one = Hp35Number.Create(1, 0);
        Assert.Equal(one, one - Hp35Number.Create(5, -11));
        Assert.Equal(9_999_999_999, (one - Hp35Number.Create(5_000_000_001, -20)).Mantissa);
    }

    [Fact]
    public void AdditionOfTheSmallestNumberKeepsTheLargest()
    {
        var largest = Hp35Number.Create(9_999_999_999, 90);
        Assert.Equal(largest, largest + Hp35Number.Create(1, -99));
        Assert.Equal(largest, largest - Hp35Number.Create(1, -99));
    }

    [Fact]
    public void RangeSaturatesAtTheTopAndEndsInZeroAtTheBottom()
    {
        var largest = Hp35Number.Create(9_999_999_999, 90);
        Assert.Equal(largest, Hp35Number.Create(1, 100));
        Assert.Equal(-largest, Hp35Number.Create(-1, 100));
        Assert.Equal(-99, Hp35Number.Create(1, -99).Exponent);
        Assert.Equal(Hp35Number.Zero, Hp35Number.Create(-1, -100));
    }

    [Fact]
    public void NegativeZeroIsDifferentFromZeroButCalculatesLikeIt()
    {
        var negativeZero = -Hp35Number.Zero;
        Assert.True(negativeZero.IsNegative);
        Assert.NotEqual(Hp35Number.Zero, negativeZero);
        Assert.Equal(Hp35Number.Zero, negativeZero + negativeZero);
        Assert.Throws<DivideByZeroException>(() => Hp35Number.Create(1, 0) / negativeZero);
    }
}
