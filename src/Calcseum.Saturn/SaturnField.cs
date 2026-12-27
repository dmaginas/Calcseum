namespace Calcseum.Saturn;

/// <summary>The nibbles of a register that an instruction changes: <paramref name="Count"/> of them from <paramref name="Low"/> up.</summary>
internal readonly record struct SaturnField(int Low, int Count)
{
    public static SaturnField Address => new(0, 5);

    public static SaturnField Whole => new(0, 16);

    /// <summary>The largest value of the field, moved to nibble 0.</summary>
    public ulong Largest => ulong.MaxValue >> (64 - (4 * Count));

    private int Shift => 4 * Low;

    public ulong Get(ulong register) => (register >> Shift) & Largest;

    /// <summary>The register with this value in the field. All other nibbles stay.</summary>
    public ulong Set(ulong register, ulong value) =>
        (register & ~(Largest << Shift)) | ((value & Largest) << Shift);
}
