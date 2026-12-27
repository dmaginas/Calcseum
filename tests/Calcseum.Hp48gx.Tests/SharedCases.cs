using System.Text.Json;
using System.Text.Json.Serialization;

namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// One case of <c>tests/cases/hp-48gx.json</c>. Each starts with the empty stack after the first start, and names the
/// pages of the guides of HP: UG and QSG as in hp48gx-behaviour.md, section 2, which has the same numbers of the cases.
/// </summary>
internal sealed record SharedCase(string Id, string Source, CaseStep[] Steps)
{
    public static SharedCase[] ReadAll()
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "hp-48gx.json"));
        return JsonSerializer.Deserialize<SharedCase[]>(file, Options)!;
    }

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };
}

/// <summary>Keys, and what the display shows after them. What the guide does not print is left out.</summary>
/// <param name="Keys">The keys as <see cref="KeyText"/> reads them.</param>
/// <param name="Lines">
/// The last lines above the menu, with one space instead of several. <c>◆</c> is the cursor. A line that ends with
/// <c>…</c> has to begin like this; <c>≈</c> before the number means that the guide prints it rounded.
/// </param>
/// <param name="Text">Instead of <paramref name="Lines"/>: the last lines joined, if the guide does not show where they break.</param>
/// <param name="Shows">Texts that stand anywhere in the display, for example a message.</param>
/// <param name="Menu">The labels of the menu from the left; labels that the guide does not prove are left out at the end.</param>
internal sealed record CaseStep(
    string Keys, string[]? Lines = null, string? Text = null, string[]? Shows = null, string[]? Menu = null)
{
    [JsonIgnore]
    public bool ExpectsSomething => Lines?.Length > 0 || Text?.Length > 0 || Shows?.Length > 0 || Menu?.Length > 0;
}

/// <summary>One key press, or a menu key that is found by its label.</summary>
internal readonly record struct KeyPress(Hp48gxKey Key, string? Label = null);

/// <summary>
/// Reads keys as text, separated by spaces: a number is typed digit by digit, <c>LS(EVAL)</c> is the left shift and
/// then EVAL, <c>RS(..)</c> the same with the right shift, <c>[REAL]</c> the menu key with this label, and a capital
/// letter the key with this letter, for example <c>α X</c>. A to F are also the six menu keys.
/// </summary>
internal static class KeyText
{
    private static readonly Dictionary<string, Hp48gxKey> Names = new()
    {
        ["MTH"] = Hp48gxKey.Mth, ["PRG"] = Hp48gxKey.Prg, ["CST"] = Hp48gxKey.Cst, ["VAR"] = Hp48gxKey.Var,
        ["▲"] = Hp48gxKey.Up, ["NXT"] = Hp48gxKey.Nxt, ["'"] = Hp48gxKey.Tick, ["STO"] = Hp48gxKey.Sto,
        ["EVAL"] = Hp48gxKey.Eval, ["◀"] = Hp48gxKey.Left, ["▼"] = Hp48gxKey.Down, ["▶"] = Hp48gxKey.Right,
        ["SIN"] = Hp48gxKey.Sin, ["COS"] = Hp48gxKey.Cos, ["TAN"] = Hp48gxKey.Tan, ["√x"] = Hp48gxKey.SquareRoot,
        ["yˣ"] = Hp48gxKey.Power, ["1/x"] = Hp48gxKey.Reciprocal, ["ENTER"] = Hp48gxKey.Enter,
        ["+/-"] = Hp48gxKey.ChangeSign, ["EEX"] = Hp48gxKey.EnterExponent, ["DEL"] = Hp48gxKey.Delete,
        ["←"] = Hp48gxKey.Backspace, ["α"] = Hp48gxKey.Alpha, ["÷"] = Hp48gxKey.Divide, ["LS"] = Hp48gxKey.LeftShift,
        ["×"] = Hp48gxKey.Multiply, ["RS"] = Hp48gxKey.RightShift, ["−"] = Hp48gxKey.Subtract, ["ON"] = Hp48gxKey.On,
        ["SPC"] = Hp48gxKey.Space, ["+"] = Hp48gxKey.Add,
    };

    private static readonly Hp48gxKey[] Digits =
    [
        Hp48gxKey.Digit0, Hp48gxKey.Digit1, Hp48gxKey.Digit2, Hp48gxKey.Digit3, Hp48gxKey.Digit4,
        Hp48gxKey.Digit5, Hp48gxKey.Digit6, Hp48gxKey.Digit7, Hp48gxKey.Digit8, Hp48gxKey.Digit9,
    ];

    /// <summary>The keys with the letters A to Z (hp48gx-behaviour.md, section 1).</summary>
    private static readonly Hp48gxKey[] Letters =
    [
        Hp48gxKey.A, Hp48gxKey.B, Hp48gxKey.C, Hp48gxKey.D, Hp48gxKey.E, Hp48gxKey.F,
        Hp48gxKey.Mth, Hp48gxKey.Prg, Hp48gxKey.Cst, Hp48gxKey.Var, Hp48gxKey.Up, Hp48gxKey.Nxt,
        Hp48gxKey.Tick, Hp48gxKey.Sto, Hp48gxKey.Eval, Hp48gxKey.Left, Hp48gxKey.Down, Hp48gxKey.Right,
        Hp48gxKey.Sin, Hp48gxKey.Cos, Hp48gxKey.Tan, Hp48gxKey.SquareRoot, Hp48gxKey.Power, Hp48gxKey.Reciprocal,
        Hp48gxKey.ChangeSign, Hp48gxKey.EnterExponent,
    ];

    public static IEnumerable<KeyPress> Parse(string keys) =>
        keys.Split(' ', StringSplitOptions.RemoveEmptyEntries).SelectMany(ParseWord);

    private static IEnumerable<KeyPress> ParseWord(string word)
    {
        if (word.Length > 2 && word[0] == '[' && word[^1] == ']')
        {
            return [new KeyPress(default, word[1..^1])];
        }

        if (word.Length > 4 && word[2] == '(' && word[^1] == ')' && word[..2] is "LS" or "RS")
        {
            return [new KeyPress(Names[word[..2]]), .. ParseWord(word[3..^1])];
        }

        if (Names.TryGetValue(word, out var key))
        {
            return [new KeyPress(key)];
        }

        if (word is [>= 'A' and <= 'Z'])
        {
            return [new KeyPress(Letters[word[0] - 'A'])];
        }

        return word.All(c => char.IsAsciiDigit(c) || c == '.')
            ? word.Select(c => new KeyPress(c == '.' ? Hp48gxKey.Point : Digits[c - '0'])).ToArray()
            : throw new FormatException($"There is no key {word}.");
    }
}
