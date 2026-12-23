namespace Calcseum.Hp35.Emulator;

/// <summary>
/// The HP-35 with its original program, without a user interface and without a clock: the caller says how much time passed.
/// </summary>
public sealed class Hp35Emulator(Hp35Rom rom)
{
    /// <summary>280 µs, so 3571 instructions make a second (hp35-processor.md, Time and start).</summary>
    public static readonly TimeSpan InstructionTime = TimeSpan.FromMicroseconds(280);

    /// <summary>
    /// While a key is held, the original program switches the display off for 3 instructions again and again. Nobody sees
    /// that on the device, but a screen can show such a moment for a whole frame. The limit is our own choice.
    /// </summary>
    private const int ShortestDarkInstructions = 10;

    private readonly Hp35Processor _processor = new(rom);

    /// <summary>
    /// The keys that the program has not fetched yet. The original would lose a key that is pressed during a calculation;
    /// that they wait is our own decision, because a click is shorter than a press on a real key.
    /// </summary>
    private readonly Queue<PressedKey> _waitingKeys = new();

    /// <summary>The key that is down for the processor.</summary>
    private PressedKey? _downKey;

    /// <summary>The program has seen that no key is down, so it can tell the next key from the last one.</summary>
    private bool _isReadyForKey;

    /// <summary>The time that is too short for an instruction.</summary>
    private TimeSpan _remainingTime;

    private string _lastLitDisplay = Hp35RegisterDisplay.AllDark;

    /// <summary>How long the display is off, counted up to <see cref="ShortestDarkInstructions"/>.</summary>
    private int _darkInstructions;

    /// <summary>The 15 positions as in <see cref="Hp35Calculator.Display"/>. While it is dark, all are spaces.</summary>
    public string Display => _processor.IsDisplayOn ? ReadRegisters()
        : _darkInstructions < ShortestDarkInstructions ? _lastLitDisplay
        : Hp35RegisterDisplay.AllDark;

    public void Press(Hp35Key key) => _waitingKeys.Enqueue(new PressedKey(key));

    /// <summary>The user let the key go. The processor hears it only after the program has fetched the key.</summary>
    public void Release(Hp35Key key)
    {
        foreach (var pressed in _waitingKeys.Append(_downKey))
        {
            if (pressed?.Key == key)
            {
                pressed.IsReleased = true;
            }
        }
    }

    public void Advance(TimeSpan elapsed)
    {
        _remainingTime += elapsed;
        while (_remainingTime >= InstructionTime)
        {
            _remainingTime -= InstructionTime;
            Step();
        }
    }

    private void Step()
    {
        if (_downKey is null && _isReadyForKey && _waitingKeys.TryDequeue(out _downKey))
        {
            _isReadyForKey = false;
            _processor.PressKey(Hp35KeyCode.Find(_downKey.Key));
        }

        var wasDisplayOn = _processor.IsDisplayOn;
        var keyboardEvent = _processor.Step();
        UpdateDarkTime(wasDisplayOn);

        switch (keyboardEvent)
        {
            case KeyboardEvent.KeyFetched when _downKey is not null:
                _downKey.IsFetched = true;
                break;
            case KeyboardEvent.NoKeyFound:
                _isReadyForKey = true;
                break;
        }

        if (_downKey is { IsFetched: true, IsReleased: true })
        {
            _processor.ReleaseKey();
            _downKey = null;
        }
    }

    private void UpdateDarkTime(bool wasDisplayOn)
    {
        if (_processor.IsDisplayOn)
        {
            _darkInstructions = 0;
            return;
        }

        if (wasDisplayOn)
        {
            _lastLitDisplay = ReadRegisters();
        }

        _darkInstructions = Math.Min(_darkInstructions + 1, ShortestDarkInstructions);
    }

    private string ReadRegisters() => Hp35RegisterDisplay.Format(_processor.A, _processor.B);

    private sealed class PressedKey(Hp35Key key)
    {
        public Hp35Key Key { get; } = key;

        public bool IsFetched { get; set; }

        public bool IsReleased { get; set; }
    }
}
