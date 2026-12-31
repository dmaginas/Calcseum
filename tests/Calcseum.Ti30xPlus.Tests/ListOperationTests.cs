namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-16: the menu OPS, where the shared file is too short, and its pages in dots (sections OPS, Measures of OPS, and Own
/// choices of story 20 of ti30x-behaviour.md). The rows here are 8 below those of the display, which has the status line.
/// </summary>
public class ListOperationTests
{
    /// <summary>Own choice Sorting: by the values, stable in both directions, and exact forms stay.</summary>
    [Fact]
    public void SortIsStableInBothDirections()
    {
        Ti30xResult[] list =
        [
            Result(Value.Exact(Rational.Create(3, 2))), Result(Value.OfPi(Rational.One)), Result(Value.Decimal(Rational.Create(3, 2))),
            Result(Value.Exact(Rational.FromInteger(-7))),
        ];

        Assert.Equal([list[3], list[0], list[2], list[1]], ListOperation.Sort(list, isDescending: false), ReferenceEqualityComparer.Instance);
        Assert.Equal([list[1], list[0], list[2], list[3]], ListOperation.Sort(list, isDescending: true), ReferenceEqualityComparer.Instance);
        Assert.Empty(ListOperation.Sort([], isDescending: true));
    }

    /// <summary>Own choice Sum: exact where + allows it; an empty list gives List Dimension (G p. 64).</summary>
    [Fact]
    public void SumStaysExact()
    {
        var quarter = Result(Value.Exact(Rational.Create(1, 4)));
        var sum = ListOperation.Sum([quarter, quarter, quarter]);

        Assert.True(sum.IsExact);
        Assert.Equal(Rational.Create(3, 4), sum.Answer.Number);
        Assert.False(ListOperation.Sum([quarter, Result(Value.Decimal(Rational.Create(1, 3)))]).IsExact);
        Values.AssertError(Ti30xError.ListDimension, () => ListOperation.Sum([]));
    }

    /// <summary>
    /// Own choices Values of a sequence and The build added: the number of elements comes from a division, for each kind of
    /// value. G p. 64: 1 to 50 elements.
    /// </summary>
    [Theory]
    [InlineData("1", "5 0", "1", 50)]
    [InlineData("1", "5 1", "1", 0)]
    [InlineData("2", "1", "1", 0)]
    [InlineData("1", "2", "⁻ 1", 0)]
    [InlineData("1", "1", "⁻ 1", 1)]
    [InlineData("0", "1", "0 . 1", 11)]
    [InlineData("0", "1", "1 ÷ 3", 4)]
    [InlineData("0", "π", "π ⁄ 7", 8)]
    [InlineData("√( 2 )", "4 √( 2 )", "√( 2 )", 4)]
    [InlineData("√( 2 )", "π", "1", 2)]
    [InlineData("⁻ 9 E 9 9", "9 E 9 9", "1 E ⁻ 9 9", 0)]
    public void StepDecidesTheNumberOfElements(string start, string end, string step, int count)
    {
        var evaluated = 0;
        Row[] fields = [RowOf("x"), RowOf(start), RowOf(end), RowOf(step)];
        IReadOnlyList<Ti30xResult> Fill() => ListOperation.Sequence(fields, (field, x, _) =>
        {
            evaluated += x is null ? 0 : 1;
            return Evaluate(field, x);
        });

        if (count == 0)
        {
            Values.AssertError(Ti30xError.ListDimension, () => Fill());
        }
        else
        {
            Assert.Equal(count, Fill().Count);
        }

        // List Dimension comes before any term.
        Assert.Equal(count, evaluated);
    }

    /// <summary>Own choice Values of a sequence: START, END, and STEP SIZE are evaluated once, EXPR for each element.</summary>
    [Fact]
    public void EachElementTakesARandomNumber()
    {
        var calculator = Keys.Check(
            "Own choice: Values of a sequence: rand", "data data ◀ 3 enter ▼ 2nd random 1 ▼ 1 ▼ 2 ▼ 1 ▼ enter ▼ {DEG L1 L2 L3}");
        var second = calculator.Screen.Lines[^1];
        Keys.Press(calculator, "▲");
        Assert.NotEqual(second.Split('=')[1], calculator.Screen.Lines[^1].Split('=')[1]);
        Keys.Check(calculator, "Own choice: Values of a sequence", "▼ ▼ [L1(3)=]");
    }

    /// <summary>Own choice Lists that follow: a new list is one change, and a protected list stays.</summary>
    [Fact]
    public void ReplacedListIsOneChange()
    {
        var calculated = 0;
        DataEditor data = null!;
        data = new DataEditor(formula =>
        {
            calculated++;
            return [.. data.Lists[formula.Lists[0]]];
        });
        data.MoveRight();
        data.SetFormula(new ListFormula(RowOf("L1")));
        calculated = 0;

        var one = Result(Value.Exact(Rational.One));
        data.Replace(0, _ => [one, one, one]);
        Assert.Equal(1, calculated);
        Assert.Equal(3, data.Lists[1].Count);
        Assert.Equal((0, 0), (data.List, data.Place));

        Values.AssertError(Ti30xError.Formula, () => data.Replace(1, _ => throw new InvalidOperationException("The check comes first.")));
        Values.AssertError(Ti30xError.Domain, () => data.Replace(0, _ => throw new Ti30xException(Ti30xError.Domain)));
        Assert.Equal(3, data.Lists[0].Count);
        Assert.Equal(1, calculated);
    }

    /// <summary>INV-3: each calculator has its own page.</summary>
    [Fact]
    public void CalculatorsHaveTheirOwnPages()
    {
        Keys.Check("Own choice: Setup screens of OPS", "data data ◀ 4 ▶ enter <SUM LIST ↑; SUM LIST: L1 [L2] L3; ›CALC>");
        Keys.Check("Own choice: Setup screens of OPS", "data data ◀ 4 <SUM LIST ↑; SUM LIST: ›[L1] L2 L3; CALC>");
    }

    /// <summary>Own choice Setup screens of OPS: 2nd [reset] 2 from a field drops the page too.</summary>
    [Fact]
    public void ResetDropsThePage() =>
        Keys.Check("Own choice: Reset", "data data ◀ 3 enter 5 2nd 0 2 clear data <›-------|-------|-------; ||; ||; ||; L1(1)=>");

    /// <summary>Measures: page 1 of SEQUENCE FILL.</summary>
    [Fact]
    public void FirstPageOfASequenceStandsAsMeasured()
    {
        var expected = Dots();
        Narrow(expected, "SEQUENCE FILL", 0, 0);
        Invert(expected, 0, 0, 101, 12);
        Narrow(expected, "↑", 184, 0);
        Narrow(expected, "FILL LIST:", 5, 13);
        Lists(expected, 82, 2);
        Narrow(expected, "1≤dim(list)≤50", 0, 52);
        Underline(expected, 0, 63, 112);
        Narrow(expected, "↓", 184, 52);
        AssertDots(expected, "data data ◀ 3 ▶ ▶ enter");
    }

    /// <summary>Measures: page 2 of SEQUENCE FILL, with SEQUENCE FILL inverted at the columns 90 to 191.</summary>
    [Fact]
    public void SecondPageOfASequenceStandsAsMeasured()
    {
        var expected = Dots();
        DrawFields(expected, "πx", "1", "4", "1");
        Narrow(expected, "SEQUENCE FILL", 91, 52);
        Invert(expected, 90, 52, 102, 12);
        var screen = AssertDots(expected, "data data ◀ 3 enter ▼ π x enter 1 enter 4 enter 1 enter");
        Assert.Null(screen.Cursor);
        Assert.False(screen.ListMarks);
    }

    /// <summary>Own choice Fields of a sequence: the cursor at the start of an untouched text, and behind a typed one.</summary>
    [Fact]
    public void ChosenFieldShowsTheCursor()
    {
        var expected = Dots();
        DrawFields(expected, "", "1", "1", "1");
        Narrow(expected, "SEQUENCE FILL", 91, 52);
        var screen = AssertDots(expected, "data data ◀ 3 enter ▼ ▼ ▼");
        Assert.Equal((72, 26), (screen.Cursor!.Left, screen.Cursor.Top));

        expected = Dots();
        DrawFields(expected, "", "1", "123", "1");
        Narrow(expected, "SEQUENCE FILL", 91, 52);
        screen = AssertDots(expected, "data data ◀ 3 enter ▼ ▼ ▼ 123");
        Assert.Equal((96, 26), (screen.Cursor!.Left, screen.Cursor.Top));
    }

    /// <summary>Own choice Fields of a sequence: a long text scrolls while it is chosen, and is cut off with ▸ otherwise.</summary>
    [Fact]
    public void LongFieldScrollsOrIsCutOff()
    {
        var expected = Dots();
        DrawFields(expected, "5678901234567", "1", "1", "1");
        Narrow(expected, "SEQUENCE FILL", 91, 52);
        var screen = AssertDots(expected, "data data ◀ 3 enter ▼ 12345678901234567");
        Assert.Equal((176, 0), (screen.Cursor!.Left, screen.Cursor.Top));

        expected = Dots();
        DrawFields(expected, "1234567890123▸", "1", "1", "1");
        Narrow(expected, "SEQUENCE FILL", 91, 52);
        AssertDots(expected, "data data ◀ 3 enter ▼ 12345678901234567 ▼");
    }

    /// <summary>Measures: SUM LIST, and own choice Sorting: the sorts have its places.</summary>
    [Theory]
    [InlineData("4", "SUM LIST", "SUM LIST:", 8, "CALC")]
    [InlineData("1", "SORT SM-LG", "SORT LIST:", 0, "SORT")]
    [InlineData("2", "SORT LG-SM", "SORT LIST:", 0, "SORT")]
    public void PageOfASumOrASortStandsAsMeasured(string item, string title, string label, int left, string action)
    {
        var expected = Dots();
        Narrow(expected, title, 0, 0);
        Invert(expected, 0, 0, (8 * title.Length) - 3, 12);
        Narrow(expected, "↑", 184, 0);
        Narrow(expected, label, left, 13);
        Lists(expected, 77, 1);
        Narrow(expected, action, 160, 52);
        Invert(expected, 160, 52, 32, 12);
        AssertDots(expected, $"data data ◀ {item} ▶ enter");
    }

    /// <summary>Measures: after CALC, as p. 41 shows it, with … at the columns 184 to 188.</summary>
    [Fact]
    public void SumStandsAsMeasured()
    {
        var expected = Dots();
        DrawTotal(expected, "0.0758915335");
        Narrow(expected, "…", 183, 13);
        Invert(expected, 120, 26, 8, 12);
        Narrow(expected, "DONE", 160, 52);
        Invert(expected, 159, 52, 33, 12);
        AssertDots(expected, "data 4.230370987868 EE (−) 5 ▼ .004854350708579 ▼ .07099487911296 enter data ◀ 4 enter enter ▶ ▶ ▶ ▶ enter");
        Assert.Equal([184, 186, 188], Enumerable.Range(180, 12).Where(x => expected[21, x]));
    }

    /// <summary>Own choice Setup screens of OPS: a line under an item shows the chosen place.</summary>
    [Fact]
    public void ChosenVariableHasALine()
    {
        var expected = Dots();
        DrawTotal(expected, "7");
        Invert(expected, 52, 26, 16, 12);
        Underline(expected, 76, 37, 8);
        Narrow(expected, "DONE", 160, 52);
        AssertDots(expected, "data 7 enter data ◀ 4 enter enter ▶");
    }

    /// <summary>The message as p. 64 shows it, with ≤ of our own font.</summary>
    [Fact]
    public void EachCharacterOfThePagesIsDrawn()
    {
        foreach (var character in "≤…↑↓▸")
        {
            Assert.Contains(true, from row in Enumerable.Range(0, DotFont.GlyphRows)
                                  from column in Enumerable.Range(0, DotFont.GlyphColumns)
                                  select DotFont.IsSet(character, column, row));
        }
    }

    private static Ti30xScreen AssertDots(bool[,] expected, string keys)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, keys);
        Assert.Equal(Text(expected), Text(calculator.Screen.Dots));
        return calculator.Screen;
    }

    private static void DrawFields(bool[,] dots, params string[] texts)
    {
        (string Name, int Left)[] names = [("EXPR IN x", 0), ("START x", 14), ("END x", 30), ("STEP SIZE", 0)];
        for (var i = 0; i < names.Length; i++)
        {
            Narrow(dots, names[i].Name, names[i].Left, 13 * i);
            Narrow(dots, ":", 67, 13 * i);
            Narrow(dots, texts[i], 72, 13 * i);
        }

        Narrow(dots, "↑", 184, 0);
    }

    private static void DrawTotal(bool[,] dots, string sum)
    {
        Narrow(dots, "SUM LIST", 0, 0);
        Invert(dots, 0, 0, 61, 12);
        Narrow(dots, "↑", 184, 0);
        Narrow(dots, "SUM OF LIST=", 0, 13);
        Narrow(dots, sum, 91, 13);
        Narrow(dots, "STORE:", 4, 26);
        (string Name, int Left)[] items =
            [("No", 52), ("x", 76), ("y", 92), ("z", 106), ("t", 120), ("a", 135), ("b", 149), ("c", 164), ("d", 178)];
        foreach (var (name, left) in items)
        {
            Narrow(dots, name, left, 26);
        }
    }

    /// <summary>L1, L2, and L3 in steps of 24 dots, one of them inverted over 16.</summary>
    private static void Lists(bool[,] dots, int left, int set)
    {
        for (var list = 0; list < 3; list++)
        {
            Narrow(dots, $"L{list + 1}", left + (24 * list), 13);
        }

        Invert(dots, left + (24 * set), 13, 16, 12);
    }

    private static bool[,] Dots() => new bool[Ti30xScreen.Height, Ti30xScreen.Width];

    /// <summary>Characters in places of 8 × 12; a blank takes 5 dots, a colon and a point 4.</summary>
    private static void Narrow(bool[,] dots, string text, int left, int top)
    {
        foreach (var character in text)
        {
            var isPoint = character is '.' or ':';
            for (var row = 0; row < DotFont.GlyphRows; row++)
            {
                for (var column = 0; column < DotFont.GlyphColumns; column++)
                {
                    if (character != ' ' && DotFont.IsSet(character, column, row))
                    {
                        dots[top + 2 + row, left + (isPoint ? 0 : 1) + column] = true;
                    }
                }
            }

            left += isPoint ? 4 : character == ' ' ? 5 : 8;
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

    private static void Underline(bool[,] dots, int left, int top, int width)
    {
        for (var x = left; x < left + width; x++)
        {
            dots[top, x] = true;
        }
    }

    private static string Text(bool[,] dots) => string.Join('\n', Enumerable.Range(0, dots.GetLength(0))
        .Select(row => string.Concat(Enumerable.Range(0, dots.GetLength(1)).Select(column => dots[row, column] ? '#' : '.'))));

    private static Row RowOf(string text) => new(text.Split(' ').Select(part => new Symbol(part)));

    private static Ti30xResult Result(Value value) => Ti30xResult.Choose(value, mayBeFraction: true, converts: false);

    private static Ti30xResult Evaluate(Row field, Value? x)
    {
        var zero = Value.Exact(Rational.Zero);
        return Evaluator.Evaluate(field, zero, _ => x ?? zero, AngleUnit.Degree, new RandomSequence(0)).Result;
    }
}
