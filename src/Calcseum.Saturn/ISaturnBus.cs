namespace Calcseum.Saturn;

/// <summary>Everything that the processor reaches: memory, devices, and keys. All addresses have 20 bits and count nibbles.</summary>
public interface ISaturnBus
{
    /// <summary>The active lines. The processor reads them once in each step.</summary>
    SaturnLines Lines { get; }

    /// <summary>Reads one nibble. Memory without a device reads as 0.</summary>
    int Read(int address);

    /// <summary>Reads one nibble of an instruction. A device that tells instructions from data needs it.</summary>
    int Fetch(int address) => Read(address);

    /// <summary>Writes one nibble. A device that cannot be written ignores it.</summary>
    void Write(int address, int nibble);

    /// <summary>CONFIG: the next device without a configuration takes this value.</summary>
    void Configure(int address);

    /// <summary>UNCNFG: the device at this address loses its configuration.</summary>
    void Unconfigure(int address);

    /// <summary>C=ID: the identity of the next device without a configuration, or 0.</summary>
    int Identify();

    /// <summary>RESET: all devices lose their configuration and reset themselves.</summary>
    void Reset();

    /// <summary>SREQ?: the answers of the devices, combined by OR.</summary>
    int RequestService();

    /// <summary>IN for this OUT: bits 0 to 8 are the key lines, bit 15 is ON. The processor also calls it once in each step.</summary>
    int ReadInput(int output);

    /// <summary>OUT has this value now, after OUT=C and OUT=CS.</summary>
    void SetOutput(int output);

    /// <summary>Whether a hardware register is at this address. It changes only the time of a transfer, and only its first address counts.</summary>
    bool IsRegisterMemory(int address);
}
