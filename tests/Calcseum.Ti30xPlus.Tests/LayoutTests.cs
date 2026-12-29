namespace Calcseum.Ti30xPlus.Tests;

/// <summary>REQ-02 and REQ-03 on the dots of the screen (section Display; the measures are own choices).</summary>
public class LayoutTests
{
    /// <summary>REQ-01: the empty line with the filled cursor at its start.</summary>
    [Fact]
    public void StartShowsTheCursorOnAnEmptyLine()
    {
        var screen = new Ti30xCalculator().Screen;

        Assert.Equal([""], screen.Lines);
        Assert.Equal(Ti30xScreen.Height, screen.Dots.GetLength(0));
        Assert.Equal(Ti30xScreen.Width, screen.Dots.GetLength(1));
        Assert.DoesNotContain(true, screen.Dots.Cast<bool>());
        var cursor = screen.Cursor!;
        Assert.Equal((0, 0, 16, 12), (cursor.Left, cursor.Top, cursor.Pattern.GetLength(0), cursor.Pattern.GetLength(1)));
        Assert.All(cursor.Pattern.Cast<bool>(), Assert.True);
        Assert.True(screen.Deg);
        Assert.False(screen.Second || screen.MoreAbove || screen.MoreBelow || screen.CursorFull);
    }

    /// <summary>REQ-03: a fraction in a root in a fraction. Its three bars stand above each other and get longer outwards.</summary>
    [Fact]
    public void FractionInARootInAFractionHasThreeBars()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "n/d 2nd √ n/d 1 ▼ 4 ▶ ▶ ▼ 3 ▶");
        Assert.Equal("{√{{1/4}}/3}", calculator.Screen.Lines[^1]);

        // The longest run of dots in each row; the digits have at most 5 in a row, the bars more.
        var bars = Enumerable.Range(0, Ti30xScreen.Height)
            .Select(row => (Row: row, Length: LongestRun(calculator.Screen.Dots, row)))
            .Where(bar => bar.Length > 6)
            .ToList();
        Assert.Equal(3, bars.Count);
        var (root, inner, outer) = (bars[0], bars[1], bars[2]);
        Assert.True(root.Row < inner.Row && inner.Row < outer.Row, string.Join(' ', bars));
        Assert.True(outer.Length > root.Length && root.Length > inner.Length, string.Join(' ', bars));

        // The entry is higher than a line of the normal font.
        Assert.True(bars[^1].Row - bars[0].Row > 8);
    }

    /// <summary>REQ-02: 3%*5000, + 2.3%*7300, × 280; the oldest line moved out at the top, 317.9 stands at the right of a line of its own.</summary>
    [Fact]
    public void FullScreenShowsFourLines()
    {
        var calculator = Keys.Check(
            "G p. 17, 18", "3 2nd % × 5000 enter + 2.3 2nd % × 7300 enter × 280 enter [ans*280|89012]");
        var screen = calculator.Screen;

        Assert.Equal(["ans+2.3%*7300", "|317.9", "ans*280|89012", ""], screen.Lines);
        Assert.True(screen.MoreAbove);
        var resultRows = Enumerable.Range(Ti30xScreen.LineHeight, Ti30xScreen.LineHeight).ToList();
        Assert.DoesNotContain(resultRows, row => Enumerable.Range(0, 120).Any(column => screen.Dots[row, column]));
        Assert.Contains(resultRows, row => Enumerable.Range(Ti30xScreen.Width - 60, 60).Any(column => screen.Dots[row, column]));
    }

    /// <summary>REQ-02, p. 8: a higher entry moves the oldest content out by a part of a line.</summary>
    [Fact]
    public void HighEntryScrollsByDotRows()
    {
        var calculator = Keys.Check("G p. 8", "1 enter 2 enter 3 enter n/d 1 ▼ 2 [{1/2}]");

        Assert.True(calculator.Screen.MoreAbove);
        Assert.Equal(["1|1", "2|2", "3|3", "{1/2}"], calculator.Screen.Lines);
    }

    /// <summary>The cursor forms of the section Display: block, underline, and block with ▸ at the end of a field.</summary>
    [Fact]
    public void CursorHasItsForms()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "12 ◀");
        var block = calculator.Screen.Cursor!;
        Assert.All(block.Pattern.Cast<bool>(), Assert.True);

        Keys.Press(calculator, "2nd insert");
        var underline = calculator.Screen.Cursor!;
        Assert.Equal(2, underline.Pattern.GetLength(0));

        Keys.Press(calculator, "2nd ▶ n/d 1");
        var fieldEnd = calculator.Screen.Cursor!;
        Assert.Contains(false, fieldEnd.Pattern.Cast<bool>());
        Assert.Equal(8, fieldEnd.Pattern.GetLength(0));
    }

    /// <summary>The history shows the marked entry or result inverted.</summary>
    [Fact]
    public void MarkedPairIsInverted()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "7 enter");
        var before = calculator.Screen.Dots.Cast<bool>().Count(isSet => isSet);
        Keys.Press(calculator, "▲");

        Assert.Null(calculator.Screen.Cursor);
        Assert.True(calculator.Screen.Dots.Cast<bool>().Count(isSet => isSet) > before);
    }

    /// <summary>D9 and D2: the error is centred with Error inverted; the menu RESET stands at the left.</summary>
    [Fact]
    public void ErrorAndMenuHaveTheirPlaces()
    {
        var error = Keys.Check("D9", "1 ÷ 0 enter <Error; Division; by 0; >").Screen;
        Assert.True(error.Dots[0, Ti30xScreen.Width / 2] || error.Dots[1, Ti30xScreen.Width / 2]);
        Assert.DoesNotContain(Enumerable.Range(0, 16), row => error.Dots[row, 0] || error.Dots[row, Ti30xScreen.Width - 1]);
        Assert.Null(error.Cursor);

        var menu = Keys.Check("D2", "2nd reset <RESET; 1:No; 2:Yes; >").Screen;
        Assert.True(Enumerable.Range(0, 16).All(row => menu.Dots[row, 0]));
        Assert.False(menu.Dots[0, Ti30xScreen.Width / 2]);
    }

    /// <summary>
    /// REQ-13, D18, p. 8: ◂▸ takes two places of the normal font, so the result of 2√2◂▸ stands in the next line, while
    /// that of 2π◂▸ stays beside it (p. 20).
    /// </summary>
    [Fact]
    public void ToggleSignTakesTwoPlaces()
    {
        var root = Keys.Check("D18", "2nd √ 8 enter ◂▸≈ [2√{2}◂▸|2.828427125]").Screen;
        Assert.Equal(["√{8}|2√{2}", "2√{2}◂▸", "|2.828427125", ""], root.Lines);

        // 2 (12 dots), the root of 2 (20 dots), and ◂▸ (24 dots): nothing to the right of 56 in the line of the entry.
        var line = Enumerable.Range(Ti30xScreen.LineHeight, Ti30xScreen.LineHeight).ToList();
        Assert.Contains(line, row => Enumerable.Range(44, 12).Any(column => root.Dots[row, column]));
        Assert.DoesNotContain(line, row => Enumerable.Range(56, Ti30xScreen.Width - 56).Any(column => root.Dots[row, column]));

        var pi = Keys.Check("G p. 20", "2 × π enter ◂▸≈ [2π◂▸|6.283185307]").Screen;
        Assert.Equal(["2*π|2π", "2π◂▸|6.283185307", ""], pi.Lines);
    }

    /// <summary>D20: √2 over 2 as a result: a root bar above a longer fraction bar, at the right of its line.</summary>
    [Fact]
    public void RootOverTwoIsAFraction()
    {
        var screen = Keys.Check("D20", "n/d 1 ▼ 2nd √ 2 enter [{1/√{2}}|{√{2}/2}]").Screen;

        // Runs of more than 6 dots in the right 30 columns, where only the result stands.
        var bars = Enumerable.Range(0, Ti30xScreen.Height)
            .Select(row => (Row: row, Length: LongestRun(screen.Dots, row, Ti30xScreen.Width - 30)))
            .Where(bar => bar.Length > 6)
            .ToList();
        Assert.Equal(2, bars.Count);
        Assert.True(bars[0].Row < bars[1].Row && bars[0].Length < bars[1].Length, string.Join(' ', bars));

        // The line is higher than one of the normal font.
        Assert.True(bars[1].Row > Ti30xScreen.LineHeight / 2);
    }

    private static int LongestRun(bool[,] dots, int row, int from = 0)
    {
        var longest = 0;
        var run = 0;
        for (var column = from; column < dots.GetLength(1); column++)
        {
            run = dots[row, column] ? run + 1 : 0;
            longest = Math.Max(longest, run);
        }

        return longest;
    }
}
