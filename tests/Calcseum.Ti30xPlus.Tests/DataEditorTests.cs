namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-16: the lists and the cells of the data editor, where the shared file is too short, and its screen in dots
/// (sections Data editor, Measures of the data editor, and Own choices of story 3 of ti30x-behaviour.md).
/// </summary>
public class DataEditorTests
{
    /// <summary>The first columns of the three lists: beside the lines at 63 and 128 (Measures).</summary>
    private static readonly int[] Columns = [0, 64, 129];

    /// <summary>G p. 45 and own choice After taking over: a list holds 50 elements, and enter on L1(50) stays there.</summary>
    [Fact]
    public void ListHoldsFiftyElements()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data " + string.Concat(Enumerable.Range(1, 50).Select(value => $"{value} enter ")));
        const string end = "<47||; 48||; 49||; ›50||; L1(50)=50>";
        Keys.Check(calculator, "G p. 45", end);
        Keys.Check(calculator, "Own choice: Moving", $"▼ {end} enter enter {end} 2nd ▲ [L1(1)=1] 2nd ▼ {end}");
        Keys.Check(calculator, "Own choice: After taking over", "7 enter <47||; 48||; 49||; ›7||; L1(50)=7>");
        Keys.Check(calculator, "Own choice: delete", "delete <47||; 48||; 49||; ›-------||; L1(50)=>");
    }

    /// <summary>The class without keys: the highlighted cell stays inside the lists and in view.</summary>
    [Fact]
    public void HighlightStaysInsideTheLists()
    {
        var data = new DataEditor(_ => []);
        for (var i = 0; i < 6; i++)
        {
            data.Put(Whole(i));
            data.MoveDown();
        }

        Assert.Equal((0, 6, 3), (data.List, data.Place, data.Top));
        Assert.Null(data.Value);
        data.MoveDown();
        data.MoveLeft();
        Assert.Equal((0, 6, 3), (data.List, data.Place, data.Top));

        data.MoveUp();
        Assert.Equal((5, 3), (data.Place, data.Top));
        data.MoveRight();
        Assert.Equal((1, 0, 0), (data.List, data.Place, data.Top));
        data.MoveRight();
        data.MoveRight();
        Assert.Equal(2, data.List);

        data.MoveToFirstCell();
        data.MoveToEnd();
        data.Clear(0);
        Assert.Equal((0, 0, 0), (data.List, data.Place, data.Top));
        Assert.All(data.Lists, Assert.Empty);
    }

    /// <summary>Clearing another list leaves the highlighted cell; Clear ALL goes to L1(1) (p. 35, 40).</summary>
    [Fact]
    public void ClearingMovesTheHighlight()
    {
        var data = new DataEditor(_ => []);
        data.Put(Whole(1));
        data.MoveRight();
        data.Put(Whole(2));
        data.MoveDown();
        data.Put(Whole(3));

        data.Clear(0);
        Assert.Equal((1, 1), (data.List, data.Place));
        data.Delete();
        data.Delete();
        Assert.Single(data.Lists[1]);
        data.ClearAll();
        Assert.Equal((0, 0), (data.List, data.Place));
        Assert.All(data.Lists, Assert.Empty);
    }

    /// <summary>INV-3: each calculator keeps its own lists.</summary>
    [Fact]
    public void CalculatorsKeepTheirOwnLists()
    {
        var first = Keys.Check("G p. 45", "data 7 enter ▲ [L1(1)=7]");
        Keys.Check("G p. 45: the lists are empty at the start", "data [L1(1)=]");
        Keys.Check(first, "G p. 46", "2nd quit data [L1(1)=7]");
    }

    /// <summary>
    /// Own choice Shown value of a cell, the first three rows p. 41: seven characters and the point, rounded once from the
    /// 13 digits. The format is NORMAL, SCI, or ENG with the decimals of FIX.
    /// </summary>
    [Theory]
    [InlineData("0.00485420000001", "NORMAL", "0.004854")]
    [InlineData("0.0709950000001", "NORMAL", "0.070995")]
    [InlineData("0.0000423037", "NORMAL", "4.230E-5")]
    [InlineData("0", "NORMAL", "0")]
    [InlineData("0.0005", "NORMAL", "0.0005")]
    [InlineData("0.00012345", "NORMAL", "1.235E-4")]
    [InlineData("0.0012345678", "NORMAL", "0.001235")]
    [InlineData("0.00099996", "NORMAL", "1.000E-3")]
    [InlineData("0.99999996", "NORMAL", "1")]
    [InlineData("1234567", "NORMAL", "1234567")]
    [InlineData("-1234567", "NORMAL", "-1.235E6")]
    [InlineData("123456.78", "NORMAL", "123456.8")]
    [InlineData("999999.96", "NORMAL", "1000000")]
    [InlineData("9999999.6", "NORMAL", "1.0000E7")]
    [InlineData("1234567890123", "NORMAL", "1.235E12")]
    [InlineData("1E99", "NORMAL", "1E99")]
    [InlineData("-1.23456E-99", "NORMAL", "-1.2E-99")]
    [InlineData("1.4999999", "NORMAL", "1.5")]
    [InlineData("0.44444449", "NORMAL", "0.444444")]
    [InlineData("123456.78", "NORMAL 2", "123456.8")]
    [InlineData("99999.996", "NORMAL 2", "100000.0")]
    [InlineData("12345678", "NORMAL 2", "1.23E7")]
    [InlineData("5", "NORMAL 9", "5.000000")]
    [InlineData("0", "NORMAL 9", "0.000000")]
    [InlineData("0.00005", "NORMAL 9", "5.000E-5")]
    [InlineData("2.00003", "SCI", "2.0000E0")]
    [InlineData("-0.0000123456", "SCI", "-1.23E-5")]
    [InlineData("9.99999E9", "SCI", "1.000E10")]
    [InlineData("0", "SCI 9", "0.0000E0")]
    [InlineData("0.000123456", "ENG", "123.5E-6")]
    [InlineData("0.99996", "ENG", "1.0000E0")]
    [InlineData("-6.6666E-10", "ENG", "-6.7E-10")]
    [InlineData("0.66666", "ENG 2", "666.7E-3")]
    public void NumberFitsIntoACell(string value, string format, string shown)
    {
        var parts = format.Split(' ');
        var notation = parts[0] switch { "SCI" => Notation.Scientific, "ENG" => Notation.Engineering, _ => Notation.Normal };
        var result = Ti30xResult.Choose(Values.Parse(value.Contains('.') ? value : $"{value}E0".Replace("E99E0", "E99")), mayBeFraction: true, converts: false);
        var cell = CellFormat.Of(result, new NumberFormat(notation, parts.Length > 1 ? int.Parse(parts[1]) : null));

        Assert.Equal(shown, cell.Replace('⁻', '-').Replace('ᴇ', 'E'));
        Assert.True(cell.Count(character => character != '.') <= CellFormat.Characters);
        Assert.All(cell, character => Assert.True(DotFont.CanDraw(character)));
    }

    /// <summary>Own choice Shown value of a cell: an exact value is cut off after six characters, whatever mode is set.</summary>
    [Theory]
    [InlineData("1/2", "1⁄2")]
    [InlineData("-2√2", "⁻2√2")]
    [InlineData("-123/100", "⁻123⁄1▸")]
    [InlineData("999/100", "999⁄100")]
    [InlineData("5π/6", "5π⁄6")]
    public void ExactValueIsCutOff(string value, string shown) => Assert.Equal(
        shown,
        CellFormat.Of(Ti30xResult.Choose(Values.Parse(value), mayBeFraction: true, converts: false), new NumberFormat(Notation.Scientific, 2)));

    /// <summary>
    /// Measures: the lines, the rows, the dashes over 56 dots, the highlighted value over 62, and the edit line, all in
    /// characters of 8 × 12 dots with the point in 4 columns.
    /// </summary>
    [Theory]
    [InlineData("data", "-------|-------|-------;||;||;||", 0, 0, 56, "L1(1)=")]
    [InlineData("data 45 ▼ 55 ▼ ▶ 30 ▼ 25 ▼", "45|30|-------;55|25|;-------|-------|;||", 1, 2, 56, "L2(3)=")]
    [InlineData("data .0048542 ▼ 7 ▶ ▶ 1.5 ▼ ▲", "0.004854|-------|1.5;7||-------;-------||;||", 2, 0, 62, "L3(1)=1.5")]
    [InlineData("data 1 n/d 4 ▼ 2 ▼ ▲ ▲", "1⁄4|-------|-------;2||;-------||;||", 0, 0, 62, "L1(1)=1⁄4")]
    [InlineData("data ▶ 1 ÷ 3000 ▼ ▲", "-------|3.333ᴇ⁻4|-------;|-------|;||;||", 1, 0, 62, "L2(1)=0.000333333")]
    public void EditorHasItsPlaces(string keys, string cells, int list, int row, int width, string editLine)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, keys.Replace("7 ▶ ▶", "7 ▼ ▶ ▶"));

        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        var rows = cells.Split(';');
        for (var y = 0; y < rows.Length; y++)
        {
            var texts = rows[y].Split('|');
            for (var x = 0; x < texts.Length; x++)
            {
                DrawText(expected, texts[x], Columns[x], 12 * y, pointWidth: 4);
            }
        }

        for (var y = 0; y < 12; y++)
        {
            for (var x = Columns[list]; x < Columns[list] + width; x++)
            {
                expected[(12 * row) + y, x] ^= true;
            }
        }

        // From row 8 to row 57 and in row 58 of the display, whose status line has 8 rows.
        for (var y = 0; y < 50; y++)
        {
            expected[y, 63] = expected[y, 128] = true;
        }

        for (var x = 0; x < Ti30xScreen.Width; x++)
        {
            expected[50, x] = true;
        }

        DrawText(expected, editLine, 0, 52, pointWidth: 8);
        Assert.Equal(Draw(expected), Draw(calculator.Screen.Dots));
        Assert.Null(calculator.Screen.Cursor);
        Assert.True(calculator.Screen.ListMarks);
    }

    /// <summary>The edit line has a cursor while a cell is changed, and scrolls after its 24 places (own choice Edit line).</summary>
    [Fact]
    public void EditLineScrolls()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data 12345678901234567");
        var cursor = calculator.Screen.Cursor!;
        Assert.Equal((184, 52, 12, 8), (cursor.Left, cursor.Top, cursor.Pattern.GetLength(0), cursor.Pattern.GetLength(1)));
        AssertEditLine("L1(1)=12345678901234567");

        Keys.Press(calculator, "8");
        Assert.Equal(184, calculator.Screen.Cursor!.Left);
        AssertEditLine("1(1)=123456789012345678");

        Keys.Press(calculator, "◀ 2nd insert");
        var underline = calculator.Screen.Cursor!;
        Assert.Equal((63, 1), (underline.Top, underline.Pattern.GetLength(0)));

        void AssertEditLine(string text)
        {
            var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
            DrawText(expected, text, 0, 52, pointWidth: 8);
            Assert.Equal(Draw(expected).Split('\n')[52..], Draw(calculator.Screen.Dots).Split('\n')[52..]);
        }
    }

    /// <summary>Own choice Edit line: a value that is longer than the 24 places is cut off with ▸.</summary>
    [Fact]
    public void LongValueIsCutOff()
    {
        // L1(10)=(11+99√(997))⁄1000 has 25 places.
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data " + string.Concat(Enumerable.Repeat("1 ▼ ", 9)) + "( 11 + 99 2nd √ 997 ) ) n/d 1000 ▼ ▲");
        var line = calculator.Screen.Lines[^1];
        Assert.True(line.Length > 24, line);

        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawText(expected, line[..23] + "▸", 0, 52, pointWidth: 8);
        Assert.Equal(Draw(expected).Split('\n')[52..], Draw(calculator.Screen.Dots).Split('\n')[52..]);
    }

    /// <summary>A refused key makes the cursor of the edit line chequered, as on the home screen (D14).</summary>
    [Fact]
    public void FullEditLineRefusesAKey()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data " + new string('1', Entry.LargestSize));
        Assert.False(calculator.Screen.CursorFull);
        Keys.Press(calculator, "1");
        Assert.True(calculator.Screen.CursorFull);
    }

    private static Ti30xResult Whole(int value) =>
        Ti30xResult.Choose(Value.Exact(Rational.FromInteger(value)), mayBeFraction: true, converts: false);

    /// <summary>Characters of 5 × 7 dots, one column and two rows inside their places.</summary>
    private static void DrawText(bool[,] dots, string text, int left, int top, int pointWidth)
    {
        foreach (var character in text)
        {
            var isNarrow = character == '.' && pointWidth < 8;
            for (var row = 0; row < DotFont.GlyphRows; row++)
            {
                for (var column = 0; column < DotFont.GlyphColumns; column++)
                {
                    if (DotFont.IsSet(character, column, row))
                    {
                        dots[top + 2 + row, left + column + (isNarrow ? 0 : 1)] = true;
                    }
                }
            }

            left += isNarrow ? pointWidth : 8;
        }
    }

    private static string Draw(bool[,] dots) => string.Join('\n', Enumerable.Range(0, dots.GetLength(0))
        .Select(row => string.Concat(Enumerable.Range(0, dots.GetLength(1)).Select(column => dots[row, column] ? '#' : '.'))));
}
