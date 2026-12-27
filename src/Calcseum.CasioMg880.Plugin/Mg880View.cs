using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;
using Calcseum.Sound;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>
/// The MG-880: passes the time, clicks, and the computer keyboard to the engine, shows its display, and plays its tones.
/// </summary>
public sealed class Mg880View : CalculatorView, ISoundSource
{
    /// <summary>The game and the song get their time about 60 times per second.</summary>
    private static readonly TimeSpan TickTime = TimeSpan.FromSeconds(1.0 / 60);

    /// <summary>If the app stood still, they make up only this much.</summary>
    private static readonly TimeSpan LongestStep = TimeSpan.FromMilliseconds(100);

    /// <summary>Nothing is heard, but the sound device opens. That takes a while, and the first note would come late.</summary>
    private static readonly Tone OpeningTone = new(new TonePart(0, 0, 0, TimeSpan.FromMilliseconds(1)));

    private readonly TimeProvider _clock;
    private readonly HighScoreFile _highScoreFile;
    private readonly Mg880Simulator _simulator;

    private readonly Action<Tone> _play;

    private readonly LiquidCrystalDisplay _display = new() { Name = "DisplayText" };

    private readonly ModeSwitch _switch = new() { Name = "ModeSwitch" };

    private readonly Dictionary<Mg880Key, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, Mg880Key?> _heldKeys = [];

    private readonly DispatcherTimer _timer = new() { Interval = TickTime };
    private long _lastTick;
    private int _savedHighScore;
    private bool _isSoundOn = true;

    /// <param name="folder">The folder of the file with the high score.</param>
    /// <param name="clock">Tells how much time has passed.</param>
    /// <param name="nextDigit">Gives the next invader, 0 to 9.</param>
    /// <param name="play">Plays a tone instead of the one before. It must return at once.</param>
    public Mg880View(string folder, TimeProvider clock, Func<int> nextDigit, Action<Tone> play)
    {
        _clock = clock;
        _play = play;
        _highScoreFile = new HighScoreFile(folder);
        _savedHighScore = _highScoreFile.Read();
        _simulator = new Mg880Simulator(nextDigit, _savedHighScore);
        _simulator.ToneChanged += PlayIfOn;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        Children.Add(_switch);
        _switch.PositionChosen += MoveSwitch;
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            key.Released += () => _simulator.Release(place.Key);
            _keys.Add(place.Key, key);
            Children.Add(key);
        }

        _lastTick = _clock.GetTimestamp();
        _timer.Tick += (_, _) => AdvanceTime();
        ShowState();
    }

    public override string EngineLine => "Simulator";

    /// <summary>The song goes on without sound, so it is heard again from its current beat.</summary>
    public bool IsSoundOn
    {
        get => _isSoundOn;
        set
        {
            if (value != _isSoundOn)
            {
                _isSoundOn = value;
                _play(value ? _simulator.SongTone : Tone.Silence);
            }
        }
    }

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
        _play(Tone.Silence); // Another model, or the app closes.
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

    private void MoveSwitch(Mg880SwitchPosition position)
    {
        AdvanceTime(); // A game that is over by now keeps its high score.
        if (position == _simulator.SwitchPosition)
        {
            return;
        }

        _simulator.MoveSwitch(position);
        if (position == Mg880SwitchPosition.Melody)
        {
            PlayIfOn(OpeningTone);
        }

        ShowState();
    }

    private void PlayIfOn(Tone tone)
    {
        if (_isSoundOn)
        {
            _play(tone);
        }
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
        _switch.Position = _simulator.SwitchPosition;
        if (_simulator.HighScore > _savedHighScore)
        {
            _savedHighScore = _simulator.HighScore;
            _highScoreFile.Raise(_savedHighScore);
        }
    }
}
