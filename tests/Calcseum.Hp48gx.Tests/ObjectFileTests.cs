using System.Globalization;
using System.Text;

namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// The object files without a ROM. The nibble sequences are those that revision K made (hp48gx-objects.md, 1.3 to 1.5,
/// marked M), or V's example where named.
/// </summary>
public class ObjectFileTests
{
    // hp48gx-objects.md, 1.3, M.
    private const string Real42 = "33920 100 000000000524 0";
    private const string StringHi = "C2A20 90000 8494";
    private const string ListOneA = "47A20 9C2A2 C2A20 70000 14 B2130";
    private const string TwoTimes = "D9D20 E1632 ED2A2 EEDA1 93632 B2130";
    private const string NameHello = "84E20 50 8454C4C4F4";

    // hp48gx-objects.md, 1.5, M and V.
    private const string EmptyDirectory = "69A20 FF7 00000 00000";
    private const string DirectoryX7 = "69A20 FF7 A0000 00000 10 85 10 33920 000 000000000007 0";
    private const string DirectoryD3 = "69A20 FF7 A0000 00000 10 44 10 C2A20 70000 33";

    [Theory]
    [InlineData(Real42, 21)]
    [InlineData(StringHi, 14)]
    [InlineData(ListOneA, 27)]
    [InlineData(TwoTimes, 30)]
    [InlineData(NameHello, 17)]
    [InlineData(EmptyDirectory, 18)]
    [InlineData(DirectoryX7, 45)]
    [InlineData(DirectoryD3, 36)]
    // hp48gx-objects.md, 1.3: a system binary has 10 nibbles, a tagged object 7 + 2·count + the object (V's example).
    [InlineData("11920 00000", 10)]
    [InlineData("CFA20 40 255454C4 33920 100 000000000524 0", 7 + 8 + 21)]
    public void TheSizeFollowsFromThePrologue(string nibbles, int size)
    {
        var parsed = Parse(nibbles);
        Assert.Equal(size, ObjectFile.Size(i => parsed[i], 0, parsed.Length, isFromFile: true));
    }

    /// <summary>hp48gx-objects.md, 1.3 and 1.4: a cut object and an unknown prologue have no size.</summary>
    [Theory]
    [InlineData("33920 100 000000000")]
    [InlineData("47A20 9C2A2 C2A20 70000 14")]
    [InlineData("C2A20 90000 84")]
    [InlineData("12345 00000")]
    public void ADamagedObjectHasNoSize(string nibbles)
    {
        var parsed = Parse(nibbles);
        Assert.Null(ObjectFile.Size(i => parsed[i], 0, parsed.Length, isFromFile: true));
    }

    /// <summary>Own choice (hp48gx-objects.md, 9, after P 2.5): a composite in a file must not point into the RAM.</summary>
    [Fact]
    public void APointerIntoTheRamDamagesALoadedComposite()
    {
        var parsed = Parse("D9D20 00008 B2130");
        Assert.Null(ObjectFile.Size(i => parsed[i], 0, parsed.Length, isFromFile: true));
        Assert.Equal(15, ObjectFile.Size(i => parsed[i], 0, parsed.Length, isFromFile: false));
    }

    /// <summary>hp48gx-objects.md, 1.1 and 1.2: the header with the revision, two nibbles in each byte; the pad nibble is 0 (9).</summary>
    [Fact]
    public void ASaveWritesTheHeaderAndPadsWithZero()
    {
        var file = ObjectFile.Write('K', Parse(Real42));

        Assert.Equal("HPHP48-K", Encoding.ASCII.GetString(file, 0, 8));
        Assert.Equal(8 + 11, file.Length);
        Assert.Equal(0x33, file[8]);
        Assert.Equal(0x00, file[^1] & 0xF0);
    }

    /// <summary>hp48gx-objects.md, 1.1 to 1.3: a binary file gives the nibbles of its object.</summary>
    [Theory]
    [InlineData(Real42)]
    [InlineData(TwoTimes)]
    [InlineData(DirectoryX7)]
    public void ABinaryFileGivesItsObject(string nibbles)
    {
        var loaded = ObjectFile.Read(ObjectFile.Write('K', Parse(nibbles)));

        Assert.Null(loaded.Reason);
        Assert.Equal(Parse(nibbles), loaded.Nibbles);
    }

    /// <summary>Decision of the user (gap 2): bytes after the object are ignored, however many; any letter is accepted (9).</summary>
    [Fact]
    public void BytesAfterTheObjectAndTheLetterDoNotMatter()
    {
        byte[] file = [.. ObjectFile.Write('M', Parse(StringHi)), .. new byte[100]];

        Assert.Equal(Parse(StringHi), ObjectFile.Read(file).Nibbles);
    }

    /// <summary>REQ-20: a reason for each file that holds no object (hp48gx-objects.md, 1.1, 1.3, 9).</summary>
    [Theory]
    [InlineData("no header")]
    [InlineData("hp49")]
    [InlineData("cut")]
    [InlineData("prologue")]
    [InlineData("empty")]
    [InlineData("large")]
    public void AFileWithoutAnObjectIsRefused(string kind)
    {
        var file = kind switch
        {
            "no header" => Encoding.ASCII.GetBytes("« 2 * »"),
            "hp49" => [.. Encoding.ASCII.GetBytes("HPHP49-X"), .. Pack(Real42)],
            "cut" => ObjectFile.Write('K', Parse(TwoTimes)[..20]),
            "prologue" => ObjectFile.Write('K', Parse("12345 00000")),
            "empty" => Encoding.ASCII.GetBytes("HPHP48-K"),
            _ => new byte[ObjectFile.LongestFile + 1],
        };

        var loaded = ObjectFile.Read(file);

        Assert.NotNull(loaded.Reason);
        Assert.Null(loaded.Nibbles);
        Assert.Null(loaded.Text);
    }

    /// <summary>hp48gx-objects.md, 2.1 and 2.2: a missing T counts as 1 (own choice, 9), so CR LF becomes LF.</summary>
    [Fact]
    public void TextWithoutModeTranslatesLineEnds()
    {
        var text = ReadText("%%HP: ;\r\n« 2\r\n* »");

        Assert.Equal("\n« 2\n* »", Latin1(text.Characters));
        Assert.Null(text.Mark);
    }

    /// <summary>hp48gx-objects.md, 2.2: mode 0 changes nothing, also no trigraph.</summary>
    [Fact]
    public void ModeZeroChangesNothing()
    {
        Assert.Equal("\r\n\\<<", Latin1(ReadText("%%HP: T(0);\r\n\\<<").Characters));
    }

    /// <summary>hp48gx-objects.md, 2.2 and 2.3: mode 3 translates trigraphs, \nnn, and \\ up to 255.</summary>
    [Fact]
    public void ModeThreeTranslatesTrigraphs()
    {
        var text = ReadText("%%HP: T(3)A(D)F(.);\\<< 2 \\-> \\\\ \\065 \\171 \\O/ \\0/ \\? \\>>");

        Assert.Equal("« 2 \u008D \\ A « Ø Ø \\? »", Latin1(text.Characters));
        Assert.Equal('.', text.Mark);
    }

    /// <summary>hp48gx-objects.md, 2.2: mode 2 translates only the codes up to 159.</summary>
    [Fact]
    public void ModeTwoStopsAt159()
    {
        Assert.Equal("\u008D \\<< \u009F \\160", Latin1(ReadText("%%HP: T(2);\\-> \\<< \\159 \\160").Characters));
    }

    /// <summary>hp48gx-objects.md, 2.1: the fraction mark of the header; the swap stays out of strings (Design Notes).</summary>
    [Fact]
    public void TheFractionMarkIsSwappedOutsideOfStrings()
    {
        var text = ReadText("%%HP: T(3)F(,);{ 3,5 \"3,5.\" 1.2 }");

        Assert.Equal(',', text.Mark);
        Assert.Equal("{ 3.5 \"3,5.\" 1,2 }", Latin1(text.ForCalculator('.')));
        Assert.Equal("{ 3,5 \"3,5.\" 1.2 }", Latin1(text.ForCalculator(',')));
    }

    /// <summary>Own choice (9): the position of a character is the line and the column in the file, counted from 1.</summary>
    [Fact]
    public void APositionIsALineAndAColumnOfTheFile()
    {
        var text = ReadText("%%HP: T(3);\r\n\\<< 2\r\n  ) \\>>");

        // The translated text is "\n« 2\n  ) »"; the parenthesis is its 8th character.
        Assert.Equal((3, 3), text.Position(7));
        Assert.Equal((2, 1), text.Position(1));
        Assert.Equal((3, 8), text.Position(100));
    }

    /// <summary>Own choice, hp48gx-objects.md, section 9: an unknown T or F is refused.</summary>
    [Theory]
    [InlineData("%%HP: T(7);1")]
    [InlineData("%%HP: F(x);1")]
    public void AnUnknownFieldIsRefused(string file)
    {
        Assert.NotNull(ObjectFile.Read(Encoding.Latin1.GetBytes(file)).Reason);
    }

    /// <summary>Own choice, hp48gx-objects.md, section 9: a text of only spaces and line ends holds no object.</summary>
    [Fact]
    public void AnEmptyTextIsEmpty()
    {
        Assert.True(ReadText("%%HP: T(3);\r\n  \r\n").IsEmpty);
        Assert.False(ReadText("%%HP: T(3);1").IsEmpty);
    }

    /// <summary>INV-3: without a ROM of revision K, the engine refuses both transfers with a reason, from bytes only.</summary>
    [Fact]
    public void AnotherRevisionRefusesBoth()
    {
        var emulator = new Hp48gxEmulator(OwnRom.CreateWithDisplay().ToRom());

        var load = emulator.LoadObject(ObjectFile.Write('K', Parse(Real42)));
        var save = emulator.SaveObject();

        Assert.True(load.IsDone);
        Assert.Contains("revision K", load.Reason);
        Assert.True(save.IsDone);
        Assert.Contains("revision K", save.Reason);
        Assert.Null(save.File);
    }

    /// <summary>
    /// INV-3, REQ-20: a program of our own with the letter K never waits at the key wait of the stack, so the load waits;
    /// a second one is refused, and a cancel ends the first with a reason.
    /// </summary>
    [Fact]
    public void ALoadWaitsUntilItIsCancelled()
    {
        // The program goes to itself for ever, so it never sleeps.
        var rom = OwnRom.CreateWithDisplay();
        var emulator = new Hp48gxEmulator(Hp48gxRomFile.Parse(rom.Goto(rom.Here).ToFile('K')).Rom!);

        var load = emulator.LoadObject(ObjectFile.Write('K', Parse(Real42)));
        emulator.Advance(TimeSpan.FromMilliseconds(100));
        var second = emulator.SaveObject();
        emulator.CancelTransfer();
        emulator.Advance(TimeSpan.FromMilliseconds(10));

        Assert.True(second.IsDone);
        Assert.NotNull(second.Reason);
        Assert.True(load.IsDone);
        Assert.Contains("cancelled", load.Reason);
    }

    /// <summary>
    /// INV-3: a program of our own with the letter K sleeps as at the key wait of the stack, with OUT 1FF and key
    /// interrupts on (hp48gx-objects.md, 3.6); the test writes the RAM pointers and the six return-stack entries of 3.8.
    /// A binary load puts the object on level 1 (3.7), and a save gives the file back equal.
    /// </summary>
    [Fact]
    public void AnOwnProgramAtAKeyWaitLoadsAndSaves()
    {
        var rom = OwnRom.CreateWithDisplay().LoadC(0x1FF, 3).Add(OwnRom.SetOutput);
        var sleep = rom.Here;
        rom.Add(OwnRom.Sleep).Goto(sleep).At(OwnRom.Interrupt).Add(OwnRom.ReturnFromInterrupt);
        var emulator = new Hp48gxEmulator(Hp48gxRomFile.Parse(rom.ToFile('K')).Rom!);
        emulator.Advance(TimeSpan.FromMilliseconds(10));

        // An empty stack: TEMPTOP, the return stack of the stack's key wait, then free memory, then 00000 at DSKTOP.
        int[] entries = [0x385B6, 0x385CA, 0x4204B, 0x420AF, 0x42190, 0x421C2];
        var ram = emulator.Machine.Ram;
        for (var i = 0; i < entries.Length; i++)
        {
            Nibbles.WriteNumber(ram.Slice(0x1000 + (5 * i), 5), entries[i]);
        }

        Nibbles.WriteNumber(ram.Slice(0x6EE, 5), 0x81000);
        Nibbles.WriteNumber(ram.Slice(0x6F3, 5), 0x81000 + (5 * entries.Length));
        Nibbles.WriteNumber(ram.Slice(0x6F8, 5), 0x8FFFB);
        Nibbles.WriteNumber(ram.Slice(0x6FD, 5), 0x90000);
        var file = ObjectFile.Write('K', Parse(TwoTimes));

        var load = emulator.LoadObject(file);
        emulator.Advance(TimeSpan.FromSeconds(2));
        var save = emulator.SaveObject();
        emulator.Advance(TimeSpan.FromSeconds(1));

        Assert.True(load.IsDone);
        Assert.Null(load.Reason);
        Assert.Equal(0x8FFF6, (int)Nibbles.ReadNumber(emulator.Machine.Ram.Slice(0x6F8, 5)));
        Assert.True(save.IsDone);
        Assert.Null(save.Reason);
        Assert.Equal(file, save.File);
    }

    internal static byte[] Parse(string nibbles) =>
        [.. nibbles.Where(c => c != ' ').Select(c => byte.Parse(c.ToString(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture))];

    private static byte[] Pack(string nibbles) => ObjectFile.Write('K', Parse(nibbles))[8..];

    private static TextFile ReadText(string file)
    {
        var loaded = ObjectFile.Read(Encoding.Latin1.GetBytes(file));
        Assert.Null(loaded.Reason);
        return loaded.Text!;
    }

    private static string Latin1(byte[] characters) => Encoding.Latin1.GetString(characters);
}
