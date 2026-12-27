using Calcseum.Saturn;

namespace Calcseum.Hp48gx;

/// <summary>
/// The presses and releases that the keys have not made yet. They take effect in their order, and slowly enough that the
/// program sees each one (hp48gx-hardware.md, 12.1). This is our own choice: a click is shorter than a press on a real key.
/// </summary>
internal sealed class KeyQueue(Hp48gxMachine machine)
{
    /// <summary>30 ms: the program needs five equal samples in 10 ms.</summary>
    private const long PressTime = Hp48gxMachine.UnitsPerSecond * 30L / 1000;

    /// <summary>70 ms: more than a step of TIMER1, by which the program follows a key that is held. Otherwise it can miss the release.</summary>
    private const long ReleaseTime = Hp48gxMachine.UnitsPerSecond * 70L / 1000;

    private readonly Queue<(Hp48gxKey Key, bool IsDown)> _changes = new();

    /// <summary>The keys that the user holds.</summary>
    private readonly HashSet<Hp48gxKey> _heldKeys = [];

    /// <summary>The keys that nobody looked at when they went down.</summary>
    private readonly HashSet<Hp48gxKey> _droppedKeys = [];

    /// <summary>The key that went down last, until its interrupt is taken.</summary>
    private Hp48gxKey? _unservedKey;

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

    /// <summary>Moves the keys as far as the program is ready for it.</summary>
    public void Update()
    {
        if (_unservedKey is { } key)
        {
            if (machine.Processor.KeyInterruptState == KeyInterruptState.Served)
            {
                _nextChangeTime = machine.Time + PressTime;
            }
            else if (!IsIgnored(key))
            {
                return;
            }

            _unservedKey = null;
        }

        while (machine.Time >= _nextChangeTime && _unservedKey is null && _changes.TryDequeue(out var change))
        {
            Apply(change.Key, change.IsDown);
        }
    }

    private void Apply(Hp48gxKey key, bool isDown)
    {
        if (isDown && IsIgnored(key))
        {
            _droppedKeys.Add(key);
        }
        else if (isDown)
        {
            machine.Keys.Set(key, true);
            _unservedKey = key;
        }
        else if (!_droppedKeys.Remove(key))
        {
            machine.Keys.Set(key, false);
            _nextChangeTime = machine.Time + ReleaseTime;
        }
    }

    /// <summary>The program sleeps and does not look at this key, for example while the calculator is off.</summary>
    private bool IsIgnored(Hp48gxKey key) =>
        machine.Processor.IsAsleep && !KeyMatrix.IsSelected(key, machine.Processor.Out);
}
