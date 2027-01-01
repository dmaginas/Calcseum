using System.Text.RegularExpressions;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>REQ-04, REQ-05, REQ-09, REQ-11: Classic, where it is not a case of the shared file.</summary>
public class ClassicTests
{
    /// <summary>Sets CLASSIC, from the home screen.</summary>
    private const string SetClassic = $"{ChooseClassic} clear";

    private const string ChooseClassic = "mode ▼ ▼ ▼ ▼ ▼ ▶ enter";

    private static readonly System.Collections.Immutable.ImmutableArray<string> Functions =
    [
        "sin(", "sin⁻¹(", "sinh(", "sinh⁻¹(", "cos(", "cos⁻¹(", "tan(", "tan⁻¹(", "tanh(", Symbol.PolarToX, Symbol.PolarToY, Symbol.RectangularToR,
        Symbol.RectangularToTheta, Symbol.NaturalLogarithm, Symbol.CommonLogarithm, Symbol.LogarithmToBase, Symbol.PowerOfE, Symbol.PowerOfTen,
        Symbol.LeastCommonMultiple, Symbol.GreatestCommonDivisor, Symbol.Absolute, Symbol.Round, Symbol.WholePart, Symbol.FractionalPart, Symbol.Floor,
        Symbol.Minimum, Symbol.Maximum, Symbol.Modulo,
    ];

    private static readonly Func<char, Value> Variables = name => Value.Exact(Rational.FromInteger(name == 'x' ? 0 : -3));

    /// <summary>
    /// Own choice "From MathPrint into one line": each entry that a case of the shared file evaluates in MATHPRINT is
    /// evaluated once more after CLASSIC was set. The result, or the error, is the one of MathPrint in one line.
    /// </summary>
    [Fact]
    public void EntriesOfTheSharedCasesKeepTheirValueInOneLine()
    {
        var compared = 0;
        foreach (var row in SharedCase.ReadAll("ti-30x-plus.json").Where(row => !row.Steps.Contains(ChooseClassic, StringComparison.Ordinal)))
        {
            foreach (Match enter in Regex.Matches(row.Steps, @"(?<=^|\s)enter(?=\s|$)"))
            {
                var keys = Regex.Replace(row.Steps[..enter.Index], Keys.CheckPattern, " ");
                var inClassic = new Ti30xCalculator();
                Keys.Press(inClassic, keys);
                if (inClassic.Screen.Cursor is null || inClassic.Screen.Second || inClassic.Screen.ListMarks
                    || Regex.IsMatch(inClassic.Screen.Lines[0], @" ↑ ?↓?$|^x\||^op=|^Expr="))
                {
                    continue; // enter works in a menu, in the history, after 2nd, or in the data editor, a field of OPS or DISTR, the screens of the function table, and the page of the stored operation, which evaluate no entry, and the page and the questions of the expression evaluation, whose CLASSIC is a case of the shared file.
                }

                Keys.Press(inClassic, SetClassic);
                Assert.DoesNotContain('{', inClassic.Screen.Lines[^1]);
                Keys.Press(inClassic, "enter");

                var inMathPrint = new Ti30xCalculator();
                Keys.Press(inMathPrint, $"{keys} enter");
                var name = $"{row.Steps[..enter.Index]} enter";
                compared++;
                if (inMathPrint.Screen.Lines[0] == "Error")
                {
                    Assert.True(inMathPrint.Screen.Lines.SequenceEqual(inClassic.Screen.Lines), $"{name}: another error");
                    continue;
                }

                // The result of MathPrint, pasted in CLASSIC, is the text that the result of Classic must have.
                Keys.Press(inMathPrint, $"{SetClassic} ▲ enter");
                var expected = inMathPrint.Screen.Lines[^1].Replace('⁻', '-');
                var actual = ReadResult(inClassic.Screen);
                Assert.True(expected == actual, $"{name}: {actual} in Classic, {expected} in MathPrint");
            }
        }

        Assert.True(compared > 200, $"only {compared} entries were compared");
    }

    /// <summary>The newest result; one that is broken into two lines (Own choice of story 5: Wide result) is joined.</summary>
    private static string ReadResult(Ti30xScreen screen)
    {
        var lines = screen.Lines.SkipLast(1).ToList();
        return lines.Count >= 2 && lines[^1].LastIndexOf('|') == 0 && lines[^2].LastIndexOf('|') == 0
            ? lines[^2][1..] + lines[^1][1..]
            : Keys.ReadNewestPair(screen).Split('|')[^1];
    }

    /// <summary>
    /// The same for 5000 entries of a fixed random sequence, which also mix templates with symbols of Classic, functions,
    /// unit signs, factorials, nCr, nPr, and random numbers from the same start, in each angle unit: each that MathPrint can evaluate has the same result in one line.
    /// </summary>
    [Fact]
    public void RandomEntriesKeepTheirValueInOneLine()
    {
        var random = new Random(12);
        var compared = 0;
        for (var i = 0; i < 5_000; i++)
        {
            var entry = CreateRow(random, 3);
            var unit = (AngleUnit)random.Next(3);
            var line = ClassicForm.Of(entry);
            Assert.DoesNotContain(line.Items, item => item is Template);
            if (Evaluate(entry, unit) is { } expected)
            {
                compared++;
                var actual = Evaluate(line, unit);
                Assert.True(expected == actual, $"{entry.ToText()} is {expected} in {unit}, but {line.ToText()} is {actual}");
            }
        }

        Assert.True(compared > 1_000, $"only {compared} entries could be evaluated");
    }

    /// <summary>Own choice "From MathPrint into one line": which parts get parentheses.</summary>
    [Theory]
    [InlineData("n/d 1 ▼ 2", "1⁄2")]
    [InlineData("(−) n/d 1 ▼ 2 ▶ × n/d 3 ▼ 4", "⁻1⁄2*3⁄4")]
    [InlineData("n/d 1 ▼ 2 ▶ 2nd √ 3", "(1⁄2)√(3)")]
    [InlineData("n/d 1 ▼ 2 ▶ 3", "(1⁄2)3")]
    [InlineData("n/d 1 + 2 ▼ 2 π", "(1+2)⁄(2π)")]
    [InlineData("n/d 2nd √ 2 ▶ ▼ (−) 2 x²", "√(2)⁄⁻2²")]
    [InlineData("n/d ( 1 + 2 ▼ 3", "(1+2)⁄3")]
    [InlineData("n/d n/d 1 ▼ 2 ▶ ▼ 3", "(1⁄2)⁄3")]
    [InlineData("4 2nd U 1 ▼ 2 ▶ x²", "(4␣1⁄2)²")]
    [InlineData("2nd U (−) 4 ▶ 1 ▼ 2", "(⁻4)␣1⁄2")]
    [InlineData("3 2nd ⁿ√ 8 ▶ + 1", "3ˣ√8+1")]
    [InlineData("2 × 2nd ⁿ√ 1 + 2 ▶ 4 + 4 ▶ x²", "2*((1+2)ˣ√(4+4))²")]
    [InlineData("2nd √ 9 + 16 ▶ 3", "√(9+16)3")]
    [InlineData("10 xⁿ (−) 2", "10^⁻2")]
    [InlineData("2 xⁿ 3 ▶ xⁿ 2", "2^3^2")]
    [InlineData("2 xⁿ 3 xⁿ 2", "2^(3^2)")]
    [InlineData("2 xⁿ 3 ▶ 5", "(2^3)5")]
    [InlineData("2 xⁿ 3 ▶ x² xⁿ 2 ▶ 2nd %", "((2^3)²^2)%")]
    [InlineData("5 2nd 1/x", "1⁄5")]
    [InlineData("2 xⁿ 3 ▶ math ▶ ▶ 1", "(2^3)°")]
    [InlineData("n/d 1 ▼ 2 ▶ math ▶ ▶ 4", "(1⁄2)ʳ")]
    [InlineData("n/d 1 ▼ 2 ▶ math ▶ ▶ 6", "1⁄2▸DMS")]
    [InlineData("math ◀ 1 n/d 1 ▼ 2 ▶ 2nd , n/d 3 ▼ 4 ▶ )", "P▸Rx(1⁄2,3⁄4)")]
    [InlineData("math ◀ 1 2 2nd , (−) n/d 3 ▼ 4 ▶ )", "P▸Rx(2,⁻3⁄4)")]
    [InlineData("2 xⁿ 1 math ▶ ▶ 1 30 math ▶ ▶ 2 ▶ + 1", "2^1°30′+1")]
    [InlineData("n/d sin 30 ▼ 2", "sin(30)⁄2")]
    [InlineData("n/d 2 sin 30 ) ▼ cos 60 )", "(2sin(30))⁄cos(60)")]
    [InlineData("n/d 1 ▼ 2 ▶ e□ 3", "(1⁄2)e^(3)")]
    [InlineData("e□ 3 ▶ n/d 2", "e^(3)⁄2")]
    [InlineData("2 xⁿ 3 ▶ e□ e□ 5 ▶ xⁿ 2", "2^3⏨^(5)^2")]
    [InlineData("2 xⁿ e□ 3", "2^e^(3)")]
    [InlineData("e□ ( 1 + 2", "e^((1+2))")]
    [InlineData("ln ln ln 2 + 1 ▶ ln 5", "logBASE(ln(5),2+1)")]
    [InlineData("ln n/d 1 ▼ 2 ▶ )", "ln(1⁄2)")]
    [InlineData("n/d 1 ▼ 2 ▶ math ▶ 1 5", "(1⁄2)abs(5)")]
    [InlineData("math ▶ 1 n/d 1 ▼ 2", "abs(1⁄2)")]
    [InlineData("math ▶ 1 ( 1 + 2 ▶ xⁿ 2 ▶ 3", "(abs((1+2))^2)3")]
    [InlineData("math 5 1 ▶ n/d 8 ▼ 2 ▶ ▶ x xⁿ 2", "sum(x^2,x,1,8⁄2)")]
    [InlineData("math 6 1 ▶ 5 ▶ math ▶ 6 x 2nd , 3", "prod(min(x,3),x,1,5)")]
    [InlineData("n/d math 5 1 ▶ 2 ▶ x ▶ ▶ ▶ ▼ 3", "sum(x,x,1,2)⁄3")]
    [InlineData("math 5", "sum(,x,,)")]
    [InlineData("4 2nd U 1 ▼ 2 ▶ math 1", "4␣1⁄2▸n/d◂▸Un/d")]
    [InlineData("2 xⁿ 3 ▶ prb", "(2^3)!")]
    [InlineData("2 xⁿ 3 prb ▶ ▶ prb prb 5", "2^3! nCr 5")]
    [InlineData("n/d 6 ▼ 2 ▶ prb", "(6⁄2)!")]
    [InlineData("4 2nd U 1 ▼ 2 ▶ prb", "(4␣1⁄2)!")]
    [InlineData("3 2nd ⁿ√ 8 ▶ prb", "(3ˣ√8)!")]
    [InlineData("5 2nd 1/x prb", "(1⁄5)!")]
    [InlineData("2nd √ 9 ▶ prb", "√(9)!")]
    [InlineData("n/d 6 ▼ 2 ▶ prb prb n/d 4 ▼ 2", "6⁄2 nCr 4⁄2")]
    [InlineData("3 2nd ⁿ√ 8 ▶ prb prb prb (−) n/d 4 ▼ 2", "3ˣ√8 nPr ⁻4⁄2")]
    [InlineData("n/d 4 prb ▼ 5 prb prb 2", "4!⁄(5 nCr 2)")]
    [InlineData("n/d 2nd random 1 ▼ 2nd random 2 1 2nd , 6", "rand⁄randint(1,6)")]
    [InlineData("n/d 6 ▼ 2 ▶ 2nd base n ◀ 1 n/d 4 ▼ 2", "6⁄2 and 4⁄2")]
    [InlineData("2 xⁿ 3 ▶ 2nd base n ◀ 7 3 2nd ⁿ√ 8", "2^3 nand 3ˣ√8")]
    [InlineData("n/d 2nd F 2nd F 2nd base n ▶ 1 ▼ 2nd A 2", "FFʰ⁄A2")]
    [InlineData("n/d 1 2nd base n ◀ 2 2 ▼ 3", "(1 or 2)⁄3")]
    [InlineData("2 xⁿ 3 ▶ 2nd A", "(2^3)A")]
    [InlineData("2 xⁿ 3 ▶ 2nd base n ▶ 1", "(2^3)ʰ")]
    [InlineData("n/d 6 ▼ 2 ▶ 2nd base n 1", "6⁄2▸Hex")]
    [InlineData("n/d", "⁄")]
    [InlineData("1 + n/d 2", "1+2⁄")]
    [InlineData("2nd √", "√()")]
    [InlineData("2 xⁿ", "2^")]
    public void UnfinishedEntryIsWrittenInOneLine(string keys, string line)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"{keys} {SetClassic}");
        Assert.Equal(line, calculator.Screen.Lines[^1]);
    }

    /// <summary>Own choice: a paste that makes the entry longer than 300 symbols is refused; its form in one line counts.</summary>
    [Fact]
    public void PasteInOneLineCanBeTooLong()
    {
        // The root is one symbol in MathPrint and two in one line, √( and ).
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"2nd √ 4 enter {SetClassic} {string.Concat(Enumerable.Repeat("1", 296))} +");
        Keys.Press(calculator, "▲ ▲ enter");
        Assert.EndsWith("1+√(4)", calculator.Screen.Lines[^1]);

        Keys.Press(calculator, "◀ ◀ ◀ ▲ ▲ enter");
        Assert.Equal(["Error", "Expression", "is too long", ""], calculator.Screen.Lines);
    }

    /// <summary>
    /// Own choice "Drawing": in CLASSIC a line has 16 rows, also with x², and each symbol takes whole places; in MATHPRINT
    /// x² makes its line higher.
    /// </summary>
    [Fact]
    public void LineOfClassicHas16Rows()
    {
        var classic = Keys.Check("Own choice: Drawing", $"{SetClassic} 3 x² + 1 n/d 8 enter [3²+1⁄8|73⁄8]").Screen;
        Assert.Equal(Ti30xScreen.LineHeight, classic.Cursor!.Top);
        ShowsText(classic, "3²+1⁄8", 0);

        var mathPrint = Keys.Check("G p. 9", "3 x² enter [3²|9]").Screen;
        Assert.True(mathPrint.Cursor!.Top > Ti30xScreen.LineHeight);

        // The line keeps its height after MATHPRINT is set, and the cursor stands below it.
        var kept = Keys.Check("Own choice: Change of the mode", $"{SetClassic} 3 x² enter mode ▼ ▼ ▼ ▼ ▼ enter clear <3²|9; >").Screen;
        Assert.Equal(Ti30xScreen.LineHeight, kept.Cursor!.Top);

        var symbols = Keys.Check("Own choice: Drawing", $"{SetClassic} 2nd √ 4 2nd U 2 xⁿ 3 2nd ⁿ√ 5 2nd 1/x [√(4␣2^3ˣ√5⁻¹]").Screen;
        ShowsText(symbols, "√(4␣2^3ˣ√5⁻¹", 0);
        Assert.Equal((12 * 12, 0), (symbols.Cursor!.Left, symbols.Cursor.Top));

        // On a symbol of two places, the cursor covers both.
        var covering = Keys.Check("Own choice: Keys", $"{SetClassic} 5 2nd 1/x ◀ [5⁻¹]").Screen.Cursor!;
        Assert.Equal((12, 24), (covering.Left, covering.Pattern.GetLength(1)));
    }

    /// <summary>p. 15: the thick slash of n/d looks different from the thin one of ÷.</summary>
    [Fact]
    public void ThickSlashDiffersFromTheThinOne()
    {
        var thick = Keys.Check("G p. 15", $"{SetClassic} 1 n/d 8 [1⁄8]").Screen;
        var thin = Keys.Check("G p. 15", $"{SetClassic} 1 ÷ 8 [1/8]").Screen;

        ShowsText(thick, "1⁄8", 0);
        ShowsText(thin, "1/8", 0);
        Assert.True(CountDots(thick) > CountDots(thin));

        static int CountDots(Ti30xScreen screen) => screen.Dots.Cast<bool>().Count(isSet => isSet);
    }

    /// <summary>The characters of the normal font from the left end of a line of 16 rows.</summary>
    private static void ShowsText(Ti30xScreen screen, string text, int line)
    {
        var font = DotFont.Large;
        for (var place = 0; place < text.Length; place++)
        {
            for (var row = 0; row < DotFont.GlyphRows; row++)
            {
                for (var column = 0; column < DotFont.GlyphColumns; column++)
                {
                    var dot = screen.Dots[
                        (line * font.Height) + font.GlyphTop + (row * font.Scale),
                        (place * font.Width) + font.GlyphLeft + (column * font.Scale)];
                    Assert.True(DotFont.IsSet(text[place], column, row) == dot, $"{text[place]} of {text} is drawn otherwise");
                }
            }
        }
    }

    /// <summary>The result in one line, the error, or null for a syntax error.</summary>
    private static string? Evaluate(Row entry, AngleUnit unit)
    {
        try
        {
            var result = Evaluator.Evaluate(entry, Value.Exact(Rational.Create(2, 3)), Variables, unit, new RandomSequence(5)).Result;
            return ClassicForm.Of(result.Shown).ToText();
        }
        catch (Ti30xException exception)
        {
            return exception.Error == Ti30xError.Syntax ? null : exception.Error.ToString();
        }
    }

    /// <summary>A sum of products with small numbers; the depth limits templates and parentheses.</summary>
    private static Row CreateRow(Random random, int depth)
    {
        var row = new Row();
        var operands = random.Next(1, 4);
        for (var i = 0; i < operands; i++)
        {
            if (i > 0)
            {
                // Nothing between two operands is an implied multiplication, or joins two numbers.
                string[] operators =
                [
                    Symbol.Add, Symbol.Subtract, Symbol.Multiply, Symbol.Divide, "", "", Symbol.Power, Symbol.Root, Symbol.FractionSlash,
                    Symbol.MixedSpace, Symbol.Combinations, Symbol.Permutations,
                ];
                Add(operators[random.Next(operators.Length)]);
            }

            Add(random.Next(5) == 0 ? Symbol.Negative : "");
            AddOperand(row, random, depth);
            for (var after = random.Next(6); after < 2; after++)
            {
                string[] signs =
                [
                    Symbol.Square, Symbol.Square, Symbol.Percent, Symbol.Reciprocal, Symbol.Degree, Symbol.Degree, Symbol.Minute, Symbol.Second,
                    Symbol.Radian, Symbol.Gradian, Symbol.Factorial, Symbol.Factorial,
                ];
                if (depth > 0 && random.Next(2) == 0)
                {
                    row.Add(new PowerTemplate(CreateRow(random, depth - 1)));
                }
                else
                {
                    Add(signs[random.Next(signs.Length)]);
                }
            }
        }

        return row;

        void Add(string text)
        {
            if (text.Length > 0)
            {
                row.Add(new Symbol(text));
            }
        }
    }

    private static void AddOperand(Row row, Random random, int depth)
    {
        Row Field() => CreateRow(random, depth - 1);

        // Mostly a digit: most other bounds are no whole numbers.
        Row Bound() => random.Next(8) == 0 ? Field() : new Row(new Symbol($"{random.Next(10)}"));
        switch (random.Next(depth > 0 ? 25 : 6))
        {
            case 4:
                row.Add(new Symbol(random.Next(2) == 0 ? "x" : "y"));
                break;
            case 5:
                row.Add(new Symbol(random.Next(2) == 0 ? Symbol.Pi : Symbol.Answer));
                break;
            case 6 or 7:
                row.Add(new Symbol(random.Next(2) == 0 ? Symbol.Open : Symbol.SquareRoot));
                foreach (var item in Field().Items)
                {
                    row.Add(item.Clone());
                }

                if (random.Next(5) > 0)
                {
                    row.Add(new Symbol(Symbol.Close));
                }

                break;
            case 8 or 9:
                row.Add(new FractionTemplate(Field(), Field()));
                break;
            case 10:
                row.Add(new MixedTemplate(Field(), Field(), Field()));
                break;
            case 11:
                row.Add(new RootTemplate(null, Field()));
                break;
            case 12:
                row.Add(new RootTemplate(Field(), Field()));
                break;
            case 13:
                row.Add(new ReciprocalTemplate(Field()));
                break;
            case 16 or 17:
                row.Add(new ExponentialTemplate(isTen: random.Next(2) == 0, Field()));
                break;
            case 18:
                row.Add(new LogarithmTemplate(Field(), Field()));
                break;
            case 19:
                row.Add(new AbsoluteTemplate(Field()));
                break;
            case 20 or 21:
                row.Add(new SeriesTemplate(isProduct: random.Next(2) == 0, Bound(), Bound(), Field()));
                break;
            case 22:
                // sum( or prod( of Classic, now and then without its last argument.
                row.Add(new Symbol(random.Next(2) == 0 ? Symbol.Sum : Symbol.Product));
                Row[] parts = [Field(), new Row(new Symbol(random.Next(2) == 0 ? "x" : "y")), Bound(), Bound()];
                foreach (var item in parts.Take(random.Next(20) == 0 ? 3 : 4).SelectMany((part, i) => i > 0 ? part.Items.Prepend(new Symbol(Symbol.Comma)) : part.Items).ToList())
                {
                    row.Add(item.Clone());
                }

                row.Add(new Symbol(Symbol.Close));
                break;
            case 23:
                row.Add(new Symbol(Symbol.Random));
                break;
            case 24:
                // Mostly from a digit to a larger number, now and then with one bound only.
                Row[] bounds = [Bound(), random.Next(8) == 0 ? Field() : new Row(new Symbol("1"), new Symbol($"{random.Next(10)}"))];
                row.Add(new Symbol(Symbol.RandomInteger));
                foreach (var item in bounds.Take(random.Next(20) == 0 ? 1 : 2).SelectMany((part, i) => i > 0 ? part.Items.Prepend(new Symbol(Symbol.Comma)) : part.Items).ToList())
                {
                    row.Add(item.Clone());
                }

                row.Add(new Symbol(Symbol.Close));
                break;
            case 14 or 15:
                // Now and then with a wrong number of arguments, and without the closing parenthesis.
                var function = new Symbol(Functions[random.Next(Functions.Length)]);
                var arguments = function.Function!.Value.Arguments + (random.Next(20) == 0 ? 1 : 0);
                row.Add(function);
                for (var i = 0; i < arguments; i++)
                {
                    foreach (var item in (i > 0 ? Field().Items.Prepend(new Symbol(Symbol.Comma)) : Field().Items).ToList())
                    {
                        row.Add(item.Clone());
                    }
                }

                if (random.Next(5) > 0)
                {
                    row.Add(new Symbol(Symbol.Close));
                }

                break;
            default:
                row.Add(new Symbol($"{random.Next(10)}"));
                break;
        }
    }
}
