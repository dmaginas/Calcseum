using static Calcseum.Ti30xPlus.Tests.PageDots;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-33: where 2nd [expr-eval] does nothing, the limit of a value, and the dots of the page and of a question (sections
/// Measures of the expression evaluation and Own choices of story 23 of ti30x-behaviour.md). The rows here are 8 below those
/// of the display, which has the status line.
/// </summary>
public class ExpressionEvaluationTests
{
    private const string Open = "2nd expr-eval";

    /// <summary>Own choice Where the key works: in the data editor, on the pages, in the table, and in menus, it does nothing.</summary>
    [Theory]
    [InlineData("data")]
    [InlineData("data 5")]
    [InlineData("table 1 x")]
    [InlineData("table 1 x enter enter")]
    [InlineData("table 1 x enter enter ▼ ▼ ▼ enter")]
    [InlineData("2nd data 1")]
    [InlineData("math")]
    [InlineData("2nd recall")]
    [InlineData("table")]
    [InlineData("2nd set op × 2")]
    [InlineData("2nd expr-eval 5")]
    [InlineData("2nd expr-eval x enter")]
    public void KeyDoesNothingElsewhere(string keys)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, keys);
        var before = calculator.Screen;
        Keys.Press(calculator, Open);

        Assert.Equal(before.Lines, calculator.Screen.Lines);
        Assert.Equal(before.Dots, calculator.Screen.Dots);
    }

    /// <summary>Own choice Question: a value has the room of an entry, 300 symbols; one more key makes the cursor chequered.</summary>
    [Fact]
    public void LongValueIsRefused()
    {
        var digits = string.Concat(Enumerable.Repeat("1", Entry.LargestSize));
        Keys.Check("Own choice: Question", $"{Open} clear x enter clear {digits} {{DEG}} 1 {{DEG FULL}}");
    }

    /// <summary>
    /// p. 54: <c>Expr=</c> takes five places, the hint the third line with its 16 places, ↓ the columns 185 to 190 down to
    /// row 70; a question takes two places, with ↑ at the top of the first line.
    /// </summary>
    [Fact]
    public void PageStandsAsMeasured()
    {
        var expected = Dots();
        Large(expected, "Expr=", 0, 0);
        Large(expected, "Enter Expression", 0, 32);
        Narrow(expected, "↓", 184, 54);
        var screen = AssertDots(expected, Open);
        Assert.Equal((60, 0), (screen.Cursor!.Left, screen.Cursor.Top));
        Assert.True(screen.Dots[70 - Ti30xScreen.StatusHeight, 187]);

        expected = Dots();
        Large(expected, "Expr=2x+z", 0, 0);
        Narrow(expected, "↓", 184, 54);
        Assert.Equal(108, AssertDots(expected, $"{Open} 2 x + x x x").Cursor!.Left);

        expected = Dots();
        Large(expected, "x=0", 0, 0);
        Narrow(expected, "↑", 184, -1);
        Narrow(expected, "↓", 184, 54);
        Assert.Equal(36, AssertDots(expected, $"{Open} 2 x enter").Cursor!.Left);

        // Own choice Page: as on the page op=, ▸ ends a wide text.
        expected = Dots();
        Large(expected, "Expr=123456789▸", 0, 0);
        Narrow(expected, "↓", 184, 54);
        AssertDots(expected, $"{Open} 123456789012345 2nd ◀");
    }

    /// <summary>Own choice Same as enter: the result stands in the history, and ▲ marks it as that of an entry.</summary>
    [Fact]
    public void ResultIsMarked()
    {
        var expected = Dots();
        Large(expected, "2+3", 0, 0);
        Large(expected, "5", 180, 0);
        Invert(expected, 180, 0, 12, 16);
        Assert.Null(AssertDots(expected, $"{Open} 2 + 3 enter ▲").Cursor);
    }
}
