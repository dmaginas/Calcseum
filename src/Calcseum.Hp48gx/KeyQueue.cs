using Calcseum.Saturn;

namespace Calcseum.Hp48gx;

/// <summary>
/// The presses and releases that the keys have not made yet. They take effect in their order, and slowly enough that the
/// program sees each one (hp48gx-hardware.md, 12.1). This is our own choice: a click is shorter than a press on a real key.
/// </summary>
internal sealed class KeyQueue(Hp48gxMachine machine)
{
    /// <summary>30 ms: the program needs five equal samples in 10 ms.</summary>
    private const long PressTime = Hp48gxMachine.UnitsPerSecond * 30 / 1000;

    /// <summary>70 ms: more than a step of TIMER1, by which the program follows a key that is held. Otherwise it can miss the release.</summary>
    private const long ReleaseTime = Hp48gxMachine.UnitsPerSecond * 70 / 1000;

    /// <summary>500 ms: longer than the program works on an event of TIMER2 while it is off.</summary>
    private const long LongestOnTime = Hp48gxMachine.UnitsPerSecond * 500 / 1000;

    private readonly Queue<(Hp48gxKey Key, bool IsDown)> _changes = new();

    /// <summary>The presses and releases of the engine itself, for example ON after a load. They come before those of the user.</summary>
    private readonly Queue<(Hp48gxKey Key, bool IsDown)> _ownChanges = new();

    /// <summary>The keys that the user holds.</summary>
    private readonly HashSet<Hp48gxKey> _heldKeys = [];

    /// <summary>The keys that nobody looked at when they went down.</summary>
    private readonly HashSet<Hp48gxKey> _droppedKeys = [];

    /// <summary>The key that went down last, until its interrupt is taken.</summary>
    private Hp48gxKey? _unservedKey;

    /// <summary>ON is up for one step, so that it can go down again and wake the program.</summary>
    private bool _isOnUpForAStep;

    /// <summary>When ON no longer waits for its interrupt, because another one has been in service since it went down.</summary>
    private long _endOfOnTime;

    private long _nextChangeTime;

    public void Press(Hp48gxKey key)
    {
        if (_heldKeys.Add(key))
        {
            _changes.Enqueue((key, true));
        }
    }

    public void Release(Hp48gxKey key)
    {
        if (_heldKeys.Remove(key))
        {
            _changes.Enqueue((key, false));
        }
    }

    /// <summary>While this is true, the presses and releases of the user wait, and only those of the engine take effect.</summary>
    public bool IsHoldingUserKeys { get; set; }

    /// <summary>No key is held or waits, and the program has surely seen the last release.</summary>
    public bool IsIdle =>
        _heldKeys.Count == 0 && _changes.Count == 0 && _ownChanges.Count == 0 && _unservedKey is null && !_isOnUpForAStep
        && machine.Time >= _nextChangeTime;

    /// <summary>The engine presses and releases a key, before all keys of the user that wait.</summary>
    public void Tap(Hp48gxKey key)
    {
        _ownChanges.Enqueue((key, true));
        _ownChanges.Enqueue((key, false));
    }

    /// <summary>Whether a key of the engine still waits.</summary>
    public bool HasOwnKeys => _ownChanges.Count > 0 || _unservedKey is not null || _isOnUpForAStep;

    /// <summary>The keys of the engine are done, and the program has surely seen the last release. Keys of the user may wait.</summary>
    public bool AreOwnKeysDone => !HasOwnKeys && machine.Time >= _nextChangeTime;

    /// <summary>Moves the keys as far as the program is ready for it.</summary>
    public void Update()
    {
        if (!machine.Processor.IsInInterrupt)
        {
            _endOfOnTime = machine.Time + LongestOnTime;
        }

        if (_isOnUpForAStep)
        {
            // In any case, because the step can also have woken the program.
            _isOnUpForAStep = false;
            _unservedKey = null;
            Apply(Hp48gxKey.On, true);
            return;
        }

        if (_unservedKey is { } key)
        {
            if (machine.Processor.KeyInterruptState == KeyInterruptState.Served)
            {
                _nextChangeTime = machine.Time + PressTime;
            }
            else if (key == Hp48gxKey.On && IsOffWithoutInterrupts)
            {
                // ON went down while the program went back to sleep, so that it did not see it. ON wakes only when it goes
                // down, so it is up for one step and then goes down again.
                machine.Keys.Set(key, false);
                _isOnUpForAStep = true;
                return;
            }
            else if (!IsIgnored(key) && !(key == Hp48gxKey.On && machine.Time >= _endOfOnTime))
            {
                return;
            }

            _unservedKey = null;
        }

        while (machine.Time >= _nextChangeTime && _unservedKey is null && TryDequeue(out var change))
        {
            Apply(change.Key, change.IsDown);
        }
    }

    private bool TryDequeue(out (Hp48gxKey Key, bool IsDown) change) =>
        _ownChanges.TryDequeue(out change) || (!IsHoldingUserKeys && _changes.TryDequeue(out change));

    /// <summary>The next key waits until the program has surely seen that no key is down.</summary>
    public void WaitAfterRelease() => _nextChangeTime = machine.Time + ReleaseTime;

    private void Apply(Hp48gxKey key, bool isDown)
    {
        if (isDown && IsIgnored(key))
        {
            _droppedKeys.Add(key);
        }
        else if (isDown)
        {
            machine.Keys.Set(key, true);
            _endOfOnTime = machine.Time + LongestOnTime;
            if (IsOffWithoutInterrupts)
            {
                // No interrupt can come. The key wakes the program, which then reads the keys itself.
                _nextChangeTime = machine.Time + PressTime;
            }
            else
            {
                _unservedKey = key;
            }
        }
        else if (!_droppedKeys.Remove(key))
        {
            machine.Keys.Set(key, false);
            WaitAfterRelease();
        }
    }

    /// <summary>The calculator is off, and an interrupt that is still in service keeps those of the keys away.</summary>
    private bool IsOffWithoutInterrupts => machine is { IsSwitchedOff: true, Processor.IsInInterrupt: true };

    /// <summary>The program sleeps and does not look at this key, for example while the calculator is off.</summary>
    private bool IsIgnored(Hp48gxKey key) =>
        machine.Processor.IsAsleep && !KeyMatrix.IsSelected(key, machine.Processor.Out);
}
