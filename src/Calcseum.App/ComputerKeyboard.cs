using Avalonia.Input;
using Calcseum.Hp35;

namespace Calcseum.App;

/// <summary>Finds the calculator key for a key of the computer keyboard (hp35-behaviour.md, Computer keyboard).</summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    public static Hp35Key? Find(KeyEventArgs e)
    {
        if ((e.KeyModifiers & CommandModifiers) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => Hp35Key.Enter,
            Key.Back => Hp35Key.ClearX,
            Key.Delete => Hp35Key.Clear,
            _ => Find(e.KeySymbol),
        };
    }

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    private static Hp35Key? Find(string? character) => character switch
    {
        [>= '0' and <= '9'] => Hp35Key.Digit0 + (character[0] - '0'),
        "." or "," => Hp35Key.DecimalPoint,
        "+" => Hp35Key.Add,
        "-" => Hp35Key.Subtract,
        "*" => Hp35Key.Multiply,
        "/" => Hp35Key.Divide,
        "e" or "E" => Hp35Key.EnterExponent,
        "n" or "N" => Hp35Key.ChangeSign,
        "p" or "P" => Hp35Key.Pi,
        _ => null,
    };
}
