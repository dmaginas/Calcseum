using System.Security.Cryptography;

namespace Calcseum.Hp48gx;

/// <summary>
/// What surrounds the kept state (hp48gx-hardware.md, 12.4): a mark, the version, the SHA-256 of the ROM, the content, and
/// the SHA-256 of everything before it.
/// </summary>
internal static class StateFrame
{
    /// <summary>A change of the content needs a new number. Version 2 added the cards behind the content of version 1.</summary>
    public const byte Version = 2;

    /// <summary>The oldest version that can still be read.</summary>
    private const byte FirstVersion = 1;

    private const int HeadSize = 9 + SHA256.HashSizeInBytes;

    private static ReadOnlySpan<byte> Mark => "HP48GXST"u8;

    public static byte[] Wrap(Hp48gxRom rom, ReadOnlySpan<byte> content, byte version = Version)
    {
        byte[] state = [.. Mark, version, .. rom.Hash, .. content];
        return [.. state, .. SHA256.HashData(state)];
    }

    /// <summary>
    /// The version and the content, or null if the state is damaged, has a version that is not known, or belongs to another
    /// ROM.
    /// </summary>
    public static (byte Version, byte[] Content)? Unwrap(Hp48gxRom rom, ReadOnlySpan<byte> state)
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

        var version = hashed[Mark.Length];
        if (version is < FirstVersion or > Version)
        {
            return null;
        }

        ReadOnlySpan<byte> head = [.. Mark, version, .. rom.Hash];
        return hashed.StartsWith(head) ? (version, hashed[head.Length..].ToArray()) : null;
    }
}
