using System.Text.RegularExpressions;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// Presses keys that are written as in ti30x-behaviour.md; <c>−</c> is the subtraction and <c>(−)</c> the negative
/// sign. A second label names its key, so 2nd is written before it: <c>2nd √</c>, <c>2nd U</c> for U n/d. Spaces
/// between the keys do not count; <c>2nd clrvar</c> is 2nd [clear var], <c>prb</c> the key ! nCr nPr, and <c>2nd data</c> 2nd [stat-reg/distr].
/// Two words are no keys: <c>wait</c> lets the three minutes pass, and <c>reopen</c> closes the calculator and opens it again from its
/// kept state. Checks in the steps:
/// <list type="bullet">
/// <item><c>[entry|result]</c>: the newest pair of the history; a result in a line of its own counts too. A line of 2nd [op] has
/// its counter before the result, <c>[4*2+3|n=1 11]</c>.</item>
/// <item><c>[entry]</c>: the entry line, or the edit line of the data editor, as <c>[L1(1)=45]</c>.</item>
/// <item><c>&lt;line; line&gt;</c>: all visible lines, see <see cref="Ti30xScreen.Lines"/>; in the MODE menu, a set item
/// stands in <c>[ ]</c>, <c>›</c> before the chosen one, and the arrow to the other page at the end of its row; in the menu
/// math, the open tab stands in <c>[ ]</c>. In the data editor, the four rows of the lists have <c>|</c> between the columns
/// and <c>›</c> before the highlighted cell, and the edit line follows: <c>&lt;45|30|-------; 55|25|; -------|›-------|; ||; L2(3)=&gt;</c>;
/// the name of a cell of a list with a formula stands in <c>[ ]</c>, and while a formula is typed, <c>›</c> stands before each cell
/// of its column: <c>&lt;8|›|-------; -1|›|; 4|›|; -------|›|; 🔒L2=9/5*L1+32&gt;</c>;
/// in its menu, in NAMES, and in that of the statistics, <c>›</c> stands before the chosen item. StatVars is <c>&lt;1-Var:L1,1; ›1:n=4; 2:x̄=52.5; 3↓Sx=5&gt;</c>,
/// with a blank for the number from the tenth value on; the setup screen has the set items in <c>[ ]</c>:
/// <c>&lt;1-VAR STATS ↑; DATA: [L1] L2 L3; FREQ: [ONE] L1 L2 L3; ›CALC&gt;</c>,
/// and that of a regression begins with <c>xDATA: [L1] L2 L3 ↑</c> and ends with its equation, <c>y=ab^x ›CALC</c>. A page of OPS is written in the same way, <c>&lt;SORT SM-LG ↑; SORT LIST: [L1] L2 L3; ›SORT&gt;</c>;
/// that with the fields of a sequence has <c>›</c> before the name of the chosen one: <c>&lt;EXPR IN x:πx ↑; ›START x:1; END x:4; STEP SIZE:1; SEQUENCE FILL&gt;</c>.
/// So are those of a distribution: <c>&lt;Binomialpdf LIST ↑; TRIALS=n=20; ›p(SUCCESS)=0.6 ↓&gt;</c>.
/// The page of a function is <c>&lt;f(x)=x(36-x) ↑↓&gt;</c>, TABLE SETUP <c>&lt;TABLE SETUP ↑; ›Start=15; Step=3; [Auto] x = ?; CALC&gt;</c>,
/// and the table has its heads, three rows, and the line below: <c>&lt;x|f(x)|; ›15|315|; 18|324|; 21|315|; x=15&gt;</c>.
/// The page of the stored operation is <c>&lt;op=*2+3 ↓&gt;</c>, and empty <c>&lt;op=; ; Enter operation.; Set op:[enter] ↓&gt;</c>.
/// The page of the expression evaluation is <c>&lt;Expr=2x+z ↓&gt;</c>, empty <c>&lt;Expr=; ; Enter Expression ↓&gt;</c>, and a question <c>&lt;x={1/4} ↑ ↓&gt;</c>.
/// The display that is off is <c>&lt;off&gt;</c>, and its status line <c>{}</c>.
/// The menus of the constants and CONVERSIONS have <c>›</c> before the chosen item, and a page of conversions before the chosen one:
/// <c>&lt;Temperature ↑; ›°F▸°C, °C▸°F; °C▸K, K▸°C&gt;</c>.</item>
/// <item><c>{2ND FIX H SCI DEG ▲ ▼ ▸ FULL}</c>: the signs of the status line, with B or O for H, ENG for SCI, and RAD or GRAD for DEG,
/// ▸ of the multi-tap, FULL for the chequered cursor, and L1 L2 L3 for the marks of the data editor.</item>
/// </list>
/// The text form of the entry is that of the plan of story 1: <c>{a/b}</c>, <c>w{a/b}</c>, <c>√{x}</c>,
/// <c>{n}√{x}</c>, <c>^{n}</c>, and in Classic <c>a⁄b</c>, <c>w␣a⁄b</c>, <c>√(x)</c>, <c>nˣ√x</c>, <c>x^n</c>, <c>x⁻¹</c>; a function is
/// <c>sin⁻¹(x)</c> or <c>P▸Rx(r,θ)</c>, a unit sign <c>30°</c>, <c>2πʳ</c>;
/// the value between the bars of abs is <c>|x|</c>, which only <c>&lt; &gt;</c> can check in the entry line, a sum or a product
/// <c>Σ_{1}^{4}(x*2)</c> or <c>Π_{1}^{5}(x)</c>, and in Classic <c>abs(x)</c>, <c>sum(x*2,x,1,4)</c>, <c>prod(x,x,1,5)</c>;
/// a logarithm or a power of e or 10 is <c>log_{2}(8)</c>, <c>e^{x}</c>, <c>⏨^{x}</c>, and in Classic <c>logBASE(8,2)</c>, <c>e^(x)</c>, <c>⏨^(x)</c>; nCr and nPr have their blanks, <c>52 nCr 5</c>; × is <c>*</c>, ÷ <c>/</c>, − <c>-</c>, and the negative sign <c>⁻</c>.
/// A physical constant is its sign, <c>2c</c>, and a conversion of units has its free place, <c>5 in▸cm</c>.
/// The signs of TYPE are <c>FFʰ</c>, <c>11ᵇ</c>, <c>5ᵈ</c>, and <c>17ᵒ</c>, because b and d are also variables.
/// </summary>
internal static class Keys
{
    private static readonly Dictionary<string, Ti30xKey> Names = new()
    {
        ["2nd"] = Ti30xKey.Second,
        ["mode"] = Ti30xKey.Mode,
        ["quit"] = Ti30xKey.Mode,
        ["delete"] = Ti30xKey.Delete,
        ["insert"] = Ti30xKey.Delete,
        ["◀"] = Ti30xKey.Left,
        ["▶"] = Ti30xKey.Right,
        ["▲"] = Ti30xKey.Up,
        ["▼"] = Ti30xKey.Down,
        ["ln"] = Ti30xKey.Logarithm,
        ["math"] = Ti30xKey.Math,
        ["data"] = Ti30xKey.Data,
        ["e□"] = Ti30xKey.PowerOfE,
        ["EE"] = Ti30xKey.Exponent,
        ["prb"] = Ti30xKey.Probability,
        ["random"] = Ti30xKey.Probability,
        ["table"] = Ti30xKey.Table,
        ["clear"] = Ti30xKey.Clear,
        ["π"] = Ti30xKey.Pi,
        ["complex"] = Ti30xKey.Pi,
        ["sin"] = Ti30xKey.Sine,
        ["cos"] = Ti30xKey.Cosine,
        ["tan"] = Ti30xKey.Tangent,
        ["÷"] = Ti30xKey.Divide,
        ["%"] = Ti30xKey.Divide,
        ["xⁿ"] = Ti30xKey.Power,
        ["ⁿ√"] = Ti30xKey.Power,
        ["n/d"] = Ti30xKey.Fraction,
        ["1/x"] = Ti30xKey.Fraction,
        ["("] = Ti30xKey.OpenParenthesis,
        [")"] = Ti30xKey.CloseParenthesis,
        ["op"] = Ti30xKey.CloseParenthesis,
        ["×"] = Ti30xKey.Multiply,
        ["constants"] = Ti30xKey.OpenParenthesis,
        ["convert"] = Ti30xKey.Digit8,
        ["set op"] = Ti30xKey.Multiply,
        ["expr-eval"] = Ti30xKey.Table,
        ["x²"] = Ti30xKey.Square,
        ["√"] = Ti30xKey.Square,
        ["U"] = Ti30xKey.Digit7,
        ["−"] = Ti30xKey.Subtract,
        ["x"] = Ti30xKey.Variable,
        ["+"] = Ti30xKey.Add,
        ["sto→"] = Ti30xKey.Store,
        ["recall"] = Ti30xKey.Store,
        ["clrvar"] = Ti30xKey.Variable,
        ["◂▸≈"] = Ti30xKey.Toggle,
        ["f◂▸d"] = Ti30xKey.Toggle,
        ["on"] = Ti30xKey.On,
        ["off"] = Ti30xKey.On,
        ["reset"] = Ti30xKey.Digit0,
        ["."] = Ti30xKey.DecimalPoint,
        ["(−)"] = Ti30xKey.Negative,
        ["answer"] = Ti30xKey.Negative,
        [","] = Ti30xKey.DecimalPoint,
        ["enter"] = Ti30xKey.Enter,
        ["base n"] = Ti30xKey.Digit9,
        ["A"] = Ti30xKey.Digit1,
        ["B"] = Ti30xKey.Digit2,
        ["C"] = Ti30xKey.Digit3,
        ["D"] = Ti30xKey.Digit4,
        ["E"] = Ti30xKey.Digit5,
        ["F"] = Ti30xKey.Digit6,
        ["0"] = Ti30xKey.Digit0,
        ["1"] = Ti30xKey.Digit1,
        ["2"] = Ti30xKey.Digit2,
        ["3"] = Ti30xKey.Digit3,
        ["4"] = Ti30xKey.Digit4,
        ["5"] = Ti30xKey.Digit5,
        ["6"] = Ti30xKey.Digit6,
        ["7"] = Ti30xKey.Digit7,
        ["8"] = Ti30xKey.Digit8,
        ["9"] = Ti30xKey.Digit9,
    };

    /// <summary>
    /// A check in brackets, angle brackets, or braces. The &gt; of the messages <c>Enter sigma&gt;0</c> and
    /// <c>Enter mu&gt;0</c> does not end it.
    /// </summary>
    public const string CheckPattern = @"\[[^\]]*\]|<(?:[^>]|>(?=0))*>|\{[^}]*\}";

    private const string Wait = "wait";
    private const string Reopen = "reopen";

    /// <summary>A check, a key, or one of the two words; the longest name counts.</summary>
    private static readonly Regex Step = new(
        $"{CheckPattern}|"
        + string.Join('|', Names.Keys.Append(Wait).Append(Reopen).OrderByDescending(name => name.Length).Select(Regex.Escape)));

    /// <summary>Presses the keys on a new calculator, checks the screens, and returns the calculator.</summary>
    public static Ti30xCalculator Check(string name, string steps) => Check(new Ti30xCalculator(), name, steps);

    /// <param name="name">Names the case in the message of a failure, together with the whole steps.</param>
    /// <returns>The calculator, or after <c>reopen</c> the new one.</returns>
    public static Ti30xCalculator Check(Ti30xCalculator calculator, string name, string steps)
    {
        var end = 0;
        var checks = 0;
        foreach (Match step in Step.Matches(steps))
        {
            Assert.True(string.IsNullOrWhiteSpace(steps[end..step.Index]), $"{name}: {steps} has an unknown key");
            end = step.Index + step.Length;
            var expected = step.Value.Length > 1 ? step.Value[1..^1] : "";
            var actual = step.Value[0] switch
            {
                '[' when expected.Contains('|') => ReadNewestPair(calculator.Screen),
                '[' => calculator.Screen.Lines[^1],
                '<' => string.Join("; ", calculator.Screen.Lines),
                '{' => ReadSigns(calculator.Screen),
                _ => null,
            };
            if (actual is not null)
            {
                Assert.True(expected == actual, $"{name}: {steps} shows {actual} after {steps[..end]}");
                checks++;
                continue;
            }

            calculator = Perform(calculator, step.Value);
        }

        Assert.True(string.IsNullOrWhiteSpace(steps[end..]), $"{name}: {steps} has an unknown key at the end");
        Assert.True(checks > 0, $"{name}: {steps} has no check");
        return calculator;
    }

    /// <summary>Presses keys without a check between them.</summary>
    /// <returns>The calculator, or after <c>reopen</c> the new one.</returns>
    public static Ti30xCalculator Press(Ti30xCalculator calculator, string keys) =>
        Split(keys).Aggregate(calculator, Perform);

    /// <summary>The keys one by one, each for a <see cref="Press"/> of its own.</summary>
    public static IEnumerable<string> Split(string keys) => Step.Matches(keys).Select(step => step.Value);

    private static Ti30xCalculator Perform(Ti30xCalculator calculator, string step)
    {
        switch (step)
        {
            case Wait:
                calculator.SwitchOff();
                return calculator;
            case Reopen:
                return new Ti30xCalculator(keptText: calculator.KeptText);
            default:
                calculator.Press(Names[step]);
                return calculator;
        }
    }

    /// <summary>
    /// The line above the entry line, joined with the one above it if it holds only the result. Directly after 2nd [op],
    /// there is no entry line and no cursor, and the last line holds the result.
    /// </summary>
    public static string ReadNewestPair(Ti30xScreen screen)
    {
        var lines = screen.Lines;
        if (screen.Cursor is not null || !lines[^1].Contains('|'))
        {
            lines = [.. lines.SkipLast(1)];
        }

        if (lines.Count == 0)
        {
            return "no pair";
        }

        // The bars of abs start a line too; a line with only the result has no second bar.
        return lines[^1].LastIndexOf('|') == 0 && lines.Count >= 2 ? lines[^2] + lines[^1] : lines[^1];
    }

    public static string ReadSigns(Ti30xScreen screen)
    {
        if (screen.IsOff)
        {
            return "";
        }

        (bool IsShown, string Text)[] signs =
        [
            (screen.Second, "2ND"), (screen.Fix, "FIX"), (screen.Base == NumberBase.Hexadecimal, "H"),
            (screen.Base == NumberBase.Binary, "B"), (screen.Base == NumberBase.Octal, "O"), (screen.Notation == Notation.Scientific, "SCI"),
            (screen.Notation == Notation.Engineering, "ENG"), (screen.Angle == AngleUnit.Degree, "DEG"),
            (screen.Angle == AngleUnit.Radian, "RAD"), (screen.Angle == AngleUnit.Gradian, "GRAD"), (screen.MoreAbove, "▲"), (screen.MoreBelow, "▼"), (screen.MultiTap, "▸"),
            (screen.CursorFull, "FULL"), (screen.ListMarks, "L1 L2 L3"),
        ];
        return string.Join(' ', signs.Where(sign => sign.IsShown).Select(sign => sign.Text));
    }
}
