using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>The MG-880: passes the time, clicks, and the computer keyboard to the engine and shows its display.</summary>
public sealed class Mg880View : CalculatorView
{
    /// <summary>The game gets its time about 60 times per second.</summary>
    private static readonly TimeSpan TickTime = TimeSpan.FromSeconds(1.0 / 60);

    /// <summary>If the app stood still, the game makes up only this much.</summary>
    private static readonly TimeSpan LongestStep = TimeSpan.FromMilliseconds(100);

    private readonly TimeProvider _clock;
    private readonly HighScoreFile _highScoreFile;
    private readonly Mg880Simulator _simulator;

    private readonly LiquidCrystalDisplay _display = new() { Name = "DisplayText" };

    private readonly Dictionary<Mg880Key, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, Mg880Key?> _heldKeys = [];

    private readonly DispatcherTimer _timer = new() { Interval = TickTime };
    private long _lastTick;
    private int _savedHighScore;

    public Mg880View()
        : this(HighScoreFile.DefaultFolder, TimeProvider.System, () => Random.Shared.Next(10))
    {
    }

    /// <param name="folder">The folder of the file with the high score.</param>
    /// <param name="clock">Tells how much time has passed.</param>
    /// <param name="nextDigit">Gives the next invader, 0 to 9.</param>
    public Mg880View(string folder, TimeProvider clock, Func<int> nextDigit)
    {
        _clock = clock;
        _highScoreFile = new HighScoreFile(folder);
        _savedHighScore = _highScoreFile.Read();
        _simulator = new Mg880Simulator(nextDigit, _savedHighScore);
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }

        _lastTick = _clock.GetTimestamp();
        _timer.Tick += (_, _) => AdvanceTime();
        ShowState();
    }

    public override string EngineLine => "Simulator";

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _lastTick = _clock.GetTimestamp();
        _timer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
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

    private void PressKey(Mg880Key key)
    {
        AdvanceTime(); // A step that is due comes before the shot.
        _simulator.Press(key);
        ShowState();
    }

    private void AdvanceTime()
    {
        var now = _clock.GetTimestamp();
        var elapsed = _clock.GetElapsedTime(_lastTick, now);
        _lastTick = now;
        _simulator.Advance(elapsed < LongestStep ? elapsed : LongestStep);
        ShowState();
    }

    private void ShowState()
    {
        _display.Text = _simulator.Display;
        _display.IsGameOver = _simulator.IsGameOver;
        _display.HasConstant = _simulator.HasConstant;
        _display.HasMemory = _simulator.HasMemory;
        if (_simulator.HighScore > _savedHighScore)
        {
            _savedHighScore = _simulator.HighScore;
            _highScoreFile.Raise(_savedHighScore);
        }
    }
}
