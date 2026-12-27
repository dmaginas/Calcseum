namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-08 and REQ-09: the ROM file, hp48gx-hardware.md, sections 9.2 to 9.4, with a file of our own.</summary>
public class Hp48gxRomFileTests
{
    [Fact]
    public void ValidFileHasItsRevision()
    {
        var file = Hp48gxRomFile.Parse(new OwnRom().ToFile('R'));

        Assert.True(file.IsValid);
        Assert.Null(file.Problem);
        Assert.Equal('R', file.Rom.Revision);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(262144)]
    [InlineData(524287)]
    [InlineData(1048576)]
    public void SizeMustBeRight(int size) =>
        AssertInvalid(Hp48gxRomFile.Parse(new byte[size]), $"rom/hp-48gx.rom has {size} bytes instead of 524288");

    [Fact]
    public void TextOfTheVersionMustBeThere() =>
        AssertInvalid(Hp48gxRomFile.Parse(new byte[524288]), "rom/hp-48gx.rom is not a program of the HP 48GX");

    /// <summary>Section 9.4: the upper nibble first.</summary>
    [Fact]
    public void ExchangedNibblesAreRefused() =>
        AssertInvalid(
            Hp48gxRomFile.Parse([.. OwnRom.Create().Select(value => (byte)((value << 4) | (value >> 4)))]),
            "rom/hp-48gx.rom is not a program of the HP 48GX");

    /// <summary>Each quarter of the ROM counts, and so do the bytes beside the hardware registers.</summary>
    [Theory]
    [InlineData(0x00000)]
    [InlineData(0x0007F)]
    [InlineData(0x000A0)]
    [InlineData(0x20000)]
    [InlineData(0x40000)]
    [InlineData(0x7FFFF)]
    public void ChangedByteIsFound(int place)
    {
        var bytes = OwnRom.Create();
        bytes[place] ^= 0x10;

        AssertInvalid(Hp48gxRomFile.Parse(bytes), "rom/hp-48gx.rom is damaged, its checksum is wrong");
    }

    /// <summary>
    /// Section 9.3: a file read out of a calculator holds the hardware registers at 00100–0013F. They do not count, and
    /// the program gets zeros there.
    /// </summary>
    [Fact]
    public void HardwareRegistersInTheFileAreIgnored()
    {
        var bytes = OwnRom.Create();
        for (var i = 0x80; i < 0xA0; i++)
        {
            bytes[i] = 0x8E;
        }

        var file = Hp48gxRomFile.Parse(bytes);

        Assert.True(file.IsValid);
        Assert.All(file.Rom.Nibbles[0x100..0x140], nibble => Assert.Equal(0, nibble));
    }

    /// <summary>Section 9.3, with files that a person has put into the folder <c>roms</c>; skipped without them.</summary>
    [Theory]
    [InlineData("gxrom-l", 'L')]
    [InlineData("gxrom-m", 'M')]
    [InlineData("gxrom-r", 'R')]
    public void FilesReadOutOfACalculatorAreValid(string name, char revision)
    {
        var path = Path.Combine(OriginalProgram.FindRepository(), "roms", name);
        Assert.SkipUnless(File.Exists(path), $"There is no file roms/{name}.");

        var file = Hp48gxRomFile.Read(path);

        Assert.True(file.IsValid, file.Problem);
        Assert.Equal(revision, file.Rom.Revision);
    }

    [Fact]
    public void FileIsReadAndChecked()
    {
        using var folder = new TemporaryFolder();
        File.WriteAllBytes(folder.File, OwnRom.Create());
        Assert.Equal('Z', Hp48gxRomFile.Read(folder.File).Rom?.Revision);

        File.WriteAllBytes(folder.File, new byte[3]);
        AssertInvalid(Hp48gxRomFile.Read(folder.File), "rom/hp-48gx.rom has 3 bytes instead of 524288");
    }

    [Fact]
    public void MissingFileOrFolderIsNamed()
    {
        using var folder = new TemporaryFolder();

        AssertInvalid(Hp48gxRomFile.Read(folder.File), "no file rom/hp-48gx.rom");
        AssertInvalid(Hp48gxRomFile.Read(Path.Combine(folder.File, "deeper")), "no file rom/hp-48gx.rom");
    }

    [Fact]
    public void LockedFileIsNamed()
    {
        using var folder = new TemporaryFolder();
        File.WriteAllBytes(folder.File, OwnRom.Create());
        using var stream = new FileStream(folder.File, FileMode.Open, FileAccess.Read, FileShare.None);

        AssertInvalid(Hp48gxRomFile.Read(folder.File), "rom/hp-48gx.rom cannot be read");
    }

    private static void AssertInvalid(Hp48gxRomFile file, string problem)
    {
        Assert.False(file.IsValid);
        Assert.Null(file.Rom);
        Assert.Equal(problem, file.Problem);
    }

    private sealed class TemporaryFolder : IDisposable
    {
        private readonly string _path = Directory.CreateTempSubdirectory("Calcseum").FullName;

        public string File => Path.Combine(_path, "test.rom");

        public void Dispose() => Directory.Delete(_path, recursive: true);
    }
}
