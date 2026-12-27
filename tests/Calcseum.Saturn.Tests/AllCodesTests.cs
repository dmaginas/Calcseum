namespace Calcseum.Saturn.Tests;

/// <summary>REQ-02: the processor knows every code and reads exactly the nibbles that belong to it.</summary>
public class AllCodesTests
{
    private const int CodeCount = 1 << 20;
    private const int UndefinedTime = 22;

    /// <summary>The code stands here. The data addresses below are far away from it.</summary>
    private const int Start = 0x40000;

    private const int MaxFailures = 50;

    [Fact]
    public void EveryCodeHasTheLengthOfTheMap()
    {
        var bus = new CodeBus();
        var processor = new SaturnProcessor(bus);
        var reported = new List<int>();
        processor.UndefinedCodeFound += reported.Add;
        var failures = new List<string>();
        for (var code = 0; code < CodeCount && failures.Count < MaxFailures; code++)
        {
            bus.Begin(code);
            Fill(processor);
            reported.Clear();
            var isUndefined = OpcodeMap.IsUndefined(code);
            var before = isUndefined ? ProcessorState.Read(processor) : null;

            processor.Step();

            var length = OpcodeMap.GetLength(code);
            if (bus.CodeReads != length || !bus.IsInOrder)
            {
                failures.Add($"{code:X5}: read {bus.CodeReads} nibbles, in order: {bus.IsInOrder}, expected {length}");
            }

            if (!OpcodeMap.CanJump(code) && processor.PC != Start + length)
            {
                failures.Add($"{code:X5}: PC {processor.PC:X5}, expected {Start + length:X5}");
            }

            if (!reported.SequenceEqual(isUndefined ? [Start] : Array.Empty<int>()))
            {
                failures.Add($"{code:X5}: undefined {isUndefined}, but reported {reported.Count} times");
            }

            if (before is not null)
            {
                before["PC"] = $"{Start + length:X5}";
                if (processor.Time != UndefinedTime || bus.HasOtherCalls
                    || ProcessorState.Read(processor).Any(entry => before[entry.Key] != entry.Value))
                {
                    failures.Add($"{code:X5}: undefined, but it has an effect or the time {processor.Time}");
                }
            }
            else if (processor.Time <= 0)
            {
                failures.Add($"{code:X5}: takes no time");
            }
        }

        Assert.True(failures.Count == 0, string.Join('\n', failures));
    }

    /// <summary>Sets all of the state, because the code before may have changed it.</summary>
    private static void Fill(SaturnProcessor processor)
    {
        processor.A = 0x123456789AB81230;
        processor.B = 0x23456789ABC92341;
        processor.C = 0x3456789ABCDA3452;
        processor.D = 0x456789ABCDEB4563;
        for (var i = 0; i < 5; i++)
        {
            processor.R[i] = 0x56789ABCDEF01234UL + (ulong)i;
        }

        processor.D0 = 0xB2000;
        processor.D1 = 0xC3001;
        processor.PC = Start;
        processor.P = 3;
        processor.ST = 0x5A5A;
        processor.HST = 0;
        processor.Carry = false;
        processor.IsDecimal = false;
        processor.Out = 0;
        for (var i = 0; i < 8; i++)
        {
            processor.ReturnStack[i] = 0xD0000 + i;
        }

        processor.Time = 0;
        processor.IsAsleep = false;
        processor.IsInInterrupt = false;
        processor.AreKeyInterruptsOn = true;
        processor.KeyInterruptState = KeyInterruptState.Waiting;
    }

    /// <summary>A code and nothing else. Behind its five nibbles stand different ones that are not 0.</summary>
    private sealed class CodeBus : ISaturnBus
    {
        private const int Window = 0x100;

        private int code;

        /// <summary>The number of reads near the code.</summary>
        public int CodeReads { get; private set; }

        public bool IsInOrder { get; private set; }

        public bool HasOtherCalls { get; private set; }

        public SaturnLines Lines => default;

        public void Begin(int newCode)
        {
            code = newCode;
            CodeReads = 0;
            IsInOrder = true;
            HasOtherCalls = false;
        }

        public int Read(int address)
        {
            var offset = address - Start;
            if (offset is < -Window or >= Window)
            {
                HasOtherCalls = true;
                return 0;
            }

            IsInOrder &= offset == CodeReads;
            CodeReads++;
            return offset is >= 0 and < 5 ? OpcodeMap.Nibble(code, offset) : (offset & 7) + 1;
        }

        public void Write(int address, int nibble) => HasOtherCalls = true;

        public void Configure(int address) => HasOtherCalls = true;

        public void Unconfigure(int address) => HasOtherCalls = true;

        public int Identify()
        {
            HasOtherCalls = true;
            return 0;
        }

        public void Reset() => HasOtherCalls = true;

        public int RequestService()
        {
            HasOtherCalls = true;
            return 0;
        }

        public int ReadInput(int output) => 0;

        public void SetOutput(int output) => HasOtherCalls = true;

        public bool IsRegisterMemory(int address) => false;
    }
}
