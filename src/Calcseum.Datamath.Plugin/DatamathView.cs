using Avalonia.Input;
using Calcseum.Plugins;

namespace Calcseum.Datamath.Plugin;

/// <summary>The Datamath II: passes clicks and the computer keyboard to the engine and shows its display.</summary>
public sealed class DatamathView : CalculatorView
{
    private readonly SevenSegmentDisplay _display = new() { Name = "DisplayText" };
    private readonly PowerSwitch _powerSwitch = new() { Name = "PowerSwitch", IsChecked = true };

    private readonly Dictionary<DatamathKey, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, DatamathKey?> _heldKeys = [];

    /// <summary>Null while the switch is OFF: the original loses its numbers.</summary>
    private DatamathCalculator? _calculator;

    public DatamathView()
    {
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        Children.Add(_powerSwitch);
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }

        _powerSwitch.IsCheckedChanged += (_, _) => ApplySwitch();
        ApplySwitch();
    }

    public override string EngineLine => "Simulator";

    public override void PressComputerKey(KeyEventArgs e)
    {
        var key = ComputerKeyboard.Find(e);

        // The system repeats a key that is held down. It counts once; that is our own choice.
        if (_heldKeys.TryAdd(IdentifyKey(e), key) && key is { } pressed)
        {
            _keys[pressed].IsHeld = true;
            PressKey(pressed);
        }

        e.Handled |= key is not null;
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

    private void ApplySwitch()
    {
        _calculator = _powerSwitch.IsChecked == true ? new DatamathCalculator() : null;
        ShowDisplay();
    }

    private void PressKey(DatamathKey key)
    {
        _calculator?.Press(key);
        ShowDisplay();
    }

    /// <summary>Without power the display is dark.</summary>
    private void ShowDisplay() => _display.Text = _calculator?.Display ?? "";
}
