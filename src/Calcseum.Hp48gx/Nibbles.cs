namespace Calcseum.Hp48gx;

/// <summary>Two nibbles in each byte, the lower one first, as in the ROM file.</summary>
internal static class Nibbles
{
    public static byte[] Pack(ReadOnlySpan<byte> nibbles)
    {
        var bytes = new byte[nibbles.Length / 2];
        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] = (byte)(nibbles[2 * i] | (nibbles[(2 * i) + 1] << 4));
        }

        return bytes;
    }

    public static void Unpack(ReadOnlySpan<byte> bytes, Span<byte> nibbles)
    {
        for (var i = 0; i < bytes.Length; i++)
        {
            nibbles[2 * i] = (byte)(bytes[i] & 0xF);
            nibbles[(2 * i) + 1] = (byte)(bytes[i] >> 4);
        }
    }

    /// <summary>The number in these nibbles, the lowest first.</summary>
    public static long ReadNumber(ReadOnlySpan<byte> nibbles)
    {
        var value = 0L;
        for (var i = 0; i < nibbles.Length; i++)
        {
            value |= (long)nibbles[i] << (4 * i);
        }

        return value;
    }

    public static void WriteNumber(Span<byte> nibbles, long value)
    {
        for (var i = 0; i < nibbles.Length; i++)
        {
            nibbles[i] = (byte)((value >> (4 * i)) & 0xF);
        }
    }
}
