using System.Diagnostics;

namespace Calcseum.Saturn.Tests;

/// <summary>
/// REQ-02: how fast the processor runs. Only by hand, in a Release build:
/// <c>dotnet run --project tests/Calcseum.Saturn.Tests -c Release -- -explicit only</c>.
/// </summary>
public class ThroughputTests(ITestOutputHelper output)
{
    private const long Units = 400_000_000;
    private const double MinUnitsPerSecond = 40_000_000;

    [Fact(Explicit = true)]
    public void ProcessorExecutesAtLeast40MillionUnitsPerSecond()
    {
        string[] program =
        [
            "1B00001", // 00000 D0=(5) 10000
            "142",     // 00007 A=DAT0 A
            "E4",      // 0000A A=A+1 A
            "140",     // 0000C DAT0=A A
            "A70",     // 0000F A=A+B W
            "BF4",     // 00012 ASR W
            "CE",      // 00015 C=C-1 A
            "5FE",     // 00017 GONC 00007: 00018 - 17
            "6CEF",    // 0001A GOTO 00007: 0001B - 20
        ];
        var bus = new RamBus();
        bus.Load(string.Concat(program));
        var processor = new SaturnProcessor(bus);

        // The first part gives the compiler time to optimize.
        Run(processor, Units / 10);
        var before = processor.Time;
        var watch = Stopwatch.StartNew();
        Run(processor, Units);
        watch.Stop();

        var speed = (processor.Time - before) / watch.Elapsed.TotalSeconds;
        output.WriteLine($"{speed / 1_000_000:F1} million GX units per second");
        Assert.InRange(processor.PC, 0x00007, 0x0001A);
        Assert.True(speed >= MinUnitsPerSecond, $"Only {speed / 1_000_000:F1} million GX units per second");
    }

    private static void Run(SaturnProcessor processor, long units)
    {
        var end = processor.Time + units;
        while (processor.Time < end)
        {
            processor.Step();
        }
    }

    /// <summary>The whole address space as RAM, without a log.</summary>
    private sealed class RamBus : ISaturnBus
    {
        private readonly byte[] memory = new byte[1 << 20];

        public SaturnLines Lines => default;

        public void Load(string nibbles)
        {
            for (var i = 0; i < nibbles.Length; i++)
            {
                memory[i] = (byte)TestBus.Hex(nibbles[i].ToString());
            }
        }

        public int Read(int address) => memory[address];

        public void Write(int address, int nibble) => memory[address] = (byte)nibble;

        public void Configure(int address)
        {
        }

        public void Unconfigure(int address)
        {
        }

        public int Identify() => 0;

        public void Reset()
        {
        }

        public int RequestService() => 0;

        public int ReadInput(int output) => 0;

        public void SetOutput(int output)
        {
        }

        public bool IsRegisterMemory(int address) => address is >= 0x00100 and < 0x00140;
    }
}
