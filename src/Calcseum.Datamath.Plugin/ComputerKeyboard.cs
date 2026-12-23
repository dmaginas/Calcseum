using Avalonia.Input;

namespace Calcseum.Datamath.Plugin;

/// <summary>Finds the calculator key for a key of the computer keyboard (datamath-behaviour.md, Computer keyboard).</summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    public static DatamathKey? Find(KeyEventArgs e)
    {
        if ((e.KeyModifiers & CommandModifiers) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => DatamathKey.Equals,
            Key.Back => DatamathKey.ClearEntry,
            Key.Delete => DatamathKey.Clear,
            _ => Find(e.KeySymbol),
        };
    }

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    private static DatamathKey? Find(string? character) => character switch
    {
        [>= '0' and <= '9'] => DatamathKey.Digit0 + (character[0] - '0'),
        "." or "," => DatamathKey.DecimalPoint,
        "+" => DatamathKey.Add,
        "-" => DatamathKey.Subtract,
        "*" => DatamathKey.Multiply,
        "/" => DatamathKey.Divide,
        "%" => DatamathKey.Percent,
        "=" => DatamathKey.Equals,
        _ => null,
    };
}
