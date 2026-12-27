using Calcseum.Saturn;

namespace Calcseum.Hp48gx;

/// <summary>Everything around the processor: memory, registers, timers, and keys. The time is counted in quarter cycles.</summary>
internal sealed class Hp48gxMachine : ISaturnBus
{
    /// <summary>The quarter cycles of a second while the display is on (hp48gx-processor.md, Cycles).</summary>
    public const int UnitsPerSecond = 7_083_000;

    private readonly MemoryMap _memory;

    /// <summary>The part of the next step of the timers that has passed, in 1/8192 of a quarter cycle.</summary>
    private long _partOfStep;

    private bool _hasMovedData;

    public Hp48gxMachine(Hp48gxRom rom)
    {
        _memory = new MemoryMap(rom.Nibbles, Registers);
        Processor = new SaturnProcessor(this);
        Processor.Reset();
    }

    public SaturnProcessor Processor { get; }

    public HardwareRegisters Registers { get; } = new();

    public KeyMatrix Keys { get; } = new();

    /// <summary>The time since the start, also while the processor sleeps.</summary>
    public long Time { get; private set; }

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
        var before = Processor.Time;
        Processor.Step();
        if (_hasMovedData)
        {
            Registers.FinishTransfer();
        }

        Wait(wasAsleep && Processor.IsAsleep ? UnitsToNextStep : Processor.Time - before);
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
        var nibble = _memory.Read(address);
        if (!_memory.IsRegister(address))
        {
            Registers.AddToCrc(nibble);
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

    /// <summary>The processor keeps OUT and gives it to <see cref="ReadInput"/>, so there is nothing to do.</summary>
    public void SetOutput(int output)
    {
    }

    public bool IsRegisterMemory(int address) => _memory.IsRegister(address);

    private void Wait(long units)
    {
        Time += units;
        _partOfStep += units * HardwareRegisters.StepsPerSecond;
        (var steps, _partOfStep) = Math.DivRem(_partOfStep, UnitsPerSecond);
        Registers.CountDown(steps);
    }
}
