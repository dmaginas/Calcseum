using static Calcseum.Ti30xPlus.Tests.PageDots;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-19: the last result before the operation, the limits, and the dots of the screens (sections Measures of the stored
/// operation and Own choices of story 21 of ti30x-behaviour.md). The rows here are 8 below those of the display, which has
/// the status line.
/// </summary>
public class StoredOperationTests
{
    private const string Store = "2nd set op";

    /// <summary>Entries whose results have all the forms that a line can show.</summary>
    private static readonly Row[] Entries =
    [
        Text("11"),
        Text("⁻5"),
        Text("1+", Root("2")),
        Text(Root("8")),
        Text("⁻", Root("2")),
        Text("5π"),
        Text("⁻5π÷3+", Fraction("0", "1")),
        Text(Fraction("3", "4")),
        Text("⁻", Fraction("3", "4")),
        Text("(1+", Root("2"), ")×", Fraction("1", "2")),
        Text(Fraction("9", "2"), new Symbol(Symbol.ConvertToMixed)),
        Text("⁻", Fraction("9", "2"), new Symbol(Symbol.ConvertToMixed)),
        Text("12", new Symbol(Symbol.ConvertToFactors)),
        Text("8", new Symbol(Symbol.ConvertToFactors)),
        Text("1.5", new Symbol(Symbol.ConvertToDms)),
        Text("⁻1.5", new Symbol(Symbol.ConvertToDms)),
    ];

    /// <summary>Operations that start with each kind of item.</summary>
    private static readonly Row[] Operations =
    [
        Text("+1"), Text("−1"), Text("×2"), Text("÷2"), Text("²"), Text("%"), Text("!"), Text("°"), Text("ʳ"),
        Text(new PowerTemplate(Text("2"))), Text(new PowerTemplate(Text("2")), "²"), Text(new Symbol(Symbol.Reciprocal)),
        Text(new Symbol(Symbol.Combinations), "2"), Text(new Symbol(Symbol.Or), "2"), Text(new Symbol(Symbol.Nand), "2"), Text("2"), Text(".5"), Text("E3"), Text("(3)"), Text("π"), Text("⁻3"), Text("x"),
        Text(Root("2")), Text(Fraction("1", "2")), Text(new MixedTemplate(Text("3"), Text("1"), Text("2"))),
        Text(new RootTemplate(Text("3"), Text("8"))), Text(new ReciprocalTemplate(Text("4"))), Text(new Symbol("sin("), "30"),
        Text("^2"), Text("⁄2"), Text(new Symbol(Symbol.Root), "8"), Text("␣1⁄2"), Text(new Symbol(Symbol.Toggle)),
        Text(new Symbol(Symbol.Convert)),
    ];

    /// <summary>
    /// Own choice Applying to the last result: the line with the shown result has the value of the calculation with
    /// <c>ans</c>, in both modes, also with a result of the other one, and its parentheses are only where they are needed.
    /// </summary>
    [Fact]
    public void ShownResultKeepsTheValue()
    {
        var problems = new List<string>();

        // 7 digits, because ▸DMS rounds what the line shows. Lines with parentheses, and those that give another value without them in at least one unit: ° changes nothing in
        // DEGREE and ʳ nothing in RADIAN.
        var enclosedLines = new HashSet<string>();
        var needed = new HashSet<string>();
        foreach (var unit in new[] { AngleUnit.Degree, AngleUnit.Radian })
        {
            foreach (var entry in Entries)
            {
                var result = Evaluate(entry, Value.Exact(Rational.Zero), unit)!;
                foreach (var shown in new[] { result.Shown, ClassicForm.Of(result.Shown) })
                {
                    foreach (var operation in Operations)
                    {
                        var expected = Digits(StoredOperation.Append(Text(new Symbol(Symbol.Answer)), operation), result.Answer);
                        var enclosed = StoredOperation.Enclose(shown, operation[0]);
                        var line = StoredOperation.Append(enclosed, operation);
                        foreach (var row in new[] { line, ClassicForm.Of(line) })
                        {
                            if (Digits(row, result.Answer) is var actual && actual != expected)
                            {
                                problems.Add($"{row.ToText()} gives {actual}, not {expected} in {unit}");
                            }
                        }

                        // 1+√2␣1⁄2 is right only because all of its signs are +.
                        if (enclosed.Count > shown.Count && operation[0] is not Symbol { Text: Symbol.MixedSpace })
                        {
                            enclosedLines.Add(line.ToText());
                            if (expected == "Error" || Digits(StoredOperation.Append(shown, operation), result.Answer) != expected)
                            {
                                needed.Add(line.ToText());
                            }
                        }
                    }
                }

                string Digits(Row row, Value answer) =>
                    Evaluate(row, answer, unit) is { } value ? Ti30xResult.FormatDecimal(Ti30xNumber.RoundTo(value.Value.Number, 7).ToRational()) : "Error";
            }
        }

        problems.AddRange(enclosedLines.Except(needed).Select(line => $"{line} needs no parentheses"));
        Assert.NotEmpty(needed);
        Assert.True(problems.Count == 0, string.Join('\n', problems));
    }

    /// <summary>Own choice Errors: 299 symbols and five more are too long, and clear shows the entry as it was.</summary>
    [Fact]
    public void TooLongLineKeepsTheEntry()
    {
        var calculator = new Ti30xCalculator();
        var digits = string.Concat(Enumerable.Repeat("0", 299));
        Keys.Check(calculator, "299 symbols", $"{Store} × 2 + 3 enter {digits} 2nd op <Error; Expression; is too long; > clear [{digits}]");
        Keys.Check(calculator, "Room for one", $"{Store} clear x² enter 2nd op [{digits}²|n=1 0]");
    }

    /// <summary>Own choice Errors: the shown digits count too, 1234567890+1+…, and after the error the line is empty again.</summary>
    [Fact]
    public void TooLongShownResultKeepsTheEmptyLine()
    {
        var operation = string.Concat(Enumerable.Repeat("+ 1 ", 149));
        Keys.Check(
            "Own choice: Errors",
            $"1234567890 enter {Store} {operation} enter 2nd op <Error; Expression; is too long; > clear <1234567890; |1234567890; >");
    }

    /// <summary>Own choice Counter and History: the oldest of 37 lines goes, and the counter goes on.</summary>
    [Fact]
    public void CounterGoesOnWhenTheHistoryIsFull()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"{Store} + 1 enter 0");
        for (var i = 0; i <= Ti30xCalculator.HistoryLength; i++)
        {
            Keys.Press(calculator, "2nd op");
        }

        Assert.Equal("37+1|n=38 38", Keys.ReadNewestPair(calculator.Screen));

        // The first line, 0+1, is gone.
        for (var i = 0; i < 2 * Ti30xCalculator.HistoryLength; i++)
        {
            calculator.Press(Ti30xKey.Up);
        }

        Assert.Equal("1+1|n=2 2", calculator.Screen.Lines[0]);
    }

    /// <summary>p. 44: the name takes three places, the hint the lines 3 and 4 from the first place on, ↓ the columns 185 to 190.</summary>
    [Fact]
    public void PageStandsAsMeasured()
    {
        var expected = Dots();
        Large(expected, "op=", 0, 0);
        Large(expected, "Enter operation.", 0, 32);
        Large(expected, "Set op:[enter]", 0, 48);
        Narrow(expected, "↓", 184, 54);
        var screen = AssertDots(expected, Store);
        Assert.Equal((36, 0), (screen.Cursor!.Left, screen.Cursor.Top));
        Assert.True(screen.Dots[70 - Ti30xScreen.StatusHeight, 187]);

        expected = Dots();
        Large(expected, "op=*2+3", 0, 0);
        Narrow(expected, "↓", 184, 54);
        Assert.Equal(84, AssertDots(expected, $"{Store} × 2 + 3").Cursor!.Left);

        // Own choice Page: as on the pages of the functions, ▸ ends a wide text.
        expected = Dots();
        Large(expected, "op=+1234567890▸", 0, 0);
        Narrow(expected, "↓", 184, 54);
        AssertDots(expected, $"{Store} + 123456789012345 2nd ◀");
    }

    /// <summary>p. 44: three centred lines, the two last ones at the rows 32 and 48 of the display.</summary>
    [Fact]
    public void MessageStandsAsMeasured()
    {
        var expected = Dots();
        Large(expected, "Operation set!", 12, 0);
        Large(expected, "[2nd][op] pastes", 0, 24);
        Large(expected, "to Home Screen.", 6, 40);
        Assert.Null(AssertDots(expected, $"{Store} × 2 enter").Cursor);
    }

    /// <summary>p. 44, 45: n=1 takes the columns 132 to 155 before two digits, and ends in their row; four lines fill the screen.</summary>
    [Fact]
    public void CounterStandsAsMeasured()
    {
        const string keys = $"{Store} × 2 + 3 enter 4 2nd op";
        var expected = Dots();
        Large(expected, "4*2+3", 0, 0);
        Narrow(expected, "n=1", 132, 6);
        Large(expected, "11", 168, 0);
        Assert.Null(AssertDots(expected, keys).Cursor);

        // Own choice History: the mark covers the result alone, and the empty line is there again.
        Invert(expected, 168, 0, 24, 16);
        AssertDots(expected, $"{keys} ▲");

        expected = Dots();
        (string Entry, string Counter, string Result)[] lines =
            [("140+35", "n=5", "175"), ("175+35", "n=6", "210"), ("210+35", "n=7", "245"), ("245+35", "n=8", "280")];
        for (var i = 0; i < lines.Length; i++)
        {
            Large(expected, lines[i].Entry, 0, 16 * i);
            Narrow(expected, lines[i].Counter, 120, (16 * i) + 6);
            Large(expected, lines[i].Result, 156, 16 * i);
        }

        var screen = AssertDots(expected, $"{Store} + 35 enter 0 {string.Concat(Enumerable.Repeat("2nd op ", 8))}");
        Assert.True(screen.MoreAbove);
        Assert.False(screen.MoreBelow);
    }

    /// <summary>Own choice Room: counter, free place, and result need two free places behind the entry, and at most a whole line.</summary>
    [Theory]
    [InlineData("+ 0", "1234567", "<1234567+0; |n=1 1234567>")]
    [InlineData("+ 0", "12345", "<12345+0; |n=1 12345>")]
    [InlineData("+ 0", "1234", "<1234+0|n=1 1234>")]
    [InlineData("÷ 7 EE 30", "(−) 1", "<⁻1/7E30; |-1.428571429E-31>")]
    [InlineData("÷ 7", "1", "<1/7; |n=1 0.142857143>")]
    public void CounterNeedsRoom(string operation, string entry, string screen) =>
        Keys.Check("Own choice: Room", $"{Store} {operation} enter {entry} 2nd op {screen}");

    private static Ti30xResult? Evaluate(Row entry, Value answer, AngleUnit unit)
    {
        try
        {
            return Evaluator.Evaluate(entry, answer, _ => Value.Exact(Rational.FromInteger(3)), unit, new RandomSequence(0)).Result;
        }
        catch (Ti30xException)
        {
            return null;
        }
    }

    private static RootTemplate Root(string radicand) => new(null, Text(radicand));

    private static FractionTemplate Fraction(string numerator, string denominator) => new(Text(numerator), Text(denominator));

    /// <summary>A row of items; each character of a text is a symbol.</summary>
    private static Row Text(params object[] parts) => new(parts.SelectMany(part =>
        part is string text ? text.Select(character => (Item)new Symbol($"{character}")) : [((Item)part).Clone()]));
}
