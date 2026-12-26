namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// REQ-18. "M [n]" is an example of the manual, "G p." a page of the guide, and "own choice" a case of the section Own
/// choices for story 3 in el531th-behaviour.md.
/// </summary>
public class FractionTests
{
    /// <summary>Error 3: the parts of a fraction wait only for a parenthesis, and a mixed number is one number.</summary>
    [Fact]
    public void PartsOfAFractionCanWait()
    {
        const string source = "M Error 3; count: own choice";
        var ten = string.Concat(Enumerable.Repeat("1+(", 10));
        Keys.Check(source, ten + "1ab/c2ab/c3=[11r2r3.]");
        Keys.Check(source, ten + "1ab/c(2=[Error 3|]");
        Keys.Check(source, new string('(', 24) + "1ab/c2ab/c3=[1r2r3.]");
        Keys.Check(source, new string('(', 22) + "1ab/c2ab/c(3=[1r2r3.]");
        Keys.Check(source, new string('(', 23) + "1ab/c2ab/c(3=[Error 3|]");
    }

    /// <summary>The search is exact at the limits of the rounding to 14 digits.</summary>
    [Fact]
    public void EachFractionIsFoundAgain()
    {
        // Own choice: the simplest fraction that equals the value, rounded to 14 digits.
        foreach (var (whole, numerator, denominator) in new[]
        {
            (0, 1, 99_999_999), (0, 12_345, 67_891), (9, 1, 999_999), (1, 999_998, 999_999), (99_999, 1, 97), (999, 9_998, 9_999),
            (0, 1, 10), (0, 1, 1_000), (0, 999, 1_000), (0, 99_999, 100_000),
        })
        {
            var fraction = Fraction.Create(((long)whole * denominator) + numerator, denominator);
            Assert.Equal(fraction, Fraction.FindSimplest(fraction.Number));
            Assert.Equal(-fraction, Fraction.FindSimplest(-fraction.Number));
        }
    }

    [Theory]
    [InlineData(9_999_999_999, 1, true)] // Own choice: 10 digits
    [InlineData(10_000_000_000, 1, false)]
    [InlineData(-1, 9_999_999_999, true)]
    [InlineData(-1, 10_000_000_000, false)]
    public void LongFractionIsLost(long numerator, long denominator, bool isKept) =>
        Assert.Equal(isKept, Fraction.Create(numerator, denominator).OrLost() is not null);
}
