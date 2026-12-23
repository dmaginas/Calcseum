using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Hp35.Emulator;
using Calcseum.Plugins;

namespace Calcseum.Hp35.Plugin;

/// <summary>
/// The HP-35: passes clicks and the computer keyboard to the engine and shows its display. The engine is the emulator
/// if the user supplied a valid ROM file, otherwise the simulator.
/// </summary>
public sealed class Hp35View : CalculatorView
{
    /// <summary>Every key darkens the display for a moment; the original takes 30 to 65 ms.</summary>
    private static readonly TimeSpan KeyPressDarkTime = TimeSpan.FromMilliseconds(50);

    private static readonly TimeSpan BlinkTime = TimeSpan.FromMilliseconds(200);

    /// <summary>The emulator gets its time about 60 times per second.</summary>
    private static readonly TimeSpan EmulatorTickTime = TimeSpan.FromSeconds(1.0 / 60);

    /// <summary>If the app stood still, the emulator makes up only this much.</summary>
    private static readonly TimeSpan LongestEmulatorStep = TimeSpan.FromMilliseconds(100);

    private readonly string _romPath;
    private readonly TimeProvider _clock;

    private readonly SevenSegmentDisplay _display = new() { Name = "DisplayText" };
    private readonly PowerSwitch _powerSwitch = new() { Name = "PowerSwitch", IsChecked = true };

    private readonly Dictionary<Hp35Key, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, Hp35Key?> _heldKeys = [];

    private readonly DispatcherTimer _displayTimer = new();

    private readonly DispatcherTimer _emulatorTimer = new() { Interval = EmulatorTickTime };

    /// <summary>The simulator. Both engines are null while the switch is OFF: the original loses its stack and memory.</summary>
    private Hp35Calculator? _calculator;
    private bool _isDark;

    private Hp35Emulator? _emulator;
    private long _lastEmulatorTick;
    private bool _isAttached;

    private string _engineLine = "";

    /// <summary>The ROM file is in the folder <c>rom</c> beside this library, because the user can rename the folder of the plugin.</summary>
    public Hp35View()
        : this(Path.Combine(Path.GetDirectoryName(typeof(Hp35View).Assembly.Location) ?? "", "rom"), TimeProvider.System)
    {
    }

    public Hp35View(string romFolder, TimeProvider clock)
    {
        _romPath = Path.Combine(romFolder, "hp-35.rom");
        _clock = clock;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        Children.Add(_powerSwitch);
        AddKeys();
        _displayTimer.Tick += (_, _) => ChangeDisplayPhase();
        _emulatorTimer.Tick += (_, _) => AdvanceEmulator();
        _powerSwitch.IsCheckedChanged += (_, _) => ApplySwitch();
        ApplySwitch();
    }

    /// <summary>While the switch is OFF, it is the line of the last start: the next ON reads the file again.</summary>
    public override string EngineLine => _engineLine;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        StartEmulatorTimer();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _isAttached = false;
        _displayTimer.Stop();
        _emulatorTimer.Stop();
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
            key.PropertyChanged += (_, e) =>
            {
                if (e.Property == Button.IsPressedProperty || e.Property == CalculatorKey.IsHeldProperty)
                {
                    ReleaseKeyIfUp(place.Key);
                }
            };
            _keys.Add(place.Key, key);
            Children.Add(key);
        }
    }

    private void ApplySwitch()
    {
        _displayTimer.Stop();
        _emulatorTimer.Stop();
        _calculator = null;
        _emulator = null;
        if (_powerSwitch.IsChecked == true)
        {
            var file = Hp35RomFile.Read(_romPath);
            if (file.IsValid)
            {
                _engineLine = $"Emulator: {Hp35RomFile.Name}";
                _emulator = new Hp35Emulator(file.Rom);
                StartEmulatorTimer();
            }
            else
            {
                _engineLine = $"Simulator: {file.Problem}";
                _calculator = new Hp35Calculator();
            }
        }

        SetDark(_calculator is null);
    }

    private void StartEmulatorTimer()
    {
        if (_emulator is not null && _isAttached)
        {
            _lastEmulatorTick = _clock.GetTimestamp();
            _emulatorTimer.Start();
        }
    }

    private void AdvanceEmulator()
    {
        if (_emulator is null)
        {
            return;
        }

        var now = _clock.GetTimestamp();
        var elapsed = _clock.GetElapsedTime(_lastEmulatorTick, now);
        _lastEmulatorTick = now;
        _emulator.Advance(elapsed < LongestEmulatorStep ? elapsed : LongestEmulatorStep);
        _display.Text = _emulator.Display;
    }

    private void ReleaseKeyIfUp(Hp35Key key)
    {
        if (!_keys[key].IsDown)
        {
            _emulator?.Release(key);
        }
    }

    private void PressKey(Hp35Key key)
    {
        if (_emulator is not null)
        {
            _emulator.Press(key);
            ReleaseKeyIfUp(key); // A screen reader clicks a key that never goes down.
            return;
        }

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
