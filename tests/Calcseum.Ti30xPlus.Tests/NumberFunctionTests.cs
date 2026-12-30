using System.Numerics;
using static Calcseum.Ti30xPlus.Tests.Values;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// The mathematics of story 14 (sections Menus MATH and NUM and Own choices of story 14). The digits are own calculations
/// outside of the engine.
/// </summary>
public class NumberFunctionTests
{
    /// <summary>REQ-09: an exact value stays exact, and a decimal one makes the result decimal.</summary>
    [Theory]
    [InlineData("lcm(", "12 18", "36")]
    [InlineData("lcm(", "0 5", "0")]
    [InlineData("lcm(", "4. 6", "12.")]
    [InlineData("gcd(", "18 33", "3")]
    [InlineData("gcd(", "0 0", "0")]
    [InlineData("gcd(", "18 33.", "3.")]
    [InlineData("abs(", "-3/4", "3/4")]
    [InlineData("abs(", "-√5", "√5")]
    [InlineData("abs(", "-π", "π")]
    [InlineData("abs(", "-0.5", "0.5")]
    [InlineData("abs(", "0", "0")]
    [InlineData("iPart(", "-7/2", "-3")]
    [InlineData("iPart(", "-5.6", "-5.")]
    [InlineData("iPart(", "-√5", "-2")]
    [InlineData("iPart(", "100π", "314")]
    [InlineData("fPart(", "-7/2", "-1/2")]
    [InlineData("fPart(", "-5.6", "-0.6")]
    [InlineData("fPart(", "4", "0")]
    [InlineData("fPart(", "π", "0.1415926535898")]
    [InlineData("int(", "-7/2", "-4")]
    [InlineData("int(", "-4", "-4")]
    [InlineData("int(", "-5.6", "-6.")]
    [InlineData("int(", "-√5", "-3")]
    [InlineData("int(", "-π", "-4")]
    [InlineData("min(", "1/2 0.7", "0.5")]
    [InlineData("min(", "√2 √3", "√2")]
    [InlineData("max(", "√2 π", "π")]
    [InlineData("max(", "355/113 π", "355/113")]
    [InlineData("max(", "-1/2 -1/3", "-1/3")]
    [InlineData("mod(", "17 12", "5")]
    [InlineData("mod(", "-17 12", "7")]
    [InlineData("mod(", "17 -12", "-7")]
    [InlineData("mod(", "-17 -12", "-5")]
    [InlineData("mod(", "24 -12", "0")]
    [InlineData("mod(", "7/2 1", "1/2")]
    [InlineData("mod(", "5.5 0.1", "0.")]
    [InlineData("mod(", "5π/2 π", "π/2")]
    [InlineData("mod(", "-5√2 3√2", "√2")]
    [InlineData("mod(", "π √2", "0.3131655288436")]
    [InlineData("mod(", "100π 7", "6.159265358979")]
    [InlineData("round(", "2/3 2", "0.67")]
    [InlineData("round(", "-2.5 0", "-3.")]
    [InlineData("round(", "2.4999 0", "2.")]
    [InlineData("round(", "√2 9", "1.414213562")]
    [InlineData("round(", "-0.04 1", "0.")]
    public void FunctionHasItsValue(string function, string arguments, string expected) =>
        AssertSame(Parse(expected), Calculate(function, arguments));

    /// <summary>Two values that share their first 13 digits still differ: roots are compared with all their digits.</summary>
    [Fact]
    public void RootsAreComparedWithAllTheirDigits()
    {
        // (1E15+1)√2 and √2·1E15 + 1 have the same 13 digits.
        var tenPower = Rational.PowerOfTen(15);
        var left = Value.Of(Surd.Create([(2, tenPower + Rational.One)]));
        var right = Value.Of(Surd.Create([(2, tenPower), (1, Rational.One)]));
        Assert.Equal(left.Number, right.Number);

        Assert.Equal(right, NumberFunctions.Minimum(left, right));
        Assert.Equal(left, NumberFunctions.Maximum(right, left));

        // √(1E30 + 1) − 1E15 is a little above 0, so its int is 0 and that of its negative −1.
        var tiny = Value.Of(Surd.Create([(BigInteger.Pow(10, 30) + 1, Rational.One), (1, -tenPower)]));
        Assert.Equal(Rational.Zero, NumberFunctions.Floor(tiny).Number);
        Assert.Equal(-Rational.One, NumberFunctions.Floor(Arithmetic.Negate(tiny)).Number);
        Assert.Equal(Rational.Zero, NumberFunctions.WholePart(Arithmetic.Negate(tiny)).Number);
    }

    /// <summary>The parts of large multiples keep their digits (own calculation).</summary>
    [Fact]
    public void LargeIrrationalValuesKeepTheirParts()
    {
        AssertSame(Value.Decimal(ParseDecimal("0.264338327950288419")), NumberFunctions.FractionalPart(Value.OfPi(Rational.PowerOfTen(20))));
        var root = Value.Of(Surd.Create([(2, Rational.PowerOfTen(30))]));
        AssertSame(Value.Decimal(ParseDecimal("0.698078569671875376")), NumberFunctions.Modulo(root, Parse("0.7")));
    }

    [Theory]
    [InlineData("lcm(", "2.5 2", Ti30xError.Domain)]
    [InlineData("lcm(", "1/2 2", Ti30xError.Domain)]
    [InlineData("lcm(", "2 -2", Ti30xError.Domain)]
    [InlineData("gcd(", "-6 9", Ti30xError.Domain)]
    [InlineData("gcd(", "√2 9", Ti30xError.Domain)]
    [InlineData("round(", "1 10", Ti30xError.Domain)]
    [InlineData("round(", "1 -1", Ti30xError.Domain)]
    [InlineData("round(", "1 0.5", Ti30xError.Domain)]
    [InlineData("round(", "1 π", Ti30xError.Domain)]
    [InlineData("mod(", "5 0", Ti30xError.DivisionByZero)]
    [InlineData("mod(", "√2 0", Ti30xError.DivisionByZero)]
    [InlineData("mod(", "π 0.0", Ti30xError.DivisionByZero)]
    public void ValueOutsideOfTheDomainIsAnError(string function, string arguments, Ti30xError error) =>
        AssertError(error, () => Calculate(function, arguments));

    /// <summary>The factors multiply to the number, and none of them has a divisor.</summary>
    [Fact]
    public void PrimeFactorsMultiplyToTheNumber()
    {
        foreach (var number in Enumerable.Range(1, 2_000).Select(small => (long)small).Append(9_999_999_999).Append(9_999_999_967).Append(99_991L * 99_991))
        {
            var factors = NumberFunctions.PrimeFactors(Value.Exact(Rational.FromInteger(number)));

            Assert.Equal(number, factors.Aggregate(1L, (product, factor) => product * (long)BigInteger.Pow(factor.Prime, factor.Count)));
            Assert.All(factors, factor => Assert.DoesNotContain(
                Enumerable.Range(2, 100_000).TakeWhile(divisor => (long)divisor * divisor <= factor.Prime), divisor => factor.Prime % divisor == 0));
            Assert.Equal(factors.OrderBy(factor => factor.Prime), factors);
        }
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-6")]
    [InlineData("5/2")]
    [InlineData("√2")]
    [InlineData("10000000000")]
    public void OnlyWholeNumbersOfTenDigitsHavePrimeFactors(string value) =>
        AssertError(Ti30xError.Domain, () => NumberFunctions.PrimeFactors(Parse(value)));

    /// <summary>
    /// Own choice, Terms: a decimal total is rounded only once. 0.1 + 0.2 + … in steps of 13 digits would lose the last
    /// digits of 1E12 + 0.04 a hundred times.
    /// </summary>
    [Fact]
    public void DecimalTotalIsRoundedOnce()
    {
        var total = Sum(1, 101, number => number == 1 ? Parse("1E12") : Parse("0.04"));
        AssertSame(Parse("1.000000000004E12"), total);
    }

    /// <summary>Own choice, Terms: more than 50 different roots make a total decimal; up to 50 it stays exact.</summary>
    [Fact]
    public void ManyRootsMakeASumDecimal()
    {
        int[] squarefree = [.. Enumerable.Range(2, 200).Where(number => !new[] { 4, 9, 25, 49, 121, 169 }.Any(square => number % square == 0))];
        Value Root(int place) => Value.Of(Surd.Create([(squarefree[place - 1], Rational.One)]));

        Assert.False(Sum(1, 50, Root).IsDecimal);
        Assert.True(Sum(1, 51, Root).IsDecimal);
    }

    /// <summary>Roots that cancel leave an exact rational, and π beside a rational is decimal, as with +.</summary>
    [Fact]
    public void TermsFollowTheRulesOfPlus()
    {
        AssertSame(Parse("0"), Sum(1, 2, number => Parse(number == 1 ? "√2" : "-√2")));
        AssertSame(Parse("6π"), Sum(1, 3, number => Value.OfPi(Rational.FromInteger(number))));
        AssertSame(Parse("4.14159265359"), Sum(1, 2, number => Parse(number == 1 ? "π" : "1")));
        AssertSame(Parse("2"), Series.Evaluate(true, Parse("1"), Parse("2"), _ => { }, _ => Parse("√2")));
    }

    /// <summary>The range holds at each step: 1E60 × 1E60 is an overflow, although × 1E-60 follows.</summary>
    [Fact]
    public void EachStepHasTheRange() => AssertError(
        Ti30xError.Overflow, () => Series.Evaluate(true, Parse("1"), Parse("3"), _ => { }, number => Parse(number.Number < Rational.FromInteger(3) ? "1E60" : "1E-60")));

    /// <summary>
    /// Own choice, Long sums: the terms of an inner loop take the place of the outer term, and those of loops beside each
    /// other are added.
    /// </summary>
    [Fact]
    public void TermsOfNestedLoopsAreMultiplied()
    {
        var nested = new TermCount();
        nested.Take(100, null);
        for (var i = 0; i < 100; i++)
        {
            nested.Take(100, new TermCount.Term());
        }

        AssertError(Ti30xError.Break, () => nested.Take(1, null));

        var term = new TermCount.Term();
        var beside = new TermCount();
        beside.Take(1, null);
        beside.Take(5_000, term);
        beside.Take(5_000, term);
        AssertError(Ti30xError.Break, () => beside.Take(1, term));
        AssertError(Ti30xError.Break, () => new TermCount().Take(BigInteger.Pow(10, 90), null));
    }

    /// <summary>
    /// REQ-10, own choices Terms with much work, Many roots, and Exact values of story 15: no entry blocks the app. The limit is generous, because the
    /// tests run beside each other: alone, each entry takes at most about 2 seconds.
    /// </summary>
    [Theory]
    [InlineData("( math 5 1 ▶ 50 ▶ 2nd √ x ▶ ▶ ▶ ) xⁿ 1000 enter <Error; ; Overflow; >")]
    [InlineData("( math 5 1 ▶ 80 ▶ 2nd √ x ▶ ▶ ▶ ) x² x² x² enter [(Σ_{1}^{80}(√{x}))²²²|2.87940918E21]")]
    [InlineData("math 5 1 ▶ 2 ▶ ( math 5 1 ▶ 50 ▶ 2nd √ x ▶ ▶ ▶ ) xⁿ 1000 enter <Error; ; Overflow; >")]
    [InlineData("( ( 1 + 2nd √ 2 ▶ ) ( 1 + 2nd √ 3 ▶ ) ( 1 + 2nd √ 5 ▶ ) ( 1 + 2nd √ 7 ▶ ) ( 1 + 2nd √ 11 ▶ ) ÷ 400 ) xⁿ 1000 enter [((1+√{2})(1+√{3})(1+√{5})(1+√{7})(1+√{11})/400)^{1000}|1.423779451E-76]")]
    [InlineData("math 5 1 ▶ 10000 ▶ 2nd √ x ▶ ▶ + 2nd √ x + 1 enter [Σ_{1}^{10000}(√{x}+√{x+1})|1333531.923]")]
    [InlineData("1 EE 10 prb prb 5 EE 9 enter <Error; ; Overflow; >")]
    [InlineData("1 EE 99 prb prb prb 1 EE 98 enter <Error; ; Overflow; >")]
    [InlineData("math 5 1 ▶ 10000 ▶ 336 prb prb 168 ÷ 1 EE 99 enter [Σ_{1}^{10000}(336 nCr 168/1E99)|60887.17586]")]
    [InlineData("math 5 1 ▶ 10000 ▶ 0", "+ 336 prb prb 168 − 336 prb prb 168", 12, "enter <Error; ; Break; >")]
    [InlineData("math 5 1 ▶ 10000 ▶ 0", "× 69 prb", 40, "enter <Error; ; Break; >")]
    [InlineData("math 5 1 ▶ 10000 ▶ x", "2nd %", 150, "enter <Error; ; Break; >")]
    [InlineData("mode ▼ ▼ ▼ ▼ ▼ ▶ enter clear math 5 x", "n/d x", 100, "2nd , x 2nd , 1 2nd , 10000 ) enter <Error; ; Break; >")]
    public async Task HeavyEntriesEnd(string start, string repeated = "", int times = 0, string end = "")
    {
        var steps = $"{start} {string.Concat(Enumerable.Repeat($"{repeated} ", times))}{end}".Trim();
        var entry = Task.Run(() => Keys.Check("Heavy entry", steps), TestContext.Current.CancellationToken);
        await entry.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
    }

    private static Value Sum(int lower, int upper, Func<int, Value> term) => Series.Evaluate(
        false, Value.Exact(Rational.FromInteger(lower)), Value.Exact(Rational.FromInteger(upper)), _ => { }, number => term((int)number.Number.Numerator));

    private static Value Calculate(string function, string arguments) =>
        new Symbol(function).Function!.Value.Calculate([.. arguments.Split(' ').Select(Parse)], AngleUnit.Degree);
}
