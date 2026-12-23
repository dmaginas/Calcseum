using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Calcseum.Hp35;
using static Calcseum.App.Tests.WindowDriver;

namespace Calcseum.App.Tests;

/// <summary>Clicks the keys in a window without a screen and reads the display.</summary>
public class MainWindowTests
{
    [AvaloniaFact]
    public void WindowShowsEachKeyOnceAndAZero()
    {
        var window = Open();

        var names = window.GetVisualDescendants().OfType<CalculatorKey>().Select(key => key.Name!);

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
            Assert.True(DarkensDisplay(window, () => Click(window, key))); // E: every key does so for a moment.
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
                Assert.Equal(engine.Display, window.FindControl<SevenSegmentDisplay>("DisplayText")!.Text);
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
        await AssertStays(window, "0.");
    }

    /// <summary>The rows from top to bottom, each from left to right (M cover).</summary>
    [AvaloniaFact]
    public void KeysAreAtTheirPlaces()
    {
        var window = Open();

        var rows = window.GetVisualDescendants().OfType<CalculatorKey>()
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
        await AssertStays(window, display);
    }
}
