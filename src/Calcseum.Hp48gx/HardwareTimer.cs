namespace Calcseum.Hp48gx;

/// <summary>TIMER1 or TIMER2 with its control nibble (hp48gx-hardware.md, 2.6). The event is the highest bit, not the value 0.</summary>
internal sealed class HardwareTimer(int bits)
{
    private const int Request = 8;
    private const int Wake = 4;
    private const int Interrupt = 2;

    private int _control;

    /// <summary>The timer woke the processor, and the next data transfer clears WKE.</summary>
    private bool _isWakeServed;

    public uint Value { get; set; }

    /// <summary>The control nibble. SRQ cannot be written.</summary>
    public int Control
    {
        get => _control | (IsRequesting ? Request : 0);
        set
        {
            _control = value & ~Request;
            _isWakeServed = false;
        }
    }

    /// <summary>Bit 0: RUN of TIMER2, without a function in TIMER1.</summary>
    public bool IsBit0Set => (_control & 1) != 0;

    public bool IsRequesting => IsHighestBitSet && (_control & (Wake | Interrupt)) != 0;

    public bool IsWaking => IsHighestBitSet && (_control & Wake) != 0;

    public bool IsInterrupting => IsHighestBitSet && (_control & Interrupt) != 0;

    private bool IsHighestBitSet => (Value >> (bits - 1)) != 0;

    public void CountDown(long steps) => Value = (uint)((Value - steps) & ((1L << bits) - 1));

    /// <summary>The processor wakes up now.</summary>
    public void MarkWake() => _isWakeServed = IsWaking;

    public void Save(BinaryWriter writer)
    {
        writer.Write(Value);
        writer.Write(_control);
        writer.Write(_isWakeServed);
    }

    public void Load(BinaryReader reader)
    {
        Value = reader.ReadUInt32();
        _control = reader.ReadInt32();
        _isWakeServed = reader.ReadBoolean();
    }

    /// <summary>The processor finished an instruction that moved data.</summary>
    public void FinishTransfer()
    {
        if (_isWakeServed)
        {
            _control &= ~Wake;
            _isWakeServed = false;
        }
    }
}
