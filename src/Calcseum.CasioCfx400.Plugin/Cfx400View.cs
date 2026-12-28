using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The CFX-400: passes the computer's local time, the clicks on the keys and the buttons, and the computer keyboard to
/// the watch, and shows its display. It ends the name of a mode, <c>C1</c> or <c>C2</c>, after 1 s, tells the watch when B has been held
/// 2 s, and flashes the position of the setting at 1 Hz (decided 2026-12-28). After a key that changes what the watch
/// keeps, it writes the state file.
/// </summary>
public sealed class Cfx400View : CalculatorView
{
    private static readonly TimeSpan ModeNameTime = TimeSpan.FromSeconds(1);

    /// <summary>B starts the setting after it is held 2 s (decided 2026-12-28).</summary>
    private static readonly TimeSpan HoldTime = TimeSpan.FromSeconds(2);

    /// <summary>The flashing position is shown for half of each second, from the last key on.</summary>
    private static readonly TimeSpan FlashTime = TimeSpan.FromSeconds(1);

    /// <summary>The time, the name, and the hold are checked about 20 times per second.</summary>
    private static readonly TimeSpan TickTime = TimeSpan.FromMilliseconds(50);

    private readonly TimeProvider _clock;

    private readonly StateFile _file;

    private readonly Cfx400Watch _watch;

    private readonly LiquidCrystalDisplay _display = new() { Name = "DisplayText" };

    private readonly Dictionary<Cfx400Key, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a key of the watch.</summary>
    private readonly Dictionary<Enum, Cfx400Key?> _heldKeys = [];

    private readonly DispatcherTimer _timer = new() { Interval = TickTime };

    private Cfx400KeptState _written;

    private long _modeNameShownAt;

    /// <summary>When B went down, while it may still start the setting.</summary>
    private long? _bPressedAt;

    private long _flashStartedAt;

    /// <param name="folder">Where the state file is kept.</param>
    /// <param name="clock">Tells the local time and how much time has passed.</param>
    public Cfx400View(string folder, TimeProvider clock)
    {
        _clock = clock;
        _file = new StateFile(folder);
        _watch = new Cfx400Watch(LocalTime, _file.Read());
        _written = _watch.Kept;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.Keys.Concat(KeyPlace.Buttons))
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => Press(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }

        _timer.Tick += (_, _) => AdvanceTime();
        ShowState();
    }

    public override string EngineLine => "Simulator";

    private DateTime LocalTime => _clock.GetLocalNow().DateTime;

    /// <summary>A key of the table in cfx400-behaviour.md, Computer keyboard, presses its key or button once.</summary>
    public override void PressComputerKey(KeyEventArgs e)
    {
        var key = ComputerKeyboard.Find(e);

        // The system repeats a key that is held down. It counts once, as on the other models.
        if (_heldKeys.TryAdd(IdentifyKey(e), key) && key is { } pressed)
        {
            _keys[pressed].IsHeld = true;
            Press(pressed);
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

        _bPressedAt = null;
    }

    /// <summary>
    /// Passes the time, ends the name of the mode once it has been shown for 1 s, and tells a hold of B. The timer
    /// calls it; tests may too.
    /// </summary>
    internal void AdvanceTime()
    {
        _watch.SetComputerTime(LocalTime);
        if (_watch.Display.ModeName.Length > 0 && _clock.GetElapsedTime(_modeNameShownAt) >= ModeNameTime)
        {
            _watch.EndModeName();
        }

        if (_bPressedAt is { } pressedAt)
        {
            if (!_keys[Cfx400Key.B].IsDown)
            {
                _bPressedAt = null;
            }
            else if (_clock.GetElapsedTime(pressedAt) >= HoldTime)
            {
                _bPressedAt = null;
                _watch.Hold(Cfx400Key.B);
                _flashStartedAt = _clock.GetTimestamp();
            }
        }

        ShowState();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AdvanceTime();
        _timer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
    }

    /// <summary>The place of the key stays the same when Shift changes meanwhile. Virtual keyboards have no places.</summary>
    private static Enum IdentifyKey(KeyEventArgs e) =>
        e.PhysicalKey != PhysicalKey.None ? e.PhysicalKey : e.Key;

    private void Press(Cfx400Key key)
    {
        _watch.SetComputerTime(LocalTime);
        _watch.Press(key);
        var now = _clock.GetTimestamp();
        _bPressedAt = key == Cfx400Key.B ? now : null;
        _flashStartedAt = now;
        if (_watch.Display.ModeName.Length > 0)
        {
            _modeNameShownAt = now;
        }

        if (_watch.Kept != _written)
        {
            _written = _watch.Kept;
            _file.Write(_written);
        }

        ShowState();
    }

    private void ShowState()
    {
        var state = _watch.Display;
        _display.State = state;
        _display.HidesSetting = state.Time?.Setting is not null
            && _clock.GetElapsedTime(_flashStartedAt).Ticks % FlashTime.Ticks >= FlashTime.Ticks / 2;
    }
}
