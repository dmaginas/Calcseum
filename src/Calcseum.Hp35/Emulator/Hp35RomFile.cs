using System.Diagnostics.CodeAnalysis;

namespace Calcseum.Hp35.Emulator;

/// <summary>What a ROM file contains: either the program, or what is wrong and where.</summary>
public sealed record Hp35RomFile
{
    /// <summary>More digits than any address needs; it keeps the number in the range of <see cref="int"/>.</summary>
    private const int MostDigits = 6;

    private Hp35RomFile(Hp35Rom? rom, string? problem) => (Rom, Problem) = (rom, problem);

    public Hp35Rom? Rom { get; }

    /// <summary>Null if the file is valid.</summary>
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
            return Invalid("The file is missing.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return Invalid("The file cannot be read.");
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
                return Invalid($"Line {lineNumber}: there are more than {Hp35Rom.Size} words.");
            }

            var parts = line.Trim().Split(':');
            if (parts.Length != 2)
            {
                return Invalid($"Line {lineNumber}: it is not an address, a colon, and a word.");
            }

            if (ParseOctal(parts[0]) is not { } address || ParseOctal(parts[1]) is not { } word)
            {
                return Invalid($"Line {lineNumber}: the address or the word is not an octal number.");
            }

            if (address <= lastAddress)
            {
                return Invalid($"Line {lineNumber}: the address is not higher than the one before.");
            }

            if (word > Hp35Rom.LargestWord)
            {
                return Invalid($"Line {lineNumber}: the word is larger than octal 1777.");
            }

            lastAddress = address;
            words.Add(word);
        }

        return words.Count == Hp35Rom.Size
            ? new Hp35RomFile(new Hp35Rom(words), null)
            : Invalid($"There are {words.Count} words instead of {Hp35Rom.Size}.");
    }

    private static Hp35RomFile Invalid(string problem) => new(null, problem);

    private static int? ParseOctal(string text) =>
        text.Length is > 0 and <= MostDigits && text.All(c => c is >= '0' and <= '7')
            ? text.Aggregate(0, (value, c) => value * 8 + (c - '0'))
            : null;
}
