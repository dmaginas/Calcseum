using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.Hp35.Plugin;

/// <summary>The HP-35: passes clicks and the computer keyboard to the engine and shows its display.</summary>
public sealed class Hp35View : CalculatorView
{
    /// <summary>Every key darkens the display for a moment; the original takes 30 to 65 ms.</summary>
    private static readonly TimeSpan KeyPressDarkTime = TimeSpan.FromMilliseconds(50);

    private static readonly TimeSpan BlinkTime = TimeSpan.FromMilliseconds(200);

    private readonly SevenSegmentDisplay _display = new() { Name = "DisplayText" };
    private readonly PowerSwitch _powerSwitch = new() { Name = "PowerSwitch", IsChecked = true };

    private readonly Dictionary<Hp35Key, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, Hp35Key?> _heldKeys = [];

    private readonly DispatcherTimer _displayTimer = new();

    /// <summary>Null while the switch is OFF: the original loses its stack and memory.</summary>
    private Hp35Calculator? _calculator;
    private bool _isDark;

    public Hp35View()
    {
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        Children.Add(_powerSwitch);
        AddKeys();
        _displayTimer.Tick += (_, _) => ChangeDisplayPhase();
        _powerSwitch.IsCheckedChanged += (_, _) => ApplySwitch();
        ApplySwitch();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _displayTimer.Stop();
    }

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

    private void AddKeys()
    {
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }
    }

    private void ApplySwitch()
    {
        _displayTimer.Stop();
        _calculator = _powerSwitch.IsChecked == true ? new Hp35Calculator() : null;
        SetDark(_calculator is null);
    }

    private void PressKey(Hp35Key key)
    {
        if (_calculator is null)
        {
            return;
        }

        _calculator.Press(key);
        SetDark(true);
        RestartTimer(KeyPressDarkTime);
    }

    private void ChangeDisplayPhase()
    {
        SetDark(!_isDark);
        if (_calculator is { IsBlinking: true })
        {
            RestartTimer(BlinkTime);
        }
        else
        {
            _displayTimer.Stop();
        }
    }

    private void SetDark(bool isDark)
    {
        _isDark = isDark;
        _display.Text = isDark ? "" : _calculator?.Display ?? "";
    }

    private void RestartTimer(TimeSpan interval)
    {
        _displayTimer.Stop();
        _displayTimer.Interval = interval;
        _displayTimer.Start();
    }
}
