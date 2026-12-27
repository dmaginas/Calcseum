namespace Calcseum.Saturn;

/// <summary>The lines from the devices to the processor. A flag that is set means an active line.</summary>
[Flags]
public enum SaturnLines
{
    None = 0,

    /// <summary>NINTX: interrupts, sets MP, does not wake the processor.</summary>
    Nint = 1,

    /// <summary>NINT2X: interrupts and wakes the processor.</summary>
    Nint2 = 2,

    /// <summary>NCD: a device wakes the processor, without an interrupt.</summary>
    Wake = 4,
}
