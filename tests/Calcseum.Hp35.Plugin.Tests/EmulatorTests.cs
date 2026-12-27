using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Calcseum.App;
using Calcseum.Hp35.Tests;
using Calcseum.Plugins;
using static Calcseum.Hp35.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp35.Plugin.Tests;

/// <summary>
/// The view with a ROM file. The ROMs are programs of our own; their displays differ from the "0." of the simulator.
/// The requirements are those of the stories "Users calculate with the original program" and, for the line in the menu
/// (REQ-05, REQ-06), "Users see which engine runs".
/// </summary>
public sealed class EmulatorTests : IDisposable
{
    private const string EmptyRecorder = "0000000000  00";

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    private string RomFolder => Path.Combine(_folder.FullName, "rom");

    private string RomPath => Path.Combine(RomFolder, "hp-35.rom");

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>
    /// REQ-26 of the story "Users load and save programs of the HP 48GX as files": this view offers no entries of its
    /// own, so its menu stays as before.
    /// </summary>
    [AvaloniaFact]
    public void ViewOffersNoMenuEntries() =>
        Assert.IsNotAssignableFrom<Calcseum.Plugins.IMenuEntrySource>(new Hp35Model().CreateView());

    /// <summary>REQ-02, REQ-11.</summary>
    [AvaloniaFact]
    public async Task ValidRomRunsInTheEmulator()
    {
        Write(OwnProgram.CreateKeyRecorder());

        await WaitForText(OpenWithRom(), EmptyRecorder);
    }

    /// <summary>REQ-05: the line changes only when the switch goes to ON, because only then the file is read.</summary>
    [AvaloniaFact]
    public void MenuNamesTheEngineOfTheLastStart()
    {
        const string simulator = "Simulator: no file rom/hp-35.rom";
        const string emulator = "Emulator: rom/hp-35.rom";
        var window = OpenWithRom();
        Assert.Equal(simulator, ReadEngineLine(window));

        Write(OwnProgram.CreateKeyRecorder());
        Assert.Equal(simulator, ReadEngineLine(window));
        ClickSwitch(window);
        Assert.Equal(simulator, ReadEngineLine(window));
        ClickSwitch(window);
        Assert.Equal(emulator, ReadEngineLine(window));

        File.Delete(RomPath);
        Assert.Equal(emulator, ReadEngineLine(window));
        ClickSwitch(window);
        Assert.Equal(emulator, ReadEngineLine(window));
        ClickSwitch(window);
        Assert.Equal(simulator, ReadEngineLine(window));
    }

    /// <summary>REQ-02, REQ-03: the file counts at each switch to ON.</summary>
    [AvaloniaFact]
    public async Task EachSwitchToOnReadsTheFile()
    {
        var window = OpenWithRom();
        Assert.Equal("0.", Text(window));

        ClickSwitch(window);
        Write(OwnProgram.CreateKeyRecorder());
        await AssertStays(window, "");
        ClickSwitch(window);
        await WaitForText(window, EmptyRecorder);

        ClickSwitch(window);
        File.Delete(RomPath);
        ClickSwitch(window);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>REQ-03: there is a folder, but no file. All other tests of the HP-35 run without the folder.</summary>
    [AvaloniaFact]
    public async Task MissingFileStartsTheSimulator()
    {
        Directory.CreateDirectory(RomFolder);

        await AssertSimulatorRuns("no file rom/hp-35.rom");
    }

    /// <summary>REQ-04, REQ-06: hp35-processor.md, ROM file.</summary>
    [AvaloniaTheory]
    [InlineData("767 words", "rom/hp-35.rom has 767 words instead of 768")]
    [InlineData("769 words", "rom/hp-35.rom has more than 768 words")]
    [InlineData("0004:2000", "rom/hp-35.rom, line 5 is not valid")]
    [InlineData("0004:0018", "rom/hp-35.rom, line 5 is not valid")]
    [InlineData("00040000", "rom/hp-35.rom, line 5 is not valid")]
    [InlineData("0003:0000", "rom/hp-35.rom, line 5 is not valid")]
    [InlineData("empty", "rom/hp-35.rom has 0 words instead of 768")]
    public async Task InvalidFileStartsTheSimulator(string defect, string reason)
    {
        var lines = OwnProgram.CreateKeyRecorder().ToLines();
        switch (defect)
        {
            case "767 words":
                lines = lines[..767];
                break;
            case "769 words":
                lines = [.. lines, "1400:0000"];
                break;
            case "empty":
                lines = [];
                break;
            default:
                lines[4] = defect;
                break;
        }

        Write(lines);

        await AssertSimulatorRuns(reason);
    }

    /// <summary>REQ-04, REQ-06.</summary>
    [AvaloniaFact]
    public async Task LockedFileStartsTheSimulator()
    {
        Write(OwnProgram.CreateKeyRecorder());
        using var locked = new FileStream(RomPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        await AssertSimulatorRuns("rom/hp-35.rom cannot be read");
    }

    /// <summary>REQ-08, REQ-09: a click is shorter than the program needs, and the keys wait in their order.</summary>
    [AvaloniaFact]
    public async Task QuickClicksAndComputerKeysAllCount()
    {
        Write(OwnProgram.CreateKeyRecorder());
        var window = OpenWithRom();

        Click(window, Hp35Key.Digit1);
        Click(window, Hp35Key.Digit3); // The program is busy for half a second.
        Type(window, Key.D2, "2");
        Type(window, Key.D2, "2");
        Click(window, Hp35Key.Digit1);

        await WaitForText(window, "0000013221  00");
    }

    /// <summary>REQ-08: the emulator hears when the key goes up, so the next key can go down.</summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HeldKeyCountsOnceAndIsReleased(bool onComputerKeyboard)
    {
        Write(OwnProgram.CreateKeyRecorder());
        var window = OpenWithRom();
        var center = Center(window, FindKey(window, Hp35Key.Digit1));

        if (onComputerKeyboard)
        {
            window.KeyPress(Key.D1, RawInputModifiers.None, PhysicalKey.Digit1, "1");
            window.KeyPress(Key.D1, RawInputModifiers.None, PhysicalKey.Digit1, "1");
        }
        else
        {
            window.MouseDown(center, MouseButton.Left);
        }

        Type(window, Key.D2, "2");
        await WaitForText(window, "0000000001  00");
        await AssertStays(window, "0000000001  00"); // The key 2 waits, because the key 1 is still down.

        if (onComputerKeyboard)
        {
            window.KeyRelease(Key.D1, RawInputModifiers.None, PhysicalKey.Digit1, "1");
        }
        else
        {
            window.MouseUp(center, MouseButton.Left);
        }

        await WaitForText(window, "0000000012  00");
    }

    /// <summary>REQ-08: the window cannot hear the key any more.</summary>
    [AvaloniaFact]
    public async Task HeldKeyIsReleasedWhenTheWindowLosesTheFocus()
    {
        Write(OwnProgram.CreateKeyRecorder());
        var window = OpenWithRom();
        window.KeyPress(Key.D1, RawInputModifiers.None, PhysicalKey.Digit1, "1");
        await WaitForText(window, "0000000001  00");

        window.Hide();
        window.Show();
        Type(window, Key.D2, "2");

        await WaitForText(window, "0000000012  00");
    }

    /// <summary>REQ-11: OFF is dark and ignores the keys; ON starts from the beginning.</summary>
    [AvaloniaFact]
    public async Task SwitchingOnStartsTheProgramAgain()
    {
        Write(OwnProgram.CreateKeyRecorder());
        var window = OpenWithRom();
        Click(window, Hp35Key.Digit1);
        await WaitForText(window, "0000000001  00");

        ClickSwitch(window);
        Click(window, Hp35Key.Digit2);
        await AssertStays(window, "");

        ClickSwitch(window);
        await WaitForText(window, EmptyRecorder);
        await AssertStays(window, EmptyRecorder);
    }

    /// <summary>
    /// REQ-07: after a minute, at most 0.1 s is made up. These are 357 instructions: one for the display, and then
    /// every second one counts.
    /// </summary>
    [AvaloniaFact]
    public async Task StandstillIsNotMadeUp()
    {
        Write(OwnProgram.CreateCounter());
        var clock = new ManualClock();
        var window = OpenWithRom(clock);
        await AssertStays(window, "");

        clock.Advance(TimeSpan.FromMinutes(1));
        await WaitForText(window, "0000000178  00");
        await AssertStays(window, "0000000178  00");

        clock.Advance(TimeSpan.FromMilliseconds(28)); // 100 instructions
        await WaitForText(window, "0000000228  00");
    }

    /// <summary>Own choice: a view that nobody sees any more does not calculate.</summary>
    [AvaloniaFact]
    public async Task TimerStopsWithTheView()
    {
        Write(OwnProgram.CreateCounter());
        var clock = new ManualClock();
        var window = OpenWithRom(clock);
        clock.Advance(TimeSpan.FromMilliseconds(28));
        await WaitForText(window, "0000000050  00");
        var display = Display(window);

        window.Close();
        clock.Advance(TimeSpan.FromMilliseconds(28));
        await Task.Delay(300, TestContext.Current.CancellationToken);

        Assert.Equal("0000000050  00", display.Text.Trim());
    }

    private void Write(OwnProgram program) => Write(program.ToLines());

    private void Write(string[] lines)
    {
        Directory.CreateDirectory(RomFolder);
        File.WriteAllLines(RomPath, lines);
    }

    private MainWindow OpenWithRom(TimeProvider? clock = null) =>
        Open(new ModelWithRom(RomFolder, clock ?? TimeProvider.System));

    /// <summary>The simulator adds; the recorder has no key for that. The menu names the reason; there is no message window.</summary>
    private async Task AssertSimulatorRuns(string reason)
    {
        var window = OpenWithRom();
        Assert.Equal("0.", Text(window)); // M p. 24
        Assert.Empty(window.OwnedWindows);
        Assert.Equal($"Simulator: {reason}", ReadEngineLine(window));

        foreach (var key in new[] { Hp35Key.Digit1, Hp35Key.Digit2, Hp35Key.Enter, Hp35Key.Digit3, Hp35Key.Add })
        {
            Click(window, key);
        }

        await WaitForText(window, "15."); // M p. 1
    }

    private static async Task WaitForText(MainWindow window, string text)
    {
        for (var i = 0; i < 1000 && Text(window) != text; i++)
        {
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }

        Assert.Equal(text, Text(window));
    }

    /// <summary>The HP-35 with another folder for the ROM.</summary>
    private sealed class ModelWithRom(string romFolder, TimeProvider clock) : ICalculatorModel
    {
        private readonly Hp35Model _model = new();

        public string Name => _model.Name;

        public Size DrawingSize => _model.DrawingSize;

        public Geometry Outline => _model.Outline;

        public double StartHeight => _model.StartHeight;

        public CalculatorView CreateView() => new Hp35View(romFolder, clock);
    }

    private sealed class ManualClock : TimeProvider
    {
        private long _ticks;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override long GetTimestamp() => _ticks;

        public void Advance(TimeSpan time) => _ticks += time.Ticks;
    }
}
