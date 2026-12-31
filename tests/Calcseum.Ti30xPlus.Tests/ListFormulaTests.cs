namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-16: the formulas of the lists, where the shared file is too short, and their screens in dots (sections List formulas,
/// Measures of the list formulas, and Own choices of story 18 of ti30x-behaviour.md).
/// </summary>
public class ListFormulaTests
{
    /// <summary>The columns of the display that each list has inside its lines (Measures of the data editor).</summary>
    private static readonly int[] Columns = [0, 64, 129];

    /// <summary>G p. 45: 50 elements, the last of which can be highlighted.</summary>
    [Fact]
    public void FormulaFillsFiftyElements()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data " + string.Concat(Enumerable.Range(1, 50).Select(value => $"{value} enter ")));
        Keys.Check(
            calculator, "G p. 45", "▶ sto→ data 1 x² enter <1|›1|-------; 2|4|; 3|9|; 4|16|; [L2(1)=]1> 2nd ▼ <47|2209|; 48|2304|; 49|2401|; 50|›2500|; [L2(50)=]2500>");
    }

    /// <summary>Own choice Calculated again: each row takes its own random number.</summary>
    [Fact]
    public void EachRowTakesARandomNumber()
    {
        var calculator = Keys.Check("Own choice: Calculated again: rand", "data 1 ▼ 1 enter ▶ sto→ 2nd random 1 × data 1 [🔒L2=rand*L1] enter {DEG L1 L2 L3}");
        var first = calculator.Screen.Lines[^1];
        Keys.Press(calculator, "▼");
        Assert.NotEqual(first.Split('=')[1], calculator.Screen.Lines[^1].Split('=')[1]);
    }

    /// <summary>Own choice Long calculations: 10 elements of 1000 terms are 10000, which the limit of story 14 allows.</summary>
    [Fact]
    public void TermsOfAllElementsCountTogether() => Keys.Check(
        "Own choice: Long calculations",
        "data " + string.Concat(Enumerable.Repeat("1 ▼ ", 10))
        + "▶ sto→ math 5 x data 1 2nd , x 2nd , 1 2nd , 1000 ) enter <1|›500500|-------; 1|500500|; 1|500500|; 1|500500|; [L2(1)=]500500>");

    /// <summary>INV-3: each calculator keeps its own formulas.</summary>
    [Fact]
    public void CalculatorsKeepTheirOwnFormulas()
    {
        var first = Keys.Check("G p. 47", "data 1 enter ▶ sto→ data 1 enter <1|›1|-------; -------|-------|; ||; ||; [L2(1)=]1>");
        Keys.Check("G p. 47: no formula at the start", "data 1 enter ▶ sto→ [🔒L2=]");
        Keys.Check(first, "G p. 47", "sto→ [🔒L2=L1]");
    }

    /// <summary>Own choice: a name of a list exists only in a formula, so in any other entry it gives Syntax.</summary>
    [Fact]
    public void NameOutsideOfAFormulaGivesSyntax()
    {
        var one = Value.Exact(Rational.One);
        Values.AssertError(Ti30xError.Syntax, () => Evaluator.Evaluate(
            RowOf("L1"), one, _ => one, AngleUnit.Degree, new RandomSequence(0)));
    }

    /// <summary>
    /// Own choice Errors of a formula: Syntax comes before all other errors, so the check finds it behind a step that cannot
    /// be calculated, and nothing else.
    /// </summary>
    [Theory]
    [InlineData("L1 +", false)]
    [InlineData("1 ÷ 0 +", false)]
    [InlineData("tanh⁻¹( 1 ) )", false)]
    [InlineData("lcm( 1.5 , )", false)]
    [InlineData("sum( 1 ÷ 0 + , x , 1 , 3 )", false)]
    [InlineData("sum( 1 , 2 , 1 , 3 )", false)]
    [InlineData("sum( 1 + , x , 3 )", false)]
    [InlineData("L1 → L2", false)]
    [InlineData("L1 → x → y", false)]
    [InlineData("1 . 2 . 3", false)]
    [InlineData("1 E", false)]
    [InlineData("1 ␣ 2", false)]
    [InlineData("L1 ∠", false)]
    // Own choices of story 18 (order of the errors) and of story 5 (Input must be Real): i counts as a value in the check.
    [InlineData("i ! +", false)]
    [InlineData("1 ÷ ( L1 − L1 )", true)]
    [InlineData("⁻ 3 !", true)]
    [InlineData("( ⁻ 3 ) !", true)]
    [InlineData("⁻ 5 ⁄ 0", true)]
    [InlineData("⁻ 1 ␣ 1 ⁄ 0", true)]
    [InlineData("⁻ 2 ^ ⁻ 9 9 9", true)]
    [InlineData("⁻ 2 ˣ√ ⁻ 4", true)]
    [InlineData("√( ⁻ 4 )", true)]
    [InlineData("⁻ 3 nCr 5", true)]
    [InlineData("tanh⁻¹( 1 ) + logBASE( 1 , 1 )", true)]
    [InlineData("lcm( 1.5 )", true)]
    [InlineData("sum( 1 , x , 3 )", true)]
    [InlineData("sum( 1 ÷ 0 , x , 5 , 3 )", true)]
    [InlineData("1 E 9 9 9", true)]
    [InlineData("rand + randint( 5 , 1", true)]
    [InlineData("1 ° 3 0 ′ + 2 ʳ → rand", true)]
    [InlineData("ans + x + π + e ▸DMS", true)]

    // Own choices of story 5: i is no syntax error; its value is refused when the formula is calculated.
    [InlineData("i", true)]
    [InlineData("L1 i", true)]
    [InlineData("i !", true)]
    public void SyntaxIsCheckedWithoutValues(string formula, bool isRight)
    {
        if (isRight)
        {
            Evaluator.CheckSyntax(RowOf(formula));
        }
        else
        {
            Values.AssertError(Ti30xError.Syntax, () => Evaluator.CheckSyntax(RowOf(formula)));
        }
    }

    /// <summary>The names in a formula, each once, also inside of a function.</summary>
    [Fact]
    public void FormulaKnowsItsListsAndKeepsACopy()
    {
        var entry = RowOf("L3 × sum( x L1 , x , 1 , 3 ) + L3");
        var formula = new ListFormula(entry);
        entry.Add(new Symbol("L2"));

        Assert.Equal([0, 2], formula.Lists);
        Assert.Equal("L3*sum(xL1,x,1,3)+L3", formula.Entry.ToText());
    }

    /// <summary>
    /// The class without keys: a change calculates each list that depends on it once, after those that it needs, and no
    /// other one.
    /// </summary>
    [Fact]
    public void ChangeCalculatesTheDependentListsOnceAndInOrder()
    {
        var calculated = new List<string>();
        DataEditor data = null!;
        data = new DataEditor(formula =>
        {
            calculated.Add(formula.Entry.ToText());
            return [.. data.Lists[formula.Lists[0]]];
        });

        // L2 = L3, L1 = L3 + L2: L1 needs both, though it stands before them.
        data.MoveRight();
        data.SetFormula(new ListFormula(RowOf("L3")));
        data.MoveLeft();
        data.SetFormula(new ListFormula(RowOf("L3 + L2")));
        calculated.Clear();

        data.MoveRight();
        data.MoveRight();
        data.Put(Whole(7));
        Assert.Equal(["L3", "L3+L2"], calculated);
        Assert.All(data.Lists, list => Assert.Single(list));

        // A list with a formula is protected; Clear ALL clears L3 alone, and the others follow it.
        calculated.Clear();
        data.MoveLeft();
        data.Delete();
        data.Clear(0);
        Assert.Empty(calculated);
        data.ClearAll();
        Assert.Equal(["L3", "L3+L2"], calculated);
        Assert.All(data.Lists, Assert.Empty);

        // L3 would lead back to itself over L2.
        calculated.Clear();
        data.MoveRight();
        data.MoveRight();
        Values.AssertError(Ti30xError.Formula, () => data.SetFormula(new ListFormula(RowOf("L2"))));
        Assert.Null(data.Formula);

        // Without its formula, L2 stays as it is, and L1 still follows.
        data.ClearFormula(1);
        data.Put(Whole(1));
        Assert.Equal(["L3+L2"], calculated);
        Assert.Empty(data.Lists[1]);
    }

    /// <summary>
    /// Measures: the inverted column of L2 has the columns 65 to 125 and the rows 8 to 55 of the display; the lock stands at
    /// the columns 1 to 9 of the edit line, and L2= begins at 12. The columns of L1 and L3 are an own choice.
    /// </summary>
    [Theory]
    [InlineData("data 8 ▼ (−) 1 ▼ 4 ▼ ▶ data ▶ 1", "8|-------|-------;⁻1||;4||;-------||", 1, 65)]
    [InlineData("data 8 ▼ ▲ data ▶ 1", "8|-------|-------;-------||;||;||", 0, 1)]
    [InlineData("data 8 ▼ ▲ ▶ ▶ data ▶ 1", "8|-------|-------;-------||;||;||", 2, 130)]
    public void FormulaInvertsItsColumn(string keys, string cells, int list, int left)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, keys);

        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawLists(expected, cells);
        Invert(expected, left, 0, 61, 48);
        Assert.Equal(Text(expected, 0, 52), Text(calculator.Screen.Dots, 0, 52));

        var actual = calculator.Screen.Dots;
        var columns = Enumerable.Range(0, Ti30xScreen.Width).Where(x => Enumerable.Range(52, 12).Any(y => actual[y, x])).ToList();
        Assert.Equal(Enumerable.Range(1, 9), columns.TakeWhile(x => x < 12));
        Assert.Equal(12, columns.First(x => x > 9));
        var line = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawText(line, $"L{list + 1}=", 11, 52);
        for (var y = 52; y < Ti30xScreen.Height; y++)
        {
            for (var x = 11; x < Ti30xScreen.Width; x++)
            {
                Assert.Equal(line[y, x], actual[y, x]);
            }
        }

        // The cursor stands behind the name.
        var cursor = calculator.Screen.Cursor!;
        Assert.Equal((35, 52, 12, 8), (cursor.Left, cursor.Top, cursor.Pattern.GetLength(0), cursor.Pattern.GetLength(1)));
        Assert.True(calculator.Screen.ListMarks);
    }

    /// <summary>Measures: the inverted name has the columns 0 to 43 and the rows 60 to 71; that of an opened cell is plain.</summary>
    [Fact]
    public void NameOfACellWithAFormulaIsInverted()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data 5 enter ▶ sto→ data 1 enter");

        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawText(expected, "L2", 0, 52);
        DrawText(expected, "(", 15, 52);
        DrawText(expected, "1", 22, 52);
        DrawText(expected, ")", 29, 52);
        DrawText(expected, "=", 36, 52);
        Invert(expected, 0, 52, 44, 12);
        DrawText(expected, "5", 44, 52);
        Assert.Equal(Text(expected, 52, 64), Text(calculator.Screen.Dots, 52, 64));

        Keys.Press(calculator, "enter");
        expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawText(expected, "L2(1)=5", 0, 52);
        Assert.Equal(Text(expected, 52, 64), Text(calculator.Screen.Dots, 52, 64));
    }

    /// <summary>Measures: NAMES is a menu in the large characters, its title inverted.</summary>
    [Fact]
    public void NamesIsAMenuInLargeCharacters()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data sto→ data ▼");

        var expected = new Picture(Ti30xScreen.Width, Ti30xScreen.Height);
        string[] lines = ["NAMES", "1:L1", "2:L2", "3:L3"];
        for (var i = 0; i < lines.Length; i++)
        {
            DotFont.Large.DrawText(expected, lines[i], 0, 16 * i);
        }

        expected.Invert(0, 0, 60, 16);
        expected.Invert(0, 32, 24, 16);
        Assert.Equal(Text(expected.Dots, 0, 64), Text(calculator.Screen.Dots, 0, 64));
        Assert.False(calculator.Screen.ListMarks);
    }

    /// <summary>A long formula scrolls with its lock, as the edit line of a cell does (own choice Edit line).</summary>
    [Fact]
    public void LongFormulaScrolls()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "data sto→ 123456789012345678901234567890");
        Assert.Equal(184, calculator.Screen.Cursor!.Left);
        var expected = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        DrawText(expected, "89012345678901234567890", 0, 52);
        Assert.Equal(Text(expected, 52, 64), Text(calculator.Screen.Dots, 52, 64));
    }

    /// <summary>The symbols of the text, which stand between blanks.</summary>
    private static Row RowOf(string text) => new(text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .SelectMany(part => part == "1.5" ? ["1", ".", "5"] : part == "nCr" ? [Symbol.Combinations] : new[] { part })
        .Select(part => new Symbol(part)));

    private static Ti30xResult Whole(int value) =>
        Ti30xResult.Choose(Value.Exact(Rational.FromInteger(value)), mayBeFraction: true, converts: false);

    /// <summary>The cells without a highlight, and the lines around them.</summary>
    private static void DrawLists(bool[,] dots, string cells)
    {
        var rows = cells.Split(';');
        for (var y = 0; y < rows.Length; y++)
        {
            var texts = rows[y].Split('|');
            for (var x = 0; x < texts.Length; x++)
            {
                DrawText(dots, texts[x], Columns[x], 12 * y);
            }
        }

        for (var y = 0; y < 50; y++)
        {
            dots[y, 63] = dots[y, 128] = true;
        }

        for (var x = 0; x < Ti30xScreen.Width; x++)
        {
            dots[50, x] = true;
        }
    }

    /// <summary>Characters of 5 × 7 dots in places of 8 × 12, one column and two rows inside them.</summary>
    private static void DrawText(bool[,] dots, string text, int left, int top)
    {
        for (var i = 0; i < text.Length; i++)
        {
            for (var row = 0; row < DotFont.GlyphRows; row++)
            {
                for (var column = 0; column < DotFont.GlyphColumns; column++)
                {
                    var x = left + (8 * i) + 1 + column;
                    if (x < Ti30xScreen.Width && DotFont.IsSet(text[i], column, row))
                    {
                        dots[top + 2 + row, x] = true;
                    }
                }
            }
        }
    }

    private static void Invert(bool[,] dots, int left, int top, int width, int height)
    {
        for (var y = top; y < top + height; y++)
        {
            for (var x = left; x < left + width; x++)
            {
                dots[y, x] ^= true;
            }
        }
    }

    private static string Text(bool[,] dots, int from, int to) => string.Join('\n', Enumerable.Range(from, to - from)
        .Select(row => string.Concat(Enumerable.Range(0, dots.GetLength(1)).Select(column => dots[row, column] ? '#' : '.'))));
}
