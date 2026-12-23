using Avalonia.Input;
using Calcseum.Plugins;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>The EL-531TH: passes clicks and the computer keyboard to the engine and shows its display.</summary>
public sealed class El531thView : CalculatorView
{
    private readonly El531thCalculator _calculator = new(Random.Shared.Next);
    private readonly LiquidCrystalDisplay _display = new() { Name = "Display" };

    private readonly Dictionary<El531thKey, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, El531thKey?> _heldKeys = [];

    public El531thView()
    {
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }

        ShowDisplay();
    }

    public override string EngineLine => "Simulator";

    public override void PressComputerKey(KeyEventArgs e)
    {
        var key = ComputerKeyboard.Find(e, _calculator.Display.Signs);

        // The system repeats a key that is held down. It counts once; that is our own choice.
        if (_heldKeys.TryAdd(IdentifyKey(e), key) && key is { } pressed)
        {
            _keys[pressed].IsHeld = true;
            PressKey(pressed);
        }

        e.Handled |= key is not null; // Otherwise Tab and the arrow keys would move the focus.
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
        if (_heldKeys.Remove(IdentifyKey(e), out var key) && key is { } released)
        {
            _keys[released].IsHeld = _heldKeys.ContainsValue(released);
        }
    }

    public override void ReleaseHeldKeys()
    {
        _heldKeys.Clear();
        foreach (var key in _keys.Values)
        {
            key.IsHeld = false;
        }
    }

    /// <summary>The place of the key stays the same when Shift changes meanwhile. Virtual keyboards have no places.</summary>
    private static Enum IdentifyKey(KeyEventArgs e) =>
        e.PhysicalKey != PhysicalKey.None ? e.PhysicalKey : e.Key;

    private void PressKey(El531thKey key)
    {
        _calculator.Press(key);
        ShowDisplay();
    }

    private void ShowDisplay() => _display.Content = _calculator.Display;
}
