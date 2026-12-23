using Avalonia.Input;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>Finds the calculator key for a key of the computer keyboard: the point and +, which are AIM and FIRE in the game.</summary>
internal static class ComputerKeyboard
{
    private const KeyModifiers CommandModifiers = KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta;

    /// <summary>The character counts and not the key, because its place depends on the keyboard layout.</summary>
    public static Mg880Key? Find(KeyEventArgs e) => (e.KeyModifiers & CommandModifiers) != 0
        ? null
        : e.KeySymbol switch
        {
            "." or "," => Mg880Key.DecimalPoint, // The number pad has a comma on some layouts.
            "+" => Mg880Key.Add,
            _ => null,
        };
}
