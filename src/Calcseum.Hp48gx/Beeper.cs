namespace Calcseum.Hp48gx;

/// <summary>
/// Collects the changes of the beeper until somebody takes them. It plays nothing. The changes are not part of the kept
/// state.
/// </summary>
internal sealed class Beeper
{
    /// <summary>Own choice: more than an hour of a tone of 8 Hz, so a caller that takes them each tick loses none.</summary>
    public const int MostChanges = 65_536;

    /// <summary>Bit 11 of OUT (hp48gx-hardware.md, 4.2).</summary>
    private const int Bit = 0x800;

    private readonly Queue<Hp48gxBeeperChange> _changes = new();
    private bool _isOn;

    /// <summary>Takes the level of OUT as it is, without a change: after a reset or a restored state.</summary>
    public void Start(int output)
    {
        _isOn = (output & Bit) != 0;
    }

    /// <summary>Notes a change of the bit. The same level again is no change.</summary>
    /// <param name="units">The time of the machine, in <see cref="Hp48gxMachine.UnitsPerSecond"/>.</param>
    public void Update(int output, long units)
    {
        var isOn = (output & Bit) != 0;
        if (isOn == _isOn)
        {
            return;
        }

        _isOn = isOn;
        if (_changes.Count == MostChanges)
        {
            _changes.Dequeue();
        }

        _changes.Enqueue(new Hp48gxBeeperChange(ToTimeSpan(units), isOn));
    }

    public IReadOnlyList<Hp48gxBeeperChange> Take()
    {
        if (_changes.Count == 0)
        {
            return [];
        }

        var changes = _changes.ToArray();
        _changes.Clear();
        return changes;
    }

    public static TimeSpan ToTimeSpan(long units) =>
        TimeSpan.FromTicks((long)((Int128)units * TimeSpan.TicksPerSecond / Hp48gxMachine.UnitsPerSecond));
}
