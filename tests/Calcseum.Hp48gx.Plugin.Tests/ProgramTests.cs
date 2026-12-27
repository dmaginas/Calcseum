using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.Hp48gx.Tests;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// The view with and without a ROM file. The ROM is a program of our own that shows the key matrix: the pixel (x, y) is
/// dark while the key at IN bit x and OUT bit y is down. The requirements are those of the story "Users calculate with
/// the original program of the HP 48GX".
/// </summary>
public sealed class ProgramTests : IDisposable
{
    private const string EngineLine = "Emulator: rom/hp-48gx.rom, revision Z";

    /// <summary>Always dark while the program runs.</summary>
    private static readonly PixelPoint Running = new(130, 63);

    /// <summary>hp48gx-hardware.md, 4.1: for each OUT bit from 0 on, the keys at the IN bits 0 to 5.</summary>
    private static readonly Hp48gxKey?[][] Matrix =
    [
        [Hp48gxKey.Add, Hp48gxKey.Space, Hp48gxKey.Point, Hp48gxKey.Digit0, Hp48gxKey.Tick, null],
        [Hp48gxKey.Subtract, Hp48gxKey.Digit3, Hp48gxKey.Digit2, Hp48gxKey.Digit1, Hp48gxKey.A, Hp48gxKey.RightShift],
        [Hp48gxKey.Multiply, Hp48gxKey.Digit6, Hp48gxKey.Digit5, Hp48gxKey.Digit4, Hp48gxKey.Mth, Hp48gxKey.LeftShift],
        [Hp48gxKey.Divide, Hp48gxKey.Digit9, Hp48gxKey.Digit8, Hp48gxKey.Digit7, Hp48gxKey.Sin, Hp48gxKey.Alpha],
        [Hp48gxKey.Backspace, Hp48gxKey.Delete, Hp48gxKey.EnterExponent, Hp48gxKey.ChangeSign, Hp48gxKey.Enter, null],
        [Hp48gxKey.Reciprocal, Hp48gxKey.Power, Hp48gxKey.SquareRoot, Hp48gxKey.Tan, Hp48gxKey.Cos, null],
        [Hp48gxKey.Right, Hp48gxKey.Down, Hp48gxKey.Left, Hp48gxKey.Eval, Hp48gxKey.Sto, null],
        [Hp48gxKey.Nxt, Hp48gxKey.Up, Hp48gxKey.Var, Hp48gxKey.Cst, Hp48gxKey.Prg, null],
        [Hp48gxKey.F, Hp48gxKey.E, Hp48gxKey.D, Hp48gxKey.C, Hp48gxKey.B, null],
    ];

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    private string RomFolder => Path.Combine(_folder.FullName, "rom");

    private string RomPath => Path.Combine(RomFolder, "hp-48gx.rom");

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>REQ-06, REQ-09.</summary>
    [AvaloniaFact]
    public async Task ValidRomRunsAndTheEngineLineNamesItsRevision()
    {
        Write(OwnRom.Create());
        var window = Open();

        await WaitForPixels(window, Running);
        Assert.Equal(EngineLine, FindView(window).EngineLine);
    }

    /// <summary>REQ-06: the file is added while the app runs, and the user leaves the model and comes back.</summary>
    [AvaloniaFact]
    public async Task FileCountsWhenTheModelAppearsAgain()
    {
        var window = WindowDriver.Open(CreateModel(), CreateModel());
        AssertNotice(window);

        Write(OwnRom.Create());
        AssertNotice(window);
        ChooseModel(window, 1);
        ChooseModel(window, 0);

        await WaitForPixels(window, Running);
        Assert.Equal(EngineLine, FindView(window).EngineLine);
    }

    /// <summary>REQ-08, REQ-09.</summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void MissingFileShowsTheNotice(bool hasFolder)
    {
        if (hasFolder)
        {
            Directory.CreateDirectory(RomFolder);
        }

        var window = Open();

        AssertNotice(window);
        Assert.Equal("No program: no file rom/hp-48gx.rom", FindView(window).EngineLine);
        AssertKeysDoNothing(window);
    }

    /// <summary>REQ-08, REQ-09: the engine names the reason, and its tests check the texts (hp48gx-hardware.md, 9.2, 9.3).</summary>
    [AvaloniaTheory]
    [InlineData("empty")]
    [InlineData("too short")]
    [InlineData("no version")]
    [InlineData("changed byte")]
    public void InvalidFileShowsTheNotice(string defect)
    {
        var bytes = OwnRom.Create();
        switch (defect)
        {
            case "empty":
                bytes = [];
                break;
            case "too short":
                bytes = bytes[..^1];
                break;
            case "no version":
                Array.Clear(bytes);
                break;
            default:
                bytes[0x1000] ^= 1;
                break;
        }

        Write(bytes);
        var problem = Hp48gxRomFile.Parse(bytes).Problem;
        Assert.NotNull(problem);

        var window = Open();

        AssertNotice(window);
        Assert.Equal($"No program: {problem}", FindView(window).EngineLine);
        AssertKeysDoNothing(window);
    }

    /// <summary>REQ-08, REQ-09.</summary>
    [AvaloniaFact]
    public void LockedFileShowsTheNotice()
    {
        Write(OwnRom.Create());
        using var locked = new FileStream(RomPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        var window = Open();

        AssertNotice(window);
        Assert.Equal($"No program: {Hp48gxRomFile.Read(RomPath).Problem}", FindView(window).EngineLine);
        Assert.NotEqual("No program: no file rom/hp-48gx.rom", FindView(window).EngineLine);
    }

    /// <summary>REQ-05: hp48gx-hardware.md, 4.1.</summary>
    [AvaloniaFact]
    public async Task EachHeldKeyArrivesAtItsPlaceInTheMatrix()
    {
        Write(OwnRom.Create());
        var window = Open();
        await WaitForPixels(window, Running);

        foreach (var key in Enum.GetValues<Hp48gxKey>())
        {
            HoldKey(window, key);
            await WaitForPixels(window, Running, FindPixel(key));
            LetKeyGo(window, key);
            await WaitForPixels(window, Running);
        }
    }

    /// <summary>REQ-05: a held key stays down, also longer than the queue of the emulator needs.</summary>
    [AvaloniaFact]
    public async Task HeldKeyStaysDown()
    {
        Write(OwnRom.Create());
        var window = Open();
        await WaitForPixels(window, Running);

        HoldKey(window, Hp48gxKey.Digit5);
        await WaitForPixels(window, Running, FindPixel(Hp48gxKey.Digit5));
        await Task.Delay(500, TestContext.Current.CancellationToken);

        Assert.Equal(Sort(Running, FindPixel(Hp48gxKey.Digit5)), ReadPixels(window));
    }

    /// <summary>REQ-05.</summary>
    [AvaloniaFact]
    public async Task TwoFingersHoldTwoKeys()
    {
        Write(OwnRom.Create());
        var window = Open();
        await WaitForPixels(window, Running);

        var first = window.TouchBegin(FindCenter(window, Hp48gxKey.On));
        var second = window.TouchBegin(FindCenter(window, Hp48gxKey.D));
        await WaitForPixels(window, Running, FindPixel(Hp48gxKey.On), FindPixel(Hp48gxKey.D));

        window.TouchEnd(second, FindCenter(window, Hp48gxKey.D));
        await WaitForPixels(window, Running, FindPixel(Hp48gxKey.On));
        window.TouchEnd(first, FindCenter(window, Hp48gxKey.On));
        await WaitForPixels(window, Running);
    }

    /// <summary>REQ-05: clicks without any time in between count once each, in their order.</summary>
    [AvaloniaFact]
    public async Task QuickClicksAllCountInTheirOrder()
    {
        Write(OwnRom.Create());
        var window = Open(new SteadyClock());
        await WaitForPixels(window, Running);
        var seen = RecordKeys(window);

        Hp48gxKey[] keys = [Hp48gxKey.Digit1, Hp48gxKey.Digit2, Hp48gxKey.Digit2, Hp48gxKey.Enter, Hp48gxKey.Digit1];
        foreach (var key in keys)
        {
            Click(window, key);
        }

        await WaitUntil(() => seen.Count >= keys.Length);
        await Task.Delay(300, TestContext.Current.CancellationToken);
        Assert.Equal(keys, seen);
    }

    /// <summary>A screen reader clicks a key that never goes down.</summary>
    [AvaloniaFact]
    public async Task ClickOfAScreenReaderCountsOnce()
    {
        Write(OwnRom.Create());
        var window = Open(new SteadyClock());
        await WaitForPixels(window, Running);
        var seen = RecordKeys(window);

        var peer = ControlAutomationPeer.CreatePeerForElement(FindKey(window, Hp48gxKey.Digit7));
        ((IInvokeProvider)peer).Invoke();

        await WaitUntil(() => seen.Count > 0);
        await WaitForPixels(window, Running);
        Assert.Equal([Hp48gxKey.Digit7], seen);
    }

    /// <summary>REQ-05: another control or the system takes the pointer.</summary>
    [AvaloniaFact]
    public async Task KeyGoesUpWhenThePointerIsLost()
    {
        Write(OwnRom.Create());
        var window = Open();
        await WaitForPixels(window, Running);
        IPointer? pointer = null;
        FindKey(window, Hp48gxKey.Digit1).AddHandler(
            InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, RoutingStrategies.Bubble, handledEventsToo: true);
        HoldKey(window, Hp48gxKey.Digit1);
        await WaitForPixels(window, Running, FindPixel(Hp48gxKey.Digit1));

        pointer!.Capture(null);

        await WaitForPixels(window, Running);
    }

    /// <summary>REQ-05: the window cannot hear any more when the key goes up.</summary>
    [AvaloniaFact]
    public async Task KeyGoesUpWhenTheWindowLosesTheFocus()
    {
        Write(OwnRom.Create());
        var window = Open();
        await WaitForPixels(window, Running);
        HoldKey(window, Hp48gxKey.Digit1);
        await WaitForPixels(window, Running, FindPixel(Hp48gxKey.Digit1));

        window.Hide();
        window.Show();

        await WaitForPixels(window, Running);
    }

    /// <summary>
    /// Own choice, as for the HP-35: after a minute, at most 0.1 s is made up. Each click takes at least 0.07 s, so the
    /// last of six keys needs more than that.
    /// </summary>
    [AvaloniaFact]
    public async Task StandstillIsNotMadeUp()
    {
        Write(OwnRom.Create());
        var clock = new ManualClock();
        var window = Open(clock);
        await WaitForPixels(window, clock, Running);
        for (var i = 0; i < 5; i++)
        {
            Click(window, Hp48gxKey.Digit1);
        }

        HoldKey(window, Hp48gxKey.F);
        clock.Advance(TimeSpan.FromMinutes(1));
        await Task.Delay(300, TestContext.Current.CancellationToken);
        Assert.DoesNotContain(FindPixel(Hp48gxKey.F), ReadPixels(window));

        await WaitForPixels(window, clock, Running, FindPixel(Hp48gxKey.F));
    }

    /// <summary>Own choice: a view that nobody sees any more does not calculate.</summary>
    [AvaloniaFact]
    public async Task ProgramStopsWithTheView()
    {
        Write(OwnRom.Create());
        var clock = new ManualClock();
        var window = Open(clock);
        await WaitForPixels(window, clock, Running);
        var display = FindDisplay(window);
        var before = display.Picture;
        Click(window, Hp48gxKey.Digit1);

        window.Close();
        clock.Advance(TimeSpan.FromMilliseconds(20));
        await Task.Delay(300, TestContext.Current.CancellationToken);

        Assert.Same(before, display.Picture);
    }

    private static PixelPoint FindPixel(Hp48gxKey key)
    {
        if (key == Hp48gxKey.On)
        {
            return new PixelPoint(15, 9);
        }

        var row = Array.FindIndex(Matrix, keys => keys.Contains(key));
        return new PixelPoint(Array.IndexOf(Matrix[row], key), row);
    }

    private static List<PixelPoint> Sort(params PixelPoint[] pixels) =>
        [.. pixels.OrderBy(pixel => pixel.Y).ThenBy(pixel => pixel.X)];

    private static List<PixelPoint> ReadPixels(Window window) => FindDisplay(window).Picture is { } picture
        ?
        [
            .. from y in Enumerable.Range(0, Hp48gxPicture.Height)
               from x in Enumerable.Range(0, Hp48gxPicture.Width)
               where picture[x, y]
               select new PixelPoint(x, y),
        ]
        : [];

    /// <summary>The keys that go down one after the other, as the display shows them.</summary>
    private static List<Hp48gxKey> RecordKeys(Window window)
    {
        var keys = new List<Hp48gxKey>();
        var before = ReadPixels(window);
        FindDisplay(window).PropertyChanged += (_, e) =>
        {
            if (e.Property == LiquidCrystalDisplay.PictureProperty)
            {
                var now = ReadPixels(window);
                keys.AddRange(Enum.GetValues<Hp48gxKey>().Where(key => now.Except(before).Contains(FindPixel(key))));
                before = now;
            }
        };
        return keys;
    }

    private static void AssertNotice(Window window) => Assert.Null(FindDisplay(window).Picture);

    private static void AssertKeysDoNothing(Window window)
    {
        foreach (var key in Enum.GetValues<Hp48gxKey>())
        {
            Click(window, key);
        }

        Dispatcher.UIThread.RunJobs();
        AssertNotice(window);
    }

    private static void ChooseModel(MainWindow window, int index)
    {
        window.ContextMenu!.Items.OfType<MenuItem>().ElementAt(index).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    private static async Task WaitUntil(Func<bool> isDone)
    {
        for (var i = 0; i < 1000 && !isDone(); i++)
        {
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }

        Assert.True(isDone());
    }

    private static Task WaitForPixels(Window window, params PixelPoint[] pixels) => WaitForPixels(window, null, pixels);

    /// <summary>Waits until exactly these pixels are dark. The clock goes on a little each time.</summary>
    private static async Task WaitForPixels(Window window, ManualClock? clock, params PixelPoint[] pixels)
    {
        var expected = Sort(pixels);
        for (var i = 0; i < 1000 && !ReadPixels(window).SequenceEqual(expected); i++)
        {
            clock?.Advance(TimeSpan.FromMilliseconds(10));
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }

        Assert.Equal(expected, ReadPixels(window));
    }

    private void Write(byte[] bytes)
    {
        Directory.CreateDirectory(RomFolder);
        File.WriteAllBytes(RomPath, bytes);
    }

    private TestedModel CreateModel(TimeProvider? clock = null) => new(RomFolder, clock ?? TimeProvider.System);

    private MainWindow Open(TimeProvider? clock = null) => WindowDriver.Open(CreateModel(clock));
}
