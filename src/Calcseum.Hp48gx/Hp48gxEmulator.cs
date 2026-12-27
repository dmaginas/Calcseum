namespace Calcseum.Hp48gx;

/// <summary>The HP 48GX: runs its original program. It starts with an empty memory and has no clock of its own.</summary>
public sealed class Hp48gxEmulator
{
    private readonly Hp48gxMachine _machine;
    private readonly KeyQueue _keys;

    /// <summary>The time that the caller let pass, in quarter cycles.</summary>
    private long _targetTime;

    /// <summary>The time that is too short for a quarter cycle, in ticks times quarter cycles of a second.</summary>
    private long _remainder;

    public Hp48gxEmulator(Hp48gxRom rom)
    {
        _machine = new Hp48gxMachine(rom);
        _keys = new KeyQueue(_machine);
    }

    /// <summary>The key goes down. Presses and releases take effect in their order, as fast as the program can follow.</summary>
    public void Press(Hp48gxKey key) => _keys.Press(key);

    public void Release(Hp48gxKey key) => _keys.Release(key);

    /// <summary>Lets this time pass in the calculator.</summary>
    public void Advance(TimeSpan elapsed)
    {
        _remainder += checked(elapsed.Ticks * Hp48gxMachine.UnitsPerSecond);
        (var units, _remainder) = Math.DivRem(_remainder, TimeSpan.TicksPerSecond);
        _targetTime += units;
        while (_machine.Time < _targetTime)
        {
            _keys.Update();
            _machine.Step();
        }
    }

    public Hp48gxPicture ReadPicture() => PictureReader.Read(_machine);
}
