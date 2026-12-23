namespace Calcseum.Hp35.Tests;

/// <summary>Presses keys that are written as in hp35-behaviour.md, separated by spaces: <c>15.6 EEX CHS 12 ↑</c>.</summary>
internal static class Keys
{
    private static readonly Dictionary<string, Hp35Key> Names = new()
    {
        ["."] = Hp35Key.DecimalPoint,
        ["CHS"] = Hp35Key.ChangeSign,
        ["EEX"] = Hp35Key.EnterExponent,
        ["↑"] = Hp35Key.Enter,
        ["CLx"] = Hp35Key.ClearX,
        ["CLR"] = Hp35Key.Clear,
        ["R↓"] = Hp35Key.RollDown,
        ["x⇄y"] = Hp35Key.ExchangeXY,
        ["+"] = Hp35Key.Add,
        ["−"] = Hp35Key.Subtract,
        ["×"] = Hp35Key.Multiply,
        ["÷"] = Hp35Key.Divide,
        ["x^y"] = Hp35Key.Power,
        ["log"] = Hp35Key.CommonLogarithm,
        ["ln"] = Hp35Key.NaturalLogarithm,
        ["e^x"] = Hp35Key.Exponential,
        ["√x"] = Hp35Key.SquareRoot,
        ["arc"] = Hp35Key.Arc,
        ["sin"] = Hp35Key.Sine,
        ["cos"] = Hp35Key.Cosine,
        ["tan"] = Hp35Key.Tangent,
        ["1/x"] = Hp35Key.Reciprocal,
        ["STO"] = Hp35Key.Store,
        ["RCL"] = Hp35Key.Recall,
        ["π"] = Hp35Key.Pi,
    };

    public static IEnumerable<Hp35Key> Parse(string keys) =>
        keys.Split(' ', StringSplitOptions.RemoveEmptyEntries).SelectMany(ParseWord);

    /// <summary>Presses the keys and returns the display after each one.</summary>
    public static List<string> Press(this Hp35Calculator calculator, string keys)
    {
        var displays = new List<string>();
        foreach (var key in Parse(keys))
        {
            calculator.Press(key);
            displays.Add(ReadDisplay(calculator));
        }

        return displays;
    }

    /// <summary>The display without dark positions; <c>|</c> stands before the exponent, <c>*</c> means blinking.</summary>
    public static string ReadDisplay(Hp35Calculator calculator) => Shorten(calculator.Display, calculator.IsBlinking);

    public static string Shorten(string display, bool isBlinking)
    {
        Assert.Equal(15, display.Length);
        var exponent = display[12..].Trim();
        return (isBlinking ? "*" : "")
            + display[..12].Trim()
            + (exponent.Length == 0 ? "" : "|" + exponent);
    }

    private static IEnumerable<Hp35Key> ParseWord(string word) =>
        Names.TryGetValue(word, out var key)
            ? [key]
            : word.Select(c => c == '.' ? Hp35Key.DecimalPoint : Hp35Key.Digit0 + (c - '0'));
}
