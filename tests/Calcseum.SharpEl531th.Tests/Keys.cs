using System.Text.RegularExpressions;

namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// Presses keys that are written as in el531th-behaviour.md; <c>−</c> is the operation. A display in brackets is
/// expected at this point: <c>[21.]</c> for the lower line, <c>[3×5+2=|17.]</c> for both. The exponent follows after a
/// space, <c>_</c> stands before the symbol with the cursor, and <c>←</c> and <c>→</c> show hidden parts. The signs of
/// the display are in braces: <c>{FIX DEG}</c>. Spaces between the keys do not count. A second label stands for 2ndF and
/// its key: <c>x⁻¹</c>, <c>%</c>; <c>archyp</c> is arc hyp, and <c>A</c> to <c>F</c>, <c>X</c>, <c>Y</c>, <c>M</c>, and
/// <c>ANS</c> are the keys with these labels. In a number base, <c>A</c> to <c>F</c>, <c>NOT</c>, <c>AND</c>, <c>OR</c>,
/// <c>XOR</c>, <c>XNOR</c>, and <c>NEG</c> need no other key, and <c>b</c>, <c>P</c>, <c>o</c>, or <c>H</c> is in the
/// braces; the digits C and A are written <c>C A</c>, because <c>CA</c> is a key. The mark for minutes is written as
/// <c>'</c>, like the high stroke. In the statistics, <c>DATA</c>, <c>(x,y)</c>, <c>x'</c>, <c>y'</c>, and after RCL or ALPHA the
/// names of the values are keys; CD is written <c>2ndF DATA</c>, because C and D are digits.
/// </summary>
internal static class Keys
{
    private static readonly Dictionary<string, El531thKey[]> Names = new()
    {
        ["."] = [El531thKey.DecimalPoint],
        ["+/−"] = [El531thKey.ChangeSign],
        ["Exp"] = [El531thKey.Exponent],
        ["+"] = [El531thKey.Add],
        ["−"] = [El531thKey.Subtract],
        ["×"] = [El531thKey.Multiply],
        ["÷"] = [El531thKey.Divide],
        ["("] = [El531thKey.OpenParenthesis],
        [")"] = [El531thKey.CloseParenthesis],
        ["="] = [El531thKey.Equals],
        ["ENT"] = [El531thKey.Equals],
        ["ON/C"] = [El531thKey.OnClear],
        ["2ndF"] = [El531thKey.SecondFunction],
        ["◀"] = [El531thKey.Left],
        ["▶"] = [El531thKey.Right],
        ["▲"] = [El531thKey.Up],
        ["▼"] = [El531thKey.Down],
        ["DEL"] = [El531thKey.Delete],
        ["SETUP"] = [El531thKey.SetUp],
        ["MODE"] = [El531thKey.Mode],
        ["HOME"] = [El531thKey.Home],
        ["RESET"] = [El531thKey.Reset],
        ["INS"] = [El531thKey.SecondFunction, El531thKey.Delete],
        ["CA"] = [El531thKey.SecondFunction, El531thKey.Mode],
        ["OFF"] = [El531thKey.SecondFunction, El531thKey.OnClear],
        ["M-CLR"] = [El531thKey.SecondFunction, El531thKey.ChangeSign],
        ["hyp"] = [El531thKey.Hyperbolic],
        ["archyp"] = [El531thKey.SecondFunction, El531thKey.Hyperbolic],
        ["sin"] = [El531thKey.Sine],
        ["sin⁻¹"] = [El531thKey.SecondFunction, El531thKey.Sine],
        ["cos"] = [El531thKey.Cosine],
        ["cos⁻¹"] = [El531thKey.SecondFunction, El531thKey.Cosine],
        ["tan"] = [El531thKey.Tangent],
        ["tan⁻¹"] = [El531thKey.SecondFunction, El531thKey.Tangent],
        ["π"] = [El531thKey.Pi],
        ["DRG"] = [El531thKey.AngularUnit],
        ["DRG▶"] = [El531thKey.SecondFunction, El531thKey.Pi],
        ["yˣ"] = [El531thKey.Power],
        ["ˣ√"] = [El531thKey.SecondFunction, El531thKey.Power],
        ["√"] = [El531thKey.SquareRoot],
        ["x²"] = [El531thKey.Square],
        ["x⁻¹"] = [El531thKey.SecondFunction, El531thKey.Square],
        ["x³"] = [El531thKey.Cube],
        ["³√"] = [El531thKey.SecondFunction, El531thKey.Cube],
        ["log"] = [El531thKey.Logarithm],
        ["10ˣ"] = [El531thKey.SecondFunction, El531thKey.Logarithm],
        ["ln"] = [El531thKey.NaturalLogarithm],
        ["eˣ"] = [El531thKey.SecondFunction, El531thKey.NaturalLogarithm],
        ["n!"] = [El531thKey.SecondFunction, El531thKey.Digit4],
        ["nCr"] = [El531thKey.SecondFunction, El531thKey.Digit5],
        ["nPr"] = [El531thKey.SecondFunction, El531thKey.Digit6],
        ["%"] = [El531thKey.SecondFunction, El531thKey.Digit1],
        ["MDF"] = [El531thKey.SecondFunction, El531thKey.Digit0],
        ["RANDOM"] = [El531thKey.SecondFunction, El531thKey.Digit7],
        [","] = [El531thKey.SecondFunction, El531thKey.Store],
        ["→rθ"] = [El531thKey.SecondFunction, El531thKey.Digit8],
        ["→xy"] = [El531thKey.SecondFunction, El531thKey.Digit9],
        ["←,→"] = [El531thKey.SecondFunction, El531thKey.Exponent],
        ["ab/c"] = [El531thKey.Fraction],
        ["d/c"] = [El531thKey.SecondFunction, El531thKey.Fraction],
        ["D°M'S"] = [El531thKey.Sexagesimal],
        ["↔DEG"] = [El531thKey.SecondFunction, El531thKey.Sexagesimal],
        ["M+"] = [El531thKey.MemoryAdd],
        ["M−"] = [El531thKey.SecondFunction, El531thKey.MemoryAdd],
        ["ALPHA"] = [El531thKey.Alpha],
        ["STO"] = [El531thKey.Store],
        ["RCL"] = [El531thKey.Recall],
        ["A"] = [El531thKey.Power],
        ["B"] = [El531thKey.SquareRoot],
        ["C"] = [El531thKey.Square],
        ["D"] = [El531thKey.Cube],
        ["E"] = [El531thKey.Logarithm],
        ["F"] = [El531thKey.NaturalLogarithm],
        ["X"] = [El531thKey.Recall],
        ["Y"] = [El531thKey.Store],
        ["M"] = [El531thKey.MemoryAdd],
        ["ANS"] = [El531thKey.Equals],
        ["▶BIN"] = [El531thKey.SecondFunction, El531thKey.Divide],
        ["▶PEN"] = [El531thKey.SecondFunction, El531thKey.Add],
        ["▶OCT"] = [El531thKey.SecondFunction, El531thKey.Subtract],
        ["▶HEX"] = [El531thKey.SecondFunction, El531thKey.Multiply],
        ["▶DEC"] = [El531thKey.SecondFunction, El531thKey.Equals],
        ["NOT"] = [El531thKey.Hyperbolic],
        ["AND"] = [El531thKey.Sine],
        ["OR"] = [El531thKey.Cosine],
        ["XOR"] = [El531thKey.Tangent],
        ["XNOR"] = [El531thKey.Pi],
        ["NEG"] = [El531thKey.ChangeSign],
        ["DATA"] = [El531thKey.MemoryAdd],
        ["(x,y)"] = [El531thKey.Store],
        ["x'"] = [El531thKey.SecondFunction, El531thKey.OpenParenthesis],
        ["y'"] = [El531thKey.SecondFunction, El531thKey.CloseParenthesis],
        ["n"] = [El531thKey.Digit0],
        ["Σxy"] = [El531thKey.Digit1],
        ["Σy"] = [El531thKey.Digit2],
        ["Σy²"] = [El531thKey.Digit3],
        ["x̄"] = [El531thKey.Digit4],
        ["sx"] = [El531thKey.Digit5],
        ["σx"] = [El531thKey.Digit6],
        ["ȳ"] = [El531thKey.Digit7],
        ["sy"] = [El531thKey.Digit8],
        ["σy"] = [El531thKey.Digit9],
        ["Σx"] = [El531thKey.DecimalPoint],
        ["Σx²"] = [El531thKey.ChangeSign],
        ["a"] = [El531thKey.OpenParenthesis],
        ["b"] = [El531thKey.CloseParenthesis],
        ["c"] = [El531thKey.Multiply],
        ["r"] = [El531thKey.Divide],
    };

    /// <summary>A display in brackets, the signs in braces, or a key; the longest name counts.</summary>
    private static readonly Regex Step = new(
        @"\[[^\]]*\]|\{[^}]*\}|" + string.Join('|', Names.Keys.OrderByDescending(name => name.Length).Select(Regex.Escape)) + "|[0-9]");

    /// <summary>A calculator whose random numbers are always the smallest ones.</summary>
    public static El531thCalculator Create() => new(_ => 0);

    /// <summary>Presses the keys on a new calculator, checks the displays, and returns the calculator.</summary>
    public static El531thCalculator Check(string name, string steps)
    {
        var calculator = Create();
        Check(calculator, name, steps);
        return calculator;
    }

    /// <summary>Presses the keys on this calculator and checks the displays.</summary>
    /// <param name="name">Names the case in the message of a failure, together with the whole steps: the source, or the
    /// group and the source of a <see cref="SharedCase"/>.</param>
    public static void Check(El531thCalculator calculator, string name, string steps)
    {
        var end = 0;
        var checks = 0;
        foreach (Match step in Step.Matches(steps))
        {
            Assert.True(string.IsNullOrWhiteSpace(steps[end..step.Index]), $"{name}: {steps} has an unknown key");
            end = step.Index + step.Length;
            var expected = step.Value.Trim('[', ']', '{', '}');
            var actual = step.Value[0] switch
            {
                '[' when expected.Contains('|') => ReadBothLines(calculator),
                '[' => ReadNumber(calculator),
                '{' => ReadSigns(calculator),
                _ => null,
            };
            if (actual is not null)
            {
                Assert.True(expected == actual, $"{name}: {steps} shows {actual} after {steps[..end]}");
                checks++;
                continue;
            }

            PressStep(calculator, step.Value);
        }

        Assert.True(string.IsNullOrWhiteSpace(steps[end..]), $"{name}: {steps} has an unknown key at the end");
        Assert.True(checks > 0, $"{name}: {steps} has no display");
    }

    /// <summary>Presses keys without a display between them.</summary>
    public static void Press(El531thCalculator calculator, string keys)
    {
        foreach (Match step in Step.Matches(keys))
        {
            PressStep(calculator, step.Value);
        }
    }

    public static string ReadBothLines(El531thCalculator calculator)
    {
        var display = calculator.Display;
        Assert.InRange(display.Equation.Length, 0, El531thDisplay.EquationPlaces);
        var equation = display.CursorPlace is { } place ? display.Equation.Insert(place, "_") : display.Equation;
        var left = display.Signs.HasFlag(DisplaySigns.MoreLeft) ? "←" : "";
        var right = display.Signs.HasFlag(DisplaySigns.MoreRight) ? "→" : "";
        return $"{left}{equation.Replace("⁻", "⁻¹").Replace("ẋ", "x̄")}{right}|{ReadNumber(calculator)}";
    }

    private static void PressStep(El531thCalculator calculator, string name)
    {
        foreach (var key in Names.TryGetValue(name, out var keys) ? keys : [(El531thKey)(name[0] - '0')])
        {
            calculator.Press(key);
        }
    }

    private static string ReadNumber(El531thCalculator calculator)
    {
        var display = calculator.Display;
        Assert.InRange(display.Number.Count(character => character is not ('.' or '\'' or '°' or '′' or '"')), 0, El531thDisplay.NumberPlaces);
        return $"{display.Number.Replace('′', '\'')} {display.Exponent}".Trim();
    }

    /// <summary>The signs without ← and →, which stand beside the equation.</summary>
    private static string ReadSigns(El531thCalculator calculator)
    {
        (DisplaySigns Sign, string Text)[] signs =
        [
            (DisplaySigns.SecondFunction, "2ndF"), (DisplaySigns.Fix, "FIX"), (DisplaySigns.Sci, "SCI"),
            (DisplaySigns.Eng, "ENG"), (DisplaySigns.Hyperbolic, "HYP"), (DisplaySigns.Alpha, "ALPHA"),
            (DisplaySigns.Deg, "DEG"), (DisplaySigns.Rad, "RAD"), (DisplaySigns.Grad, "GRAD"), (DisplaySigns.Memory, "M"),
            (DisplaySigns.MoreAbove, "▲"), (DisplaySigns.MoreBelow, "▼"),
            (DisplaySigns.Binary, "b"), (DisplaySigns.Pental, "P"), (DisplaySigns.Octal, "o"), (DisplaySigns.Hexadecimal, "H"),
            (DisplaySigns.Statistics, "STAT"),
        ];
        return string.Join(' ', signs.Where(sign => calculator.Display.Signs.HasFlag(sign.Sign)).Select(sign => sign.Text));
    }
}
