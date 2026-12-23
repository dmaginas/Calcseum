using static Calcseum.SharpEl531th.Tests.FunctionLimitTests;

namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// REQ-21 and REQ-22 without keys: the data and the formulas. "Mathematics" was calculated with mpmath and rounded to 14
/// digits; converted data are rounded to 14 digits first (own choice: precision). Numbers are written as in
/// <see cref="FunctionLimitTests"/>.
/// </summary>
public class StatisticsDataTests
{
    /// <summary>The data of the calculated table in el531th-behaviour.md, Statistics.</summary>
    private const string TestData = "1 2.5 | 2 4 | 3 7 2 | 5 18";

    /// <summary>REQ-21, mathematics: all values in the order of <see cref="StatisticsValue"/>.</summary>
    [Theory]
    [InlineData(StatisticsMode.Linear,
        "5 2.8 1.4832396974191 1.3266499161422 1.4E1 4.8E1 7.7 6.0786511661717 5.4369108876273 "
        + "3.85E1 4.4425E2 1.425E2 9.6216802823251E-1 -3.3409090909091 3.9431818181818 none")]
    [InlineData(StatisticsMode.Quadratic,
        "5 2.8 1.4832396974191 1.3266499161422 1.4E1 4.8E1 7.7 6.0786511661717 5.4369108876273 "
        + "3.85E1 4.4425E2 1.425E2 none 2.695652173913 -9.8913043478261E-1 8.0978260869565E-1")]
    [InlineData(StatisticsMode.Exponential,
        "5 2.8 1.4832396974191 1.3266499161422 1.4E1 4.8E1 1.8169554298002 7.3860461459879E-1 6.6062805069517E-1 "
        + "9.0847771490009 1.8688782276228E1 2.9816199137927E1 9.9924976347016E-1 1.527593357066 4.9759353644595E-1 none")]
    [InlineData(StatisticsMode.Logarithmic,
        "5 8.9996193406605E-1 5.9895407079425E-1 5.3572080707847E-1 4.4998096703303 5.4846413295236 7.7 6.0786511661717 5.4369108876273 "
        + "3.85E1 4.4425E2 4.7123043187407E1 8.5656971923747E-1 -1.2349047731375E-1 8.6931348773465 none")]
    [InlineData(StatisticsMode.Power,
        "5 8.9996193406605E-1 5.9895407079425E-1 5.3572080707847E-1 4.4998096703303 5.4846413295236 1.8169554298002 7.3860461459879E-1 6.6062805069517E-1 "
        + "9.0847771490009 1.8688782276228E1 9.8883815208156 9.6771342923192E-1 2.1022164079775 1.1933429277676 none")]
    [InlineData(StatisticsMode.Inverse,
        "5 4.7333333333333E-1 3.1304951684997E-1 2.8E-1 2.3666666666667 1.5122222222222 7.7 6.0786511661717 5.4369108876273 "
        + "3.85E1 4.4425E2 1.2766666666667E1 -7.1688117171256E-1 1.4288832199546E1 -1.3920068027211E1 none")]
    public void Values(StatisticsMode mode, string expected)
    {
        var statistics = Create(mode, TestData);
        foreach (var (value, text) in Enum.GetValues<StatisticsValue>().Zip(expected.Split(' ')))
        {
            Assert.Equal(text != "none", Statistics.Has(mode, value));
            if (text != "none")
            {
                Assert.True(Number(text) == statistics.Calculate(value), $"{value}: {statistics.Calculate(value)}");
            }
        }
    }

    /// <summary>REQ-21, mathematics: 4 y' and 10 x'.</summary>
    [Theory]
    [InlineData(StatisticsMode.Linear, "1.2431818181818E1", "3.3832853025937")]
    [InlineData(StatisticsMode.Quadratic, "1.1695652173913E1", "3.6755605083379 -2.4540839982708")]
    [InlineData(StatisticsMode.Exponential, "1.117934270026E1", "3.7759565340468")]
    [InlineData(StatisticsMode.Logarithmic, "1.1927753383606E1", "3.2044437748002")]
    [InlineData(StatisticsMode.Power, "1.099363855324E1", "3.6947426134591")]
    [InlineData(StatisticsMode.Inverse, "1.0808815192744E1", "3.2456546163506")]
    public void Estimates(StatisticsMode mode, string y, string x)
    {
        var statistics = Create(mode, TestData);
        Assert.Equal(Number(y), statistics.EstimateY(Number("4")));
        CheckEstimateX(statistics, "10", x);
    }

    /// <summary>
    /// REQ-21, mathematics: −b and the root cancel each other in all but the last digits, in the first or the second value.
    /// The data are exactly y = 10⁷x + x² and y = −10⁷x + x².
    /// </summary>
    [Theory]
    [InlineData("0 0 | 1 10000001 | -1 -9999999", "1", "9.9999999999999E-8 -1E7")]
    [InlineData("0 0 | 1 10000001 | -1 -9999999", "1E-90", "1E-97 -1E7")]
    [InlineData("0 0 | 1 -9999999 | -1 10000001", "1", "1E7 -9.9999999999999E-8")]
    [InlineData("0 0 | 1 -9999999 | -1 10000001", "-1E-90", "1E7 1E-97")]
    public void ParabolaIsExact(string data, string y, string x) =>
        CheckEstimateX(Create(StatisticsMode.Quadratic, data), y, x);

    /// <summary>REQ-21, mathematics; own choices: two values, limits of x' and y'. "none" is Error 2.</summary>
    [Theory]
    [InlineData(StatisticsMode.Quadratic, "1 0 | 4 3 | -2 3", "0", "1", "1.3333333333333")] // y = (x − 1)² ÷ 3
    [InlineData(StatisticsMode.Quadratic, "1 0 | 4 3 | -2 3", "-1", "none", "1.3333333333333")]
    [InlineData(StatisticsMode.Quadratic, "0 1 | 1 3 | 2 5", "7", "3", "-1")] // c = 0
    [InlineData(StatisticsMode.Quadratic, "0 4 | 1 4 | 2 4", "4", "none", "4")] // b = c = 0
    [InlineData(StatisticsMode.Quadratic, "0 0 | 1 1 | -1 1", "4", "2 -2", "1")] // b = 0
    [InlineData(StatisticsMode.Linear, "1 2 | 2 2", "2", "none", "2")]
    [InlineData(StatisticsMode.Exponential, "1 1 | 2 1", "1", "none", "1")]
    [InlineData(StatisticsMode.Exponential, "1 1 | 2 1", "0", "none", "1")]
    [InlineData(StatisticsMode.Logarithmic, "1 3 | 2 3", "3", "none", "none")]
    [InlineData(StatisticsMode.Power, "1 3 | 2 3", "3", "none", "none")]
    [InlineData(StatisticsMode.Inverse, "1 3 | 2 2", "1", "none", "-1")] // y = 1 + 2 ÷ x, so y = a
    [InlineData(StatisticsMode.Inverse, "1 3 | 2 3", "4", "none", "3")]
    [InlineData(StatisticsMode.Inverse, "1 3 | 2 2", "3", "1", "-1")]
    public void EstimatesAtTheirLimits(StatisticsMode mode, string data, string y, string x, string yAtMinusOne)
    {
        var statistics = Create(mode, data);
        if (x == "none")
        {
            Assert.ThrowsAny<ArithmeticException>(() => statistics.EstimateX(Number(y)));
        }
        else
        {
            CheckEstimateX(statistics, y, x);
        }

        if (yAtMinusOne == "none")
        {
            Assert.ThrowsAny<ArithmeticException>(() => statistics.EstimateY(Number("-1")));
            Assert.ThrowsAny<ArithmeticException>(() => statistics.EstimateY(Number("0")));
        }
        else
        {
            Assert.Equal(Number(yAtMinusOne), statistics.EstimateY(Number("-1")));
        }
    }

    /// <summary>REQ-21, own choice: x' does not take y ≤ 0 in EXP and PWR, y' does not take 0 in INV.</summary>
    [Fact]
    public void EstimatesRejectUnsuitableNumbers()
    {
        foreach (var mode in new[] { StatisticsMode.Exponential, StatisticsMode.Power })
        {
            Assert.ThrowsAny<ArithmeticException>(() => Create(mode, TestData).EstimateX(Number("0")));
            Assert.ThrowsAny<ArithmeticException>(() => Create(mode, TestData).EstimateX(Number("-1")));
        }

        Assert.ThrowsAny<ArithmeticException>(() => Create(StatisticsMode.Inverse, TestData).EstimateY(Number("0")));
    }

    /// <summary>
    /// REQ-21, own choices: missing data and too large in between. The names are the values with a result; all others that
    /// the mode has are Error 2.
    /// </summary>
    [Theory]
    [InlineData(StatisticsMode.SingleVariable, "", "Count SumX SumXSquared")]
    [InlineData(StatisticsMode.SingleVariable, "7", "Count MeanX PopulationDeviationX SumX SumXSquared")]
    [InlineData(StatisticsMode.SingleVariable, "1E60", "Count MeanX SumX")]
    [InlineData(StatisticsMode.SingleVariable, "1 6E99 | 1 6E99", "")]
    [InlineData(StatisticsMode.SingleVariable, "0 6E99 | 0 6E99", "SumX SumXSquared")]
    [InlineData(StatisticsMode.Linear, "", "Count SumX SumXSquared SumY SumYSquared SumXY")]
    [InlineData(StatisticsMode.Linear, "3 1 | 3 2",
        "Count MeanX SampleDeviationX PopulationDeviationX SumX SumXSquared MeanY SampleDeviationY PopulationDeviationY SumY SumYSquared SumXY")]
    [InlineData(StatisticsMode.Linear, "1 2 | 2 2",
        "Count MeanX SampleDeviationX PopulationDeviationX SumX SumXSquared MeanY SampleDeviationY PopulationDeviationY SumY SumYSquared SumXY "
        + "CoefficientA CoefficientB")]
    [InlineData(StatisticsMode.Linear, "1 1E60 | 2 2E60", // Σy² is only a part of sy, σy, and r.
        "Count MeanX SampleDeviationX PopulationDeviationX SumX SumXSquared MeanY SumY SumXY CoefficientA CoefficientB")]
    [InlineData(StatisticsMode.Linear, "1E60 1 | 2E60 2", // Σx²
        "Count MeanX SumX MeanY SampleDeviationY PopulationDeviationY SumY SumYSquared SumXY")]
    [InlineData(StatisticsMode.Linear, "1E49 1E52 | 2E49 2E52", // Σxy is 5E101.
        "Count MeanX SampleDeviationX PopulationDeviationX SumX SumXSquared MeanY SumY")]
    [InlineData(StatisticsMode.Quadratic, "1 1 | 2 2",
        "Count MeanX SampleDeviationX PopulationDeviationX SumX SumXSquared MeanY SampleDeviationY PopulationDeviationY SumY SumYSquared SumXY")]
    [InlineData(StatisticsMode.Quadratic, "1E26 1 | 2E26 2 | 3E26 4", // Σx⁴
        "Count MeanX SampleDeviationX PopulationDeviationX SumX SumXSquared MeanY SampleDeviationY PopulationDeviationY SumY SumYSquared SumXY")]
    public void ValuesWithAResult(StatisticsMode mode, string data, string names)
    {
        var statistics = Create(mode, data);
        foreach (var value in Enum.GetValues<StatisticsValue>().Where(value => Statistics.Has(mode, value)))
        {
            var exception = Record.Exception(() => { statistics.Calculate(value); });
            if (names.Split(' ').Contains(value.ToString()))
            {
                Assert.True(exception is null, $"{value} has no result");
            }
            else
            {
                Assert.True(exception is ArithmeticException, $"{value} has a result");
            }
        }

        if (mode != StatisticsMode.SingleVariable && !names.Contains("CoefficientA"))
        {
            Assert.ThrowsAny<ArithmeticException>(() => statistics.EstimateX(Number("1")));
            Assert.ThrowsAny<ArithmeticException>(() => statistics.EstimateY(Number("1")));
        }
    }

    /// <summary>REQ-22, own choices: unsuitable data, frequency, number of values.</summary>
    [Theory]
    [InlineData(StatisticsMode.SingleVariable, "0 | -1.5 | 5 1 | 5 1E12 | 5 2.9999999999998 | 5 3.0000000000002", "5 0 | 5 -1 | 5 2.5 | 5 2.9999999999997 | 5 3.0000000000003 | 5 1E-99")]
    [InlineData(StatisticsMode.Linear, "0 0 | -1 -2 | 1 2 3", "1 2 0 | 1 2 0.5")]
    [InlineData(StatisticsMode.Quadratic, "0 0 | -1 -2 | 1 2 3", "1 2 0 | 1 2 0.5")]
    [InlineData(StatisticsMode.Exponential, "0 1 | -1 1E-99", "1 0 | 1 -1")]
    [InlineData(StatisticsMode.Logarithmic, "1 0 | 1E-99 -1", "0 1 | -1 1")]
    [InlineData(StatisticsMode.Power, "1 1", "0 1 | -1 1 | 1 0 | 1 -1")]
    [InlineData(StatisticsMode.Inverse, "-1 0 | 1 -1", "0 1")]
    public void UnsuitableData(StatisticsMode mode, string suitable, string unsuitable)
    {
        Create(mode, suitable);
        foreach (var set in unsuitable.Split('|'))
        {
            var statistics = new Statistics(mode);
            Assert.Equal(DataError.Unsuitable, statistics.Enter([.. Read(set)]));
            Assert.Equal(0, statistics.SetCount);
        }
    }

    /// <summary>REQ-22, own choice: frequency; a value that is almost whole counts as whole.</summary>
    [Fact]
    public void AlmostWholeFrequencyBecomesWhole()
    {
        var statistics = Create(StatisticsMode.SingleVariable, "5 2.9999999999998 | 5 3.0000000000002");
        Assert.Equal(Number("6"), statistics.Calculate(StatisticsValue.Count));
    }

    /// <summary>REQ-22, own choice: number of values; one and a frequency in SD, two and a frequency in the other modes.</summary>
    [Theory]
    [InlineData(StatisticsMode.SingleVariable, "", "1 2 3")]
    [InlineData(StatisticsMode.Linear, "1", "1 2 3 4")]
    public void WrongNumberOfValues(StatisticsMode mode, string tooFew, string tooMany)
    {
        var statistics = new Statistics(mode);
        Assert.Equal(DataError.WrongCount, statistics.Enter([.. Read(tooFew)]));
        Assert.Equal(DataError.WrongCount, statistics.Enter([.. Read(tooMany)]));
        Assert.Equal(0, statistics.SetCount);
    }

    /// <summary>REQ-22, M Data Entry: 100 items; own choice: a typed frequency counts, also by a correction.</summary>
    [Fact]
    public void FrequencyByCorrectionCountsAsAnItem()
    {
        var statistics = Create(StatisticsMode.SingleVariable, string.Join('|', Enumerable.Repeat("1", 99)));
        Assert.True(statistics.SelectFirst());
        Assert.Null(statistics.Enter([Number("2"), Number("1")]));
        Assert.True(statistics.SelectPrevious() is false && statistics.SelectNext() && statistics.SelectNext() && statistics.SelectNext());
        Assert.Equal("N2", statistics.Selected?.Name);
        Assert.Equal(DataError.TooMany, statistics.Enter([Number("1")]));
        statistics.EndSelection();
        Assert.Equal(DataError.TooMany, statistics.Repeat());
        Assert.Equal(DataError.TooMany, statistics.Enter([Number("1")]));
        Assert.Equal(99, statistics.SetCount);

        // The frequency that is there already can change.
        Assert.True(statistics.SelectFirst() && statistics.SelectNext());
        Assert.Null(statistics.Enter([Number("5")]));
        Assert.Equal(Number("103"), statistics.Calculate(StatisticsValue.Count));
    }

    /// <summary>
    /// REQ-22, own choices: an error at DATA changes no data, also not by the valid values of a correction; more values than
    /// the set has from the item on are Error 1.
    /// </summary>
    [Fact]
    public void RejectedCorrectionChangesNothing()
    {
        var statistics = Create(StatisticsMode.Power, "1 2 3");
        Assert.True(statistics.SelectFirst());
        Assert.Equal(DataError.Unsuitable, statistics.Enter([Number("5"), Number("0")]));
        Assert.Equal(DataError.Unsuitable, statistics.Enter([Number("5"), Number("6"), Number("0")]));
        Assert.Equal(new DataItem(DataItemKind.X, 1, Number("1")), statistics.Selected);
        Assert.True(statistics.SelectNext());
        Assert.Equal(DataError.WrongCount, statistics.Enter([.. Read("1 2 3")]));
        Assert.Equal(new DataItem(DataItemKind.Y, 1, Number("2")), statistics.Selected);
    }

    private static Statistics Create(StatisticsMode mode, string data)
    {
        var statistics = new Statistics(mode);
        foreach (var set in data.Split('|', StringSplitOptions.RemoveEmptyEntries))
        {
            Assert.Null(statistics.Enter([.. Read(set)]));
        }

        return statistics;
    }

    private static void CheckEstimateX(Statistics statistics, string y, string expected)
    {
        var (first, second) = statistics.EstimateX(Number(y));
        El531thNumber[] values = second is { } other ? [first, other] : [first];
        Assert.Equal(Read(expected), values);
    }
}
