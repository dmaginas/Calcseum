using Calcseum.Hp35.Emulator;

namespace Calcseum.Hp35.Tests;

/// <summary>REQ-04: the form of hp35-processor.md, section ROM file. The words are invented; the texts are our own choice.</summary>
public class Hp35RomFileTests
{
    /// <summary>The words 0, 1, 2 and so on, in the form of the published file.</summary>
    private static string[] ValidLines { get; } =
        [.. Enumerable.Range(0, 768).Select(i => $"{Convert.ToString(i, 8).PadLeft(4, '0')}:{Convert.ToString(i, 8)}")];

    [Fact]
    public void OrderOfTheLinesDecidesThePlace()
    {
        var file = Hp35RomFile.Parse(ValidLines);

        Assert.True(file.IsValid);
        Assert.Null(file.Problem);
        Assert.Equal(
            (0, 255, 256, 512, 767),
            (file.Rom.Read(0, 0), file.Rom.Read(0, 255), file.Rom.Read(1, 0), file.Rom.Read(2, 0), file.Rom.Read(2, 255)));
    }

    /// <summary>The addresses only have to ascend, for example with a gap between the banks.</summary>
    [Fact]
    public void EmptyLinesAndGapsBetweenAddressesAreAllowed()
    {
        var lines = ValidLines.ToList();
        lines[767] = "02777:1777";
        lines.Insert(256, "");
        lines.Add("  ");

        var file = Hp35RomFile.Parse(lines);

        Assert.Equal(256, file.Rom?.Read(1, 0));
        Assert.Equal(1023, file.Rom?.Read(2, 255));
    }

    [Theory]
    [InlineData("0011:2000", "Line 10: the word is larger than octal 1777.")]
    [InlineData("0011:0018", "Line 10: the address or the word is not an octal number.")]
    [InlineData("0018:0011", "Line 10: the address or the word is not an octal number.")]
    [InlineData("0011:", "Line 10: the address or the word is not an octal number.")]
    [InlineData("0011:-1", "Line 10: the address or the word is not an octal number.")]
    [InlineData("0011:77777777777777777777", "Line 10: the address or the word is not an octal number.")]
    [InlineData("0011 0011", "Line 10: it is not an address, a colon, and a word.")]
    [InlineData("0011:0011:0011", "Line 10: it is not an address, a colon, and a word.")]
    [InlineData("0010:0011", "Line 10: the address is not higher than the one before.")]
    public void InvalidLineIsNamed(string line, string problem)
    {
        var lines = ValidLines.ToArray();
        lines[9] = line;

        AssertInvalid(Hp35RomFile.Parse(lines), problem);
    }

    [Fact]
    public void NumberOfWordsMustBeRight()
    {
        AssertInvalid(Hp35RomFile.Parse([]), "There are 0 words instead of 768.");
        AssertInvalid(Hp35RomFile.Parse(ValidLines[..767]), "There are 767 words instead of 768.");
        AssertInvalid(Hp35RomFile.Parse([.. ValidLines, "1400:0"]), "Line 769: there are more than 768 words.");
    }

    [Fact]
    public void FileIsReadOrTheReasonIsNamed()
    {
        var folder = Directory.CreateTempSubdirectory("Calcseum-");
        try
        {
            var path = Path.Combine(folder.FullName, "own.txt");
            AssertInvalid(Hp35RomFile.Read(path), "The file is missing.");
            AssertInvalid(Hp35RomFile.Read(Path.Combine(folder.FullName, "none", "own.txt")), "The file is missing.");
            AssertInvalid(Hp35RomFile.Read(folder.FullName), "The file cannot be read.");

            File.WriteAllLines(path, ValidLines);
            Assert.True(Hp35RomFile.Read(path).IsValid);

            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                AssertInvalid(Hp35RomFile.Read(path), "The file cannot be read.");
            }
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void RomRefusesOtherWords()
    {
        Assert.Throws<ArgumentException>(() => new Hp35Rom(new int[767]));
        Assert.Throws<ArgumentException>(() => new Hp35Rom([.. new int[767], 1024]));
    }

    private static void AssertInvalid(Hp35RomFile file, string problem)
    {
        Assert.False(file.IsValid);
        Assert.Null(file.Rom);
        Assert.Equal(problem, file.Problem);
    }
}
