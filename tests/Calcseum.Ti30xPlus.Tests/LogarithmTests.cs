using static Calcseum.Ti30xPlus.Tests.Values;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// The mathematics of story 13 (section Own choices of story 13). "Own calculation" are digits of mpmath with 420 digits,
/// calculated outside of the engine and rounded to 13. The arguments of <c>ToBase</c> are the value and the base.
/// </summary>
public class LogarithmTests
{
    /// <summary>Own calculation; each row holds decimal arguments and their digits.</summary>
    [Theory]
    [InlineData("Natural", "1 = 0; 2 = 6.931471805599E-1; 0.5 = -6.931471805599E-1; 5 = 1.609437912434; 10 = 2.302585092994; 1.000000000001 = 9.999999999995E-13; 0.9999999999999 = -1E-13; 1E99 = 2.279559242064E+2; 1E-99 = -2.279559242064E+2; 9.999999999999E99 = 2.302585092994E+2; 7.389056098931 = 2.0")]
    [InlineData("Common", "2 = 3.01029995664E-1; 5 = 6.98970004336E-1; 0.3 = -5.228787452803E-1; 1000 = 3.0; 1.000000000001 = 4.34294481903E-13; 9.999999999999 = 1.0; 1E99 = 9.9E+1; 3E-99 = -9.852287874528E+1")]
    [InlineData("ToBase", "5 2 = 2.321928094887; 10 0.5 = -3.321928094887; 8 4 = 1.5; 2 1.000000000001 = 6.931471805603E+11; 2 0.9999999999999 = -6.931471805599E+12; 1E99 1E-99 = -1.0; 9 0.3 = -1.824978578786; 1.000000000001 2 = 1.442695040888E-12; 7 1E99 = 8.536343838528E-3")]
    [InlineData("PowerOfE", "0 = 1.0; 1 = 2.718281828459; -1 = 3.678794411714E-1; 0.5 = 1.6487212707; 230 = 7.722018499984E+99; 230.2585 = 9.999907006387E+99; -227.9 = 1.05751752765E-99; -228 = 0; -1E99 = 0; 1E-13 = 1.0; -0.5 = 6.065306597126E-1; 1E-99 = 1.0; 2 = 7.389056098931")]
    [InlineData("PowerOfTen", "0.5 = 3.162277660168; -0.5 = 3.162277660168E-1; 99.9 = 7.943282347243E+99; -98.7 = 1.995262314969E-99; -1E99 = 0; 0.30103 = 2.000000019968; 2.5 = 3.162277660168E+2")]
    public void DecimalResultIsRightToThirteenDigits(string function, string table)
    {
        foreach (var row in table.Split("; "))
        {
            var sides = row.Split(" = ");
            var result = Evaluate(function, [.. sides[0].Split(' ').Select(argument => Parse(argument).ToDecimal())]);

            Assert.True(result.IsDecimal, row);
            Assert.True(ParseDecimal(sides[1]) == result.Number, $"{row}, but was {result.Number}");
        }
    }

    /// <summary>Own calculation: exact arguments without a whole logarithm give a decimal result.</summary>
    [Theory]
    [InlineData("Natural", "2", "0.6931471805599")]
    [InlineData("Natural", "√2", "0.34657359028")]
    [InlineData("Natural", "π", "1.144729885849")]
    [InlineData("Common", "√2", "0.150514997832")]
    [InlineData("Common", "π", "0.4971498726941")]
    [InlineData("ToBase", "8 4", "1.5")]
    [InlineData("ToBase", "3 2", "1.584962500721")]
    [InlineData("ToBase", "1000 √2", "19.93156856932")]
    [InlineData("PowerOfE", "1", "2.718281828459")]
    [InlineData("PowerOfE", "√2", "4.113250378783")]
    [InlineData("PowerOfE", "π", "23.14069263278")]
    [InlineData("PowerOfTen", "1/2", "3.162277660168")]
    [InlineData("PowerOfTen", "π", "1385.455731368")] // from the 13 digits of π, as 10 xⁿ
    public void OtherExactArgumentsGiveADecimalResult(string function, string arguments, string expected) =>
        AssertSame(Parse(expected), Evaluate(function, ParseAll(arguments)));

    /// <summary>REQ-09, own choice Exact values: a whole logarithm of exact values is exact, and so are e⁰ and whole powers of 10.</summary>
    [Theory]
    [InlineData("Natural", "1", "0")]
    [InlineData("Common", "1", "0")]
    [InlineData("Common", "100", "2")]
    [InlineData("Common", "1/1000", "-3")]
    [InlineData("ToBase", "8 2", "3")]
    [InlineData("ToBase", "8 1/2", "-3")]
    [InlineData("ToBase", "4/9 2/3", "2")]
    [InlineData("ToBase", "4/9 3/2", "-2")]
    [InlineData("ToBase", "1 7", "0")]
    [InlineData("ToBase", "7 7", "1")]
    [InlineData("ToBase", "8 √2", "6")]
    [InlineData("ToBase", "1/8 √2", "-6")]
    [InlineData("ToBase", "2√2 √2", "3")]
    [InlineData("ToBase", "√2/2 √2", "-1")]
    [InlineData("ToBase", "2π 2π", "1")]
    [InlineData("ToBase", "1 π", "0")]
    [InlineData("PowerOfE", "0", "1")]
    [InlineData("PowerOfTen", "-2", "1/100")]
    [InlineData("PowerOfTen", "3", "1000")]
    [InlineData("PowerOfTen", "0", "1")]
    public void WholeLogarithmIsExact(string function, string arguments, string expected) =>
        AssertSame(Parse(expected), Evaluate(function, ParseAll(arguments)));

    /// <summary>
    /// REQ-09: a value that is not quite a power of its base has no exact logarithm, although all 13 digits are those of a
    /// whole number.
    /// </summary>
    [Fact]
    public void NearlyWholeLogarithmIsNotExact()
    {
        var value = Value.Exact(Rational.PowerOfTen(50) + Rational.One);
        AssertSame(Parse("50."), Logarithms.Common(value));

        // One below 1E100, whose nearest power is outside of the range.
        AssertSame(Parse("100."), Logarithms.Common(Value.Exact(Rational.PowerOfTen(100) - Rational.One)));
    }

    /// <summary>Own choice Digits: a value or a base very near 1 keeps its digits (own calculation).</summary>
    [Fact]
    public void ValueNearOneKeepsItsDigits()
    {
        var two = Parse("2");
        var above = Near(-50, 1);
        var below = Near(-50, -1);
        AssertSame(Parse("1E-50"), Logarithms.Natural(above));
        AssertSame(Parse("-1E-50"), Logarithms.Natural(below));
        AssertSame(Parse("6.931471805599E49"), Logarithms.ToBase(two, above));
        AssertSame(Parse("-6.931471805599E49"), Logarithms.ToBase(two, below));
        AssertSame(Parse("2"), Logarithms.ToBase(Value.Exact(above.Number * above.Number), above));

        // On both sides of the bound between the two ways to calculate.
        AssertSame(Parse("1E-19"), Logarithms.Natural(Near(-19, 1)));
        AssertSame(Parse("-1E-19"), Logarithms.Natural(Near(-19, -1)));
        AssertSame(Parse("1E-20"), Logarithms.Natural(Near(-20, 1)));

        // So near that the logarithm to this base is above the range.
        AssertError(Ti30xError.Overflow, () => Logarithms.ToBase(two, Near(-120, 1)));

        static Value Near(int exponent, int sign) =>
            Value.Exact(Rational.One + (Rational.FromInteger(sign) * Rational.PowerOfTen(exponent)));
    }

    /// <summary>The same for a sum of roots: 1 + (√2 − 1)⁶⁰ (own calculation).</summary>
    [Fact]
    public void SumOfRootsNearOneKeepsItsDigits()
    {
        var small = Powers.Power(Arithmetic.Subtract(Parse("√2"), Parse("1")), Parse("60"));
        var value = Arithmetic.Add(small, Parse("1"));
        Assert.False(value.IsDecimal);

        AssertSame(Parse("1.080087350211E-23"), Logarithms.Natural(value));
        AssertSame(Parse("6.417510402511E22"), Logarithms.ToBase(Parse("2"), value));
    }

    /// <summary>
    /// Own choice, Whole logarithms of roots and π: a base of many roots is not multiplied out, which would take very long;
    /// only its logarithms 1 and -1 are exact. The digits are an own calculation.
    /// </summary>
    [Fact]
    public async Task LongSumOfRootsAsBaseIsFast()
    {
        int[] primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71];
        var sum = Value.Of(Surd.Create(primes.Select(prime => ((System.Numerics.BigInteger)prime, Rational.One))));
        Assert.False(sum.IsDecimal);

        var logarithm = await Task.Run(
            () => Logarithms.ToBase(Value.Exact(Rational.PowerOfTen(99)), sum), TestContext.Current.CancellationToken)
            .WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        AssertSame(Parse("49.03508495253"), logarithm);
        AssertSame(Parse("1"), Logarithms.ToBase(sum, sum));
    }

    /// <summary>REQ-10, p. 63: a value of 0 or less; own choice Base: a base of 0 or less, or of 1.</summary>
    [Theory]
    [InlineData("Natural", "0")]
    [InlineData("Natural", "0.")]
    [InlineData("Natural", "-√2")]
    [InlineData("Common", "-1")]
    [InlineData("Common", "-1E-99")]
    [InlineData("ToBase", "0 2")]
    [InlineData("ToBase", "-π 2")]
    [InlineData("ToBase", "5 1")]
    [InlineData("ToBase", "5 1.")]
    [InlineData("ToBase", "1 1")]
    [InlineData("ToBase", "5 0")]
    [InlineData("ToBase", "5 -2")]
    public void ArgumentOutsideOfTheDomainIsAnError(string function, string arguments) =>
        AssertError(Ti30xError.Domain, () => Evaluate(function, ParseAll(arguments)));

    /// <summary>REQ-10: a power of 1E100 or more.</summary>
    [Theory]
    [InlineData("PowerOfE", "231")]
    [InlineData("PowerOfE", "230.26")]
    [InlineData("PowerOfE", "1E99")]
    [InlineData("PowerOfTen", "100")]
    [InlineData("PowerOfTen", "100.")]
    [InlineData("PowerOfTen", "1E99")]
    public void LargePowerOverflows(string function, string exponent) =>
        AssertError(Ti30xError.Overflow, () => Evaluate(function, Parse(exponent)));

    private static Value[] ParseAll(string arguments) => [.. arguments.Split(' ').Select(Parse)];

    private static Value Evaluate(string function, params Value[] arguments) => function switch
    {
        "Natural" => Logarithms.Natural(arguments[0]),
        "Common" => Logarithms.Common(arguments[0]),
        "ToBase" => Logarithms.ToBase(arguments[0], arguments[1]),
        "PowerOfE" => Logarithms.PowerOfE(arguments[0]),
        "PowerOfTen" => Logarithms.PowerOfTen(arguments[0]),
        _ => throw new ArgumentOutOfRangeException(nameof(function)),
    };
}
