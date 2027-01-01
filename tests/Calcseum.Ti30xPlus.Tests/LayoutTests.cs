namespace Calcseum.Ti30xPlus.Tests;

/// <summary>REQ-02, REQ-03, REQ-08, REQ-11, and REQ-14 on the dots of the screen (section Display; the measures are own choices).</summary>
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
        Assert.Equal((AngleUnit.Degree, Notation.Normal, false), (screen.Angle, screen.Notation, screen.Fix));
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
    /// REQ-02, D18, p. 8: ◂▸ takes one place of the normal font. The result of 2√2◂▸ stands in the next line, because fewer
    /// than two places would stay free, while those of 2π◂▸ (p. 20) and √37◂▸ (p. 8) stay beside it.
    /// </summary>
    [Fact]
    public void ToggleSignTakesOnePlace()
    {
        var root = Keys.Check("D18", "2nd √ 8 enter ◂▸≈ [2√{2}◂▸|2.828427125]").Screen;
        Assert.Equal(["√{8}|2√{2}", "2√{2}◂▸", "|2.828427125", ""], root.Lines);

        // 2 (12 dots), the root of 2 (20 dots), and ◂▸ (12 dots): nothing to the right of 44 in the line of the entry.
        var line = Enumerable.Range(Ti30xScreen.LineHeight, Ti30xScreen.LineHeight).ToList();
        Assert.Contains(line, row => Enumerable.Range(32, 12).Any(column => root.Dots[row, column]));
        Assert.DoesNotContain(line, row => Enumerable.Range(44, Ti30xScreen.Width - 44).Any(column => root.Dots[row, column]));

        var pi = Keys.Check("G p. 20", "2 × π enter ◂▸≈ [2π◂▸|6.283185307]").Screen;
        Assert.Equal(["2*π|2π", "2π◂▸|6.283185307", ""], pi.Lines);
        Assert.True(ShowsGlyph(pi, DotFont.ToggleInOnePlace, place: 2, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(pi, '6', place: 5, line: 1, isInverted: false));

        var other = Keys.Check("G p. 8", "2nd √ 37 enter ◂▸≈ [√{37}◂▸|6.08276253]").Screen;
        Assert.Equal(["√{37}|√{37}", "√{37}◂▸|6.08276253", ""], other.Lines);
    }

    /// <summary>REQ-02, section Room for a result: 7 and 8 places for the result beside an entry of 7 places.</summary>
    [Theory]
    [InlineData("1000000 enter", "1000000|1000000")]
    [InlineData("1000000. enter", "1000000.; |1000000")]
    public void ResultNeedsTwoFreePlaces(string keys, string lines) => Assert.Equal(lines, string.Join("; ", Press(keys).Lines.SkipLast(1)));

    /// <summary>REQ-08, p. 16: ▸f◂▸d takes four places, with ◂▸ in one.</summary>
    [Fact]
    public void ConversionTakesFourPlaces() => AssertPlaces(Press("5 2nd f◂▸d"), $"5▸f{DotFont.ToggleInOnePlace}d", line: 0);

    /// <summary>REQ-08, p. 42, 43: ! takes one place, nCr and nPr five with their blanks, rand four, and randint( eight.</summary>
    [Theory]
    [InlineData("4 prb", "4!")]
    [InlineData("52 prb prb 5", "52 nCr 5")]
    [InlineData("8 prb prb prb 3", "8 nPr 3")]
    [InlineData("5 sto→ 2nd random 1", "5→rand")]
    [InlineData("2nd random 2 3 2nd , 5 )", "randint(3,5)")]
    public void ProbabilityTakesWholePlaces(string keys, string places) => AssertPlaces(Press(keys), places, line: 0);

    /// <summary>Own choice, Drawing: in the small font, the blanks stay.</summary>
    [Fact]
    public void CombinationsKeepTheirBlanksInAnExponent()
    {
        var screen = Press("2 xⁿ 5 prb prb 2");
        const string places = "5 nCr 2";
        for (var place = 0; place < places.Length; place++)
        {
            Assert.True(ShowsGlyphAt(screen, DotFont.Small, places[place], 12 + (6 * place), top: 0), $"{places[place]} is drawn otherwise");
        }
    }

    /// <summary>The cursor covers nCr whole, as it covers every symbol.</summary>
    [Fact]
    public void CursorCoversCombinationsWhole()
    {
        var cursor = Press("5 prb prb ◀").Cursor!;
        Assert.Equal((12, 60), (cursor.Left, cursor.Pattern.GetLength(1)));
    }

    /// <summary>REQ-08, p. 43: the menu RANDOM with its title and the number of the chosen item inverted; the fourth line is empty.</summary>
    [Fact]
    public void RandomMenuHasItsPlaces()
    {
        var screen = Press("2nd random ▼");
        AssertPlaces(screen, "RANDOM", line: 0, isInverted: true, hasCursor: false);
        AssertPlaces(screen, "1:rand", line: 1, hasCursor: false);
        AssertPlaces(screen, "2:", line: 2, isInverted: true, hasCursor: false);
        Assert.True(ShowsGlyph(screen, 'r', place: 2, line: 2, isInverted: false));
        Assert.True(ShowsGlyph(screen, '(', place: 9, line: 2, isInverted: false));
        Assert.DoesNotContain(Enumerable.Range(48, Ti30xScreen.Height - 48), row => Enumerable.Range(0, Ti30xScreen.Width).Any(column => screen.Dots[row, column]));
        Assert.Null(screen.Cursor);
    }

    /// <summary>The characters of the normal font from the left end of a line, with the cursor behind them.</summary>
    private static void AssertPlaces(Ti30xScreen screen, string places, int line, bool isInverted = false, bool hasCursor = true)
    {
        for (var place = 0; place < places.Length; place++)
        {
            Assert.True(ShowsGlyph(screen, places[place], place, line, isInverted), $"{places[place]} of {places} is drawn otherwise");
        }

        if (hasCursor)
        {
            Assert.Equal(places.Length * DotFont.Large.Width, screen.Cursor!.Left);
        }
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

    /// <summary>
    /// REQ-14, D28, p. 12: RECALL VAR at the left with its title inverted and the number of the chosen item inverted;
    /// 2√2 in one line with the root sign of the font, and ↓ in place of the colon of the last item.
    /// </summary>
    [Fact]
    public void RecallMenuShowsARootInOneLine()
    {
        var screen = Keys.Check("D28", "2nd √ 8 ▶ sto→ x enter 2nd recall <RECALL VAR; 1:x=2√2; 2:y=0; 3↓z=0>").Screen;

        Assert.True(Enumerable.Range(0, Ti30xScreen.LineHeight).All(row => screen.Dots[row, 0]));
        Assert.False(screen.Dots[0, Ti30xScreen.Width - 30]);
        Assert.True(ShowsGlyph(screen, '1', place: 0, line: 1, isInverted: true));
        Assert.True(ShowsGlyph(screen, '√', place: 5, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, '2', place: 6, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, '2', place: 0, line: 2, isInverted: false));
        Assert.True(ShowsGlyph(screen, '↓', place: 1, line: 3, isInverted: false));
        Assert.Null(screen.Cursor);
    }

    /// <summary>Own choice: ↑ in place of the colon of the first item while items lie above; the chosen one is inverted.</summary>
    [Fact]
    public void RecallMenuMarksItemsAboveAndBelow()
    {
        var screen = Keys.Check("Own choice: ↑ marks the items above", "2nd recall ▼ ▼ ▼ <RECALL VAR; 2↑y=0; 3:z=0; 4↓t=0>").Screen;

        Assert.True(ShowsGlyph(screen, '↑', place: 1, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, ':', place: 1, line: 2, isInverted: false));
        Assert.True(ShowsGlyph(screen, '4', place: 0, line: 3, isInverted: true));
        Assert.True(ShowsGlyph(screen, '↓', place: 1, line: 3, isInverted: true));
        Assert.True(ShowsGlyph(screen, 't', place: 2, line: 3, isInverted: false));
    }

    /// <summary>Own choice: a value too wide for its line of RECALL VAR is cut off with ▸, and its exponent stays.</summary>
    [Fact]
    public void RecallMenuCutsAWideValue()
    {
        var screen = Keys.Check(
            "Own choice: a wide value is cut off with ▸; digits: own calculation",
            "(−) 2 ÷ 3 EE (−) 20 sto→ x enter 2nd recall <RECALL VAR; 1:x=-6.666666667E19; 2:y=0; 3↓z=0>").Screen;

        Assert.True(ShowsGlyph(screen, '⁻', place: 4, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, '6', place: 11, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, '▸', place: 12, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, 'ᴇ', place: 13, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, '9', place: 15, line: 1, isInverted: false));
    }

    /// <summary>Own choice: a wide value without an exponent is cut off with ▸ at the right.</summary>
    [Fact]
    public void RecallMenuCutsAWideRoot()
    {
        var screen = Keys.Check(
            "Own choice: a wide value is cut off with ▸",
            "n/d 10 2nd √ 997 ▶ + 11 2nd √ 991 ▶ ▼ 7 ▶ sto→ x enter 2nd recall <RECALL VAR; 1:x=(10√997+11√991)/7; 2:y=0; 3↓z=0>").Screen;

        Assert.True(ShowsGlyph(screen, '√', place: 14, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, '▸', place: 15, line: 1, isInverted: false));
    }

    /// <summary>REQ-14: → of sto→ is drawn as a character of the normal font, after the number.</summary>
    [Fact]
    public void StoreArrowIsDrawn()
    {
        var screen = Keys.Check("G p. 12", "15 sto→ x [15→x]").Screen;

        Assert.True(ShowsGlyph(screen, '→', place: 2, line: 0, isInverted: false));
        Assert.True(ShowsGlyph(screen, 'x', place: 3, line: 0, isInverted: false));
    }

    /// <summary>
    /// REQ-03, p. 24: the parentheses of sin(π/6) are as high as the fraction, 19 rows, also while the closing one is
    /// missing. The last one ends then at the end of the row.
    /// </summary>
    [Fact]
    public void ParenthesesGrowWithAFraction()
    {
        // sin takes three places, the parenthesis one, the fraction 8 columns, and the closing parenthesis one place.
        var closed = Keys.Check("G p. 24", "sin π n/d 6 ▶ ) + 1 [sin({π/6})+1]").Screen;
        AssertParenthesis(closed, left: 36, isOpen: true, top: 0, height: 19);
        AssertParenthesis(closed, left: 56, isOpen: false, top: 0, height: 19);

        var open = Keys.Check("Own choice: Drawing", "sin π n/d 6 ▶ [sin({π/6}]").Screen;
        AssertParenthesis(open, left: 36, isOpen: true, top: 0, height: 19);
    }

    /// <summary>REQ-03: only the parenthesis around the fraction grows, and each one that encloses it.</summary>
    [Fact]
    public void OnlyParenthesesAroundATemplateGrow()
    {
        // ( 2 ) ( ( n/d 1 2 ) × ( 3 ) ): places of 12 columns, with 8 for the fraction.
        var screen = Keys.Check("Own choice: Drawing", "( 2 ) ( ( n/d 1 ▼ 2 ▶ ) × ( 3 ) ) [(2)(({1/2})*(3))]").Screen;
        AssertParenthesis(screen, left: 36, isOpen: true, top: 0, height: 19);
        AssertParenthesis(screen, left: 48, isOpen: true, top: 0, height: 19);
        AssertParenthesis(screen, left: 68, isOpen: false, top: 0, height: 19);
        AssertParenthesis(screen, left: 128, isOpen: false, top: 0, height: 19);

        // The others are characters, in the 16 rows around the middle line, which is one row lower here.
        Assert.Equal(6, CountRows(screen, 0 + 3));
        Assert.Equal(6, CountRows(screen, 92 + 3));

        static int CountRows(Ti30xScreen screen, int column) =>
            Enumerable.Range(0, Ti30xScreen.LineHeight + 3).Count(row => screen.Dots[row, column]);
    }

    /// <summary>REQ-03: sin(90) and (3²) keep their characters, and sin(90) its line of 16 rows; ⁻¹ of a function takes one place (p. 27).</summary>
    [Fact]
    public void FunctionWithoutATemplateIsALineOf16Rows()
    {
        var sine = Keys.Check("Own choice: Exact values", "sin 90 ) enter [sin(90)|1]").Screen;
        Assert.Equal(Ti30xScreen.LineHeight, sine.Cursor!.Top);

        var entry = Keys.Check("G p. 27", "tan tan 1 math ▶ ▶ 1 30 math ▶ ▶ 2 5 math ▶ ▶ 3 ) [tan⁻¹(1°30′5″)]").Screen;
        var places = $"tan{DotFont.InverseInOnePlace}(1°30′5″)";
        for (var place = 0; place < places.Length; place++)
        {
            Assert.True(ShowsGlyph(entry, places[place], place, line: 0, isInverted: false), $"{places[place]} is drawn otherwise");
        }

        Assert.Equal((places.Length * 12, 0), (entry.Cursor!.Left, entry.Cursor.Top));

        // x² is no template; the middle line stands 3 rows lower, and the stroke of the character has 6 rows.
        var square = Keys.Check("Own choice: Drawing", "( 3 x² ) [(3²)]").Screen;
        Assert.Equal(6, Enumerable.Range(0, 19).Count(row => square.Dots[row, 3]));
    }

    /// <summary>p. 23: r and g stand raised behind the angle, so nothing of them is below the middle of the line but the tail of g.</summary>
    [Fact]
    public void RadianAndGradianStandRaised()
    {
        var screen = Keys.Check("G p. 23", "1 math ▶ ▶ 4 1 math ▶ ▶ 5 [1ʳ1ᵍ]").Screen;

        Assert.True(ShowsGlyph(screen, 'ʳ', place: 1, line: 0, isInverted: false));
        Assert.True(ShowsGlyph(screen, 'ᵍ', place: 3, line: 0, isInverted: false));
        Assert.DoesNotContain(Enumerable.Range(11, 5), row => Enumerable.Range(12, 12).Any(column => screen.Dots[row, column]));
    }

    /// <summary>Own choice: Functions as symbols: the cursor covers the whole function, also one whose parenthesis has grown.</summary>
    [Fact]
    public void CursorCoversAFunction()
    {
        var small = Keys.Check("Own choice: Functions as symbols", "sin 30 2nd ◀ [sin(30]").Screen.Cursor!;
        Assert.Equal((0, 0, 16, 48), (small.Left, small.Top, small.Pattern.GetLength(0), small.Pattern.GetLength(1)));

        var grown = Keys.Check("Own choice: Functions as symbols", "sin π n/d 6 2nd ◀ [sin({π/6}]").Screen.Cursor!;
        Assert.Equal((0, 0, 19, 48), (grown.Left, grown.Top, grown.Pattern.GetLength(0), grown.Pattern.GetLength(1)));
    }

    /// <summary>REQ-08, p. 23: the four tabs fill the first line, the open one inverted, and ◂▸ takes one place.</summary>
    [Fact]
    public void MathMenuHasItsPlaces()
    {
        var dms = Keys.Check("G p. 23", "math ▶ ▶ <MATH NUM [DMS] R◂▸P; 1:°; 2:′; 3↓″>").Screen;
        var titles = $"MATH NUM DMS R{DotFont.ToggleInOnePlace}P";
        for (var place = 0; place < titles.Length; place++)
        {
            Assert.True(ShowsGlyph(dms, titles[place], place, line: 0, isInverted: place is >= 9 and < 12), $"place {place} is drawn otherwise");
        }

        Assert.True(ShowsGlyph(dms, '1', place: 0, line: 1, isInverted: true));
        Assert.True(ShowsGlyph(dms, '↓', place: 1, line: 3, isInverted: false));
        Assert.True(ShowsGlyph(dms, '″', place: 2, line: 3, isInverted: false));
        Assert.Null(dms.Cursor);

        var polar = Keys.Check("G p. 26", "math ◀ <MATH NUM DMS [R◂▸P]; 1:P▸Rx(; 2:P▸Ry(; 3↓R▸Pr(>").Screen;
        Assert.True(ShowsGlyph(polar, DotFont.ToggleInOnePlace, place: 14, line: 0, isInverted: true));
        Assert.True(ShowsGlyph(polar, '▸', place: 3, line: 1, isInverted: false));
    }

    /// <summary>REQ-08, p. 29: the parentheses of log(10⁵) are as high as the power, 19 rows; the 10 takes one place, low beside its exponent.</summary>
    [Fact]
    public void ParenthesesGrowWithAPowerOfTen()
    {
        var screen = Keys.Check("G p. 29", "ln ln e□ e□ 5 ▶ ) [log(⏨^{5})]").Screen;

        // log takes three places, the parenthesis and the 10 one each, and the exponent one of the small font.
        AssertParenthesis(screen, left: 36, isOpen: true, top: 0, height: 19);
        AssertParenthesis(screen, left: 66, isOpen: false, top: 0, height: 19);
        Assert.True(ShowsGlyphAt(screen, DotFont.Large, '⏨', left: 48, top: 3));
        Assert.True(ShowsGlyphAt(screen, DotFont.Small, '5', left: 60, top: 0));
        Assert.Equal((78, 3), (screen.Cursor!.Left, screen.Cursor.Top));

        // Nothing of the 10 stands in the upper part of its line.
        Assert.DoesNotContain(Enumerable.Range(0, 7), row => Enumerable.Range(48, 12).Any(column => screen.Dots[row, column]));
    }

    /// <summary>Own choice, Drawing: the base of logBASE is small and fills the lower half, so that the line keeps 16 rows.</summary>
    [Fact]
    public void LogarithmToABaseIsALineOf16Rows()
    {
        var screen = Keys.Check("Own choice: Drawing", "ln ln ln 2 ▶ 8 ▶ [log_{2}(8)]").Screen;
        Assert.True(ShowsGlyph(screen, 'g', place: 2, line: 0, isInverted: false));
        Assert.True(ShowsGlyphAt(screen, DotFont.Small, '2', left: 36, top: 8));
        Assert.DoesNotContain(Enumerable.Range(0, 8), row => Enumerable.Range(36, 6).Any(column => screen.Dots[row, column]));
        Assert.True(ShowsGlyphAt(screen, DotFont.Large, '(', left: 42, top: 0));
        Assert.True(ShowsGlyphAt(screen, DotFont.Large, '8', left: 54, top: 0));
        Assert.True(ShowsGlyphAt(screen, DotFont.Large, ')', left: 66, top: 0));
        Assert.Equal((78, 0), (screen.Cursor!.Left, screen.Cursor.Top));

        var below = Press("ln ln ln 2 ▶ 8 ▶ enter");
        Assert.Equal(Ti30xScreen.LineHeight, below.Cursor!.Top);

        // The cursor starts in the empty base, a dotted box of the small font.
        var empty = Press("ln ln ln");
        Assert.Equal((36, 8, 8, 6), (empty.Cursor!.Left, empty.Cursor.Top, empty.Cursor.Pattern.GetLength(0), empty.Cursor.Pattern.GetLength(1)));
    }

    /// <summary>Own choice, Drawing: a higher base grows downwards, and the parentheses of the template only with the value.</summary>
    [Fact]
    public void LogarithmGrowsWithItsFields()
    {
        // The fraction in the base has 19 rows and starts at the middle line, so the line has 8 + 19 rows.
        var high = Press("ln ln ln n/d 1 ▼ 2 ▶ ▶ 8 ▶ enter");
        Assert.Equal(27, high.Cursor!.Top);
        Assert.True(ShowsGlyphAt(high, DotFont.Large, '(', left: 44, top: 0));

        var value = Keys.Check("Own choice: Drawing", "ln ln ln 2 ▶ n/d 1 ▼ 2 ▶ ▶ [log_{2}({1/2})]").Screen;
        AssertParenthesis(value, left: 42, isOpen: true, top: 0, height: 19);
        AssertParenthesis(value, left: 62, isOpen: false, top: 0, height: 19);
    }

    /// <summary>
    /// Own choice, Drawing in a small field: in an exponent, the base starts at the middle line of the small line and
    /// reaches 4 rows below it; the exponent rises by them, so that it still ends 3 rows above the middle of the e.
    /// </summary>
    [Fact]
    public void LogarithmInAnExponentIsNotCut()
    {
        var screen = Press("e□ ln ln ln 2 ▶ 8 ▶ ▶");
        AssertSmallLogarithm(screen, left: 12);
        Assert.True(ShowsGlyphAt(screen, DotFont.Large, 'e', left: 0, top: 7));
        Assert.DoesNotContain(Enumerable.Range(12, 11), row => Enumerable.Range(12, 42).Any(column => screen.Dots[row, column]));
        Assert.Equal((54, 7), (screen.Cursor!.Left, screen.Cursor.Top));
    }

    /// <summary>The same in a numerator: the base ends one row above the fraction bar, and the denominator stands below it.</summary>
    [Fact]
    public void LogarithmInANumeratorIsNotCut()
    {
        var screen = Press("n/d ln ln ln 2 ▶ 8 ▶ ▶ 5 enter");
        AssertSmallLogarithm(screen, left: 1);
        Assert.DoesNotContain(Enumerable.Range(0, 44), column => screen.Dots[12, column] || screen.Dots[14, column]);
        Assert.All(Enumerable.Range(0, 44), column => Assert.True(screen.Dots[13, column]));
        Assert.True(ShowsGlyphAt(screen, DotFont.Small, '5', left: 19, top: 15));
    }

    /// <summary>log₂(8) in the small font at the top of the screen: its line has 8 rows, and the base starts in its middle.</summary>
    private static void AssertSmallLogarithm(Ti30xScreen screen, int left)
    {
        const string places = "log2(8)";
        for (var place = 0; place < places.Length; place++)
        {
            Assert.True(
                ShowsGlyphAt(screen, DotFont.Small, places[place], left + (place * DotFont.Small.Width), top: place == 3 ? 4 : 0),
                $"{places[place]} is drawn otherwise");
        }

        Assert.DoesNotContain(Enumerable.Range(0, 4), row => Enumerable.Range(left + 18, 6).Any(column => screen.Dots[row, column]));
    }

    /// <summary>Own choice, Classic: logBASE( takes eight places, e^( and ⏨^( three each, in a line of 16 rows.</summary>
    [Fact]
    public void LogarithmsOfClassicTakeWholePlaces()
    {
        var screen = Keys.Check("Own choice: Classic", "mode ▼ ▼ ▼ ▼ ▼ ▶ enter clear ln ln ln e□ 5 e□ e□ [logBASE(e^(5⏨^(]").Screen;
        const string places = "logBASE(e^(5⏨^(";
        for (var place = 0; place < places.Length; place++)
        {
            Assert.True(ShowsGlyph(screen, places[place], place, line: 0, isInverted: false), $"{places[place]} is drawn otherwise");
        }

        Assert.Equal((places.Length * 12, 0), (screen.Cursor!.Left, screen.Cursor.Top));
    }

    /// <summary>
    /// REQ-08, p. 21: Σ in one place of the normal font, the upper bound centred above it and x= with the lower one below it,
    /// all in 32 rows; then the expression in the parentheses of the template.
    /// </summary>
    [Theory]
    [InlineData("math 5 1 ▶ 4 ▶ x × 2", 'Σ')]
    [InlineData("math 6 1 ▶ 4 ▶ x × 2", 'Π')]
    public void SeriesHasItsBounds(string keys, char sign)
    {
        var screen = Press($"{keys} ▶");
        Assert.True(ShowsGlyphAt(screen, DotFont.Small, '4', left: 6, top: 0));
        Assert.True(ShowsGlyphAt(screen, DotFont.Large, sign, left: 3, top: 8));
        foreach (var (character, left) in new[] { ('x', 0), ('=', 6), ('1', 12) })
        {
            Assert.True(ShowsGlyphAt(screen, DotFont.Small, character, left, top: 24), $"{character} is drawn otherwise");
        }

        foreach (var (character, left) in new[] { ('(', 18), ('x', 30), ('*', 42), ('2', 54), (')', 66) })
        {
            Assert.True(ShowsGlyphAt(screen, DotFont.Large, character, left, top: 8), $"{character} is drawn otherwise");
        }

        Assert.Equal((78, 8), (screen.Cursor!.Left, screen.Cursor.Top));
    }

    /// <summary>REQ-08, p. 21: the cursor starts in the empty lower bound; the parentheses grow with a fraction in the expression.</summary>
    [Fact]
    public void SeriesStartsBelowAndGrows()
    {
        var empty = Press("math 5").Cursor!;
        Assert.Equal((12, 24, 8, 6), (empty.Left, empty.Top, empty.Pattern.GetLength(0), empty.Pattern.GetLength(1)));

        var fraction = Keys.Check("G p. 21", "math 6 1 ▶ 5 ▶ 1 n/d x ▶ ▶ ▶ [Π_{1}^{5}({1/x})]").Screen;
        AssertParenthesis(fraction, left: 18, isOpen: true, top: 7, height: 19);
        AssertParenthesis(fraction, left: 38, isOpen: false, top: 7, height: 19);
    }

    /// <summary>REQ-08, own choice Drawing: the bars of abs take one place each and are as high as the value.</summary>
    [Theory]
    [InlineData("math ▶ 1 5", 24, 16)]
    [InlineData("math ▶ 1 2nd √ 5 ▶", 32, 18)]
    [InlineData("math ▶ 1 n/d 1 ▼ 2 ▶", 20, 19)]
    public void BarsAreAsHighAsTheValue(string keys, int right, int height)
    {
        var screen = Press($"{keys} ▶");
        foreach (var left in new[] { 0, right })
        {
            for (var row = 0; row < Ti30xScreen.Height; row++)
            {
                for (var column = left + 1; column < left + 11; column++)
                {
                    Assert.True(screen.Dots[row, column] == (row < height && column - left is 5 or 6), $"row {row}, column {column}");
                }
            }
        }

        Assert.Equal(right + 12, screen.Cursor!.Left);
    }

    /// <summary>REQ-08, own choice Drawing: ▸n/d◂▸Un/d takes nine places, with ◂▸ in one.</summary>
    [Fact]
    public void MixedConversionTakesNinePlaces()
    {
        var screen = Press("5 math 1");
        var places = $"5▸n/d{DotFont.ToggleInOnePlace}Un/d";
        for (var place = 0; place < places.Length; place++)
        {
            Assert.True(ShowsGlyph(screen, places[place], place, line: 0, isInverted: false), $"{places[place]} is drawn otherwise");
        }

        Assert.Equal(10 * 12, screen.Cursor!.Left);
    }

    /// <summary>REQ-09, own choice Wide results: factors wider than the line are cut off with ▸ in the last place.</summary>
    [Fact]
    public void WideFactorsAreCutOff()
    {
        var screen = Press("6469693230 math 4 enter");
        const string places = "2*3*5*7*11*13*1▸";
        for (var place = 0; place < places.Length; place++)
        {
            Assert.True(ShowsGlyph(screen, places[place], place, line: 1, isInverted: false), $"{places[place]} is drawn otherwise");
        }

        // Marked in the history, the whole line is inverted.
        var marked = Press("6469693230 math 4 enter ▲");
        Assert.True(ShowsGlyph(marked, '2', place: 0, line: 1, isInverted: true));
        Assert.True(ShowsGlyph(marked, '▸', place: 15, line: 1, isInverted: true));
    }

    /// <summary>The screen after these keys on a new calculator.</summary>
    private static Ti30xScreen Press(string keys)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, keys);
        return calculator.Screen;
    }

    /// <summary>The strokes of a parenthesis of this height: its ends in the first and last two rows, the long stroke between.</summary>
    private static void AssertParenthesis(Ti30xScreen screen, int left, bool isOpen, int top, int height)
    {
        for (var y = 0; y < height; y++)
        {
            var step = Math.Min(Math.Min(y, height - 1 - y) / 2, 2);
            var stroke = left + 1 + (2 * (isOpen ? 3 - step : 1 + step));
            for (var x = left + 1; x < left + 11; x++)
            {
                Assert.True(screen.Dots[top + y, x] == (x == stroke || x == stroke + 1), $"row {y}, column {x - left} of the parenthesis at {left}");
            }
        }
    }

    /// <summary>REQ-21, Measures of the complex numbers: i, ∠, and θ take one place each, ▸r∠θ and ▸a+bi one place per character.</summary>
    [Theory]
    [InlineData("3 + 4 π π π", "3+4i")]
    [InlineData("5 2nd complex 1 2", "5∠2")]
    [InlineData("3 + 4 π π π 2nd complex 4", "3+4i▸r∠θ")]
    [InlineData("5 2nd complex 5", "5▸a+bi")]
    public void ComplexSignsTakeOnePlace(string keys, string places) => AssertPlaces(Press(keys), places, line: 0);

    /// <summary>
    /// REQ-20, Measures of the number bases: an operator has a free place on each side, every character of a function, a
    /// conversion, and a sign takes one place, and A to F are letters of their own.
    /// </summary>
    [Theory]
    [InlineData("1111 2nd base n ◀ 1 1010", "1111 and 1010")]
    [InlineData("11111 2nd base n ◀ 4 101", "11111 xnor 101")]
    [InlineData("2nd base n ◀ 6 1", "2's(1")]
    [InlineData("2nd base n ◀ 5 1 )", "not(1)")]
    [InlineData("127 2nd base n 1", "127▸Hex")]
    [InlineData("1 2nd base n ▶ 1 + 1 2nd base n ▶ 2", "1ʰ+1ᵇ")]
    [InlineData("1 2nd base n ▶ 3 + 1 2nd base n ▶ 4", "1ᵈ+1ᵒ")]
    [InlineData("2nd A 2nd B 2nd C 2nd D 2nd E 2nd F", "\uE020\uE021\uE022\uE023\uE024\uE025")]
    public void SignsOfTheBasesTakeTheirPlaces(string keys, string places) => AssertPlaces(Press(keys), places, line: 0);

    /// <summary>REQ-20, Measures of the number bases: A to F are bolder than the other letters, and the signs are drawn as h, b, d, and o.</summary>
    [Fact]
    public void HexadecimalDigitsAreBold()
    {
        for (var i = 0; i < 6; i++)
        {
            Assert.True(CountDots((char)(Symbol.FirstHexDigit + i)) > CountDots((char)('A' + i)), $"{(char)('A' + i)} is not bold");
        }

        foreach (var (sign, letter) in new[] { ('ʰ', 'h'), ('ᵇ', 'b'), ('ᵈ', 'd'), ('ᵒ', 'o') })
        {
            Assert.All(
                Enumerable.Range(0, DotFont.GlyphRows * DotFont.GlyphColumns),
                dot => Assert.Equal(
                    DotFont.IsSet(letter, dot % DotFont.GlyphColumns, dot / DotFont.GlyphColumns),
                    DotFont.IsSet(sign, dot % DotFont.GlyphColumns, dot / DotFont.GlyphColumns)));
        }

        static int CountDots(char character) => Enumerable.Range(0, DotFont.GlyphRows * DotFont.GlyphColumns)
            .Count(dot => DotFont.IsSet(character, dot % DotFont.GlyphColumns, dot / DotFont.GlyphColumns));
    }

    /// <summary>REQ-20, p. 52, 53: the menu of the number bases, and a value of HEX in RECALL VAR with its bold digits.</summary>
    [Fact]
    public void BaseMenuHasItsPlaces()
    {
        var menu = Press("2nd base n");
        AssertPlaces(menu, "CONVR", line: 0, isInverted: true, hasCursor: false);
        Assert.True(ShowsGlyph(menu, 'C', place: 11 + 4, line: 0, isInverted: false));
        Assert.True(ShowsGlyph(menu, '1', place: 0, line: 1, isInverted: true));
        Assert.True(ShowsGlyph(menu, '▸', place: 2, line: 1, isInverted: false));
        Assert.Null(menu.Cursor);

        var recall = Press("10 sto→ x enter mode ▼ ▼ ▼ ▼ ▶ enter clear 2nd recall");
        Assert.True(ShowsGlyph(recall, (char)Symbol.FirstHexDigit, place: 4, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(recall, 'h', place: 5, line: 1, isInverted: false));
    }

    /// <summary>REQ-21, Own choice Wide result: a complex result wider than the screen breaks before the sign of its imaginary part, both lines at the right.</summary>
    [Fact]
    public void WideComplexResultTakesTwoLines()
    {
        var screen = Keys.Check("Own choice: Wide result", "1.234567891 + 9.876543219 π π π enter <1.234567891+9.876543219i; |1.234567891; |+9.876543219i; >").Screen;
        var first = "1.234567891";
        var second = "+9.876543219i";
        var places = Ti30xScreen.Width / DotFont.Large.Width;
        for (var place = 0; place < first.Length; place++)
        {
            Assert.True(ShowsGlyph(screen, first[place], places - first.Length + place, line: 1, isInverted: false), $"{first[place]} of {first}");
        }

        for (var place = 0; place < second.Length; place++)
        {
            Assert.True(ShowsGlyph(screen, second[place], places - second.Length + place, line: 2, isInverted: false), $"{second[place]} of {second}");
        }
    }

    /// <summary>REQ-21, p. 60: the menu COMPLEX has the title and three items, the chosen number inverted, ↓ beside the third.</summary>
    [Fact]
    public void ComplexMenuHasItsPlaces()
    {
        var screen = Keys.Check("G p. 60", "2nd complex <COMPLEX; ›1:∠; 2:polar angle; 3↓magnitude>").Screen;
        AssertPlaces(screen, "COMPLEX", line: 0, isInverted: true, hasCursor: false);
        Assert.True(ShowsGlyph(screen, '1', place: 0, line: 1, isInverted: true));
        Assert.True(ShowsGlyph(screen, '∠', place: 2, line: 1, isInverted: false));
        Assert.True(ShowsGlyph(screen, '↓', place: 1, line: 3, isInverted: false));
        Assert.Null(screen.Cursor);
    }

    /// <summary>
    /// REQ-11, p. 4: both pages of the MODE menu, with places of 8 × 12 dots and 6 dots between two items: each
    /// character, the inverted items, the line under the chosen one, and the arrow at the right.
    /// </summary>
    [Theory]
    [InlineData("", 0, 0, "DEGREE RADIAN GRADIAN;NORMAL SCI ENG;FLOAT 0 1 2 3 4 5 6 7 8 9;REAL a+bi r∠θ", "0 0 0 0", '↓', 52)]
    [InlineData("▶ enter ▼ ▶ ▶ enter ▼ ▶ ▶ ▶ enter ▶", 2, 4, "DEGREE RADIAN GRADIAN;NORMAL SCI ENG;FLOAT 0 1 2 3 4 5 6 7 8 9;REAL a+bi r∠θ", "1 2 3 0", '↓', 52)]
    [InlineData("▼ ▼ ▶ ▶ ▶ ▶ ▶ ▶ ▶ ▶ ▶ ▶ enter", 2, 10, "DEGREE RADIAN GRADIAN;NORMAL SCI ENG;FLOAT 0 1 2 3 4 5 6 7 8 9;REAL a+bi r∠θ", "0 0 10 0", '↓', 52)]
    [InlineData("▼ ▼ ▼ ▼ ▼ ▶", 1, 1, "DEC HEX BIN OCT;MATHPRINT CLASSIC", "0 0", '↑', 0)]
    public void ModeMenuHasItsPlaces(string keys, int chosenRow, int chosenItem, string page, string setItems, char arrow, int arrowTop)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"mode {keys}");
        var screen = calculator.Screen;
        Assert.Null(screen.Cursor);

        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        var rows = page.Split(';');
        var set = setItems.Split(' ').Select(int.Parse).ToArray();
        for (var row = 0; row < rows.Length; row++)
        {
            var left = 0;
            var items = rows[row].Split(' ');
            for (var item = 0; item < items.Length; item++)
            {
                var width = 8 * items[item].Length;
                Assert.True(left + width <= Ti30xScreen.Width - 8, $"{items[item]} reaches the arrow");
                for (var column = left; column < left + width; column++)
                {
                    for (var y = 0; y < 9; y++)
                    {
                        expected[(12 * row) + y, column] =
                            IsGlyphDot(items[item][(column - left) / 8], ((column - left) % 8) - 1, y - 1) != (item == set[row]);
                    }

                    expected[(12 * row) + 10, column] = (row, item) == (chosenRow, chosenItem);
                }

                left += width + 6;
            }
        }

        for (var y = 0; y < 12; y++)
        {
            for (var x = 0; x < 8; x++)
            {
                expected[arrowTop + y, Ti30xScreen.Width - 8 + x] = IsGlyphDot(arrow, x - 1, y - 1);
            }
        }

        Assert.Equal(Draw(expected), Draw(screen.Dots));
    }

    private static bool IsGlyphDot(char character, int column, int row) =>
        column is >= 0 and < DotFont.GlyphColumns && row is >= 0 and < DotFont.GlyphRows && DotFont.IsSet(character, column, row);

    private static string Draw(bool[,] dots) => string.Join('\n', Enumerable.Range(0, dots.GetLength(0))
        .Select(row => string.Concat(Enumerable.Range(0, dots.GetLength(1)).Select(column => dots[row, column] ? '#' : '.'))));

    /// <summary>The dots of one place of the normal font in a text line: the character, or its inverse.</summary>
    private static bool ShowsGlyph(Ti30xScreen screen, char character, int place, int line, bool isInverted) =>
        ShowsGlyphAt(screen, DotFont.Large, character, place * DotFont.Large.Width, line * Ti30xScreen.LineHeight, isInverted);

    /// <summary>The same for a character of one of the fonts whose place has this upper left corner.</summary>
    private static bool ShowsGlyphAt(Ti30xScreen screen, DotFont font, char character, int left, int top, bool isInverted = false)
    {
        for (var row = 0; row < DotFont.GlyphRows; row++)
        {
            for (var column = 0; column < DotFont.GlyphColumns; column++)
            {
                var dot = screen.Dots[
                    top + font.GlyphTop + (row * font.Scale),
                    left + font.GlyphLeft + (column * font.Scale)];
                if (dot != (DotFont.IsSet(character, column, row) != isInverted))
                {
                    return false;
                }
            }
        }

        return true;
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
