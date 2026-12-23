using Avalonia.Input;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>Finds the calculator key for a key of the computer keyboard (el531th-behaviour.md, Computer keyboard).</summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    /// <param name="signs">The signs of the display: they tell whether E means the exponent or the key of the letter E.</param>
    public static El531thKey? Find(KeyEventArgs e, DisplaySigns signs)
    {
        if ((e.KeyModifiers & CommandModifiers) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => El531thKey.Equals,
            Key.Left => El531thKey.Left,
            Key.Right => El531thKey.Right,
            Key.Up => El531thKey.Up,
            Key.Down => El531thKey.Down,
            Key.Back => El531thKey.Delete,
            Key.Delete => El531thKey.OnClear,
            Key.Home => El531thKey.Home,
            Key.Tab => El531thKey.SecondFunction,
            Key.Space => El531thKey.Alpha,
            _ => Find(e.KeySymbol?.ToUpperInvariant(), signs),
        };
    }

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    private static El531thKey? Find(string? character, DisplaySigns signs) => character switch
    {
        [>= '0' and <= '9'] => El531thKey.Digit0 + (character[0] - '0'),
        "." or "," => El531thKey.DecimalPoint, // The number pad has a comma on some layouts.
        "+" => El531thKey.Add,
        "-" => El531thKey.Subtract,
        "*" => El531thKey.Multiply,
        "/" => El531thKey.Divide,
        "(" => El531thKey.OpenParenthesis,
        ")" => El531thKey.CloseParenthesis,
        "=" => El531thKey.Equals,
        "A" => El531thKey.Power,
        "B" => El531thKey.SquareRoot,
        "C" => El531thKey.Square,
        "D" => El531thKey.Cube,
        "E" => (signs & (DisplaySigns.Alpha | DisplaySigns.Hexadecimal)) != 0 ? El531thKey.Logarithm : El531thKey.Exponent,
        "F" => El531thKey.NaturalLogarithm,
        "X" => El531thKey.Recall,
        "Y" => El531thKey.Store,
        "M" => El531thKey.MemoryAdd,
        "S" => El531thKey.Sine,
        "O" => El531thKey.Cosine,
        "T" => El531thKey.Tangent,
        "H" => El531thKey.Hyperbolic,
        "L" => El531thKey.Logarithm,
        "P" => El531thKey.Pi,
        "N" => El531thKey.ChangeSign,
        _ => null,
    };
}
