using static Calcseum.Ti30xPlus.Tests.PageDots;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-17: the pages of DISTR in dots, and what the shared file cannot check (sections Distributions, Measures of the
/// distributions, and Own choices of story 19 of ti30x-behaviour.md). The rows here are 8 below those of the display, which
/// has the status line.
/// </summary>
public class DistributionPageTests
{
    private const string Open = "2nd data ▶ ";

    /// <summary>The rows of the table Values with several values of x: here all 13 digits of each element.</summary>
    [Theory]
    [InlineData(false, 1, "4.230370987868E-5 0.004854350708579 0.07099487911296")]
    [InlineData(true, 1, "4.734497069203E-5 0.006465875352035 0.1275212461472")]
    [InlineData(false, 2, "0.0625 0.25 0.375 0.25 0.0625")]
    [InlineData(true, 2, "0.0625 0.3125 0.6875 0.9375 1")]
    public void ListsHaveAllDigits(bool isCumulative, int range, string expected)
    {
        // ALL has 4 trials with 0.5, LIST 20 trials with 0.6.
        var setup = new DistributionSetup(isCumulative ? DistributionKind.BinomialCdf : DistributionKind.BinomialPdf);
        for (var i = 0; i < range; i++)
        {
            setup.MoveRight();
        }

        setup.MoveDown();
        setup.Field!.Text = RowOf(range == 2 ? "4" : "2 0");
        setup.MoveDown();
        setup.Field!.Text = RowOf(range == 2 ? ". 5" : ". 6");
        Ti30xResult[] source = [.. new[] { 3, 6, 9 }.Select(x => Evaluate(RowOf($"{x}")))];

        var values = setup.Calculate([source, [], []], Evaluate);

        Assert.Equal(expected.Split(' ').Select(Values.ParseDecimal), values.Select(value => value.Answer.Number));
        Assert.All(values, value => Assert.True(value.Answer.IsDecimal));
        Assert.Equal(1, setup.TargetList);
    }

    /// <summary>Measures: the first page, with LIST inverted at the columns 79 to 110.</summary>
    [Fact]
    public void RangePageStandsAsMeasured()
    {
        var expected = Dots();
        Title(expected, "Binomialpdf", 84);
        Narrow(expected, "x:", 0, 13);
        Narrow(expected, "SINGLE", 23, 13);
        Narrow(expected, "LIST", 79, 13);
        Narrow(expected, "ALL", 119, 13);
        Invert(expected, 79, 13, 32, 12);
        Narrow(expected, "↓", 184, 52);
        AssertDots(expected, $"{Open}4 ▶");
    }

    /// <summary>Measures: the fields begin at the column 0, and the text follows the equals sign.</summary>
    [Fact]
    public void FieldsStandAsMeasured()
    {
        var expected = Dots();
        Title(expected, "Binomialpdf LIST", 124);
        Narrow(expected, "TRIALS=n=20", 0, 13);

        // As in the edit line, a point in a field takes a whole place, with its dots in the middle.
        Narrow(expected, "p(SUCCESS)=0", 0, 26);
        Narrow(expected, ".", 97, 26);
        Narrow(expected, "6", 104, 26);
        Narrow(expected, "↓", 184, 52);
        var screen = AssertDots(expected, $"{Open}4 ▶ enter 20 ▼ 0.6");
        Assert.Equal((112, 26), (screen.Cursor!.Left, screen.Cursor.Top));
    }

    /// <summary>Measures: xLIST at the column 17, SAVE TO at 1, the lists at 70, 94, and 118, and CALC at 160 to 191.</summary>
    [Fact]
    public void ListsStandAsMeasured()
    {
        var expected = Dots();
        Title(expected, "Binomialpdf LIST", 124);
        Narrow(expected, "xLIST:", 17, 13);
        Lists(expected, 13, 0);
        Narrow(expected, "SAVE TO:", 1, 26);
        Lists(expected, 26, 1);
        Narrow(expected, "CALC", 160, 52);
        Invert(expected, 160, 52, 32, 12);
        AssertDots(expected, $"{Open}4 ▶ enter 20 ▼ 0.6 enter ▼ ▼");
    }

    /// <summary>Own choices Pages and Moving: with ALL, SAVE TO stands alone; a line shows the chosen place.</summary>
    [Fact]
    public void ChosenListHasALine()
    {
        var expected = Dots();
        Title(expected, "Binomialcdf ALL", 116);
        Narrow(expected, "SAVE TO:", 1, 13);
        Lists(expected, 13, 1);
        Underline(expected, 118, 24, 16);
        Narrow(expected, "CALC", 160, 52);
        AssertDots(expected, $"{Open}5 ▶ ▶ ▼ ▼ ▼ ▶");
    }

    /// <summary>Own choice Pages: three fields, and no ↓ on a last page; the untouched field has its cursor at the start.</summary>
    [Fact]
    public void PageOfANormalFunctionStandsInTheSamePlaces()
    {
        var expected = Dots();
        Title(expected, "Normalpdf", 70);
        Narrow(expected, "x=", 0, 13);
        Narrow(expected, "mu=0", 0, 26);
        Narrow(expected, "sigma=1", 0, 39);
        Narrow(expected, "CALC", 160, 52);
        var screen = AssertDots(expected, $"{Open}1");
        Assert.Equal((16, 13), (screen.Cursor!.Left, screen.Cursor.Top));
        Assert.False(screen.ListMarks);
    }

    /// <summary>Own choice Fields: a long text is cut off with ▸ before the column 184, and scrolls while it is chosen.</summary>
    [Fact]
    public void LongFieldScrollsOrIsCutOff()
    {
        var expected = Dots();
        Title(expected, "Binomialpdf SINGLE", 140);
        Narrow(expected, "TRIALS=n=", 0, 13);
        Narrow(expected, "p(SUCCESS)=23456789012", 0, 26);
        Narrow(expected, "↓", 184, 52);
        var screen = AssertDots(expected, $"{Open}4 ▼ ▼ 123456789012");
        Assert.Equal((176, 26), (screen.Cursor!.Left, screen.Cursor.Top));

        expected = Dots();
        Title(expected, "Binomialpdf SINGLE", 140);
        Narrow(expected, "TRIALS=n=", 0, 13);
        Narrow(expected, "p(SUCCESS)=12345678901▸", 0, 26);
        Narrow(expected, "↓", 184, 52);
        AssertDots(expected, $"{Open}4 ▼ ▼ 1234567890123 ▲");
    }

    /// <summary>Own choice One value: as SUM LIST after CALC, with all 13 digits.</summary>
    [Theory]
    [InlineData("1 1 ▼ ▼ ▼", "Normalpdf", 70, "0.2419707245191", 48)]
    [InlineData("4 ▼ 20 ▼ .6 ▼ 3 ▼", "Binomialpdf SINGLE", 140, "4.230370987868ᴇ⁻5", 48)]
    [InlineData("2 ▼ ▼ 10 ▼ ▼", "Normalcdf", 70, "7.619853024161ᴇ⁻24", 48)]
    [InlineData("3 .1 ▼ ▼ 1 EE (−) 20 ▼", "invNormal", 69, "⁻1.281551565545ᴇ⁻20", 44)]
    public void ValueHasAllDigits(string keys, string title, int width, string value, int left)
    {
        var expected = Dots();
        Title(expected, title, width);
        Narrow(expected, "VALUE=", 0, 13);
        Narrow(expected, value, left, 13);
        Store(expected);
        Invert(expected, 52, 26, 16, 12);

        // The line under the chosen item, with a free row above it.
        for (var x = 52; x < 68; x++)
        {
            expected[36, x] = false;
            expected[37, x] = true;
        }

        Narrow(expected, "DONE", 160, 52);
        AssertDots(expected, $"{Open}{keys} enter");
    }

    /// <summary>INV-3: each calculator has its own pages, and a reset from a field drops them.</summary>
    [Fact]
    public void CalculatorsHaveTheirOwnPages()
    {
        Keys.Check("Own choice: Opening", $"{Open}6 ▶ enter 5 <Poissonpdf LIST ↑; ›mu=5 ↓>");
        Keys.Check("Own choice: Opening", $"{Open}6 <Poissonpdf ↑; x: ›[SINGLE] LIST ↓> enter <Poissonpdf SINGLE ↑; ›mu=1 ↓>");
        Keys.Check("Own choice: Fields", $"1 + {Open}1 5 2nd 0 2 clear <>");
    }

    /// <summary>The messages of p. 62 to 65 need &gt; of our own font.</summary>
    [Fact]
    public void GreaterSignIsDrawn() => Assert.True(DotFont.CanDraw('>'));

    /// <summary>In a title, i has 7 dots, l 6, and every other character 8, also a blank.</summary>
    private static void Title(bool[,] dots, string title, int width)
    {
        var left = 0;
        foreach (var character in title)
        {
            Narrow(dots, $"{character}", left, 0);
            left += character switch { 'i' => 7, 'l' => 6, _ => 8 };
        }

        Assert.Equal(width, left);
        Invert(dots, 0, 0, width, 12);
        Narrow(dots, "↑", 184, 0);
    }

    private static void Lists(bool[,] dots, int top, int set)
    {
        for (var list = 0; list < 3; list++)
        {
            Narrow(dots, $"L{list + 1}", 70 + (24 * list), top);
        }

        Invert(dots, 70 + (24 * set), top, 16, 12);
    }

    private static Row RowOf(string text) => new(text.Split(' ').Select(part => new Symbol(part)));

    private static Ti30xResult Evaluate(Row field)
    {
        var zero = Value.Exact(Rational.Zero);
        return Evaluator.Evaluate(field, zero, _ => zero, AngleUnit.Degree, new RandomSequence(0)).Result;
    }
}
