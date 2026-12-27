namespace Calcseum.Hp48gx;

/// <summary>The original program: 2^20 nibbles, the lower nibble of each byte of the file first.</summary>
public sealed class Hp48gxRom
{
    public const int Size = 1 << 20;

    internal Hp48gxRom(byte[] nibbles, char revision) => (Nibbles, Revision) = (nibbles, revision);

    /// <summary>The letter in the text of the version, for example K.</summary>
    public char Revision { get; }

    internal byte[] Nibbles { get; }
}
