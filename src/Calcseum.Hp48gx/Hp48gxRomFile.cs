using System.Diagnostics.CodeAnalysis;

namespace Calcseum.Hp48gx;

/// <summary>What a ROM file contains: either the program, or what is wrong with it.</summary>
public sealed record Hp48gxRomFile
{
    /// <summary>The file as the user knows it: its place in the folder of the plugin, with / on each system.</summary>
    public const string Name = "rom/hp-48gx.rom";

    private const int FileSize = Hp48gxRom.Size / 2;
    private const string VersionText = "Version HP48-";
    private const int ValidChecksum = 0xFFFF;
    private const int RegisterWindow = 0x00100, RegisterWindowSize = 0x40;

    private Hp48gxRomFile(Hp48gxRom? rom, string? problem) => (Rom, Problem) = (rom, problem);

    public Hp48gxRom? Rom { get; }

    /// <summary>A text for the user that names the file; null if the file is valid.</summary>
    public string? Problem { get; }

    [MemberNotNullWhen(true, nameof(Rom))]
    [MemberNotNullWhen(false, nameof(Problem))]
    public bool IsValid => Rom is not null;

    /// <summary>Reads and checks a file. It does not throw if the file is missing or locked.</summary>
    public static Hp48gxRomFile Read(string path)
    {
        try
        {
            // A file of a wrong size is not worth its memory.
            using var stream = File.OpenRead(path);
            if (stream.Length != FileSize)
            {
                return InvalidSize(stream.Length);
            }

            var bytes = new byte[FileSize];
            stream.ReadExactly(bytes);
            return Parse(bytes);
        }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
        {
            return Invalid($"no file {Name}");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return Invalid($"{Name} cannot be read");
        }
    }

    /// <summary>Checks the size, the text of the version, and the checksums (hp48gx-hardware.md, 9.2 and 9.3).</summary>
    public static Hp48gxRomFile Parse(byte[] bytes)
    {
        if (bytes.Length != FileSize)
        {
            return InvalidSize(bytes.Length);
        }

        var nibbles = new byte[Hp48gxRom.Size];
        Nibbles.Unpack(bytes, nibbles);
        if (FindRevision(nibbles) is not { } revision)
        {
            return Invalid($"{Name} is not a program of the HP 48GX");
        }

        // A file read out of a calculator holds the hardware registers there; the ROM itself has zeros (section 9.3).
        Array.Clear(nibbles, RegisterWindow, RegisterWindowSize);
        return HasValidChecksum(nibbles, 0) && HasValidChecksum(nibbles, Hp48gxRom.Size / 2)
            ? new Hp48gxRomFile(new Hp48gxRom(nibbles, revision), null)
            : Invalid($"{Name} is damaged, its checksum is wrong");
    }

    private static Hp48gxRomFile Invalid(string problem) => new(null, problem);

    private static Hp48gxRomFile InvalidSize(long size) => Invalid($"{Name} has {size} bytes instead of {FileSize}");

    /// <summary>Looks for the text at each nibble, because it can start at an odd address.</summary>
    private static char? FindRevision(byte[] nibbles)
    {
        for (var start = 0; start <= nibbles.Length - (2 * (VersionText.Length + 1)); start++)
        {
            var length = 0;
            while (length < VersionText.Length && ReadLetter(nibbles, start, length) == VersionText[length])
            {
                length++;
            }

            if (length == VersionText.Length && ReadLetter(nibbles, start, length) is >= 'A' and <= 'Z' and var revision)
            {
                return revision;
            }
        }

        return null;
    }

    private static char ReadLetter(byte[] nibbles, int start, int number) =>
        (char)(nibbles[start + (2 * number)] | (nibbles[start + (2 * number) + 1] << 4));

    /// <summary>Each half has its own checksum. Its two quarters take turns, 16 nibbles each.</summary>
    private static bool HasValidChecksum(byte[] nibbles, int start)
    {
        const int block = 16;
        const int quarter = Hp48gxRom.Size / 4;
        var crc = 0;
        for (var address = start; address < start + quarter; address += block)
        {
            crc = AddBlock(crc, address);
            crc = AddBlock(crc, address + quarter);
        }

        return crc == ValidChecksum;

        int AddBlock(int sum, int first)
        {
            for (var i = first; i < first + block; i++)
            {
                sum = Checksum.Add(sum, nibbles[i]);
            }

            return sum;
        }
    }
}
