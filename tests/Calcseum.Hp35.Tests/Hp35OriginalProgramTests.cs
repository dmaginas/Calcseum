using Calcseum.Hp35.Emulator;

namespace Calcseum.Hp35.Tests;

/// <summary>
/// The emulator with the ROM v2 that a person has put into the folder <c>roms</c> of the repository. Git ignores this
/// folder; without the file the tests are skipped. Each row names its source: "M p." is a page of the HP-35 Operating
/// Manual, "E v2" is the emulator of the sources with ROM v2, observed on 2026-12-23. The rows have the form of
/// <see cref="Hp35CalculatorTests"/>.
/// </summary>
public class Hp35OriginalProgramTests
{
    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);

    private static readonly string RomPath = Path.Combine(FindRepository(), "roms", "hp-35-v2.rom");

    /// <summary>REQ-12: hp35-behaviour.md, Examples.</summary>
    [Theory]
    [InlineData("M p. 24", "", "0.")]
    [InlineData("M p. 1", "12 ↑ 3 +", "12. 3. 15.")]
    [InlineData("M p. 1", "12 ↑ 3 −", "9.")]
    [InlineData("M p. 1", "12 ↑ 3 ×", "36.")]
    [InlineData("M p. 1", "12 ↑ 3 ÷", "4.")]
    [InlineData("M p. 2", "3 ↑ +", "6.")]
    [InlineData("M p. 2", "3 ↑ ×", "9.")]
    [InlineData("M p. 3", "1 ↑ 3 + 5 + 7 + 9 +", "25.")]
    [InlineData("M p. 3", "2 ↑ 4 × 6 × 8 × 10 ×", "3840.")]
    [InlineData("M p. 4", "2 ↑ 3 + 4 ÷ 5 + 6 ×", "5. 4. 1.25 5. 6.25 6. 37.5")]
    [InlineData("M p. 4", "12 ↑ 1.58 ×", "18.96")]
    [InlineData("M p. 4", "12 ↑ 1.58 × 8 ↑ 2.67 ×", "21.36")]
    [InlineData("M p. 4", "12 ↑ 1.58 × 8 ↑ 2.67 × +", "40.32")]
    [InlineData("M p. 5", "12 ↑ 1.58 × 8 ↑ 2.67 × + 16 ↑ .54 ×", "8.64")]
    [InlineData("M p. 5", "12 ↑ 1.58 × 8 ↑ 2.67 × + 16 ↑ .54 × +", "48.96")]
    [InlineData("M p. 5", "7 ↑ 3 +", "10.")]
    [InlineData("M p. 5", "7 ↑ 3 + 5 ↑ 11 + ×", "16. 160.")]
    [InlineData("M p. 5", "7 ↑ 3 + 5 ↑ 11 + × 13 ↑ 17 + ×", "30. 4800.")]
    [InlineData("M p. 7", "3 ↑ 4 ×", "12.")]
    [InlineData("M p. 7", "3 ↑ 4 × 5 ↑ 6 × +", "30. 42.")]
    [InlineData("M p. 8", "49 √x", "7.")]
    [InlineData("M p. 8", "25 1/x", ".04")]
    [InlineData("M p. 8", "3 ↑ × 4 ↑ × + √x", "9. 4. 4. 16. 25. 5.")]
    [InlineData("M p. 9", "3 ↑ × π ×", "9. 3.141592654 28.27433389")]
    [InlineData("M p. 9", "9 ↑ 2 x^y", "512.")]
    [InlineData("M p. 10", "1972 ↑ 1965 − 1/x", "7. .1428571429")]
    [InlineData("M p. 10", "1972 ↑ 1965 − 1/x 1.37 EEX 9 ↑ 926 EEX 6 ÷", "1.479481641")]
    [InlineData("M p. 10", "1972 ↑ 1965 − 1/x 1.37 EEX 9 ↑ 926 EEX 6 ÷ x^y", "1.057551118")]
    [InlineData("M p. 12", "987654 ↑ × 1/x", "9.754604237|11 1.025156916|-12")]
    [InlineData("M p. 14", "CHS 3 ↑ CHS 4 ×", "12.")]
    [InlineData("M p. 14", "CHS 3 ↑ CHS 4 × 5 CHS ×", "-5. -60.")]
    [InlineData("M p. 14", "CHS 3 ↑ CHS 4 × 5 CHS × 6 CHS ×", "-6. 360.")]
    [InlineData("M p. 15", "25 STO 1 RCL ÷", "25. 1. 25. .04")]
    [InlineData("M p. 15", "25 STO 1 RCL ÷ 3 RCL ÷", "3. 25. .12")]
    [InlineData("M p. 16", "1 ↑ 2 ↑ 3 ↑ 4 R↓ R↓ R↓ R↓", "4. 3. 2. 1. 4.")]
    [InlineData("M p. 16", "2 ↑ 9 x⇄y x^y", "512.")]
    [InlineData("M p. 17", "2 ↑ 10 x^y", "100.")]
    [InlineData("M p. 18", "CHS 25.6 tan", "-.4791197214")]
    [InlineData("M p. 19", ".3 arc sin", ".3 .3 17.45760312")]
    [InlineData("M p. 19", "CHS .7 arc cos", "-.7 -.7 134.427004")]
    [InlineData("M p. 22", "5 ln", "1.609437912")]
    [InlineData("M p. 32", "3 1/x 6 1/x + 1/x", ".5 2.")]
    [InlineData("M p. 32", "292 1/x 1 + 1/x 15 + 1/x 7 + 1/x 3 +", "3.141592653")]
    [InlineData("M p. 32", "3 ↑ 4 × 5 ↑ 6 × + 7 ↑ 8 × +", "98.")]
    [InlineData("M p. 32", "3 ↑ 4 + 5 ↑ 6 + × 7 ↑ 8 + ×", "1155.")]
    [InlineData("M p. 32", "4 ↑ 5 × 7 ÷ 29 ↑ 3 ÷ 11 ÷ + 19 ↑ 2 ↑ 4 + ÷ 13 ↑ π + 4 ÷ + ×", "26.90641536")]
    [InlineData("M p. 33", "2.54 STO 5 ↑ 12 × 3 + RCL ×", "2.54 160.02")]
    [InlineData("M p. 33", "2672 ↑ 2341 STO − 1 ↑ .35 − × RCL ÷ 12 × 6.5 ÷ 100 ×", "16.96710808")]
    [InlineData("M p. 35", "3 ↑ 4 + ↑ 25 ↑ 7 ↑ 9 + √x × log ↑ 6 + ×", "56.")]
    public void ExamplesOfTheManual(string source, string keys, string expected) => AssertDisplays(source, keys, expected);

    /// <summary>REQ-12: hp35-behaviour.md, Known deviations, column Manual, and the steps of the problems as E v2 shows them.</summary>
    [Theory]
    [InlineData("M p. 9", "2 ↑ 3 ÷ 8 x^y", "3.999999999")]
    [InlineData("M p. 10", "17 ↑ 1.05 x^y", "2.292018319")]
    [InlineData("M p. 18", "3.191489362 ln", "1.160487693")]
    [InlineData("M p. 18", "3.191489362 ln 25000 ×", "29012.19233")]
    [InlineData("M p. 18", "30.5 sin", ".5075383628")]
    [InlineData("M p. 18", "150 cos", "-.8660254041")]
    [InlineData("M p. 19", "10.2 arc tan", "84.40066068")]
    [InlineData("E v2, M p. 32", "45 cos", ".7071067814")]
    [InlineData("E v2, M p. 32", "45 cos 150 cos ×", "-.8660254041 -.6123724361")]
    [InlineData("E v2, M p. 32", "45 cos 150 cos × 45 sin", ".7071067814")]
    [InlineData("E v2, M p. 32", "45 cos 150 cos × 45 sin 150 sin ×", ".4999999995 .3535533903")]
    [InlineData("E v2, M p. 32", "45 cos 150 cos × 45 sin 150 sin × 60 cos × +", ".5000000001 .1767766952 -.4355957409")]
    [InlineData("M p. 32, problem 6", "45 cos 150 cos × 45 sin 150 sin × 60 cos × + arc cos 60 ×",
        "-.4355957409 115.8232079 6. 60. 6949.392474")]
    [InlineData("E v2, M p. 33", "30 ↑ tan x⇄y cos", ".577350269 30. .866025404")]
    [InlineData("M p. 33, problem 7a", "30 ↑ tan x⇄y cos 5 × ×", "4.33012702 2.5")]
    [InlineData("M p. 33, problem 7b", "3 ↑ ↑ 4 ÷ arc tan", "36.86989764")]
    [InlineData("M p. 33, problem 7b, sine: E v2", "3 ↑ ↑ 4 ÷ arc tan sin ÷", ".5999999997 5.000000003")]
    [InlineData("E v2", "2 ↑ 9 x^y", "80.99999995")]
    public void LastDigitsAreThoseOfTheOriginal(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    /// <summary>REQ-13: hp35-processor.md, ROM file. ROM v4 shows 2.02.</summary>
    [Fact]
    public void BugOfTheExponentialIsThere() => AssertDisplays("E v2", "2.02 ln e^x", ".7030975114 2.");

    [Theory]
    [InlineData("M p. 13", "9.10", "9. 9. 9.1 9.10")]
    [InlineData("M p. 13", "15.6 EEX 1 2", "15.6 15.6|01 15.6|12")] // The manual prints no exponent directly after EEX.
    [InlineData("M p. 13", "9.109 EEX CHS 3 1", "9.109|-00 9.109|-03 9.109|-31")]
    [InlineData("M p. 10", "1.37 EEX 9 ↑", "1.37|09")]
    [InlineData("M p. 14", "CLx CHS 3", "-0. -3.")]
    [InlineData("M p. 14", "3 CHS ↑ CHS 4", "3. -4.")]
    [InlineData("M p. 19", "CLx CHS .", "-0. -.")]
    [InlineData("M p. 6", "1 ↑ 2 ↑ 3 ↑ 4 ↑ R↓ R↓ R↓", "4. 4. 3. 2.")]
    [InlineData("M p. 6, 7", "1 ↑ 2 ↑ 3 ↑ 4 + R↓ R↓ R↓", "7. 2. 1. 1.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 30 sin R↓ R↓ R↓", ".5 3. 2. 2.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 4 √x R↓ R↓ R↓", "2. 3. 2. 1.")]
    [InlineData("M p. 22", "1 EEX 99 ↑ 10 ×", "9.999999999|99")]
    [InlineData("M p. 22", "1 EEX CHS 99 ↑ 10 ÷", "0.")]
    [InlineData("M p. 22", "1 ↑ 0 ÷ CLx", "*0. 0.")]
    [InlineData("M p. 22", "1 CHS √x CLx", "*0. 0.")]
    [InlineData("M p. 22", "0 ln CLx", "*0. 0.")]
    [InlineData("M p. 22", "1.1 arc sin CLx", "*0. 0.")]
    public void EntryStackAndErrorsAreThoseOfTheManual(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    /// <summary>hp35-processor.md, ROM file: here ROM v2 differs from the rows with source E, which are from v4.</summary>
    [Theory]
    [InlineData("E v2", "1 EEX 5 CHS", "1. 1.|05 1.|05")]
    [InlineData("E v2", "5 EEX CHS 1 . 2", "5. 5.|-00 5.|-01 5.|-10 5.|-02")]
    [InlineData("E v2", ".0000000000 EEX 5", ".0000000000 .0000000000 .0000000000|05")]
    [InlineData("E v2", "CLx CHS x⇄y x⇄y", "-0. 0. 0.")]
    [InlineData("E v2", "CLx CHS R↓ R↓ R↓ R↓", "-0. 0. 0. 0. 0.")]
    [InlineData("E v2", "CLx CHS STO 5 RCL", "-0. -0. 5. 0.")]
    public void EntryDiffersFromVersion4(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    /// <summary>REQ-11: hp35-processor.md, Time and start; own choice.</summary>
    [Fact]
    public void StackAndMemoryAreEmptyAtTheStart() => AssertDisplays("own choice", "R↓ R↓ R↓ RCL", "0. 0. 0. 0. 0.");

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

    private static void AssertDisplays(string source, string keys, string expected)
    {
        var emulator = Start();
        List<string> displays = [ReadDisplay(emulator), .. Press(emulator, keys)];
        var actual = string.Join(' ', displays.TakeLast(expected.Split(' ').Length));
        Assert.True(expected == actual, $"{source}: {keys}\nexpected {expected}\nactual   {actual}");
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
