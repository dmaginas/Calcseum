using Calcseum.Saturn;

namespace Calcseum.Hp48gx;

/// <summary>Everything around the processor: memory, registers, timers, and keys. The time is counted in units that fit both speeds.</summary>
internal sealed class Hp48gxMachine : ISaturnBus
{
    /// <summary>
    /// The processor makes 7,083,000 quarter cycles a second while the display is on, and 7,868,000 while it is off
    /// (hp48gx-processor.md, Cycles). In this unit both take a whole number.
    /// </summary>
    public const long UnitsPerSecond = 7_083L * 7_868 * 1000;

    private const int UnitsWithDisplay = 7_868;
    private const int UnitsWithoutDisplay = 7_083;

    /// <summary>A read of the first nibble of TIMER2 takes more quarter cycles (hp48gx-processor.md, Memory on the GX).</summary>
    private const int SlowOffset = 0x38, SlowReadTime = 5;

    private readonly MemoryMap _memory;

    /// <summary>The part of the next step of the timers that has passed, in 1/8192 of a unit.</summary>
    private long _partOfStep;

    private bool _hasMovedData;

    /// <summary>The quarter cycles that the devices add to the instruction.</summary>
    private int _extraTime;

    public Hp48gxMachine(Hp48gxRom rom)
    {
        _memory = new MemoryMap(rom.Nibbles, Registers, Cards);
        Processor = new SaturnProcessor(this);
        Processor.Reset();
        Beeper.Start(Processor.Out);
    }

    public SaturnProcessor Processor { get; }

    public HardwareRegisters Registers { get; } = new();

    public KeyMatrix Keys { get; } = new();

    public Beeper Beeper { get; } = new();

    /// <summary>The two slots. After a change, <see cref="UpdateCards"/> tells the card detection.</summary>
    public CardSlots Cards { get; } = new();

    /// <summary>The latch of the bank switcher, bits 6 to 1 of the address (hp48gx-hardware.md, 1.3).</summary>
    public int BankLatch => _memory.Latch;

    /// <summary>The nibbles of the RAM, wherever the program has put it.</summary>
    public Span<byte> Ram => _memory.Ram;

    /// <summary>The time since the start, also while the processor sleeps.</summary>
    public long Time { get; private set; }

    /// <summary>The program sleeps and looks at no key but ON (hp48gx-hardware.md, 5.3, off).</summary>
    public bool IsSwitchedOff => Processor is { IsAsleep: true, Out: 0, AreKeyInterruptsOn: false };

    public SaturnLines Lines =>
        (Registers.IsNintActive ? SaturnLines.Nint : SaturnLines.None)
        | (Registers.IsNint2Active(Processor.IsAsleep) ? SaturnLines.Nint2 : SaturnLines.None)
        | (Processor.IsAsleep && Registers.IsWakeActive ? SaturnLines.Wake : SaturnLines.None);

    /// <summary>Executes one instruction. While the processor sleeps, the time goes on to the next step of the timers.</summary>
    public void Step()
    {
        var wasAsleep = Processor.IsAsleep;
        if (wasAsleep)
        {
            Registers.MarkWake();
        }

        Registers.IsKeyDown = (Keys.Read(Processor.Out) & KeyMatrix.KeyLines) != 0;
        _hasMovedData = false;
        _extraTime = 0;
        var unitsPerCycle = Registers.IsDisplayOn ? UnitsWithDisplay : UnitsWithoutDisplay;
        var before = Processor.Time;
        Processor.Step();
        if (_hasMovedData)
        {
            Registers.FinishTransfer();
        }

        Wait(wasAsleep && Processor.IsAsleep ? UnitsToNextStep : (Processor.Time - before + _extraTime) * unitsPerCycle);
    }

    private long UnitsToNextStep
    {
        get
        {
            var missing = UnitsPerSecond - _partOfStep;
            return (missing + HardwareRegisters.StepsPerSecond - 1) / HardwareRegisters.StepsPerSecond;
        }
    }

    /// <summary>Reads a nibble for the display or for the code of an instruction, without an effect on the CRC.</summary>
    public int Fetch(int address) => _memory.Read(address);

    public int Read(int address)
    {
        _hasMovedData = true;
        var nibble = _memory.ReadData(address);
        if (!_memory.IsRegister(address))
        {
            Registers.AddToCrc(nibble);
        }
        else if ((address & 0x3F) == SlowOffset)
        {
            _extraTime += SlowReadTime;
        }

        return nibble;
    }

    public void Write(int address, int nibble)
    {
        _hasMovedData = true;
        _memory.Write(address, nibble);
    }

    public void Configure(int address) => _memory.Configure(address);

    public void Unconfigure(int address) => _memory.Unconfigure(address);

    public int Identify() => _memory.Identify();

    public void Reset() => _memory.Reset();

    /// <summary>No device of the HP 48GX answers SREQ?. The program reads the registers 118 and 119 instead.</summary>
    public int RequestService() => 0;

    public int ReadInput(int output) => Keys.Read(output);

    /// <summary>
    /// The processor keeps OUT and gives it to <see cref="ReadInput"/>. Only the beeper is noted, with the time at the start
    /// of the instruction.
    /// </summary>
    public void SetOutput(int output) => Beeper.Update(output, Time);

    public bool IsRegisterMemory(int address) => _memory.IsRegister(address);

    /// <summary>Everything but the keys. The time starts at 0 again.</summary>
    public void Save(BinaryWriter writer)
    {
        ProcessorState.Save(Processor, writer);
        Registers.Save(writer);
        _memory.Save(writer);
        writer.Write(_partOfStep);
    }

    public void Load(BinaryReader reader)
    {
        ProcessorState.Load(Processor, reader);
        Registers.Load(reader);
        _memory.Load(reader);
        _partOfStep = reader.ReadInt64();
        Beeper.Start(Processor.Out);
    }

    /// <summary>The slots changed: the card detection sees it when it next runs.</summary>
    public void UpdateCards() => Registers.Cards = Cards.Status;

    /// <summary>The part of the state that came with the cards (hp48gx-hardware.md, 12.4): the latch, the seen card bits, and the slots.</summary>
    public void SaveCards(BinaryWriter writer)
    {
        writer.Write((byte)_memory.Latch);
        writer.Write((byte)Registers.SeenCards);
        Cards.Save(writer);
    }

    public void LoadCards(BinaryReader reader)
    {
        _memory.Latch = reader.ReadByte() & 0x3F;
        Registers.SeenCards = reader.ReadByte() & 0xF;
        Cards.Load(reader);
        UpdateCards();
    }

    private void Wait(long units)
    {
        Time += units;
        _partOfStep += units * HardwareRegisters.StepsPerSecond;
        (var steps, _partOfStep) = Math.DivRem(_partOfStep, UnitsPerSecond);
        Registers.CountDown(steps);
    }
}
