namespace Calcseum.Saturn;

/// <summary>How far the interrupt of a key is. It lets a key that is held interrupt only once.</summary>
public enum KeyInterruptState
{
    /// <summary>No key is down, or the program executed RSI.</summary>
    Waiting,

    /// <summary>A key went down, and its interrupt is due as soon as it is allowed.</summary>
    Requested,

    /// <summary>The interrupt was taken. The next one needs the release of all keys, or RSI.</summary>
    Served,
}
