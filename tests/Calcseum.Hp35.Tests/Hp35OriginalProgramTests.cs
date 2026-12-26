using Calcseum.Hp35.Emulator;

namespace Calcseum.Hp35.Tests;

/// <summary>
/// The emulator with the ROM v2 that a person has put into the folder <c>roms</c> of the repository. Git ignores this
/// folder; without the file the tests that need it are skipped.
/// </summary>
public class Hp35OriginalProgramTests
{
    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);

    private static readonly string RomPath = Path.Combine(FindRepository(), "roms", "hp-35-v2.rom");

    /// <summary>The cases that the web version passes too, see <see cref="DisplayCase.ReadAllWithRom"/>.</summary>
    [Theory]
    [MemberData(nameof(ReadSharedCases))]
    public void ShowsTheDisplaysOfTheSharedCases(string group, string source, string keys, string expected)
    {
        var emulator = Start();
        List<string> displays = [ReadDisplay(emulator), .. Press(emulator, keys)];
        var actual = string.Join(' ', displays.TakeLast(expected.Split(' ').Length));
        Assert.True(expected == actual, $"{group}, {source}: {keys}\nexpected {expected}\nactual   {actual}");
    }

    public static IEnumerable<TheoryDataRow<string, string, string, string>> ReadSharedCases() =>
        DisplayCase.ReadAllWithRom().Select(row =>
            new TheoryDataRow<string, string, string, string>(row.Group, row.Source, row.Keys, row.Displays!));

    /// <summary>Notices when cases are lost, also without the ROM. New ones may be added.</summary>
    [Fact]
    public void SharedCasesAreCompleteAndNameTheirSource()
    {
        var cases = DisplayCase.ReadAllWithRom();

        Assert.True(cases.Length >= 92);
        Assert.DoesNotContain(cases, row => string.IsNullOrWhiteSpace(row.Source));
        Assert.All(cases, row => Assert.False(string.IsNullOrWhiteSpace(row.Displays)));
    }

    /// <summary>REQ-08: hp35-processor.md, Keys (P 25).</summary>
    [Fact]
    public void HeldKeyCountsOnce()
    {
        var emulator = Start();

        emulator.Press(Hp35Key.Digit5);
        emulator.Advance(2 * Second);
        emulator.Release(Hp35Key.Digit5);

        Assert.Equal("5.", ReadDisplay(emulator));
    }

    /// <summary>REQ-09, own choice (decision of 2026-12-23); the results: M p. 1 and M p. 19. The program needs time for the sine.</summary>
    [Theory]
    [InlineData("12 ↑ 3 +", "15.")]
    [InlineData(".5 arc sin CLx 12 ↑ 3 +", "15.")]
    public void QuickKeysAllCountInTheirOrder(string keys, string expected)
    {
        var emulator = Start();
        foreach (var key in Keys.Parse(keys))
        {
            emulator.Press(key);
            emulator.Release(key);
        }

        emulator.Advance(5 * Second);

        Assert.Equal(expected, ReadDisplay(emulator));
    }

    /// <summary>REQ-07: hp35-processor.md, Time and start (L): sine takes about half a second.</summary>
    [Fact]
    public void SineTakesAboutHalfASecond()
    {
        var emulator = Start();
        Press(emulator, "30");
        emulator.Press(Hp35Key.Sine);
        emulator.Release(Hp35Key.Sine);

        var time = TimeSpan.Zero;
        while (emulator.Display.Trim() != ".5" && time < 5 * Second)
        {
            emulator.Advance(TimeSpan.FromMilliseconds(10));
            time += TimeSpan.FromMilliseconds(10);
        }

        Assert.InRange(time.TotalSeconds, 0.3, 0.8);
    }

    private static Hp35Emulator Start()
    {
        Assert.SkipUnless(File.Exists(RomPath), "There is no file roms/hp-35-v2.rom.");
        var file = Hp35RomFile.Read(RomPath);
        Assert.True(file.IsValid, file.Problem);
        return new Hp35Emulator(file.Rom);
    }

    private static List<string> Press(Hp35Emulator emulator, string keys)
    {
        var displays = new List<string>();
        foreach (var key in Keys.Parse(keys))
        {
            emulator.Press(key);
            emulator.Release(key);
            displays.Add(ReadDisplay(emulator));
        }

        return displays;
    }

    /// <summary>Waits until the longest calculation is over, then watches for a second whether the display blinks.</summary>
    private static string ReadDisplay(Hp35Emulator emulator)
    {
        emulator.Advance(3 * Second);
        var displays = new HashSet<string>();
        for (var i = 0; i < 100; i++)
        {
            emulator.Advance(Second / 100);
            displays.Add(emulator.Display);
        }

        var isBlinking = displays.RemoveWhere(string.IsNullOrWhiteSpace) > 0;
        return Keys.Shorten(Assert.Single(displays), isBlinking);
    }

    private static string FindRepository()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Calcseum.slnx")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? AppContext.BaseDirectory;
    }
}
