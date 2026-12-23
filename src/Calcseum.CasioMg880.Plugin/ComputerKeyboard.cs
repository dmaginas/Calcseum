using Avalonia.Input;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>Finds the calculator key for a key of the computer keyboard (mg880-behaviour.md, Computer keyboard).</summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    public static Mg880Key? Find(KeyEventArgs e)
    {
        if ((e.KeyModifiers & CommandModifiers) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => Mg880Key.Equals,
            Key.Back => Mg880Key.Clear,
            Key.Delete => Mg880Key.AllClear,
            _ => Find(e.KeySymbol),
        };
    }

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    private static Mg880Key? Find(string? character) => character switch
    {
        [>= '0' and <= '9'] => Mg880Key.Digit0 + (character[0] - '0'),
        "." or "," => Mg880Key.DecimalPoint, // The number pad has a comma on some layouts.
        "+" => Mg880Key.Add,
        "-" => Mg880Key.Subtract,
        "*" => Mg880Key.Multiply,
        "/" => Mg880Key.Divide,
        "%" => Mg880Key.Percent,
        "=" => Mg880Key.Equals,
        "g" or "G" => Mg880Key.Game,
        "r" or "R" => Mg880Key.MemoryRecall,
        "m" or "M" => Mg880Key.MemoryAdd,
        "n" or "N" => Mg880Key.MemorySubtract,
        _ => null,
    };
}
