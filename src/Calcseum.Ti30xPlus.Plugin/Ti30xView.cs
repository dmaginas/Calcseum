using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// The TI-30X Plus: passes clicks and the computer keyboard to the engine and shows its display. It has the clock that switches
/// the engine off, and the file that keeps its state.
/// </summary>
public sealed class Ti30xView : CalculatorView
{
    /// <summary>The calculator goes off by itself three minutes after the last key (p. 1).</summary>
    internal static readonly TimeSpan TimeUntilOff = TimeSpan.FromMinutes(3);

    private readonly TimeProvider _clock;
    private readonly StateFile _file;
    private readonly Ti30xCalculator _calculator;
    private readonly DotDisplay _display = new() { Name = "Display" };
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };

    private readonly Dictionary<Ti30xKey, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, Ti30xKey?> _heldKeys = [];

    /// <summary>The state that the file holds, or that the calculator started with: only another one is written.</summary>
    private string _written;

    private long _lastKeyAt;

    /// <param name="folder">The folder of the state file.</param>
    public Ti30xView(string folder, TimeProvider clock)
    {
        (_file, _clock, _lastKeyAt) = (new StateFile(folder), clock, clock.GetTimestamp());

        // Without a kept state, its random numbers start anew for each calculator (own choice of story 15).
        _calculator = new Ti30xCalculator(Random.Shared.Next(), _file.Read());
        _written = _calculator.KeptText;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }

        _timer.Tick += (_, _) => AdvanceTime();
        ShowDisplay();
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

    /// <summary>Switches the calculator off when its time has passed. The timer calls it once a second.</summary>
    internal void AdvanceTime()
    {
        if (!_calculator.Screen.IsOff && _clock.GetElapsedTime(_lastKeyAt) >= TimeUntilOff)
        {
            _calculator.SwitchOff();
            ShowDisplay();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AdvanceTime();
        _timer.Start();
    }

    /// <summary>A view that is no longer shown would live on in its timer.</summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
    }

    /// <summary>The place of the key stays the same when Shift changes meanwhile. Virtual keyboards have no places.</summary>
    private static Enum IdentifyKey(KeyEventArgs e) =>
        e.PhysicalKey != PhysicalKey.None ? e.PhysicalKey : e.Key;

    private void PressKey(Ti30xKey key)
    {
        // The time may have passed since the last tick.
        AdvanceTime();
        _calculator.Press(key);
        _lastKeyAt = _clock.GetTimestamp();
        ShowDisplay();
        var text = _calculator.KeptText;
        if (text != _written && _file.Write(text))
        {
            _written = text;
        }
    }

    private void ShowDisplay() => _display.Content = _calculator.Screen;
}
