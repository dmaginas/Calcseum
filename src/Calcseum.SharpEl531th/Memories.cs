namespace Calcseum.SharpEl531th;

internal enum Memory
{
    A,
    B,
    C,
    D,
    E,
    F,
    X,
    Y,
    M,

    /// <summary>ANS, the last result.</summary>
    Answer,
}

/// <summary>The ten memories. After the start, all are 0.</summary>
internal sealed class Memories
{
    private readonly El531thNumber[] _values = new El531thNumber[Enum.GetValues<Memory>().Length];

    public El531thNumber this[Memory memory]
    {
        get => _values[(int)memory];
        set => _values[(int)memory] = value;
    }

    /// <summary>M has its own way of clearing.</summary>
    public void ClearAllButM()
    {
        var m = this[Memory.M];
        Array.Clear(_values);
        this[Memory.M] = m;
    }
}
