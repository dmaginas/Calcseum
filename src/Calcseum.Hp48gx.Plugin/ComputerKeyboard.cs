using Avalonia.Input;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>Finds the calculator key for a key of the computer keyboard (hp48gx-behaviour.md, section 6).</summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    /// <summary>In this order, the keys carry the white letters A to Z.</summary>
    private static readonly Hp48gxKey[] Letters =
    [
        Hp48gxKey.A, Hp48gxKey.B, Hp48gxKey.C, Hp48gxKey.D, Hp48gxKey.E, Hp48gxKey.F,
        Hp48gxKey.Mth, Hp48gxKey.Prg, Hp48gxKey.Cst, Hp48gxKey.Var, Hp48gxKey.Up, Hp48gxKey.Nxt,
        Hp48gxKey.Tick, Hp48gxKey.Sto, Hp48gxKey.Eval, Hp48gxKey.Left, Hp48gxKey.Down, Hp48gxKey.Right,
        Hp48gxKey.Sin, Hp48gxKey.Cos, Hp48gxKey.Tan, Hp48gxKey.SquareRoot, Hp48gxKey.Power, Hp48gxKey.Reciprocal,
        Hp48gxKey.ChangeSign, Hp48gxKey.EnterExponent,
    ];

    private static readonly Hp48gxKey[] Digits =
    [
        Hp48gxKey.Digit0, Hp48gxKey.Digit1, Hp48gxKey.Digit2, Hp48gxKey.Digit3, Hp48gxKey.Digit4,
        Hp48gxKey.Digit5, Hp48gxKey.Digit6, Hp48gxKey.Digit7, Hp48gxKey.Digit8, Hp48gxKey.Digit9,
    ];

    public static Hp48gxKey? Find(KeyEventArgs e)
    {
        if ((e.KeyModifiers & CommandModifiers) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => Hp48gxKey.Enter,
            Key.Back => Hp48gxKey.Backspace,
            Key.Delete => Hp48gxKey.Delete,
            Key.Escape => Hp48gxKey.On,
            Key.Home => Hp48gxKey.Alpha,
            Key.PageUp => Hp48gxKey.LeftShift,
            Key.PageDown => Hp48gxKey.RightShift,
            Key.Left => Hp48gxKey.Left,
            Key.Right => Hp48gxKey.Right,
            Key.Up => Hp48gxKey.Up,
            Key.Down => Hp48gxKey.Down,
            _ => Find(e.KeySymbol),
        };
    }

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    private static Hp48gxKey? Find(string? character) => character switch
    {
        [>= '0' and <= '9'] => Digits[character[0] - '0'],
        [>= 'a' and <= 'z'] => Letters[character[0] - 'a'],
        [>= 'A' and <= 'Z'] => Letters[character[0] - 'A'],
        "." or "," => Hp48gxKey.Point, // The number pad has a comma on some layouts.
        "+" => Hp48gxKey.Add,
        "-" => Hp48gxKey.Subtract,
        "*" => Hp48gxKey.Multiply,
        "/" => Hp48gxKey.Divide,
        "'" => Hp48gxKey.Tick,
        " " => Hp48gxKey.Space,
        _ => null,
    };
}
