using Calcseum.Hp35.Emulator;

namespace Calcseum.Hp35.Tests;

/// <summary>REQ-04: the form of hp35-processor.md, section ROM file. The words are invented; the texts are those of REQ-06.</summary>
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
    [InlineData("0011:2000", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0011:0018", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0018:0011", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0011:", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0011:-1", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0011:77777777777777777777", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0011 0011", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0011:0011:0011", "rom/hp-35.rom, line 10 is not valid")]
    [InlineData("0010:0011", "rom/hp-35.rom, line 10 is not valid")]
    public void InvalidLineIsNamed(string line, string problem)
    {
        var lines = ValidLines.ToArray();
        lines[9] = line;

        AssertInvalid(Hp35RomFile.Parse(lines), problem);
    }

    [Fact]
    public void NumberOfWordsMustBeRight()
    {
        AssertInvalid(Hp35RomFile.Parse([]), "rom/hp-35.rom has 0 words instead of 768");
        AssertInvalid(Hp35RomFile.Parse(ValidLines[..767]), "rom/hp-35.rom has 767 words instead of 768");
        AssertInvalid(Hp35RomFile.Parse([.. ValidLines, "1400:0"]), "rom/hp-35.rom has more than 768 words");
    }

    [Fact]
    public void FileIsReadOrTheReasonIsNamed()
    {
        var folder = Directory.CreateTempSubdirectory("Calcseum-");
        try
        {
            var path = Path.Combine(folder.FullName, "own.txt");
            AssertInvalid(Hp35RomFile.Read(path), "no file rom/hp-35.rom");
            AssertInvalid(Hp35RomFile.Read(Path.Combine(folder.FullName, "none", "own.txt")), "no file rom/hp-35.rom");
            AssertInvalid(Hp35RomFile.Read(folder.FullName), "rom/hp-35.rom cannot be read");

            File.WriteAllLines(path, ValidLines);
            Assert.True(Hp35RomFile.Read(path).IsValid);

            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                AssertInvalid(Hp35RomFile.Read(path), "rom/hp-35.rom cannot be read");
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
