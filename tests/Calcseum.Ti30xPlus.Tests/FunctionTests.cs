using System.Collections.Immutable;
using static Calcseum.Ti30xPlus.Tests.StatisticsTests;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-15, REQ-18: f( and g( in an entry, the checks of their texts, the equations that RegEQ→ stores, and the rows of a
/// table, where they are no case of the shared file (sections Function table and Own choices of story 4 of
/// ti30x-behaviour.md).
/// </summary>
public class FunctionTests
{
    private static readonly Value Zero = Value.Exact(Rational.Zero);

    /// <summary>Own choice Order of the errors: Syntax, an empty function, a circle, also behind another function.</summary>
    [Theory]
    [InlineData("1 +", "", "f( 1 )", Ti30xError.Syntax)]
    [InlineData("g( x ) +", "", "f( 1 )", Ti30xError.Syntax)]
    [InlineData("g( x )", "x +", "f( 1 )", Ti30xError.Syntax)]
    [InlineData("g( x )", "x → y", "f( 1 )", Ti30xError.Syntax)]
    [InlineData("i ∠", "", "f( 1 )", Ti30xError.Syntax)]
    [InlineData("g( x )", "", "f( 1 )", Ti30xError.InvalidFunction)]
    [InlineData("f( x ) + g( x )", "", "f( 1 )", Ti30xError.InvalidFunction)]
    [InlineData("g( x )", "g( x )", "f( 1 )", Ti30xError.MemoryLimit)]
    [InlineData("g( x )", "1 + f( x )", "g( 1 )", Ti30xError.MemoryLimit)]
    // Nothing is evaluated before the circle is found, not even 1÷0.
    [InlineData("f( x )", "", "1 ÷ 0 + f( 1 )", Ti30xError.MemoryLimit)]
    [InlineData("x", "", "f( )", Ti30xError.Syntax)]
    [InlineData("x", "", "f( 1 , 2 )", Ti30xError.Argument)]
    [InlineData("1 ÷ x", "", "f( 0 )", Ti30xError.DivisionByZero)]
    public void WrongFunctionGivesItsFirstError(string f, string g, string entry, Ti30xError expected) =>
        Values.AssertError(expected, () => Evaluate(f, g, entry));

    /// <summary>A function that the entry does not use may be wrong; own choice Value of f( and g(.</summary>
    [Theory]
    [InlineData("x + 1", "x +", "f( 1 )", "2")]
    [InlineData("x ² + 1", "", "2 f( 3 ) ²", "200")]
    [InlineData("x", "", "⁻ f( 3 ) ²", "⁻9")]
    [InlineData("y x", "", "f( 2 y )", "18")]
    [InlineData("x ÷ 3", "2 x", "g( f( 6 ) )", "4")]
    [InlineData("sum( x , x , 1 , 3 ) + x", "", "f( 10 )", "16")]
    [InlineData("x", "", "f( 2", "2")]
    // Own choices of story 5: a complex value goes through f, as through an entry.
    [InlineData("x ²", "", "f( i )", "⁻1")]
    [InlineData("x + i", "", "f( 1 )", "1+i")]
    public void FunctionStandsForItsTextInParentheses(string f, string g, string entry, string expected) =>
        Assert.Equal(expected, Evaluate(f, g, entry).Shown.ToText());

    /// <summary>
    /// Own choices of story 14: the sums in functions count together, also outside of a loop; one inside of a loop takes the
    /// place of its term.
    /// </summary>
    [Theory]
    [InlineData("sum( x , x , 1 , 10000 )", "f( x )", "g( 1 )", false)]
    [InlineData("sum( x , x , 1 , 10000 )", "f( x ) + f( x )", "g( 1 )", true)]
    [InlineData("sum( x , x , 1 , 5000 )", "f( x ) + f( x )", "g( 1 )", false)]
    [InlineData("sum( x , x , 1 , 5000 )", "f( x ) + f( x ) + sum( x , x , 1 , 1 )", "g( 1 )", true)]
    [InlineData("sum( x , x , 1 , 100 )", "", "sum( f( x ) , x , 1 , 100 )", false)]
    [InlineData("sum( x , x , 1 , 101 )", "", "sum( f( x ) , x , 1 , 100 )", true)]
    public void SumsInFunctionsCountTogether(string f, string g, string entry, bool breaks)
    {
        if (breaks)
        {
            Values.AssertError(Ti30xError.Break, () => Evaluate(f, g, entry));
        }
        else
        {
            Evaluate(f, g, entry);
        }
    }

    /// <summary>
    /// Own choices Nesting and Checks in an entry: 50 parentheses and functions may be open, those of the entry and of the
    /// functions counted together; more are an error and no stack overflow.
    /// </summary>
    [Theory]
    [InlineData(16, 16, 16, false)]
    [InlineData(17, 16, 16, true)]
    [InlineData(16, 17, 16, true)]
    [InlineData(16, 16, 17, true)]
    [InlineData(49, 49, 49, true)]
    public void NestingCountsAcrossTheFunctions(int inEntry, int inF, int inG, bool isTooLong)
    {
        // f( and g( are open too.
        void EvaluateDeep() => Evaluate($"{Deep(inF)}g( x )", $"{Deep(inG)}x", $"{Deep(inEntry)}f( 1 )");
        if (isTooLong)
        {
            Values.AssertError(Ti30xError.ExpressionTooLong, EvaluateDeep);
        }
        else
        {
            EvaluateDeep();
        }

        static string Deep(int count) => string.Concat(Enumerable.Repeat("cos( ", count));
    }

    /// <summary>The limit is found fast, also if every symbol of the longest entry and of f(x) calls a function.</summary>
    [Fact]
    public void ManyCallsAreCheckedOnce()
    {
        var error = Assert.Throws<Ti30xException>(() => Evaluate(
            string.Concat(Enumerable.Repeat("g( x ) ", 100)), string.Concat(Enumerable.Repeat("cos( ", 50)) + "x",
            string.Concat(Enumerable.Repeat("f( x ) ", 100))));
        Assert.Equal(Ti30xError.ExpressionTooLong, error.Error);
    }

    /// <summary>
    /// REQ-15, own choice RegEQ→: with keys, each equation goes into g(x), in the form of the set mode, and g( gives the 10
    /// digits of y′(. The coefficients are those of <see cref="RegressionTests"/>; the lines and the exact fits are an own
    /// calculation.
    /// </summary>
    [Theory]
    [InlineData(0, "1 2 3 4 5", "2 5 9 15 22", "5*x-4.4", "5*x-4.4")]
    [InlineData(1, "1 2 3 4 5", "2 5 9 15 22", "3.8*x", "3.8*x")]
    [InlineData(2, "1 2", "3 2", "2/x+1", "2/x+1")]
    [InlineData(3, "1 2 3 4 5", "2 5 9 15 22", "0.7142857142857*x²+0.7142857142857*x+0.6", "0.7142857142857*x²+0.7142857142857*x+0.6")]
    [InlineData(4, "0 1 2 3", "1 2 9 28", "1*x^{3}+0*x²+0*x+1", "1*x^3+0*x²+0*x+1")]
    [InlineData(5, "1 2 3 4 5", "2 5 9 15 22", "⁻0.54740957914+11.64222329568*ln(x)", "⁻0.54740957914+11.64222329568*ln(x)")]
    [InlineData(6, "1 2 3 4 5", "2 5 9 15 22", "1.894415293099*x^{1.483940132776}", "1.894415293099*x^1.483940132776")]
    [InlineData(7, "0 1 2 3 4", "10 14 23 35 48", "9.875259892315*1.499830732542^{x}", "9.875259892315*1.499830732542^x")]
    [InlineData(8, "0 1 2 3 4", "10 14 23 35 48", "9.875259892315*e^{0.405352256769*x}", "9.875259892315*e^(0.405352256769*x)")]
    public void EquationOfARegressionGoesIntoTheFunction(int item, string x, string y, string text, string classicText)
    {
        var regression = Regression.All[item];
        var estimate = Ti30xResult.FormatDecimal(
            Statistics.Estimate(Statistics.OfRegression(regression, Numbers(x), Numbers(y)), Statistics.EstimateY, Values.Parse("6")).Number);
        foreach (var isClassic in new[] { false, true })
        {
            var calculator = new Ti30xCalculator();
            Keys.Press(calculator, isClassic ? "mode ▼ ▼ ▼ ▼ ▼ ▶ enter clear" : "");
            Keys.Press(calculator, $"data {x.Replace(" ", " ▼ ")} ▼ ▶ {y.Replace(" ", " ▼ ")} enter");
            var toItem = string.Concat(Enumerable.Repeat("▼ ", 3 + item));
            Keys.Press(calculator, $"2nd data {toItem} enter ▼ ▼ ▼ ▶ ▶ enter enter clear table 1 ▼");
            Assert.Equal([$"g(x)={(isClassic ? classicText : text)} ↑↓"], calculator.Screen.Lines);

            Keys.Press(calculator, "2nd quit table 3 6 ) enter");
            Assert.Equal($"g(6)|{estimate}", Keys.ReadNewestPair(calculator.Screen));
        }
    }

    /// <summary>Own choice RegEQ→: signs, 0, and a coefficient with an exponent.</summary>
    [Theory]
    [InlineData(0, "-2 -5", "⁻2*x-5")]
    [InlineData(0, "0 0", "0*x+0")]
    [InlineData(2, "-1 -3", "⁻1/x-3")]
    [InlineData(3, "1 -2 -3", "1*x²-2*x-3")]
    [InlineData(4, "-1 -2 3 -4", "⁻1*x^{3}-2*x²+3*x-4")]
    [InlineData(5, "2 -3", "2-3*ln(x)")]
    [InlineData(6, "2 -3", "2*x^{⁻3}")]
    [InlineData(8, "2 -3", "2*e^{⁻3*x}")]
    [InlineData(1, "1.5E-12", "1.5E⁻12*x")]
    [InlineData(0, "1 -1.5E15", "1*x-1.5E15")]
    public void EquationHasTheSignsOfItsCoefficients(int item, string coefficients, string expected) =>
        Assert.Equal(expected, Regression.All[item].Write(Numbers(coefficients)).ToText());

    /// <summary>
    /// Own choice Columns: a row that was calculated keeps its values and their forms, also after it has left the screen, so
    /// that a random number stays. Each row is calculated only once.
    /// </summary>
    [Fact]
    public void RowsKeepTheirValuesWhileTheTableIsOpen()
    {
        var calls = 0;
        var table = new FunctionTable([1], (_, _, _) => Result(Value.Exact(Rational.FromInteger(++calls))), (Zero, Value.Exact(Rational.One)));
        Assert.Equal(3, calls);
        for (var i = 0; i < 5; i++)
        {
            table.MoveDown();
        }

        Assert.Equal((5, 3), (table.Row, table.Top));
        Assert.Equal(6, calls);
        for (var i = 0; i < 5; i++)
        {
            table.MoveUp();
        }

        table.MoveRight();
        Assert.Equal((0, 0, 1, 6), (table.Row, table.Top, table.Column, calls));
        Assert.Equal("1", table.Value!.Text);
    }

    /// <summary>Own choice Table with x = ?: three rows and no more; an empty one has no value to change.</summary>
    [Fact]
    public void TypedRowsStayWithinTheThree()
    {
        var table = new FunctionTable([0, 1], (function, x, _) => function == 0 ? Result(x) : null);
        table.MoveUp();
        table.Toggle();
        Assert.Equal((0, null), (table.Row, table.Value));
        table.Put(Result(Value.Exact(Rational.FromInteger(4))));
        table.MoveRight();
        table.MoveRight();
        table.MoveRight();
        Assert.Equal((2, null, false), (table.Column, table.Value, table.CanType));
        for (var i = 0; i < 4; i++)
        {
            table.MoveDown();
        }

        Assert.Equal((2, 0), (table.Row, table.Top));
        Assert.False(table.IsEmpty(0));
        Assert.True(table.IsEmpty(1));
    }

    /// <summary>
    /// Own choice Checks in an entry: more than 50 open parentheses, f( of the cell counted too, are an error at CALC and not
    /// in each cell, also with <c>x = ?</c>.
    /// </summary>
    [Theory]
    [InlineData(49, "", 0, false)]
    [InlineData(50, "", 0, true)]
    [InlineData(30, "table 3", 30, true)]
    public void DeepFunctionsGiveTheirErrorAtCalc(int inF, string call, int inG, bool isTooLong)
    {
        foreach (var isAsking in new[] { false, true })
        {
            var calculator = new Ti30xCalculator();
            Keys.Press(calculator, $"table 1 {Open(inF)} {call} x enter {Open(inG)} {(inG > 0 ? "x" : "")} enter ▼ ▼ {(isAsking ? "▶" : "")} enter enter");
            Assert.Equal(isTooLong ? "Expression" : isAsking ? "›||" : "›0|0|", calculator.Screen.Lines[1]);
            if (isTooLong)
            {
                Keys.Press(calculator, "clear");
                Assert.Equal("›CALC", calculator.Screen.Lines[^1]);
            }
        }

        static string Open(int count) => string.Concat(Enumerable.Repeat("( ", count));
    }

    /// <summary>
    /// Own choice Long calculations: the terms of all cells of one key press count together, and Break is shown as a
    /// message. Then the table and the typed line are as before; only another error stays in its cell. f(x) and g(x) have as
    /// many terms as x says, and Argument for an x below 1.
    /// </summary>
    [Theory]
    // CALC: the rows together, and both columns together.
    [InlineData("enter enter 3000 ▼ 300 ▼ ▼ enter <x|f(x)|; ›3000|3000|; 3300|3300|; 3600|3600|; x=3000>")]
    [InlineData("enter enter 3000 ▼ 500 ▼ ▼ enter <Error; ; Break; > clear <TABLE SETUP ↑; Start=3000; Step=500; [Auto] x = ?; ›CALC>")]
    [InlineData("enter math 5 1 ▶ x ▶ ▶ 1 enter 1600 ▼ 10 ▼ ▼ enter <x|f(x)|g(x); ›1600|1600|1600; 1610|1610|1610; 1620|1620|1620; x=1600>")]
    [InlineData("enter math 5 1 ▶ x ▶ ▶ 1 enter 1700 ▼ 10 ▼ ▼ enter <Error; ; Break; >")]
    // ▼ and ▲, twice, because no row is kept.
    [InlineData("enter enter (−) 3000 ▼ 4500 ▼ ▼ enter ▼ ▼ ▼ <Error; ; Break; > clear <x|f(x)|; -3000|Error|; 1500|1500|; ›6000|6000|; x=6000> ▼ <Error; ; Break; > clear ▲ <x|f(x)|; -3000|Error|; ›1500|1500|; 6000|6000|; x=1500>")]
    [InlineData("enter enter (−) 3000 ▼ (−) 14000 ▼ ▼ enter ▲ <Error; ; Break; > clear <x|f(x)|; ›-3000|Error|; -17000|Error|; -31000|Error|; x=-3000> ▲ <Error; ; Break; >")]
    // A typed x.
    [InlineData("enter enter ▼ ▼ ▶ enter enter 5 enter ▲ 10001 enter <Error; ; Break; > clear <x|f(x)|; ›5|5|; ||; ||; x=10001> clear 0 enter <x|f(x)|; 0|Error|; ›||; ||; x=>")]
    public void BreakChangesNothingInTheTable(string steps) => Keys.Check("Break", $"table 1 math 5 1 ▶ x ▶ ▶ 1 {steps}");

    /// <summary>Own choice List formulas: a changed function calculates no list, as a changed variable does not.</summary>
    [Fact]
    public void ChangedFunctionCalculatesNoList() => Keys.Check(
        "L2 = f(L1)",
        "table 1 x x² 2nd quit data 3 enter ▶ sto→ table 2 data 1 ) enter ▲ <3|›9|-------; -------|-------|; ||; ||; [L2(1)=]9>"
        + " table 1 clear 2 x 2nd quit data <›3|9|-------; -------|-------|; ||; ||; L1(1)=3> 4 enter <4|8|-------; ›-------|-------|; ||; ||; L1(2)=>");

    private static Ti30xResult Result(Value value) => Ti30xResult.Choose(value, mayBeFraction: true, converts: false);

    /// <summary>Evaluates an entry with the texts of the functions; y is 3, all other variables are 7.</summary>
    private static Ti30xResult Evaluate(string f, string g, string entry)
    {
        var functions = new Functions { [0] = RowOf(f), [1] = RowOf(g) };
        return Evaluator.Evaluate(
            RowOf(entry), Zero, name => Value.Exact(Rational.FromInteger(name == 'y' ? 3 : 7)), AngleUnit.Degree, new RandomSequence(0),
            functions: functions).Result;
    }

    /// <summary>Symbols with blanks between them; the digits of a number stand together.</summary>
    private static Row RowOf(string symbols) => new(symbols.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .SelectMany(part => char.IsAsciiDigit(part[0]) ? part.Select(digit => $"{digit}") : [part]).Select(symbol => new Symbol(symbol)));
}
