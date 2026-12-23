using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.Hp35;

namespace Calcseum.App.Tests;

/// <summary>Clicks the keys in a window without a screen and reads the display.</summary>
public class MainWindowTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    [AvaloniaFact]
    public void WindowShowsEachKeyOnceAndAZero()
    {
        var window = Open();

        var names = window.GetVisualDescendants().OfType<Button>()
            .Where(button => button.Parent is Grid { Name: "KeyGrid" })
            .Select(button => button.Name!);

        Assert.Equal(Enum.GetNames<Hp35Key>().Order(), names.Order());
        Assert.Equal("0.", Text(window)); // M p. 24
    }

    /// <summary>M p. 4.</summary>
    [AvaloniaFact]
    public async Task ClicksShowTheDisplayOfTheEngine()
    {
        var window = Open();
        (Hp35Key Key, string Display)[] steps =
        [
            (Hp35Key.Digit2, "2."),
            (Hp35Key.Enter, "2."),
            (Hp35Key.Digit3, "3."),
            (Hp35Key.Add, "5."),
            (Hp35Key.Digit4, "4."),
            (Hp35Key.Divide, "1.25"),
            (Hp35Key.Digit5, "5."),
            (Hp35Key.Add, "6.25"),
            (Hp35Key.Digit6, "6."),
            (Hp35Key.Multiply, "37.5"),
        ];

        foreach (var (key, display) in steps)
        {
            Click(window, key);
            Assert.Equal("", Text(window)); // E: every key darkens the display for a moment.
            await WaitUntil(window, dark: false);
            Assert.Equal(display, Text(window));
        }
    }

    /// <summary>The window shows the same as an engine that gets the same keys.</summary>
    [AvaloniaFact]
    public async Task EachButtonSendsItsKey()
    {
        foreach (var key in Enum.GetValues<Hp35Key>())
        {
            var window = Open();
            var engine = new Hp35Calculator();

            // The key works on 8 in Y and 2 in X; R↓ then shows what it did to Y.
            foreach (var next in new[] { Hp35Key.Digit8, Hp35Key.Enter, Hp35Key.Digit2, key, Hp35Key.RollDown })
            {
                Click(window, next);
                engine.Press(next);
                await WaitUntil(window, dark: false);
                Assert.Equal(engine.Display, window.FindControl<TextBlock>("DisplayText")!.Text);
            }

            window.Close();
        }
    }

    /// <summary>M p. 22; the times are from E.</summary>
    [AvaloniaFact]
    public async Task DivisionByZeroBlinksUntilTheNextKey()
    {
        var window = Open();
        foreach (var key in new[] { Hp35Key.Digit1, Hp35Key.Enter, Hp35Key.Digit0, Hp35Key.Divide })
        {
            Click(window, key);
        }

        await WaitUntil(window, dark: false);
        var watch = Stopwatch.StartNew();
        for (var i = 0; i < 3; i++)
        {
            Assert.Equal("0.", Text(window));
            await WaitUntil(window, dark: true);
            await WaitUntil(window, dark: false);
        }

        // Six phases of about 200 ms. The upper limit is wide, because a busy machine delays timers.
        Assert.InRange(watch.ElapsedMilliseconds, 1000, 3000);

        Click(window, Hp35Key.ClearX);
        await WaitUntil(window, dark: false);
        await AssertStaysLit(window, "0.");
    }

    /// <summary>The rows from top to bottom, each from left to right (M cover).</summary>
    [AvaloniaFact]
    public void KeysAreAtTheirPlaces()
    {
        var window = Open();

        var rows = window.FindControl<Grid>("KeyGrid")!.Children.OfType<Button>()
            .GroupBy(button => button.Bounds.Y)
            .OrderBy(row => row.Key)
            .Select(row => string.Join(' ', row.OrderBy(button => button.Bounds.X).Select(button => button.Content)));

        Assert.Equal(
            [
                "x^y log ln e^x CLR",
                "√x arc sin cos tan",
                "1/x x⇄y R↓ STO RCL",
                "ENTER↑ CHS EEX CLx",
                "− 7 8 9",
                "+ 4 5 6",
                "× 1 2 3",
                "÷ 0 . π",
            ],
            rows);
    }

    /// <summary>arc and STO do not change the display themselves, so a second key shows that they work.</summary>
    [AvaloniaTheory]
    [InlineData("30.", Hp35Key.DecimalPoint, Hp35Key.Digit5, Hp35Key.Arc, Hp35Key.Sine)] // M p. 19
    [InlineData("7.", Hp35Key.Digit7, Hp35Key.Store, Hp35Key.ClearX, Hp35Key.Recall)] // M p. 15
    public async Task ArcAndStoreWorkOnALaterKey(string display, params Hp35Key[] keys)
    {
        var window = Open();
        foreach (var key in keys)
        {
            Click(window, key);
        }

        await WaitUntil(window, dark: false);
        Assert.Equal(display, Text(window));
    }

    /// <summary>M p. 22 for CLx, E for the other key.</summary>
    [AvaloniaTheory]
    [InlineData(Hp35Key.ClearX, "0.")]
    [InlineData(Hp35Key.Digit5, "5.")]
    public async Task RootOfMinusOneBlinksUntilTheNextKey(Hp35Key nextKey, string display)
    {
        var window = Open();
        foreach (var key in new[] { Hp35Key.Digit1, Hp35Key.ChangeSign, Hp35Key.SquareRoot })
        {
            Click(window, key);
        }

        for (var i = 0; i < 3; i++)
        {
            await WaitUntil(window, dark: false);
            Assert.Equal("0.", Text(window));
            await WaitUntil(window, dark: true);
        }

        Click(window, nextKey);
        await WaitUntil(window, dark: false);
        await AssertStaysLit(window, display);
    }

    private static MainWindow Open()
    {
        var window = new MainWindow();
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    private static void Click(MainWindow window, Hp35Key key)
    {
        var button = window.GetVisualDescendants().OfType<Button>().Single(b => b.Name == key.ToString());
        var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
    }

    private static string Text(MainWindow window) =>
        (window.FindControl<TextBlock>("DisplayText")!.Text ?? "").Trim();

    /// <summary>Longer than one blinking period of 400 ms.</summary>
    private static async Task AssertStaysLit(MainWindow window, string display)
    {
        var watch = Stopwatch.StartNew();
        while (watch.ElapsedMilliseconds < 700)
        {
            Assert.Equal(display, Text(window));
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }
    }

    private static async Task WaitUntil(MainWindow window, bool dark)
    {
        var watch = Stopwatch.StartNew();
        while (Text(window).Length == 0 != dark)
        {
            Assert.True(watch.Elapsed < Timeout, $"The display did not become {(dark ? "dark" : "lit")}.");
            await Task.Delay(5, TestContext.Current.CancellationToken);
        }
    }
}
