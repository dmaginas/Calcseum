namespace Calcseum.Hp48gx;

/// <summary>
/// The 64 nibbles of the hardware registers (hp48gx-hardware.md, section 2), without batteries and partners of the serial
/// port and of the infrared light. The offsets are those from the base, so 0x28 is the address 00128.
/// </summary>
internal sealed class HardwareRegisters
{
    /// <summary>TIMER2 counts so often in a second.</summary>
    public const int StepsPerSecond = 8192;

    private const int BitOffset = 0x00, DisplayTest = 0x03, Crc = 0x04, LowPower = 0x08, LowPowerControl = 0x09, ChipMode = 0x0A,
        Annunciators = 0x0B, BaudRate = 0x0D, CardDetect = 0x0E, CardStatus = 0x0F, SerialControl = 0x10, SerialReceive = 0x11,
        SerialTransmit = 0x12, SerialBuffers = 0x13, ServiceRequest = 0x18, InfraredControl = 0x1A, LedControl = 0x1C, LedBuffer = 0x1D,
        MainStart = 0x20, LineOffset = 0x25, LineCount = 0x28, Timer1Control = 0x2E, Timer2Control = 0x2F, MenuStart = 0x30,
        Timer1Value = 0x37, Timer2Value = 0x38;

    private const int SerialOn = 8;
    private const int CardDetectOn = 8, CardMoved = 2;
    private const int EmptyBufferInterrupt = 4;

    private readonly int[] _nibbles = new int[0x40];
    private readonly HardwareTimer _timer1 = new(4);
    private readonly HardwareTimer _timer2 = new(32);

    private int _crc;

    public HardwareRegisters() => _nibbles[LowPowerControl] = 1;

    /// <summary>The steps of the clock since the start, also while the timers stand still.</summary>
    public long Clock { get; private set; }

    public bool IsTimer2Running => _timer2.IsBit0Set;

    public uint Timer2
    {
        get => _timer2.Value;
        set => _timer2.Value = value;
    }

    /// <summary>The card bits of 10F as the slots are now, with the numbering of the GX (hp48gx-hardware.md, 2.4).</summary>
    public int Cards { get; set; }

    /// <summary>The card bits that the card detection saw last. A difference sets SMP.</summary>
    public int SeenCards { get; set; }

    /// <summary>A selected key is down, without ON.</summary>
    public bool IsKeyDown { get; set; }

    public bool IsUpperRomVisible => (_nibbles[LineCount + 1] & 8) != 0;

    public bool IsDisplayOn => (_nibbles[BitOffset] & 8) != 0;

    public int PixelOffset => _nibbles[BitOffset] & 7;

    public int MainAddress => ReadStored(MainStart, 5) & 0xFFFFE;

    public int MenuAddress => ReadStored(MenuStart, 5) & 0xFFFFE;

    /// <summary>LINENIBS with its sign.</summary>
    public int LineNibbles => ReadStored(LineOffset, 3) << 20 >> 20;

    /// <summary>The height of the main picture minus 1.</summary>
    public int LastMainRow => ReadStored(LineCount, 2) & 0x3F;

    /// <summary>The bits of <see cref="Hp48gxAnnunciators"/> have the order of the registers.</summary>
    public Hp48gxAnnunciators VisibleAnnunciators
    {
        get
        {
            var isVisible = (_nibbles[Annunciators + 1] & 8) != 0 && IsTimer2Running;
            return isVisible ? (Hp48gxAnnunciators)(ReadStored(Annunciators, 2) & 0x3F) : Hp48gxAnnunciators.None;
        }
    }

    /// <summary>NINT: a moved card or SWINT.</summary>
    public bool IsNintActive => (_nibbles[CardDetect] & 3) != 0;

    /// <summary>A timer wakes the processor.</summary>
    public bool IsWakeActive => _timer1.IsWaking || _timer2.IsWaking;

    private bool IsCardDetectionOn => (_nibbles[CardDetect] & CardDetectOn) != 0;

    private bool IsSerialRequesting => (_nibbles[SerialControl] & EmptyBufferInterrupt) != 0;

    private bool IsLedRequesting => (_nibbles[LedControl] & EmptyBufferInterrupt) != 0;

    /// <summary>NINT2. The interrupt of a timer reaches a sleeping processor only if the timer also wakes it.</summary>
    public bool IsNint2Active(bool isAsleep) =>
        IsSerialRequesting || IsLedRequesting || IsInterrupting(_timer1, isAsleep) || IsInterrupting(_timer2, isAsleep);

    public int Read(int offset) => offset switch
    {
        >= Crc and < Crc + 4 => (_crc >> (4 * (offset - Crc))) & 0xF,
        LowPower or ChipMode => 0,
        CardStatus => IsCardDetectionOn ? Cards : 0,
        SerialReceive => 8,
        >= SerialBuffers and < ServiceRequest => 0,
        ServiceRequest => (_timer1.IsRequesting || _timer2.IsRequesting ? 4 : 0) | (IsSerialRequesting ? 2 : 0),
        ServiceRequest + 1 => (IsKeyDown ? 8 : 0) | (IsNint2Active(false) ? 4 : 0) | (IsNintActive ? 2 : 0) | (IsLedRequesting ? 1 : 0),
        LineCount => CurrentLine & 0xF,
        LineCount + 1 => (_nibbles[offset] & 0xC) | (CurrentLine >> 4),
        Timer1Control => _timer1.Control,
        Timer2Control => _timer2.Control,
        Timer1Value => (int)_timer1.Value,
        >= Timer2Value => (int)(_timer2.Value >> (4 * (offset - Timer2Value))) & 0xF,
        _ => _nibbles[offset],
    };

    public void Write(int offset, int nibble)
    {
        switch (offset)
        {
            case >= Crc and < Crc + 4:
                _crc = SetNibble(_crc, offset - Crc, nibble);
                break;
            case Timer1Control:
                _timer1.Control = nibble;
                break;
            case Timer2Control:
                _timer2.Control = nibble;
                break;
            case Timer1Value:
                _timer1.Value = (uint)nibble;
                break;
            case >= Timer2Value:
                _timer2.Value = (uint)SetNibble((int)_timer2.Value, offset - Timer2Value, nibble);
                break;
            case SerialControl:
                // SON = 0 clears the serial port.
                _nibbles[offset] = (nibble & SerialOn) != 0 ? nibble : 0;
                _nibbles[SerialTransmit] = (nibble & SerialOn) != 0 ? _nibbles[SerialTransmit] : 0;
                break;
            case SerialTransmit:
                // The buffers for sending are always empty, because nothing is connected.
                _nibbles[offset] = (_nibbles[SerialControl] & SerialOn) != 0 ? nibble & 0xC : 0;
                break;
            default:
                _nibbles[offset] = nibble & FindWritableBits(offset);
                break;
        }
    }

    /// <summary>A nibble that the program read through D0, D1, A, or C, but not from the registers.</summary>
    public void AddToCrc(int nibble) => _crc = Checksum.Add(_crc, nibble);

    /// <summary>Lets the clock go on by this number of steps.</summary>
    public void CountDown(long steps)
    {
        Clock += steps;
        if (!IsTimer2Running)
        {
            return;
        }

        // The card detection runs with TIMER2 and sets SMP once for each change (hp48gx-hardware.md, 2.4).
        if (IsCardDetectionOn && Cards != SeenCards)
        {
            SeenCards = Cards;
            _nibbles[CardDetect] |= CardMoved;
        }

        // TIMER1 makes a step each time the lower 9 bits of TIMER2 pass 0.
        var before = (long)_timer2.Value;
        _timer1.CountDown((before >> 9) - ((before - steps) >> 9));
        _timer2.CountDown(steps);
    }

    /// <summary>The processor wakes up now.</summary>
    public void MarkWake()
    {
        _timer1.MarkWake();
        _timer2.MarkWake();
    }

    /// <summary>The processor finished an instruction that moved data.</summary>
    public void FinishTransfer()
    {
        _timer1.FinishTransfer();
        _timer2.FinishTransfer();
    }

    public void Save(BinaryWriter writer)
    {
        foreach (var nibble in _nibbles)
        {
            writer.Write((byte)nibble);
        }

        writer.Write(_crc);
        writer.Write(Clock);
        _timer1.Save(writer);
        _timer2.Save(writer);
    }

    public void Load(BinaryReader reader)
    {
        for (var i = 0; i < _nibbles.Length; i++)
        {
            _nibbles[i] = reader.ReadByte();
        }

        _crc = reader.ReadInt32();
        Clock = reader.ReadInt64();
        _timer1.Load(reader);
        _timer2.Load(reader);
    }

    /// <summary>The row that is refreshed, counted down. A row takes two steps of the clock.</summary>
    private int CurrentLine => 63 - (int)((Clock >> 1) & 63);

    private static bool IsInterrupting(HardwareTimer timer, bool isAsleep) =>
        timer.IsInterrupting && (!isAsleep || timer.IsWaking);

    /// <summary>The bits that a register keeps. The others are read only or show the state of a device.</summary>
    private static int FindWritableBits(int offset) => offset switch
    {
        DisplayTest => 0xE,
        BaudRate => 0x7,
        InfraredControl => 0x6,
        LedControl => 0xC,
        LedBuffer => 0x1,
        _ => 0xF,
    };

    private static int SetNibble(int value, int number, int nibble) =>
        (value & ~(0xF << (4 * number))) | (nibble << (4 * number));

    private int ReadStored(int offset, int nibbles)
    {
        var value = 0;
        for (var i = 0; i < nibbles; i++)
        {
            value |= _nibbles[offset + i] << (4 * i);
        }

        return value;
    }
}
