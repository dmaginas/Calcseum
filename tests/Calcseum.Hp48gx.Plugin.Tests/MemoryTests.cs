using System.Security.Cryptography;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Calcseum.App;
using Calcseum.Hp48gx.Tests;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// The view keeps the memory and gives the time of the computer. Most tests use programs of our own: one counts in RAM
/// and shows the number, the other sleeps and shows the clock that the emulator sets. The requirements are those of the
/// story "Users find their programs again in the HP 48GX".
/// </summary>
public sealed class MemoryTests : IDisposable
{
    /// <summary>The time of the next event of TIMER2, 13 nibbles, and its CRC (hp48gx-hardware.md, 6.1).</summary>
    private const int EventTime = 0x80058;
    private const int EventChecksum = 0x80065;
    private const int EventNibbles = 13;

    /// <summary>TIMER2, 8 nibbles, and its steps in a second (hp48gx-hardware.md, 2 and 2.6).</summary>
    private const int Timer = OwnRom.Registers + 0x38;
    private const int TimerNibbles = 8;
    private const int StepsPerSecond = 8192;

    /// <summary>The program with the clock shows the registers in this number of rows, and the RAM below.</summary>
    private const int RegisterRows = 3;

    /// <summary>The byte behind the mark of the file, which has 8 bytes.</summary>
    private const int VersionPlace = 8;

    private static readonly TimeSpan Minute = TimeSpan.FromMinutes(1);

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    private string RomFolder => Path.Combine(_folder.FullName, "rom");

    private string StateFolder => Path.Combine(_folder.FullName, "Calcseum");

    private string StatePath => Path.Combine(StateFolder, StateFile.Name);

    private string UnusablePath => Path.Combine(StateFolder, "hp-48gx-state.unusable-1.bin");

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>REQ-13: another view of the same window reads what the first one has just written.</summary>
    [AvaloniaFact]
    public async Task CounterGoesOnAfterAnotherModel()
    {
        WriteRom(CreateCounter());
        var clock = new ManualClock();
        var window = WindowDriver.Open(CreateModel(clock), CreateModel(clock));
        await Count(window, clock);
        var before = ReadCounter(window);

        ChooseModel(window, 1);

        Assert.Equal(before, ReadCounter(window));
        await Count(window, clock);
        Assert.True(ReadCounter(window) > before);
    }

    /// <summary>REQ-13.</summary>
    [AvaloniaFact]
    public async Task CounterGoesOnAfterTheWindowWasClosed()
    {
        WriteRom(CreateCounter());
        var clock = new ManualClock();
        var before = await CountAndClose(clock);
        clock.Advance(TimeSpan.FromDays(2));

        var window = Open(clock);

        Assert.Equal(before, ReadCounter(window));
        await Count(window, clock);
        Assert.True(ReadCounter(window) > before);
    }

    /// <summary>REQ-13: without an orderly end, the file of the last minute is there.</summary>
    [AvaloniaFact]
    public async Task StateIsWrittenEachMinute()
    {
        WriteRom(CreateCounter());
        var clock = new ManualClock();
        var window = Open(clock);
        await Count(window, clock);
        await PassTime(clock, Minute - clock.Passed - TimeSpan.FromMilliseconds(1));
        Assert.False(File.Exists(StatePath));

        await PassTime(clock, TimeSpan.FromMilliseconds(1));
        var first = File.ReadAllBytes(StatePath);
        var count = ReadCounter(window);

        await PassTime(clock, Minute - TimeSpan.FromMilliseconds(1));
        Assert.Equal(first, File.ReadAllBytes(StatePath));
        await PassTime(clock, TimeSpan.FromMilliseconds(1));
        Assert.NotEqual(first, File.ReadAllBytes(StatePath));

        // The first window never ends. What it wrote after the first minute is enough for a second one.
        File.WriteAllBytes(StatePath, first);
        Assert.Equal(count, ReadCounter(Open(clock)));
    }

    /// <summary>REQ-13: a file stands where the folder should be. The next try is after a minute.</summary>
    [AvaloniaFact]
    public async Task FolderThatCannotBeWrittenDisturbsNothing()
    {
        WriteRom(CreateCounter());
        File.WriteAllText(StateFolder, "");
        var clock = new ManualClock();
        var window = Open(clock);
        await Count(window, clock);
        await PassTime(clock, Minute);
        var before = ReadCounter(window);
        await Count(window, clock);
        Assert.True(ReadCounter(window) > before);

        File.Delete(StateFolder);
        await PassTime(clock, TimeSpan.FromSeconds(30));
        Assert.False(File.Exists(StatePath));
        await PassTime(clock, TimeSpan.FromSeconds(30));
        Assert.True(File.Exists(StatePath));
    }

    /// <summary>REQ-14: the calculator starts anew, and the old file is there under its new name.</summary>
    [AvaloniaTheory]
    [InlineData("cut short")]
    [InlineData("changed byte")]
    [InlineData("empty")]
    [InlineData("other version")]
    [InlineData("other ROM")]
    public async Task UnusableFileIsKeptAside(string defect)
    {
        WriteRom(CreateCounter());
        var clock = new ManualClock();
        await CountAndClose(clock);
        var state = File.ReadAllBytes(StatePath);
        switch (defect)
        {
            case "cut short":
                state = state[..^1];
                break;
            case "changed byte":
                state[state.Length / 2] ^= 1;
                break;
            case "empty":
                state = [];
                break;
            case "other version":
                ChangeVersion(state);
                break;
            default:
                WriteRom(CreateCounter(), revision: 'Y');
                break;
        }

        File.WriteAllBytes(StatePath, state);

        var window = Open(clock);

        Assert.Equal(0UL, ReadCounter(window));
        await Count(window, clock);
        Assert.Equal(state, File.ReadAllBytes(StatePath));
        window.Close();
        Assert.Equal(state, File.ReadAllBytes(UnusablePath));
        Assert.NotEqual(state, File.ReadAllBytes(StatePath));
        Assert.Equal(2, Directory.GetFiles(StateFolder).Length);
    }

    /// <summary>REQ-14.</summary>
    [AvaloniaFact]
    public async Task LockedFileIsNotOverwritten()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows refuses to rename a locked file.");
        WriteRom(CreateCounter());
        var clock = new ManualClock();
        await CountAndClose(clock);
        var state = File.ReadAllBytes(StatePath);

        using (new FileStream(StatePath, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var window = Open(clock);
            Assert.Equal(0UL, ReadCounter(window));
            window.Close();
        }

        Assert.Equal(state, File.ReadAllBytes(StatePath));
        Assert.Equal([StatePath], Directory.GetFiles(StateFolder));
    }

    /// <summary>REQ-09: without a program, nothing reads or changes the memory.</summary>
    [AvaloniaFact]
    public void StateStaysWithoutARom()
    {
        Directory.CreateDirectory(StateFolder);
        File.WriteAllBytes(StatePath, [1, 2, 3]);

        var window = Open(new ManualClock());
        Assert.Null(FindDisplay(window).Picture);
        window.Close();

        Assert.Equal([1, 2, 3], File.ReadAllBytes(StatePath));
        Assert.Equal([StatePath], Directory.GetFiles(StateFolder));
    }

    /// <summary>REQ-11: the local date and time of the computer, at each appearance.</summary>
    [AvaloniaFact]
    public async Task ClockIsSetWhenTheViewAppears()
    {
        WriteRom(CreateClock());
        var clock = new ManualClock();
        foreach (var days in new[] { 0, 2, -365 })
        {
            clock.SetTimeOfDay(TimeSpan.FromDays(days));
            var window = Open(clock);
            await PassTime(clock, TimeSpan.FromMilliseconds(100));
            AssertTime(clock, window, StepsPerSecond / 100);
            window.Close();
        }
    }

    /// <summary>REQ-11: the computer slept, or somebody set its clock. Only a step back of less than 1 s is waited for (own choice, hp48gx-hardware.md, 12.5).</summary>
    [AvaloniaTheory]
    [InlineData(3600)]
    [InlineData(0.5)]
    [InlineData(-1)]
    [InlineData(-3600)]
    public async Task CalculatorFollowsAJumpOfTheClock(double seconds)
    {
        WriteRom(CreateClock());
        var clock = new ManualClock();
        var window = Open(clock);
        await PassTime(clock, TimeSpan.FromMilliseconds(100));

        clock.SetTimeOfDay(TimeSpan.FromSeconds(seconds));
        await PassTime(clock, TimeSpan.Zero);
        await PassTime(clock, TimeSpan.FromMilliseconds(10));

        AssertTime(clock, window, StepsPerSecond / 100);
    }

    /// <summary>REQ-11: the calculator does not count this time twice (own choice, hp48gx-hardware.md, 12.5).</summary>
    [AvaloniaFact]
    public async Task SmallStepBackIsWaitedFor()
    {
        WriteRom(CreateCounter());
        var clock = new ManualClock();
        var window = Open(clock);
        await Count(window, clock);
        var before = ReadCounter(window);

        clock.SetTimeOfDay(TimeSpan.FromMilliseconds(-900));
        await PassTime(clock, TimeSpan.Zero);
        await PassTime(clock, TimeSpan.FromMilliseconds(900));
        Assert.Equal(before, ReadCounter(window));

        await PassTime(clock, TimeSpan.FromMilliseconds(10));
        Assert.True(ReadCounter(window) > before);
    }

    /// <summary>
    /// REQ-11: at most 1 s in an hour. The view gets its time only 60 times a second, so this is half a minute, with the
    /// same share of a second.
    /// </summary>
    [AvaloniaFact]
    public async Task ClockStaysRightInNormalSteps()
    {
        WriteRom(CreateClock());
        var clock = new ManualClock();
        var window = Open(clock);

        for (var i = 0; i < 300; i++)
        {
            await PassTime(clock, TimeSpan.FromMilliseconds(100));
        }

        AssertTime(clock, window, StepsPerSecond / 120);
    }

    /// <summary>
    /// REQ-11, REQ-13: a program, a variable, the stack, and FIX 2, with revision K and through clicks. The pages of the
    /// guides: UG 5-12 (variables), UG 29-7 (programs), UG 4-2 (FIX).
    /// </summary>
    [AvaloniaFact]
    public async Task OriginalProgramFindsEverythingAgain()
    {
        Assert.NotNull(OriginalProgram.ReadFile().Rom); // Skips the test without the file.
        WriteRom(File.ReadAllBytes(Path.Combine(FindRepository(), "roms", "gxrom-k")));
        var clock = new SteadyClock(100);
        var window = WindowDriver.Open(CreateModel(clock), CreateModel(clock));
        await Run(window, clock, TimeSpan.FromSeconds(3));
        Assert.True(ReadText(window).Shows("Try To Recover Memory?"));
        await Press(window, clock, "F");
        await Run(window, clock, TimeSpan.FromSeconds(5));
        await Press(window, clock, "ON LS(−) 2 SPC × ENTER ' α P STO 5 ENTER ' α X STO 7 ENTER 2 SPC α α F I X ENTER");
        AssertLastLine("1: 7.00", window);

        ChooseModel(window, 1);
        await Run(window, clock, TimeSpan.FromSeconds(1));
        AssertLastLine("1: 7.00", window);
        await Press(window, clock, "α P ENTER");
        AssertLastLine("1: 14.00", window);

        window.Close();
        clock.SetTimeOfDay(TimeSpan.FromDays(2));
        window = Open(clock);
        await Run(window, clock, TimeSpan.FromSeconds(1));
        AssertLastLine("1: 14.00", window);
        await Press(window, clock, "α P ENTER");
        AssertLastLine("1: 28.00", window);
        await Press(window, clock, "α X ENTER");
        AssertLastLine("1: 5.00", window);

        // 12.292026, because the test began on 27 December.
        await Press(window, clock, "α α D A T E ENTER");
        AssertLastLine("1: 12.29", window);
    }

    /// <summary>Counts without an end: 16 nibbles at the start of the RAM, which is also the start of the picture.</summary>
    internal static OwnRom CreateCounter()
    {
        var rom = OwnRom.CreateWithDisplay().PointTo(OwnRom.Ram);
        // C=DAT0 W, C=C+1 W, DAT0=C W.
        var next = rom.Here;
        return rom.Add("1567", "B76", "1547").Goto(next).At(OwnRom.Interrupt).Goto(OwnRom.Start);
    }

    /// <summary>
    /// Sleeps with a valid time in RAM, so that the emulator can set the clock (hp48gx-hardware.md, 6.1). The upper rows
    /// of the picture show the registers, the others the RAM.
    /// </summary>
    private static OwnRom CreateClock()
    {
        // The formula of hp48gx-hardware.md, 2.2, for the time 1.
        var checksum = Enumerable.Range(0, EventNibbles)
            .Aggregate(0, (crc, i) => (crc >> 4) ^ (((crc ^ (i == 0 ? 1 : 0)) & 0xF) * 0x1081));
        var rom = OwnRom.CreateWithDisplay()
            .PointTo(OwnRom.Registers + 0x20).LoadC(OwnRom.Registers, 5).Add(OwnRom.WriteAddressField)
            .PointTo(OwnRom.Registers + 0x30).LoadC(OwnRom.Ram, 5).Add(OwnRom.WriteAddressField)
            .Store(OwnRom.Registers + 0x28, RegisterRows - 1)
            .Store(OwnRom.Registers + 0x29, 0)
            .Store(EventTime, 1)
            // DAT0=C with 4 nibbles.
            .PointTo(EventChecksum).LoadC(checksum, 4).Add("15C3")
            // RUN of TIMER2.
            .Store(OwnRom.Registers + 0x2F, 1);
        var sleep = rom.Here;
        return rom.Add(OwnRom.Sleep).Goto(sleep).At(OwnRom.Interrupt).Goto(OwnRom.Start);
    }

    internal static ulong ReadCounter(Window window) => ReadNibbles(window, 0, 0, 16);

    /// <summary>The time of the next event minus the steps until then is the time now (hp48gx-hardware.md, 6.1).</summary>
    private static void AssertTime(ManualClock clock, Window window, int tolerance)
    {
        var next = (long)ReadNibbles(window, RegisterRows, EventTime - OwnRom.Ram, EventNibbles);
        var actual = next - (int)ReadNibbles(window, 0, Timer - OwnRom.Registers, TimerNibbles);

        // The calculator counts from the year 0, which has 366 days, and .NET from the year 1.
        var time = clock.GetLocalNow().DateTime.AddDays(366);
        var expected = (long)((Int128)time.Ticks * StepsPerSecond / TimeSpan.TicksPerSecond);
        Assert.InRange(actual - expected, -tolerance, tolerance);
    }

    /// <summary>Reads memory from the picture: 34 nibbles in each row, and the first pixel of a nibble is its bit 0.</summary>
    private static ulong ReadNibbles(Window window, int firstRow, int offset, int count)
    {
        var picture = FindDisplay(window).Picture!;
        var value = 0UL;
        for (var i = 0; i < 4 * count; i++)
        {
            var (row, x) = Math.DivRem((4 * offset) + i, 4 * OwnRom.Row);
            if (x < Hp48gxPicture.Width && picture[x, firstRow + row])
            {
                value |= 1UL << i;
            }
        }

        return value;
    }

    /// <summary>
    /// Another version of the same state: only the byte of the version and the last checksum are different (Design Notes
    /// of the story).
    /// </summary>
    private static void ChangeVersion(byte[] state)
    {
        state[VersionPlace]++;
        SHA256.HashData(state.AsSpan(..^SHA256.HashSizeInBytes), state.AsSpan(^SHA256.HashSizeInBytes..));
    }

    /// <summary>Lets this time pass and waits until the view has seen it.</summary>
    internal static async Task PassTime(ManualClock clock, TimeSpan time)
    {
        clock.Advance(time);
        var before = clock.Looks;
        for (var i = 0; i < 1000 && clock.Looks == before; i++)
        {
            await Task.Delay(1, TestContext.Current.CancellationToken);
        }

        Assert.NotEqual(before, clock.Looks);
    }

    internal static async Task Count(Window window, ManualClock clock)
    {
        var target = ReadCounter(window) + 1000;
        for (var i = 0; i < 100 && ReadCounter(window) < target; i++)
        {
            await PassTime(clock, TimeSpan.FromMilliseconds(10));
        }

        Assert.True(ReadCounter(window) >= target);
    }

    private async Task<ulong> CountAndClose(ManualClock clock)
    {
        var window = Open(clock);
        await Count(window, clock);
        var count = ReadCounter(window);
        window.Close();
        return count;
    }

    /// <summary>Clicks the keys one by one, and each only when the program has finished the one before.</summary>
    internal static async Task Press(Window window, SteadyClock clock, string keys)
    {
        foreach (var (key, _) in KeyText.Parse(keys))
        {
            Click(window, key);
            await Run(window, clock, TimeSpan.FromMilliseconds(100));
        }
    }

    /// <summary>Lets the program run for this time, and then until the sign for busy has been off for a while.</summary>
    internal static async Task Run(Window window, SteadyClock clock, TimeSpan time)
    {
        var end = clock.Passed + time;
        var idle = 0;
        for (var i = 0; i < 1000 && idle < 3; i++)
        {
            await PassTime(clock, TimeSpan.Zero);
            var isBusy = FindDisplay(window).Picture!.Annunciators.HasFlag(Hp48gxAnnunciators.Busy);
            idle = isBusy || clock.Passed < end ? 0 : idle + 1;
        }

        Assert.Equal(3, idle);
    }

    internal static DisplayText ReadText(Window window) =>
        OriginalProgram.Reader.Read(new Screen([FindDisplay(window).Picture!]));

    internal static void AssertLastLine(string expected, Window window)
    {
        var text = ReadText(window);
        var line = text.Lines[^1];
        Assert.True(line.Font.Simplify(expected) == line.Text, $"expected {expected}\nactual\n{text}");
    }

    internal static string FindRepository()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "Calcseum.slnx")))
        {
            folder = folder.Parent!;
        }

        return folder.FullName;
    }

    private void WriteRom(OwnRom rom, char revision = 'Z') => WriteRom(rom.ToFile(revision));

    private void WriteRom(byte[] bytes)
    {
        Directory.CreateDirectory(RomFolder);
        File.WriteAllBytes(Path.Combine(RomFolder, "hp-48gx.rom"), bytes);
    }

    private TestedModel CreateModel(TimeProvider clock) => new(RomFolder, StateFolder, clock);

    private MainWindow Open(TimeProvider clock) => WindowDriver.Open(CreateModel(clock));
}
