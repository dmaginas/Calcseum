using System.Diagnostics.CodeAnalysis;

namespace Calcseum.Hp35.Emulator;

/// <summary>What a ROM file contains: either the program, or what is wrong and where.</summary>
public sealed record Hp35RomFile
{
    /// <summary>The file as the user knows it: its place in the folder of the plugin, with / on each system.</summary>
    public const string Name = "rom/hp-35.rom";

    /// <summary>More digits than any address needs; it keeps the number in the range of <see cref="int"/>.</summary>
    private const int MostDigits = 6;

    private Hp35RomFile(Hp35Rom? rom, string? problem) => (Rom, Problem) = (rom, problem);

    public Hp35Rom? Rom { get; }

    /// <summary>A text for the user that names the file; null if the file is valid.</summary>
    public string? Problem { get; }

    [MemberNotNullWhen(true, nameof(Rom))]
    [MemberNotNullWhen(false, nameof(Problem))]
    public bool IsValid => Rom is not null;

    /// <summary>Reads a file in the form of hp35-processor.md, ROM file. It does not throw if the file is missing or locked.</summary>
    public static Hp35RomFile Read(string path)
    {
        try
        {
            return Parse(File.ReadLines(path));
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

    public static Hp35RomFile Parse(IEnumerable<string> lines)
    {
        var words = new List<int>(Hp35Rom.Size);
        var lastAddress = -1;
        var lineNumber = 0;
        foreach (var line in lines)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (words.Count == Hp35Rom.Size)
            {
                return Invalid($"{Name} has more than {Hp35Rom.Size} words");
            }

            var parts = line.Trim().Split(':');
            if (parts.Length != 2)
            {
                return InvalidLine(lineNumber);
            }

            if (ParseOctal(parts[0]) is not { } address || ParseOctal(parts[1]) is not { } word)
            {
                return InvalidLine(lineNumber);
            }

            if (address <= lastAddress)
            {
                return InvalidLine(lineNumber);
            }

            if (word > Hp35Rom.LargestWord)
            {
                return InvalidLine(lineNumber);
            }

            lastAddress = address;
            words.Add(word);
        }

        return words.Count == Hp35Rom.Size
            ? new Hp35RomFile(new Hp35Rom(words), null)
            : Invalid($"{Name} has {words.Count} words instead of {Hp35Rom.Size}");
    }

    private static Hp35RomFile Invalid(string problem) => new(null, problem);

    private static Hp35RomFile InvalidLine(int number) => Invalid($"{Name}, line {number} is not valid");

    private static int? ParseOctal(string text) =>
        text.Length is > 0 and <= MostDigits && text.All(c => c is >= '0' and <= '7')
            ? text.Aggregate(0, (value, c) => value * 8 + (c - '0'))
            : null;
}
