using System.Numerics;
using static Calcseum.Ti30xPlus.Tests.Values;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// The mathematics of story 15 (sections Probability, Random numbers, and Own choices of story 15). The numbers are own
/// calculations outside of the engine, unless they name a page.
/// </summary>
public class ProbabilityTests
{
    /// <summary>REQ-09: exact values give exact results, and a decimal one makes the result decimal.</summary>
    [Theory]
    [InlineData("!", "0", "1")]
    [InlineData("!", "4", "24")]
    [InlineData("!", "4.", "24.")]
    [InlineData("!", "13", "6227020800")]
    [InlineData("nCr", "52 5", "2598960")]
    [InlineData("nCr", "52. 5", "2598960.")]
    [InlineData("nCr", "5 2.", "10.")]
    [InlineData("nCr", "52 47", "2598960")]
    [InlineData("nCr", "5 0", "1")]
    [InlineData("nCr", "0 0", "1")]
    [InlineData("nCr", "3 5", "0")]
    [InlineData("nCr", "3. 5", "0.")]
    [InlineData("nCr", "10000000000 9999999999", "10000000000")]
    [InlineData("nPr", "8 3", "336")]
    [InlineData("nPr", "8 0", "1")]
    [InlineData("nPr", "3 5", "0")]
    [InlineData("nPr", "8 3.", "336.")]
    public void FunctionHasItsValue(string function, string arguments, string expected) =>
        AssertSame(Parse(expected), Calculate(function, arguments));

    [Theory]
    [InlineData("!", "70", Ti30xError.Domain)]
    [InlineData("!", "5/2", Ti30xError.Domain)]
    [InlineData("!", "-3", Ti30xError.Domain)]
    [InlineData("!", "1E99", Ti30xError.Domain)]
    [InlineData("!", "√2", Ti30xError.Domain)]
    [InlineData("!", "π", Ti30xError.Domain)]
    [InlineData("nCr", "5.5 2", Ti30xError.Domain)]
    [InlineData("nCr", "-5 2", Ti30xError.Domain)]
    [InlineData("nCr", "2 5/2", Ti30xError.Domain)]
    [InlineData("nPr", "5 -1", Ti30xError.Domain)]
    [InlineData("nCr", "337 168", Ti30xError.Overflow)]
    [InlineData("nCr", "337 169", Ti30xError.Overflow)]
    [InlineData("nCr", "1E99 5E98", Ti30xError.Overflow)]
    [InlineData("nPr", "70 70", Ti30xError.Overflow)]
    [InlineData("nPr", "1E99 1E98", Ti30xError.Overflow)]
    [InlineData("randint", "1.5 3", Ti30xError.Domain)]
    [InlineData("randint", "1 π", Ti30xError.Domain)]
    [InlineData("randint", "5 3", Ti30xError.Domain)]
    public void ValueOutsideOfTheDomainOrTheRangeIsAnError(string function, string arguments, Ti30xError error) =>
        AssertError(error, () => Calculate(function, arguments));

    /// <summary>Each number of Pascal's triangle is the sum of the two above it, and nPr is nCr × r!.</summary>
    [Fact]
    public void CombinationsFormPascalsTriangle()
    {
        BigInteger[] above = [1];
        for (var n = 1; n <= 69; n++)
        {
            BigInteger[] line = [1, .. above.Zip(above.Skip(1), (left, right) => left + right), 1];
            for (var r = 0; r <= n; r++)
            {
                var (all, chosen) = (Value.Exact(Rational.FromInteger(n)), Value.Exact(Rational.FromInteger(r)));
                var combinations = Probability.Combinations(all, chosen);
                Assert.Equal(line[r], combinations.Number.Numerator);
                Assert.Equal(Arithmetic.Multiply(combinations, Probability.Factorial(chosen)), Probability.Permutations(all, chosen));
            }

            above = line;
        }
    }

    /// <summary>REQ-09, section Random numbers: the states after 5; the first one gives 0.000093165 (p. 43).</summary>
    [Fact]
    public void SequenceHasItsStates()
    {
        var sequence = new RandomSequence(5);

        Assert.Equal(200_070, sequence.Next());
        Assert.Equal(1_563_150_291, sequence.Next());
        Assert.Equal(289_488_136, sequence.Next());
    }

    /// <summary>Own choice, Start: a start counts modulo 2147483563, and 12345 stands in for 0.</summary>
    [Fact]
    public void StartCountsModulo()
    {
        Assert.Equal(new RandomSequence(5).Next(), new RandomSequence(2_147_483_568).Next());
        Assert.Equal(new RandomSequence(12_345).Next(), new RandomSequence(0).Next());
        Assert.Equal(new RandomSequence(12_345).Next(), new RandomSequence(2_147_483_563).Next());
        Assert.InRange(new RandomSequence(BigInteger.Pow(10, 99)).Next(), 1, RandomSequence.Modulus - 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => new RandomSequence(-1));

        var sequence = new RandomSequence(7);
        sequence.Next();
        sequence.Restart(5);
        Assert.Equal(200_070, sequence.Next());
    }

    /// <summary>REQ-09: 10000 numbers from a further start: all between 0 and 1, and randint(1,6) gives each of 1 to 6 about as often.</summary>
    [Fact]
    public void RandomNumbersStayInTheirRange()
    {
        var sequence = new RandomSequence(2_026);
        for (var i = 0; i < 10_000; i++)
        {
            var number = Probability.Random(sequence);
            Assert.True(number.IsDecimal && number.Number > Rational.Zero && number.Number < Rational.One, $"{number}");
        }

        var counts = Enumerable.Range(0, 10_000).CountBy(_ => (int)Probability.RandomInteger(Parse("1"), Parse("6"), sequence).Number.Numerator).ToDictionary();
        Assert.Equal([1, 2, 3, 4, 5, 6], counts.Keys.Order());
        Assert.All(counts.Values, count => Assert.InRange(count, 1_500, 1_850));
    }

    /// <summary>The bounds of randint: the smallest state gives A, the largest one B, and a decimal bound a decimal number.</summary>
    [Fact]
    public void RandomIntegerReachesItsBounds()
    {
        // The start before a state s is s times the inverse of 40014.
        var inverse = BigInteger.ModPow(40_014, RandomSequence.Modulus - 2, RandomSequence.Modulus);
        AssertSame(Parse("-3"), Probability.RandomInteger(Parse("-3"), Parse("3"), new RandomSequence(inverse)));
        AssertSame(Parse("3"), Probability.RandomInteger(Parse("-3"), Parse("3"), new RandomSequence(RandomSequence.Modulus - inverse)));
        AssertSame(Parse("4."), Probability.RandomInteger(Parse("4."), Parse("4"), new RandomSequence(5)));
    }

    /// <summary>INV-3: without a start, each engine gives the same numbers, and two engines do not disturb each other.</summary>
    [Fact]
    public void EachCalculatorHasItsOwnSequence()
    {
        var (first, second, third) = (new Ti30xCalculator(), new Ti30xCalculator(), new Ti30xCalculator(5));
        Keys.Check(first, "Own choice: Start", "2nd random 1 enter [rand|0.230024033]");
        Keys.Check(second, "Own choice: Start", "2nd random 1 enter [rand|0.230024033]");
        Keys.Check(third, "G p. 43", "2nd random 1 enter [rand|0.000093165]");
    }

    private static Value Calculate(string function, string arguments)
    {
        Value[] values = [.. arguments.Split(' ').Select(Parse)];
        return function switch
        {
            "!" => Probability.Factorial(values[0]),
            "nCr" => Probability.Combinations(values[0], values[1]),
            "nPr" => Probability.Permutations(values[0], values[1]),
            _ => Probability.RandomInteger(values[0], values[1], new RandomSequence(5)),
        };
    }
}
