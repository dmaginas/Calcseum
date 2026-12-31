using static Calcseum.Ti30xPlus.Tests.PageDots;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-18: the pages of the functions, TABLE SETUP, and the table in dots (section Measures of the function table and Own
/// choices of story 4 of ti30x-behaviour.md). The rows here are 8 below those of the display, which has the status line.
/// </summary>
public class FunctionTablePageTests
{
    private const string Parabola = "table 1 x ( 36 − x )";

    /// <summary>The name takes the first five of the 16 places; ↑ begins in row 9 of the display, ↓ ends in row 70.</summary>
    [Fact]
    public void FunctionStandsAsMeasured()
    {
        var expected = Dots();
        Large(expected, "f(x)=x(36-x)", 0, 0);
        Arrows(expected);
        var screen = AssertDots(expected, Parabola);
        Assert.Equal((144, 0), (screen.Cursor!.Left, screen.Cursor.Top));
        Assert.True(screen.Dots[9 - Ti30xScreen.StatusHeight, 187]);
        Assert.True(screen.Dots[70 - Ti30xScreen.StatusHeight, 187]);
    }

    /// <summary>p. 40: nine characters of a long text, then ▸ at the column 168; the place under ↑ stays empty.</summary>
    [Fact]
    public void LongTextIsCutOff()
    {
        var expected = Dots();
        Large(expected, "f(x)=9.8752598▸", 0, 0);
        Arrows(expected);
        var screen = AssertDots(expected, "table 1 9.875259892315 × 1.5 2nd quit table 1");
        Assert.Equal((60, 0), (screen.Cursor!.Left, screen.Cursor.Top));
    }

    /// <summary>Own choice Pages of the functions: the line moves with the cursor, which stays before ▸.</summary>
    [Fact]
    public void LongTextMovesWithTheCursor()
    {
        // 11 digits: at the end, the cursor takes the last of the 15 places and no ▸ follows.
        var expected = Dots();
        Large(expected, "x)=12345678901", 0, 0);
        Arrows(expected);
        var screen = AssertDots(expected, "table 1 12345678901");
        Assert.Equal(168, screen.Cursor!.Left);

        // Two places back, the text ends at the right, without a free place for the cursor.
        expected = Dots();
        Large(expected, "(x)=12345678901", 0, 0);
        Arrows(expected);
        Assert.Equal(156, AssertDots(expected, "table 1 12345678901 ◀ ◀").Cursor!.Left);

        // From the start, the cursor goes up to the place before ▸, and then the line moves.
        expected = Dots();
        Large(expected, "f(x)=123456789▸", 0, 0);
        Arrows(expected);
        const string longText = "table 1 123456789012345 2nd ◀ ▶ ▶ ▶ ▶ ▶ ▶ ▶ ▶";
        Assert.Equal(156, AssertDots(expected, longText).Cursor!.Left);
        expected = Dots();
        Large(expected, "(x)=1234567890▸", 0, 0);
        Arrows(expected);
        Assert.Equal(156, AssertDots(expected, $"{longText} ▶").Cursor!.Left);
    }

    /// <summary>Own choice Pages of the functions: a text that is higher than the screen moves up to the cursor.</summary>
    [Fact]
    public void HighTextMovesWithTheCursor()
    {
        const string high = "table 1 n/d 1 ▼ n/d 1 ▼ n/d 1 ▼ n/d 1 ▼ 5";
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, high);
        var cursor = calculator.Screen.Cursor!;
        Assert.InRange(cursor.Top + cursor.Pattern.GetLength(0), 1, Ti30xScreen.Height);
        Assert.True(cursor.Top >= 0);
    }

    /// <summary>
    /// The title inverted at the columns 0 to 88, Auto at 0 to 34 and x = ? at 65 to 98, the rows at 21, 34, and 47 of the
    /// display, CALC at 160 to 191.
    /// </summary>
    [Fact]
    public void SetupStandsAsMeasured()
    {
        const string keys = "table 1 x enter enter 15 ▼ 3 ▼ ▼";
        var expected = Setup("15", "3");
        Invert(expected, 0, 39, 35, 12);
        Invert(expected, 160, 52, 32, 12);
        AssertDots(expected, keys);

        expected = Setup("15", "3");
        Invert(expected, 65, 39, 34, 12);
        Invert(expected, 160, 52, 32, 12);
        AssertDots(expected, $"{keys} ▲ ▶ enter");

        // Own choice TABLE SETUP: a line shows the chosen place.
        expected = Setup("15", "3");
        Invert(expected, 0, 39, 35, 12);
        Underline(expected, 65, 50, 34);
        AssertDots(expected, $"{keys} ▲ ▶");
    }

    /// <summary>The lines, the heads at 25, 80, and 141, the rows at 20, 32, and 44 of the display, and x inverted at 0 to 59.</summary>
    [Fact]
    public void TableStandsAsMeasured()
    {
        const string keys = $"{Parabola} enter x − 4 enter 15 ▼ 3 ▼ ▼ enter";
        var expected = Table();
        Narrow(expected, "x=15", 0, 52);
        Invert(expected, 0, 12, 60, 12);
        var screen = AssertDots(expected, keys);
        Assert.False(screen.ListMarks);
        Assert.Null(screen.Cursor);

        // Own choice Columns: a value is inverted as one of the data editor.
        expected = Table();
        Narrow(expected, "f(x)=324", 0, 52);
        Invert(expected, 64, 24, 62, 12);
        AssertDots(expected, $"{keys} ▼ ▶");

        static bool[,] Table()
        {
            var dots = Dots();
            Narrow(dots, "x", 25, 0);
            Narrow(dots, "f(x)", 80, 0);
            Narrow(dots, "g(x)", 141, 0);
            (string X, string F, string G)[] rows = [("15", "315", "11"), ("18", "324", "14"), ("21", "315", "17")];
            for (var row = 0; row < rows.Length; row++)
            {
                Narrow(dots, rows[row].X, 0, 12 + (row * 12));
                Narrow(dots, rows[row].F, 64, 12 + (row * 12));
                Narrow(dots, rows[row].G, 129, 12 + (row * 12));
            }

            Invert(dots, 63, 0, 1, 50);
            Invert(dots, 128, 0, 1, 50);
            Invert(dots, 0, 50, 192, 1);
            return dots;
        }
    }

    private static bool[,] Setup(string start, string step)
    {
        var dots = Dots();

        // A blank in the title takes a whole place.
        Narrow(dots, "TABLE", 0, 0);
        Narrow(dots, "SETUP", 48, 0);
        Invert(dots, 0, 0, 89, 12);
        Narrow(dots, "↑", 184, 0);
        Narrow(dots, $"Start={start}", 0, 13);
        Narrow(dots, $"Step={step}", 0, 26);
        Narrow(dots, "Auto", 1, 39);
        Narrow(dots, "x = ?", 65, 39);
        Narrow(dots, "CALC", 160, 52);
        return dots;
    }

    private static void Arrows(bool[,] dots)
    {
        Narrow(dots, "↑", 184, -1);
        Narrow(dots, "↓", 184, 54);
    }
}
