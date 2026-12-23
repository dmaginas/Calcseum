using System.Text.RegularExpressions;

namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// Presses keys that are written as in el531th-behaviour.md; <c>−</c> is the operation. A display in brackets is
/// expected at this point: <c>[21.]</c> for the lower line, <c>[3×5+2=|17.]</c> for both. The exponent follows after a
/// space, <c>_</c> stands before the symbol with the cursor, and <c>←</c> and <c>→</c> show hidden parts. The signs of
/// the display are in braces: <c>{FIX DEG}</c>. Spaces between the keys do not count.
/// </summary>
internal static partial class Keys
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
    };

    /// <summary>Presses the keys on a new calculator, checks the displays, and returns the calculator.</summary>
    public static El531thCalculator Check(string source, string steps)
    {
        var calculator = new El531thCalculator();
        Check(calculator, source, steps);
        return calculator;
    }

    public static void Check(El531thCalculator calculator, string source, string steps)
    {
        var end = 0;
        var checks = 0;
        foreach (Match step in Step().Matches(steps))
        {
            Assert.True(string.IsNullOrWhiteSpace(steps[end..step.Index]), $"Unknown key in {steps}");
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
                Assert.True(expected == actual, $"{source}: {steps[..end]} shows {actual}");
                checks++;
                continue;
            }

            foreach (var key in Names.TryGetValue(step.Value, out var keys) ? keys : [(El531thKey)(step.Value[0] - '0')])
            {
                calculator.Press(key);
            }
        }

        Assert.True(string.IsNullOrWhiteSpace(steps[end..]) && checks > 0, $"Unknown key or no display in {steps}");
    }

    public static string ReadBothLines(El531thCalculator calculator)
    {
        var display = calculator.Display;
        Assert.InRange(display.Equation.Length, 0, El531thDisplay.EquationPlaces);
        var equation = display.CursorPlace is { } place ? display.Equation.Insert(place, "_") : display.Equation;
        var left = display.Signs.HasFlag(DisplaySigns.MoreLeft) ? "←" : "";
        var right = display.Signs.HasFlag(DisplaySigns.MoreRight) ? "→" : "";
        return $"{left}{equation}{right}|{ReadNumber(calculator)}";
    }

    private static string ReadNumber(El531thCalculator calculator)
    {
        var display = calculator.Display;
        Assert.InRange(display.Number.Count(character => character is not ('.' or '\'')), 0, El531thDisplay.NumberPlaces);
        return $"{display.Number} {display.Exponent}".Trim();
    }

    /// <summary>The signs without ← and →, which stand beside the equation.</summary>
    private static string ReadSigns(El531thCalculator calculator)
    {
        (DisplaySigns Sign, string Text)[] signs =
        [
            (DisplaySigns.SecondFunction, "2ndF"), (DisplaySigns.Fix, "FIX"), (DisplaySigns.Sci, "SCI"),
            (DisplaySigns.Eng, "ENG"), (DisplaySigns.Deg, "DEG"), (DisplaySigns.MoreAbove, "▲"), (DisplaySigns.MoreBelow, "▼"),
        ];
        return string.Join(' ', signs.Where(sign => calculator.Display.Signs.HasFlag(sign.Sign)).Select(sign => sign.Text));
    }

    [GeneratedRegex(@"\[[^\]]*\]|\{[^}]*\}|\+/−|Exp|ENT|ON/C|2ndF|DEL|SETUP|MODE|HOME|RESET|INS|CA|OFF|M-CLR|[0-9.+−×÷()=◀▶▲▼]")]
    private static partial Regex Step();
}
