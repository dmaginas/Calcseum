using Avalonia.Input;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// Finds the key or the button of the CFX-400 for a key of the computer keyboard (cfx400-behaviour.md, Computer
/// keyboard; decided 2026-12-28).
/// </summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    public static Cfx400Key? Find(KeyEventArgs e)
    {
        if ((e.KeyModifiers & CommandModifiers) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => Cfx400Key.Equals,
            Key.Back => Cfx400Key.B,
            Key.Delete => Cfx400Key.C,
            _ => Find(e.KeySymbol),
        };
    }

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    private static Cfx400Key? Find(string? character) => character switch
    {
        [>= '0' and <= '9'] => Cfx400Key.Digit0 + (character[0] - '0'),
        "." or "," => Cfx400Key.Point, // The number pad has a comma on some layouts.
        "+" => Cfx400Key.Add,
        "-" => Cfx400Key.Subtract,
        "*" => Cfx400Key.Multiply,
        "/" => Cfx400Key.Divide,
        "=" => Cfx400Key.Equals,
        "b" or "B" => Cfx400Key.B,
        "c" or "C" => Cfx400Key.C,
        "l" or "L" => Cfx400Key.L,
        "a" or "A" => Cfx400Key.A,
        _ => null,
    };
}
