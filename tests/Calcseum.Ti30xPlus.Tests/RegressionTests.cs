using static Calcseum.Ti30xPlus.Tests.StatisticsTests;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-15: the nine regressions without keys, their estimates and errors, and the dots of their setup screen (sections
/// Regressions, Digits of the regressions, Measures of the regression setup screen, and Own choices of story 17 of
/// ti30x-behaviour.md). Values that no picture shows are an own calculation in the steps of this document.
/// </summary>
public class RegressionTests
{
    private const string Growth = "0 1 2 3 4";
    private const string GrowthY = "10 14 23 35 48";
    private const string Rising = "1 2 3 4 5";
    private const string RisingY = "2 5 9 15 22";

    /// <summary>The values of each equation before n; ExpReg of p. 40, the exact fits p. 31, the others an own calculation.</summary>
    [Theory]
    [InlineData("ExpReg", Growth, GrowthY, null, "a=9.875259892315; b=1.499830732542; r²=0.9948028114493; r=0.9973980205762")]
    [InlineData("ExpReg", Growth, GrowthY, "2 1 1 1 3", "a=9.966570062063; b=1.488081675176; r²=0.9970432139491; r=0.998520512533")]
    [InlineData("ExpReg", "0 1 2", "8 5 2", null, "a=8.617738760125; b=0.5000000000002; r²=0.9666076686914; r=-0.983162076512")]
    [InlineData("expReg", Growth, GrowthY, null, "a=9.875259892315; b=0.405352256769; r²=0.9948028114493; r=0.9973980205762")]
    [InlineData("LnReg", Rising, RisingY, null, "a=-0.54740957914; b=11.64222329568; r²=0.8513436222083; r=0.9226828394461")]
    [InlineData("PwrReg", Rising, RisingY, null, "a=1.894415293099; b=1.483940132776; r²=0.995604007059; r=0.9977995826112")]
    [InlineData("QuadraticReg", Rising, RisingY, null, "a=0.7142857142857; b=0.7142857142857; c=0.6; R²=0.9997778271495")]
    [InlineData("QuadraticReg", "1 2 3 4", "2 5 9 15", "1 2 1 3", "a=0.7359550561798; b=0.623595505618; c=0.7078651685393; R²=0.999640859884")]
    [InlineData("QuadraticReg", "0 1 2", "1 3 9", null, "a=2; b=0; c=1; R²=1")]
    [InlineData("CubicReg", Growth, "1 2 9 30 60", null, "a=0.25; b=3.642857142857; c=-3.821428571429; d=1.185714285714; R²=0.9990362902306")]
    [InlineData("CubicReg", "0 1 2 3", "1 2 9 28", null, "a=1; b=0; c=0; d=1; R²=1")]
    [InlineData("RecipReg", "1 2 4", "6 3 2", null, "a=5.428571428571; b=0.5; r²=0.9917582417582; r=0.9958705948858")]
    [InlineData("PropReg", "1 2 3", "2 4 7", null, "a=2.214285714286")]
    [InlineData("PropReg", "2 2", "3 5", null, "a=2")]
    [InlineData("PropReg", "2", "6", null, "a=3")]
    [InlineData("LinReg", "33 49 65 79", "5.3 14.45 20.21 38.45", null, "a=0.6773251895535; b=-18.66637320977; r²=0.9281621369968; r=0.9634117172823")]
    [InlineData("LinReg", "1 2 3", "5 5 5", null, "a=0; b=5; r²=Error; r=Error")]
    [InlineData("RecipReg", "1 2 3", "5 5 5", null, "a=0; b=5; r²=Error; r=Error")]
    [InlineData("QuadraticReg", "1 2 3", "5 5 5", null, "a=0; b=0; c=5; R²=Error")]
    [InlineData("CubicReg", "1 2 3 4", "5 5 5 5", null, "a=0; b=0; c=0; d=5; R²=Error")]
    [InlineData("LnReg", "1 2 3", "5 5 5", null, "a=5; b=0; r²=Error; r=Error")]
    [InlineData("PwrReg", "1 2 3", "5 5 5", null, "a=5; b=0; r²=Error; r=Error")]
    [InlineData("ExpReg", "1 2 3", "5 5 5", null, "a=5; b=1; r²=Error; r=Error")]
    [InlineData("expReg", "1 2 3", "5 5 5", null, "a=5; b=0; r²=Error; r=Error")]
    public void RegressionHasItsValuesBeforeThoseOfTwoVariables(string name, string x, string y, string? frequencies, string expected)
    {
        var values = Calculate(name, x, y, frequencies).Values.Select(Shown).ToList();
        var first = expected.Split("; ");
        Assert.Equal(first, values.Take(first.Length));

        // Behind them follow the values of 2-Var without a, b, r², and r; the curves have no x′( (own choice Order).
        var others = Statistics.OfTwo(Numbers(x), Numbers(y), frequencies is null ? null : Numbers(frequencies)).Values
            .Where(value => value.Name is not ("a" or "b" or "r²" or "r"))
            .Where(value => value.Name != Statistics.EstimateX || name is not ("QuadraticReg" or "CubicReg"));
        Assert.Equal(others.Select(Shown), values.Skip(first.Length));
    }

    /// <summary>The digits that a result shows; own calculation, and own choice y′( and x′(.</summary>
    [Theory]
    [InlineData("ExpReg", Growth, GrowthY, "y", "5", "74.94795299")]
    [InlineData("ExpReg", Growth, GrowthY, "x", "48", "3.900726728")]
    [InlineData("expReg", Growth, GrowthY, "y", "5", "74.94795299")]
    [InlineData("expReg", Growth, GrowthY, "x", "48", "3.900726728")]
    [InlineData("LnReg", Rising, RisingY, "y", "6", "20.31265425")]
    [InlineData("LnReg", Rising, RisingY, "x", "10", "2.474310572")]
    [InlineData("PwrReg", Rising, RisingY, "y", "6", "27.05235394")]
    [InlineData("PwrReg", Rising, RisingY, "x", "10", "3.068288541")]
    [InlineData("PwrReg", Rising, RisingY, "y", "0", "0")]
    [InlineData("PwrReg", Rising, RisingY, "x", "0", "0")]
    [InlineData("QuadraticReg", Rising, RisingY, "y", "6", "30.6")]
    [InlineData("CubicReg", "0 1 2 3", "1 2 9 28", "y", "4", "65")]
    [InlineData("RecipReg", "1 2", "3 2", "y", "4", "1.5")]
    [InlineData("RecipReg", "1 2", "3 2", "x", "1.5", "4")]
    [InlineData("PropReg", "2 2", "3 5", "y", "7", "14")]
    [InlineData("PropReg", "2 2", "3 5", "x", "7", "3.5")]
    [InlineData("LinReg", "1 2", "5 8", "y", "10", "32")]
    [InlineData("LinReg", "1 2", "5 8", "x", "32", "10")]
    [InlineData("ExpReg", "1 2 3", "5 5 5", "y", "7", "5")]
    // Own choice Range of the estimates: the power is below 1E-99.
    [InlineData("PwrReg", "1E30 1E40", "1 1E-20", "y", "1E51", "0")]
    public void EstimateFollowsTheEquation(string name, string x, string y, string estimate, string argument, string expected) =>
        Assert.Equal(expected, Ti30xResult.FormatDecimal(Estimate(name, x, y, estimate, argument).Number));

    /// <summary>Own choice x′( after PwrReg: a negative x only where a negative x has such a power.</summary>
    [Fact]
    public void NegativeBaseOfAPowerNeedsAnOddExponent()
    {
        var power = Regression.All.Single(regression => regression.Title == "ax^b");
        Assert.Equal(Numbers("-2")[0], Ti30xNumber.FromRational(power.EstimateX(Numbers("5 3"), Numbers("-40")[0])).ToRational());
        Values.AssertError(Ti30xError.Domain, () => power.EstimateX(Numbers("5 2"), Numbers("-40")[0]));
        Values.AssertError(Ti30xError.Domain, () => power.EstimateX(Numbers("5 1.5"), Numbers("-40")[0]));
    }

    /// <summary>Own choice y′( and x′(: the errors of an estimate.</summary>
    [Theory]
    [InlineData("RecipReg", "1 2 4", "6 3 2", "y", "0", Ti30xError.DivisionByZero)]
    [InlineData("RecipReg", "1 2 4", "6 3 2", "x", "0.5", Ti30xError.DivisionByZero)]
    [InlineData("RecipReg", "1 2", "5 5", "x", "4", Ti30xError.DivisionByZero)]
    [InlineData("LnReg", Rising, RisingY, "y", "0", Ti30xError.Domain)]
    [InlineData("LnReg", "1 2", "5 5", "x", "5", Ti30xError.DivisionByZero)]
    [InlineData("LnReg", Rising, RisingY, "x", "10000", Ti30xError.Overflow)]
    [InlineData("LinReg", "1 2", "5 5", "x", "1", Ti30xError.DivisionByZero)]
    [InlineData("PropReg", "1 2", "0 0", "x", "1", Ti30xError.DivisionByZero)]
    [InlineData("PwrReg", "1 2", "5 5", "x", "4", Ti30xError.DivisionByZero)]
    [InlineData("PwrReg", Rising, RisingY, "x", "-1", Ti30xError.Domain)]
    [InlineData("PwrReg", "1 2 4", "8 4 1", "x", "0", Ti30xError.DivisionByZero)]
    [InlineData("ExpReg", Growth, GrowthY, "x", "-1", Ti30xError.Domain)]
    // Own choice Range of the estimates: the power is above the range, although a is 0.
    [InlineData("ExpReg", "2000 2001 2002 2003 2004", GrowthY, "y", "2002", Ti30xError.Overflow)]
    [InlineData("ExpReg", "1 2", "5 5", "x", "4", Ti30xError.DivisionByZero)]
    [InlineData("expReg", Growth, GrowthY, "x", "0", Ti30xError.Domain)]
    [InlineData("expReg", "1 2", "5 5", "x", "4", Ti30xError.DivisionByZero)]
    [InlineData("QuadraticReg", Rising, RisingY, "x", "9", Ti30xError.NothingCalculated)]
    [InlineData("CubicReg", Growth, GrowthY, "x", "9", Ti30xError.NothingCalculated)]
    public void EstimateWithoutAValueGivesItsError(string name, string x, string y, string estimate, string argument, Ti30xError error) =>
        Values.AssertError(error, () => Estimate(name, x, y, estimate, argument));

    /// <summary>p. 31, 62 to 65; own choices Not enough points, Values without a logarithm, and Order of the errors.</summary>
    [Theory]
    [InlineData("LinReg", "3 3", "1 2", null, Ti30xError.Statistics)]
    [InlineData("RecipReg", "3 3", "1 2", null, Ti30xError.Statistics)]
    [InlineData("LnReg", "3 3", "1 2", null, Ti30xError.Statistics)]
    [InlineData("PwrReg", "3 3", "1 2", null, Ti30xError.Statistics)]
    [InlineData("ExpReg", "3 3", "5 5", null, Ti30xError.Statistics)]
    [InlineData("expReg", "3", "1", null, Ti30xError.Statistics)]
    [InlineData("QuadraticReg", "1 2 1 2 1", "1 2 3 4 5", null, Ti30xError.Statistics)]
    [InlineData("QuadraticReg", "1 2 3", "1 2 4", "1 1 0", Ti30xError.Statistics)]
    [InlineData("CubicReg", "1 2 3 2 1", "1 2 3 4 5", null, Ti30xError.Statistics)]
    [InlineData("PropReg", "0 0", "1 2", null, Ti30xError.Statistics)]
    [InlineData("LnReg", "0 1 2", "1 2 3", null, Ti30xError.Domain)]
    [InlineData("PwrReg", "0 1 2", "1 2 3", null, Ti30xError.Domain)]
    [InlineData("RecipReg", "0 1 2", "1 2 3", null, Ti30xError.DivisionByZero)]
    [InlineData("PwrReg", "1 2 3", "-1 2 3", null, Ti30xError.Domain)]
    [InlineData("ExpReg", "1 2 3", "-1 2 3", null, Ti30xError.Domain)]
    [InlineData("expReg", "1 2 3", "-1 2 3", null, Ti30xError.Domain)]
    [InlineData("LnReg", "0 0", "1 2", null, Ti30xError.Domain)]
    [InlineData("RecipReg", "0 0", "1 2", null, Ti30xError.DivisionByZero)]
    [InlineData("LnReg", "0 1", "1 2 3", null, Ti30xError.DimensionMismatch)]
    [InlineData("LnReg", "0 1", "1 2", "1 -1", Ti30xError.Frequency)]
    [InlineData("LnReg", "0 1", "1 2", "0 0", Ti30xError.Statistics)]
    [InlineData("LinReg", "", "", null, Ti30xError.Statistics)]
    [InlineData("LinReg", "1E-60 2E-60", "1E40 2E40", null, Ti30xError.Overflow)]
    [InlineData("LnReg", "1000000000000 1000000000001", "1 2", null, Ti30xError.Statistics)]
    public void PointsWithoutARegressionGiveTheirError(string name, string x, string y, string? frequencies, Ti30xError error) =>
        Values.AssertError(error, () => Calculate(name, x, y, frequencies));

    /// <summary>Own choice Values without a logarithm: an element with the frequency 0 does not count.</summary>
    [Theory]
    [InlineData("LnReg", "0 1 2 4", "3 1 2 5")]
    [InlineData("PwrReg", "0 1 2 4", "-1 1 2 5")]
    [InlineData("RecipReg", "0 1 2 4", "3 1 2 5")]
    [InlineData("ExpReg", "9 1 2 4", "-1 1 2 5")]
    [InlineData("expReg", "9 1 2 4", "-1 1 2 5")]
    public void FrequencyOfZeroLeavesTheElementOutOfARegression(string name, string x, string y) => Assert.Equal(
        Calculate(name, "1 2 4", "1 2 5").Values.Select(Shown), Calculate(name, x, y, "0 1 1 1").Values.Select(Shown));

    /// <summary>Own choice Precision: points on a curve, whose steps would give more than 1, have at most r² = 1.</summary>
    [Fact]
    public void CorrelationIsAtMostOne()
    {
        for (var factor = 2; factor < 40; factor++)
        {
            var y = string.Join(' ', Enumerable.Range(1, 4).Select(x => factor * x * x));
            var values = Calculate("PwrReg", "1 2 3 4", y).Values;
            Assert.All(values.Where(value => value.Name is "r²" or "r"), value => Assert.True(value.Number <= Rational.One));
        }
    }

    /// <summary>
    /// Measures of the regression setup screen, with the rows of the display counted below its status line (p. 39, 40), and
    /// the equation of each item (own choice Equations below).
    /// </summary>
    /// <param name="equationColumn">The first inverted column of RegEQ→, and how many follow.</param>
    [Theory]
    [InlineData("4", "", "y=ax+b", 71, 17, false)]
    [InlineData("5", "▼ ▼ ▼ ▼", "y=ax", 71, 17, true)]
    [InlineData("6", "▼ ▼ ▼ ▼", "y=a/x+b", 71, 17, true)]
    [InlineData("7", "▼ ▼ ▼ ▼", "y=ax²+bx+c", 71, 17, true)]
    [InlineData("8", "▼ ▼ ▼ ▼", "y=ax³+bx²+cx+d", 71, 17, true)]
    [InlineData("9", "▼ ▼ ▼ ▼", "y=a+blnx", 71, 17, true)]
    [InlineData("▲ ▲ ▲ enter", "▼ ▼ ▼ ▼", "y=ax^b", 71, 17, true)]
    [InlineData("▲ ▲ enter", "▼ ▼ ▼ ▶ enter", "y=ab^x", 96, 29, true)]
    [InlineData("▲ enter", "▼ ▼ ▼ ▶ ▶ enter", "y=ae^(bx)", 134, 29, true)]
    public void RegressionSetupHasItsPlaces(string item, string keys, string equation, int equationColumn, int width, bool isOnCalc)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"2nd data {item} {keys}");

        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawText(expected, "↑", 184, 0);
        DrawText(expected, "x", 10, 0);
        DrawText(expected, "y", 10, 13);
        DrawText(expected, "DATA:", 20, 0);
        DrawText(expected, "DATA:", 20, 13);
        DrawText(expected, "FREQ:", 20, 26);
        DrawText(expected, "ONE", 64, 26);
        for (var list = 0; list < 3; list++)
        {
            DrawText(expected, $"L{list + 1}", 72 + (24 * list), 0);
            DrawText(expected, $"L{list + 1}", 72 + (24 * list), 13);
            DrawText(expected, $"L{list + 1}", 96 + (24 * list), 26);
        }

        DrawText(expected, "RegEQ→", 2, 39);
        DrawText(expected, ":", 52, 39);
        DrawText(expected, "NO", 72, 39);
        DrawText(expected, "f(x)", 96, 39);
        DrawText(expected, "g(x)", 134, 39);
        DrawText(expected, equation, 2, 52);
        DrawText(expected, "CALC", 160, 52);
        Invert(expected, 72, 0, 16);
        Invert(expected, 96, 13, 16);
        Invert(expected, 63, 26, 25);
        Invert(expected, equationColumn, 39, width);
        if (isOnCalc)
        {
            Invert(expected, 160, 52, 32);
        }
        else
        {
            // The line of the chosen place in the set L1 of xDATA, with its free row.
            for (var x = 72; x < 88; x++)
            {
                (expected[10, x], expected[11, x]) = (false, true);
            }
        }

        Assert.Equal(Draw(expected), Draw(calculator.Screen.Dots));
    }

    private static Statistics Calculate(string name, string x, string y, string? frequencies = null) => Statistics.OfRegression(
        Regression.All.Single(regression => regression.Label.Split(' ')[0] == name), Numbers(x), Numbers(y),
        frequencies is null ? null : Numbers(frequencies));

    private static Value Estimate(string name, string x, string y, string estimate, string argument) =>
        Statistics.Estimate(Calculate(name, x, y), $"{estimate}′(", Values.Parse(argument));
}
