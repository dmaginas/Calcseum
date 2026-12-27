namespace Calcseum.Hp48gx;

/// <summary>
/// Sets the clock of the original program in its memory, as soon as the program sleeps (hp48gx-hardware.md, 6.1 and 12.3).
/// Until then the change waits.
/// </summary>
internal sealed class ClockSetting(Hp48gxMachine machine)
{
    // Places in the RAM: the time of the next event of TIMER2, its CRC, and the time of the automatic switch-off.
    private const int EventPlace = 0x58, ChecksumPlace = 0x65, SwitchOffPlace = 0x69;
    private const int TimeLength = 13, ChecksumLength = 4;

    /// <summary>TIMER2 comes to its event after these steps, so that the program looks at its alarms.</summary>
    private const int StepsToEvent = 16;

    private const long LatestTime = (1L << (4 * TimeLength)) - 1;

    /// <summary>The clock of the program begins with the year 0, and <see cref="DateTime"/> with the year 1.</summary>
    private const long TicksOfYear0 = 366 * TimeSpan.TicksPerDay;

    /// <summary>Whether a new time waits. Otherwise only a difference can wait.</summary>
    private bool _isNewTime;

    /// <summary>The new time minus the clock of the registers, or the difference, in steps of TIMER2.</summary>
    private long _steps;

    /// <summary>What is too short for a step, in ticks times steps of a second. It stays for the next change.</summary>
    private long _remainder;

    private Span<byte> EventTime => machine.Ram.Slice(EventPlace, TimeLength);

    private Span<byte> EventChecksum => machine.Ram.Slice(ChecksumPlace, ChecksumLength);

    private Span<byte> SwitchOffTime => machine.Ram.Slice(SwitchOffPlace, TimeLength);

    /// <summary>Replaces everything that waits.</summary>
    public void Set(DateTime localTime)
    {
        _isNewTime = true;
        _steps = -machine.Registers.Clock;
        _remainder = 0;
        AddTicks(localTime.Ticks + TicksOfYear0);
    }

    /// <summary>Comes on top of what waits.</summary>
    public void Add(TimeSpan missed) => AddTicks(missed.Ticks);

    /// <summary>Makes the change that waits, if the program allows it now.</summary>
    public void Update()
    {
        if ((!_isNewTime && _steps == 0) || !IsPossible())
        {
            return;
        }

        var registers = machine.Registers;
        var before = Nibbles.ReadNumber(EventTime) - (int)registers.Timer2;
        var after = Limit(_steps + (_isNewTime ? registers.Clock : before));
        registers.Timer2 = StepsToEvent;
        Nibbles.WriteNumber(EventTime, Limit(after + StepsToEvent));
        Nibbles.WriteNumber(EventChecksum, FindChecksum(EventTime));

        // The time without a key goes on where it was.
        if (Nibbles.ReadNumber(SwitchOffTime) is not 0 and var switchOff)
        {
            Nibbles.WriteNumber(SwitchOffTime, Limit(switchOff + after - before));
        }

        _isNewTime = false;
        _steps = 0;
    }

    public void Save(BinaryWriter writer)
    {
        writer.Write(_isNewTime);
        writer.Write(_steps);
        writer.Write(_remainder);
    }

    public void Load(BinaryReader reader)
    {
        _isNewTime = reader.ReadBoolean();
        _steps = reader.ReadInt64();
        _remainder = reader.ReadInt64();
    }

    private static long Limit(long time) => Math.Clamp(time, 1, LatestTime);

    private static int FindChecksum(ReadOnlySpan<byte> nibbles)
    {
        var crc = 0;
        foreach (var nibble in nibbles)
        {
            crc = Checksum.Add(crc, nibble);
        }

        return crc;
    }

    private void AddTicks(long ticks)
    {
        var (steps, remainder) = Int128.DivRem(((Int128)ticks * HardwareRegisters.StepsPerSecond) + _remainder, TimeSpan.TicksPerSecond);
        _steps += (long)steps;
        _remainder = (long)remainder;
    }

    /// <summary>
    /// The program sleeps, its clock runs, and it has set a time already. An interrupt in service holds the change back, but
    /// not while the calculator is off, because there it can last until ON.
    /// </summary>
    private bool IsPossible() =>
        (machine.Processor is { IsAsleep: true, IsInInterrupt: false } || machine.IsSwitchedOff)
        && machine.Registers.IsTimer2Running
        && Nibbles.ReadNumber(EventTime) != 0
        && Nibbles.ReadNumber(EventChecksum) == FindChecksum(EventTime);
}
