using Avalonia.Input;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>Finds the calculator key for a key of the computer keyboard (ti30x-behaviour.md, Computer keyboard).</summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    public static Ti30xKey? Find(KeyEventArgs e)
    {
        if ((e.KeyModifiers & CommandModifiers) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => Ti30xKey.Enter,
            Key.Left => Ti30xKey.Left,
            Key.Right => Ti30xKey.Right,
            Key.Up => Ti30xKey.Up,
            Key.Down => Ti30xKey.Down,
            Key.Back => Ti30xKey.Delete,
            Key.Delete or Key.Escape => Ti30xKey.Clear,
            Key.Home => Ti30xKey.On,
            Key.Tab => Ti30xKey.Second,
            _ => Find(e.KeySymbol?.ToUpperInvariant()),
        };
    }

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    private static Ti30xKey? Find(string? character) => character switch
    {
        "0" => Ti30xKey.Digit0,
        "1" => Ti30xKey.Digit1,
        "2" => Ti30xKey.Digit2,
        "3" => Ti30xKey.Digit3,
        "4" => Ti30xKey.Digit4,
        "5" => Ti30xKey.Digit5,
        "6" => Ti30xKey.Digit6,
        "7" => Ti30xKey.Digit7,
        "8" => Ti30xKey.Digit8,
        "9" => Ti30xKey.Digit9,
        "." or "," => Ti30xKey.DecimalPoint, // The number pad has a comma on some layouts.
        "+" => Ti30xKey.Add,
        "-" => Ti30xKey.Subtract,
        "*" => Ti30xKey.Multiply,
        "/" => Ti30xKey.Divide,
        "(" => Ti30xKey.OpenParenthesis,
        ")" => Ti30xKey.CloseParenthesis,
        "=" => Ti30xKey.Enter,
        "!" => Ti30xKey.Probability,
        "Y" or "^" => Ti30xKey.Power, // On some layouts, ^ waits for the next key and may not arrive.
        "A" => Ti30xKey.Toggle,
        "B" => Ti30xKey.Table,
        "C" => Ti30xKey.Cosine,
        "D" => Ti30xKey.Data,
        "E" => Ti30xKey.Exponent,
        "F" => Ti30xKey.Fraction,
        "L" => Ti30xKey.Logarithm,
        "M" => Ti30xKey.Math,
        "N" => Ti30xKey.Negative,
        "O" => Ti30xKey.Mode,
        "P" => Ti30xKey.Pi,
        "Q" => Ti30xKey.Square,
        "R" => Ti30xKey.Store,
        "S" => Ti30xKey.Sine,
        "T" => Ti30xKey.Tangent,
        "W" => Ti30xKey.PowerOfE,
        "X" => Ti30xKey.Variable,
        _ => null,
    };
}
