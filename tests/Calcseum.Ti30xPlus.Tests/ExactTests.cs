using System.Numerics;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>The exact values of story 2 (section Exact results of ti30x-behaviour.md; the limits are partly own choices).</summary>
public class ExactTests
{
    /// <summary>D20, D21: square factors come out of the root; a radicand stays squarefree.</summary>
    [Theory]
    [InlineData("8", "2", "2")]
    [InlineData("12", "2", "3")]
    [InlineData("1000000", "1000", "1")]
    [InlineData("999999", "3", "111111")]
    [InlineData("9771597", "99", "997")]
    [InlineData("37", "1", "37")]
    [InlineData("1000036000324", "1000018", "1")] // 1000018²
    [InlineData("200014", "1", "200014")] // 2 × 97 × 1031
    public void SquareFactorsComeOut(string value, string root, string free)
    {
        var split = Surd.SplitSquare(Parse(value));

        Assert.Equal((Parse(root), Parse(free)), split);
    }

    /// <summary>Own choice: a large rest whose factors are not found makes the root decimal.</summary>
    [Fact]
    public void UnknownFactorsMakeTheRootDecimal()
    {
        // Three primes above the trial divisors.
        var product = new BigInteger(10007) * 10009 * 10037;

        Assert.Null(Surd.SplitSquare(product));
        var root = Powers.SquareRoot(Value.Exact(Rational.FromInteger(product)));
        Assert.True(root.IsDecimal);
    }

    /// <summary>The 13 digits of an exact irrational: π is 3.141592653590 (p. 20), √2 1.414213562373.</summary>
    [Fact]
    public void IrrationalKeepsThirteenDigits()
    {
        var pi = Value.OfPi(Rational.One);
        var root = Powers.SquareRoot(Value.Exact(Rational.FromInteger(2)));

        Assert.Equal(Rational.Create(3141592653590, 1_000_000_000_000), pi.Number);
        Assert.Equal(Rational.Create(1414213562373, 1_000_000_000_000), root.Number);
        Assert.False(pi.IsDecimal || root.IsDecimal);
        Assert.IsType<PiMultiple>(pi.Form);
        Assert.IsType<Surd>(root.Form);
    }

    /// <summary>D20, D21, D22: steps that stay exact, and those that become decimal.</summary>
    [Fact]
    public void StepsKeepTheExactForm()
    {
        var two = Powers.SquareRoot(Value.Exact(Rational.FromInteger(2)));
        var three = Powers.SquareRoot(Value.Exact(Rational.FromInteger(3)));
        var pi = Value.OfPi(Rational.One);

        Assert.Equal("√{6}", Text(Arithmetic.Multiply(two, three)));
        Assert.Equal("√{3}+√{2}", Text(Arithmetic.Add(two, three)));
        Assert.Equal("{√{2}/2}", Text(Arithmetic.Divide(Value.Exact(Rational.One), two)));
        Assert.True(Arithmetic.Subtract(two, two).IsRational);
        Assert.True(Arithmetic.Divide(pi, pi).IsRational);
        Assert.Equal("{π/2}", Text(Arithmetic.Divide(pi, Value.Exact(Rational.FromInteger(2)))));
        Assert.True(Arithmetic.Multiply(pi, pi).IsDecimal);
        Assert.True(Arithmetic.Multiply(pi, two).IsDecimal);
        Assert.True(Arithmetic.Add(pi, Value.Exact(Rational.One)).IsDecimal);
        Assert.True(Arithmetic.Divide(Value.Exact(Rational.One), pi).IsDecimal);
        Assert.Equal(pi, Arithmetic.Add(pi, Value.Exact(Rational.Zero)));

        // Own choice: a divisor of two terms makes the step decimal.
        Assert.True(Arithmetic.Divide(Value.Exact(Rational.One), Arithmetic.Add(two, three)).IsDecimal);
    }

    /// <summary>D21: a whole power of a root is multiplied out; π² is decimal (D22).</summary>
    [Fact]
    public void WholePowersOfRootsStayExact()
    {
        var two = Powers.SquareRoot(Value.Exact(Rational.FromInteger(2)));
        var sum = Arithmetic.Add(Value.Exact(Rational.One), two);

        Assert.Equal(Rational.FromInteger(8), Powers.Power(two, Value.Exact(Rational.FromInteger(6))).Number);
        Assert.Equal("3+2√{2}", Text(Powers.Power(sum, Value.Exact(Rational.FromInteger(2)))));
        Assert.Equal("{√{2}/4}", Text(Powers.Power(two, Value.Exact(Rational.FromInteger(-3)))));
        Assert.True(Powers.Power(Value.OfPi(Rational.One), Value.Exact(Rational.FromInteger(2))).IsDecimal);
        Assert.True(Powers.Power(two, Value.Exact(Rational.Create(1, 2))).IsDecimal);
    }

    /// <summary>Own choice: very long parts go on as a decimal number, as for fractions.</summary>
    [Fact]
    public void LongPartsBecomeDecimal()
    {
        var third = Arithmetic.Divide(Powers.SquareRoot(Value.Exact(Rational.FromInteger(2))), Value.Exact(Rational.FromInteger(3)));

        // (√2/3)^701 has a denominator of 335 digits; its value is below 1E-99.
        var power = Powers.Power(third, Value.Exact(Rational.FromInteger(701)));

        Assert.True(power.IsDecimal);
        Assert.True(power.Number.IsZero);
    }

    /// <summary>Terms that nearly cancel keep their 13 digits: (√2 − 1)^150 = 3.833956661E-58 (own calculation).</summary>
    [Fact]
    public void NearlyCancellingTermsKeepTheirDigits()
    {
        var two = Powers.SquareRoot(Value.Exact(Rational.FromInteger(2)));
        var difference = Arithmetic.Subtract(two, Value.Exact(Rational.One));

        var power = Powers.Power(difference, Value.Exact(Rational.FromInteger(150)));

        Assert.Equal("3.833956661E-58", Ti30xResult.FormatDecimal(power.Number));
    }

    private static BigInteger Parse(string text) => BigInteger.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

    private static string Text(Value value) => value.Form!.ToRow().ToText();
}
