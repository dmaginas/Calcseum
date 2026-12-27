using System.Globalization;

namespace Calcseum.Saturn.Tests;

/// <summary>Devices that answer as a case says, and that write down what the processor asks.</summary>
internal sealed class TestBus : ISaturnBus
{
    public const int AddressMask = 0xFFFFF;

    private Dictionary<string, string> inputs = [];
    private (int First, int Last)? registerMemory;
    private int identity;
    private int serviceRequest;

    public Dictionary<int, int> Memory { get; } = [];

    public List<int> Reads { get; } = [];

    public List<int> Writes { get; } = [];

    /// <summary>All calls except those that every step may make: reads, writes, and the questions for keys and lines.</summary>
    public List<string> Calls { get; } = [];

    public SaturnLines Lines { get; private set; }

    public void Set(BusSettings settings)
    {
        foreach (var (address, nibbles) in settings.Memory ?? [])
        {
            Load(Hex(address), nibbles);
        }

        if (settings.RegisterMemory is { } range)
        {
            registerMemory = (Hex(range[0]), Hex(range[1]));
        }

        inputs = settings.Inputs ?? inputs;
        identity = settings.Identity is { } id ? Hex(id) : identity;
        serviceRequest = settings.ServiceRequest is { } answer ? Hex(answer) : serviceRequest;
        if (settings.Lines is { } names)
        {
            Lines = default;
            foreach (var name in names)
            {
                Lines |= name switch
                {
                    "NINTX" => SaturnLines.Nint,
                    "NINT2X" => SaturnLines.Nint2,
                    "NCD" => SaturnLines.Wake,
                    _ => throw new InvalidDataException($"Unknown line {name}"),
                };
            }
        }
    }

    /// <summary>Puts nibbles into the memory, in the order of rising addresses.</summary>
    public void Load(int address, string nibbles)
    {
        for (var i = 0; i < nibbles.Length; i++)
        {
            Memory[(address + i) & AddressMask] = Hex(nibbles[i].ToString());
        }
    }

    public void ClearLog()
    {
        Reads.Clear();
        Writes.Clear();
        Calls.Clear();
    }

    public int Read(int address)
    {
        Reads.Add(address);
        return Memory.GetValueOrDefault(address);
    }

    public void Write(int address, int nibble)
    {
        Writes.Add(address);
        Memory[address] = nibble;
    }

    public void Configure(int address) => Calls.Add($"configure {address:X5}");

    public void Unconfigure(int address) => Calls.Add($"unconfigure {address:X5}");

    public int Identify()
    {
        Calls.Add("identify");
        return identity;
    }

    public void Reset() => Calls.Add("reset");

    public int RequestService()
    {
        Calls.Add("requestService");
        return serviceRequest;
    }

    public int ReadInput(int output) => inputs.TryGetValue($"{output:X3}", out var input) ? Hex(input) : 0;

    public void SetOutput(int output) => Calls.Add($"output {output:X3}");

    public bool IsRegisterMemory(int address) =>
        registerMemory is { } range && address >= range.First && address <= range.Last;

    public static int Hex(string value) => int.Parse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
}
