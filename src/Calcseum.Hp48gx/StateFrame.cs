using System.Security.Cryptography;

namespace Calcseum.Hp48gx;

/// <summary>
/// What surrounds the kept state (hp48gx-hardware.md, 12.4): a mark, the version, the SHA-256 of the ROM, the content, and
/// the SHA-256 of everything before it.
/// </summary>
internal static class StateFrame
{
    /// <summary>A change of the content needs a new number.</summary>
    private const byte Version = 1;

    private const int HeadSize = 9 + SHA256.HashSizeInBytes;

    private static ReadOnlySpan<byte> Mark => "HP48GXST"u8;

    public static byte[] Wrap(Hp48gxRom rom, ReadOnlySpan<byte> content)
    {
        byte[] state = [.. Mark, Version, .. rom.Hash, .. content];
        return [.. state, .. SHA256.HashData(state)];
    }

    /// <summary>The content, or null if the state is damaged, has another version, or belongs to another ROM.</summary>
    public static byte[]? Unwrap(Hp48gxRom rom, ReadOnlySpan<byte> state)
    {
        if (state.Length <= HeadSize + SHA256.HashSizeInBytes)
        {
            return null;
        }

        var hashed = state[..^SHA256.HashSizeInBytes];
        if (!SHA256.HashData(hashed).AsSpan().SequenceEqual(state[hashed.Length..]))
        {
            return null;
        }

        ReadOnlySpan<byte> head = [.. Mark, Version, .. rom.Hash];
        return hashed.StartsWith(head) ? hashed[head.Length..].ToArray() : null;
    }
}
