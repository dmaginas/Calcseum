using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// The HP 48GX: passes the keys to the emulator and shows its picture. Without a valid ROM file, nothing runs, and the
/// display says so.
/// </summary>
public sealed class Hp48gxView : CalculatorView
{
    /// <summary>The emulator gets its time about 60 times per second.</summary>
    private static readonly TimeSpan TickTime = TimeSpan.FromSeconds(1.0 / 60);

    /// <summary>If the app stood still, the emulator makes up only this much.</summary>
    private static readonly TimeSpan LongestStep = TimeSpan.FromMilliseconds(100);

    private readonly string _romPath;
    private readonly TimeProvider _clock;

    private readonly LiquidCrystalDisplay _display = new() { Name = "Display" };

    /// <summary>The keys that are down for the emulator.</summary>
    private readonly HashSet<Hp48gxKey> _downKeys = [];

    private readonly DispatcherTimer _timer = new() { Interval = TickTime };

    private Hp48gxEmulator? _emulator;
    private long _lastTick;
    private string _engineLine = "";

    /// <summary>The ROM file is in the folder <c>rom</c> beside this library, because the user can rename the folder of the plugin.</summary>
    public Hp48gxView()
        : this(Path.Combine(Path.GetDirectoryName(typeof(Hp48gxView).Assembly.Location) ?? "", "rom"), TimeProvider.System)
    {
    }

    public Hp48gxView(string romFolder, TimeProvider clock)
    {
        _romPath = Path.Combine(romFolder, "hp-48gx.rom");
        _clock = clock;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            AddKey(place);
        }

        _timer.Tick += (_, _) => Advance();
    }

    public override string EngineLine => _engineLine;

    /// <summary>Reads the file only now, so that a file counts that was added while the app runs.</summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_emulator is null)
        {
            ReadRom();
        }

        if (_emulator is not null)
        {
            _lastTick = _clock.GetTimestamp();
            _timer.Start();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
        ReleaseHeldKeys();
    }

    /// <summary>The computer keyboard does not work yet.</summary>
    public override void PressComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseHeldKeys()
    {
        foreach (var key in _downKeys)
        {
            _emulator?.Release(key);
        }

        _downKeys.Clear();
    }

    private void AddKey(KeyPlace place)
    {
        var key = new CalculatorKey(place);
        key.Click += (_, _) =>
        {
            PressKey(place.Key);
            if (!key.IsPressed)
            {
                ReleaseKey(place.Key); // A screen reader clicks a key that never goes down.
            }
        };
        key.PropertyChanged += (_, e) =>
        {
            // This also happens when the key loses the pointer.
            if (e.Property == Button.IsPressedProperty && !key.IsPressed)
            {
                ReleaseKey(place.Key);
            }
        };
        Children.Add(key);
    }

    private void ReadRom()
    {
        var file = Hp48gxRomFile.Read(_romPath);
        if (!file.IsValid)
        {
            _engineLine = $"No program: {file.Problem}";
            return;
        }

        _engineLine = $"Emulator: {Hp48gxRomFile.Name}, revision {file.Rom.Revision}";
        _emulator = new Hp48gxEmulator(file.Rom);
        _display.Picture = _emulator.ReadPicture();
    }

    private void Advance()
    {
        if (_emulator is null)
        {
            return;
        }

        var now = _clock.GetTimestamp();
        var elapsed = _clock.GetElapsedTime(_lastTick, now);
        _lastTick = now;
        _emulator.Advance(elapsed < LongestStep ? elapsed : LongestStep);
        _display.Picture = _emulator.ReadPicture();
    }

    private void PressKey(Hp48gxKey key)
    {
        if (_downKeys.Add(key))
        {
            _emulator?.Press(key);
        }
    }

    private void ReleaseKey(Hp48gxKey key)
    {
        if (_downKeys.Remove(key))
        {
            _emulator?.Release(key);
        }
    }
}
