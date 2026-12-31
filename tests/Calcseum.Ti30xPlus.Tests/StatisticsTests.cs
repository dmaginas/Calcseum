namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-15: the statistics without keys, the digits of their values, and the setup screen and StatVars in dots (sections
/// Statistics, Digits of the values in StatVars, Measures of the setup screen, and Own choices of story 16 of
/// ti30x-behaviour.md). Values that no picture shows are an own calculation with 60 digits.
/// </summary>
public class StatisticsTests
{
    /// <summary>p. 33, 34: every value with its 13 digits.</summary>
    [Fact]
    public void TwoVariablesHaveTheirValuesInOrder() => AssertValues(
        Statistics.OfTwo(Numbers("33 49 65 79"), Numbers("5.3 14.45 20.21 38.45")),
        "n=4; x̄=56.5; Sx=19.89137166378; σx=17.22643317695; ȳ=19.6025; Sy=13.98459956524; σy=12.11101848525; Σx=226; Σx²=13956; "
        + "Σy=78.41; Σy²=2123.7391; Σxy=5234.15; a=0.6773251895535; b=-18.66637320977; r²=0.9281621369968; r=0.9634117172823; "
        + "x′(; y′(; minX=33; maxX=79; minY=5.3; maxY=38.45");

    /// <summary>p. 37 with its decimal weights; own choices Order in 1-Var, S, and Quartiles.</summary>
    [Fact]
    public void OneVariableHasItsValuesInOrder() => AssertValues(
        Statistics.OfOne(Numbers("12 13 10 11"), Numbers("1 0.5 1 0.5")),
        "n=3; x̄=11.33333333333; Sx=Error; σx=1.105541596785; Σx=34; Σx²=389; minX=10; Q1=10; Med=11.5; Q3=12; maxX=13");

    /// <summary>A falling line has a negative r, which is exactly −1 for points on the line (p. 34).</summary>
    [Fact]
    public void FallingLineHasANegativeCorrelation()
    {
        var statistics = Statistics.OfTwo(Numbers("45 55"), Numbers("30 25"));
        Assert.Equal("-0.5", Shown(statistics, "a"));
        Assert.Equal("52.5", Shown(statistics, "b"));
        Assert.Equal("1", Shown(statistics, "r²"));
        Assert.Equal("-1", Shown(statistics, "r"));
    }

    /// <summary>
    /// Own choice Quartiles: with whole frequencies the median itself belongs to neither half; with decimal ones the
    /// frequencies are counted up to n/4, n/2, and 3n/4. A large frequency is not written out.
    /// </summary>
    [Theory]
    [InlineData("5 1 4 2 3", "1 1 1 1 1", "1.5", "3", "4.5")]
    [InlineData("1 2 3 4", "1 1 1 1", "1.5", "2.5", "3.5")]
    [InlineData("1 2", "1 1", "1", "1.5", "2")]
    [InlineData("1 2 3", "1 1 1", "1", "2", "3")]
    [InlineData("7", "1", "7", "7", "7")]
    [InlineData("7 9", "1 0", "7", "7", "7")]
    [InlineData("1 2 3", "2 1 4", "1", "3", "3")]
    [InlineData("1 2", "1000000000 1000000000", "1", "1.5", "2")]
    [InlineData("3 1 2", "1000000000 1 1000000000", "2", "2", "3")]
    [InlineData("1 2 3 4", "0.5 0.5 0.5 0.5", "1.5", "2.5", "3.5")]
    [InlineData("1 2 3", "0.5 5 0.5", "2", "2", "2")]
    public void QuartilesCountTheFrequencies(string x, string frequencies, string first, string median, string third)
    {
        var statistics = Statistics.OfOne(Numbers(x), Numbers(frequencies));
        Assert.Equal((first, median, third), (Shown(statistics, "Q1"), Shown(statistics, "Med"), Shown(statistics, "Q3")));
    }

    /// <summary>Own choice Frequencies: 0 leaves an element out, also for min and max.</summary>
    [Fact]
    public void FrequencyOfZeroLeavesTheElementOut()
    {
        var statistics = Statistics.OfTwo(Numbers("1 2 100"), Numbers("3 5 -100"), Numbers("1 1 0"));
        AssertValues(statistics, string.Join("; ", Statistics.OfTwo(Numbers("1 2"), Numbers("3 5")).Values.Select(Shown)));
        Assert.Equal("2", Shown(statistics, "maxX"));
    }

    /// <summary>p. 62 to 65; own choice Frequencies: the order of the errors.</summary>
    [Theory]
    [InlineData("", "", null, Ti30xError.Statistics)]
    [InlineData("", "1", null, Ti30xError.DimensionMismatch)]
    [InlineData("1 2", "1 2 3", null, Ti30xError.DimensionMismatch)]
    [InlineData("1 2", "1 2", "-1", Ti30xError.DimensionMismatch)]
    [InlineData("1 2", "1 2", "0 -1", Ti30xError.Frequency)]
    [InlineData("1 2", "1 2", "0 0", Ti30xError.Statistics)]
    [InlineData("1E60 2E60", "1 2", null, Ti30xError.Overflow)]
    [InlineData("1E-60 2E-60", "1E40 2E40", null, Ti30xError.Overflow)]
    public void ListsThatCannotBeCalculatedGiveTheirError(string x, string y, string? frequencies, Ti30xError error) => Values.AssertError(
        error, () => Statistics.OfTwo(Numbers(x), Numbers(y), frequencies is null ? null : Numbers(frequencies)));

    /// <summary>x′( and y′( after p. 36 and 38, and their errors (own choice Regression without a line).</summary>
    [Fact]
    public void EstimatesUseTheLine()
    {
        var braking = Statistics.OfTwo(Numbers("33 49 65 79"), Numbers("5.3 14.45 20.21 38.45"));
        Assert.Equal(Values.ParseDecimal("18.58651221567"), Statistics.Estimate(braking, Statistics.EstimateY, Values.Parse("55")).Number);
        Assert.Equal(Values.ParseDecimal("57.08686729230"), Statistics.Estimate(braking, Statistics.EstimateX, Values.Parse("20")).Number);

        var level = Statistics.OfTwo(Numbers("1 2"), Numbers("3 3"));
        Values.AssertError(Ti30xError.DivisionByZero, () => Statistics.Estimate(level, Statistics.EstimateX, Values.Parse("1")));
        var upright = Statistics.OfTwo(Numbers("3 3"), Numbers("1 2"));
        Values.AssertError(Ti30xError.Statistics, () => Statistics.Estimate(upright, Statistics.EstimateX, Values.Parse("1")));
        Values.AssertError(Ti30xError.Statistics, () => Statistics.Estimate(upright, Statistics.EstimateY, Values.Parse("1")));
        var one = Statistics.OfOne(Numbers("1 2"));
        Values.AssertError(Ti30xError.NothingCalculated, () => Statistics.Estimate(one, Statistics.EstimateY, Values.Parse("1")));
        Values.AssertError(Ti30xError.NothingCalculated, () => Statistics.Estimate(null, Statistics.EstimateY, Values.Parse("1")));
        Values.AssertError(Ti30xError.NothingCalculated, () => Statistics.ValueOf(one, Statistics.MeanY));
    }

    /// <summary>
    /// The first two rows p. 37 and 38, the third one p. 40; the others own choice Shown values. The places are those behind
    /// the equals sign.
    /// </summary>
    [Theory]
    [InlineData("11.33333333333", false, "NORMAL", 12, "11.333333333")]
    [InlineData("-18.66637320977", false, "NORMAL", 12, "-18.66637320")]
    [InlineData("1.581138830084", true, "NORMAL", 11, "1.58113883")]
    [InlineData("0.9999999999999", false, "NORMAL", 12, "0.9999999999")]
    [InlineData("0", false, "NORMAL", 9, "0")]
    [InlineData("12345678.5", false, "NORMAL", 9, "12345678")]
    [InlineData("1234567890", false, "NORMAL", 12, "1234567890")]
    [InlineData("1234567890", false, "NORMAL", 9, "1.23456E9")]
    [InlineData("-123456789.5", false, "NORMAL", 9, "-1.2345E8")]
    [InlineData("12345678901.23", false, "NORMAL", 12, "1.2345678E10")]
    [InlineData("0.00001234567890123", false, "NORMAL", 12, "0.0000123456")]
    [InlineData("0.00000001234567", false, "NORMAL", 9, "1.2345E-8")]
    [InlineData("0.0000000001234567", false, "NORMAL", 12, "1.234567E-10")]
    [InlineData("-1.234567E-99", false, "NORMAL", 9, "-1.23E-99")]
    [InlineData("5E99", false, "NORMAL", 9, "5E99")]
    [InlineData("1234567.891234", true, "NORMAL", 11, "1234567.891")]
    [InlineData("-18.66637320977", false, "NORMAL 2", 12, "-18.67")]
    [InlineData("0.001", false, "NORMAL 2", 9, "0.00")]
    [InlineData("1234567890", false, "NORMAL 2", 9, "1.23E9")]
    [InlineData("0.00000000123", false, "NORMAL 9", 9, "1.2300E-9")]
    [InlineData("19.89137166378", true, "SCI", 11, "1.9891371E1")]
    [InlineData("-123456.789", false, "ENG", 9, "-123.45E3")]
    public void ValueIsCutAtTheEndOfTheLine(string number, bool isDeviation, string format, int places, string shown)
    {
        var parts = format.Split(' ');
        var notation = parts[0] switch { "SCI" => Notation.Scientific, "ENG" => Notation.Engineering, _ => Notation.Normal };
        var text = StatFormat.Of(
            new StatValue("n", Values.ParseDecimal(number), isDeviation), new NumberFormat(notation, parts.Length > 1 ? int.Parse(parts[1]) : null), places);
        Assert.Equal(shown, text.Replace('⁻', '-').Replace('ᴇ', 'E'));
        Assert.True(text.Length <= places);
    }

    /// <summary>
    /// Measures of the setup screen, with the rows of the display counted below its status line: the rows, the labels, the
    /// set items inverted, CALC, and ↑ (p. 35 to 38). Own choice: a line under the chosen item.
    /// </summary>
    /// <param name="sets">The first inverted column of each row.</param>
    /// <param name="line">The first column of the line in the last row, or -1.</param>
    [Theory]
    [InlineData("2nd data 2 ▼ ▼", "1-VAR STATS", new[] { 72, 63 }, true, -1)]
    [InlineData("2nd data 3 ▼ ▼ ▼", "2-VAR STATS", new[] { 72, 96, 63 }, true, -1)]
    [InlineData("2nd data 2 ▼ ▶ ▶ enter", "1-VAR STATS", new[] { 72, 120 }, true, -1)]
    [InlineData("2nd data 2 ▼ ▶ ▶ ▶", "1-VAR STATS", new[] { 72, 63 }, false, 144)]
    public void SetupScreenHasItsPlaces(string keys, string title, int[] sets, bool isOnCalc, int line)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, keys);

        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawText(expected, title, 0, 0);
        Invert(expected, 0, 0, 88);
        DrawText(expected, "↑", 184, 0);
        var hasTwo = title[0] == '2';
        for (var i = 0; i < sets.Length; i++)
        {
            var top = 13 * (i + 1);
            var isFrequency = i == sets.Length - 1;
            if (hasTwo && !isFrequency)
            {
                DrawText(expected, i == 0 ? "x" : "y", 10, top);
            }

            DrawText(expected, isFrequency ? "FREQ:" : "DATA:", 20, top);
            if (isFrequency)
            {
                DrawText(expected, "ONE", 64, top);
            }

            for (var list = 0; list < 3; list++)
            {
                DrawText(expected, $"L{list + 1}", (isFrequency ? 96 : 72) + (24 * list), top);
            }

            Invert(expected, sets[i], top, sets[i] == 63 ? 25 : 16);
        }

        DrawText(expected, "CALC", 160, 52);
        if (isOnCalc)
        {
            Invert(expected, 160, 52, 32);
        }

        for (var x = line; line >= 0 && x < line + 16; x++)
        {
            expected[(13 * sets.Length) + 11, x] = true;
        }

        Assert.Equal(Draw(expected), Draw(calculator.Screen.Dots));
        Assert.Null(calculator.Screen.Cursor);
        Assert.False(calculator.Screen.ListMarks);
    }

    /// <summary>Own choice Setup screen: the chosen item shows its line also where it is set.</summary>
    [Fact]
    public void ChosenPlaceIsVisibleInASetItem()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "2nd data 2");
        Assert.DoesNotContain(true, Enumerable.Range(72, 16).Select(x => calculator.Screen.Dots[13 + 10, x]));
        Assert.All(Enumerable.Range(72, 16), x => Assert.True(calculator.Screen.Dots[13 + 11, x]));
    }

    /// <summary>x with a bar takes one place in StatVars and in an entry (p. 35), so 11.333333333 ends at the right edge (p. 37).</summary>
    [Fact]
    public void MeanTakesOnePlace()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data 12 ▼ 13 ▼ 10 ▼ 11 ▼ ▶ 1 ▼ .5 ▼ 1 ▼ .5 enter 2nd data 2 ▼ ▶ ▶ enter enter");
        var expected = new Picture(Ti30xScreen.Width, Ti30xScreen.Height);
        DotFont.Large.DrawText(expected, $"2:{DotFont.MeanInOnePlace}=11.333333333", 0, Ti30xScreen.LineHeight * 2);
        Assert.Equal(Draw(expected.Dots).Split('\n')[32..48], Draw(calculator.Screen.Dots).Split('\n')[32..48]);

        Keys.Press(calculator, "2");
        Assert.Equal(12, calculator.Screen.Cursor!.Left);
    }

    /// <summary>INV-3: each calculator keeps its own statistics.</summary>
    [Fact]
    public void CalculatorsKeepTheirOwnStatistics()
    {
        var first = Keys.Check("G p. 35", "data 7 enter 2nd data 2 ▼ ▼ enter 1 enter [n|1]");
        Keys.Check("G p. 62", "2nd data 1 <Error; Calculate; 1-Var,2-Var Stat; or a regression.>");
        Keys.Check(first, "G p. 36", "2nd data 1 1 enter [n|1]");
    }

    private static void AssertValues(Statistics statistics, string expected) =>
        Assert.Equal(expected, string.Join("; ", statistics.Values.Select(Shown)));

    internal static string Shown(StatValue value) => value.IsFunction
        ? value.Name
        : $"{value.Name}={(value.Number is { } number ? Ti30xResult.FormatFixed(Ti30xNumber.FromRational(number)) : "Error")}";

    private static string Shown(Statistics statistics, string name) =>
        Shown(statistics.Values.Single(value => value.Name == name))[(name.Length + 1)..];

    internal static List<Rational> Numbers(string text) =>
        [.. text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Values.ParseDecimal)];

    internal static void Invert(bool[,] dots, int left, int top, int width)
    {
        for (var y = top; y < top + 12; y++)
        {
            for (var x = left; x < left + width; x++)
            {
                dots[y, x] ^= true;
            }
        }
    }

    /// <summary>Characters of 5 × 7 dots, one column and two rows inside their places of 8 × 12.</summary>
    internal static void DrawText(bool[,] dots, string text, int left, int top)
    {
        for (var i = 0; i < text.Length; i++)
        {
            for (var row = 0; row < DotFont.GlyphRows; row++)
            {
                for (var column = 0; column < DotFont.GlyphColumns; column++)
                {
                    dots[top + 2 + row, left + (8 * i) + 1 + column] |= DotFont.IsSet(text[i], column, row);
                }
            }
        }
    }

    internal static string Draw(bool[,] dots) => string.Join('\n', Enumerable.Range(0, dots.GetLength(0))
        .Select(row => string.Concat(Enumerable.Range(0, dots.GetLength(1)).Select(column => dots[row, column] ? '#' : '.'))));
}
