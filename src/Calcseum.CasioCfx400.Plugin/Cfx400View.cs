using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;
using Calcseum.Sound;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The CFX-400: passes the computer's local time, the time since it was opened, the clicks on the keys and the buttons,
/// and the computer keyboard to the watch, and shows its display. It ends the name of a mode, <c>C1</c> or <c>C2</c>, after 1 s, tells the watch when B has been held
/// 2 s and when a key goes up, and flashes the position of the setting at 1 Hz (decided 2026-12-28). It plays the tones
/// of the watch while the sound is on in the menu. After a key that changes what the watch keeps, it writes the state
/// file.
/// </summary>
public sealed class Cfx400View : CalculatorView, ISoundSource
{
    private static readonly TimeSpan ModeNameTime = TimeSpan.FromSeconds(1);

    /// <summary>B starts the setting after it is held 2 s (decided 2026-12-28).</summary>
    private static readonly TimeSpan HoldTime = TimeSpan.FromSeconds(2);

    /// <summary>The flashing position is shown for half of each second, from the last key on.</summary>
    private static readonly TimeSpan FlashTime = TimeSpan.FromSeconds(1);

    /// <summary>The time, the name, and the hold are checked about 20 times per second.</summary>
    private static readonly TimeSpan TickTime = TimeSpan.FromMilliseconds(50);

    /// <summary>
    /// While the 1/100 s of the stopwatch run on the display: about 60 times per second. The system timer of Windows has
    /// steps of about 15.6 ms, so 16 ms would often wait for two of them and give only about 36 ticks per second.
    /// </summary>
    private static readonly TimeSpan FastTickTime = TimeSpan.FromMilliseconds(15);

    private readonly TimeProvider _clock;

    /// <summary>The stopwatch counts from here on, so that setting the computer's clock does not change it.</summary>
    private readonly long _openedAt;

    private readonly Action<Tone> _play;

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

    private bool _isSoundOn = true;

    /// <param name="folder">Where the state file is kept.</param>
    /// <param name="clock">Tells the local time and how much time has passed.</param>
    /// <param name="play">Plays a tone instead of the one before. It must return at once.</param>
    public Cfx400View(string folder, TimeProvider clock, Action<Tone> play)
    {
        _clock = clock;
        _openedAt = clock.GetTimestamp();
        _play = play;
        _file = new StateFile(folder);
        _watch = new Cfx400Watch(LocalTime, _file.Read());
        _written = _watch.Kept;
        _watch.ToneChanged += PlayIfOn;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.Keys.Concat(KeyPlace.Buttons))
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => Press(place.Key);
            key.Released += () => Release(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }

        _timer.Tick += (_, _) => AdvanceTime();
        ShowState();
    }

    public override string EngineLine => "Simulator";

    /// <summary>The alarm goes on without sound, so the rest of it is heard when the sound comes back.</summary>
    public bool IsSoundOn
    {
        get => _isSoundOn;
        set
        {
            if (value == _isSoundOn)
            {
                return;
            }

            if (value)
            {
                AdvanceTime(); // Still silent: the rest of the alarm counts from now.
            }

            _isSoundOn = value;
            _play(value ? _watch.CurrentTone : Tone.Silence);
        }
    }

    /// <summary>How often the view looks at its clock now, for tests.</summary>
    internal TimeSpan TickInterval => _timer.Interval;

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
        PassTime();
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
        _play(Tone.Silence); // Another model, or the app closes.
    }

    /// <summary>The place of the key stays the same when Shift changes meanwhile. Virtual keyboards have no places.</summary>
    private static Enum IdentifyKey(KeyEventArgs e) =>
        e.PhysicalKey != PhysicalKey.None ? e.PhysicalKey : e.Key;

    private void PlayIfOn(Tone tone)
    {
        if (_isSoundOn)
        {
            _play(tone);
        }
    }

    private void PassTime()
    {
        _watch.SetRunningTime(_clock.GetElapsedTime(_openedAt));
        _watch.SetComputerTime(LocalTime);
    }

    /// <summary>The light goes out at once.</summary>
    private void Release(Cfx400Key key)
    {
        _watch.Release(key);
        ShowState();
    }

    /// <summary>The key counts at its press, not at the next tick.</summary>
    private void Press(Cfx400Key key)
    {
        PassTime();
        var modeName = _watch.Display.ModeName;
        _watch.Press(key);
        var now = _clock.GetTimestamp();
        _bPressedAt = key == Cfx400Key.B ? now : null;
        _flashStartedAt = now;
        if (_watch.Display.ModeName != modeName) // The key that stops the alarm leaves the name as it was.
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
        _display.HidesSetting = (state.Time?.Setting ?? state.Alarm?.Setting) is not null
            && _clock.GetElapsedTime(_flashStartedAt).Ticks % FlashTime.Ticks >= FlashTime.Ticks / 2;
        var tickTime = _watch.ShowsCountingStopwatch ? FastTickTime : TickTime;
        if (_timer.Interval != tickTime)
        {
            _timer.Interval = tickTime;
        }
    }
}
