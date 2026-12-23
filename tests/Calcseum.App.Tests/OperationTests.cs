using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Hp35;
using static Calcseum.App.Tests.WindowDriver;

namespace Calcseum.App.Tests;

/// <summary>
/// The switch and the computer keyboard. The keyboard is our own choice, see hp35-behaviour.md, Computer keyboard.
/// </summary>
public class OperationTests
{
    /// <summary>ON at the start: decision of 2026-12-23. The display: M p. 24.</summary>
    [AvaloniaFact]
    public void AppStartsSwitchedOn()
    {
        var window = Open();

        Assert.True(window.FindControl<PowerSwitch>("PowerSwitch")!.IsChecked);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>
    /// M p. 24 for the display. Empty stack and memory: our decision, REQ-13.
    /// </summary>
    [AvaloniaFact]
    public async Task SwitchingOnStartsWithEmptyStackAndMemory()
    {
        var window = Open();
        foreach (var key in new[] { Hp35Key.Digit1, Hp35Key.Enter, Hp35Key.Digit5, Hp35Key.Store })
        {
            Click(window, key);
        }

        ClickSwitch(window);
        Assert.Equal("", Text(window));
        ClickSwitch(window);
        Assert.Equal("0.", Text(window));

        foreach (var key in new[] { Hp35Key.Recall, Hp35Key.RollDown })
        {
            Click(window, key);
            await WaitUntil(window, dark: false);
            Assert.Equal("0.", Text(window));
        }
    }

    /// <summary>REQ-14.</summary>
    [AvaloniaFact]
    public async Task SwitchedOffIgnoresAllKeys()
    {
        var window = Open();
        ClickSwitch(window);

        Click(window, Hp35Key.Digit5);
        Type(window, Key.D5, "5");
        await AssertStays(window, "");

        ClickSwitch(window);
        Assert.Equal("0.", Text(window)); // M p. 24
    }

    /// <summary>REQ-14; the error itself: M p. 22.</summary>
    [AvaloniaFact]
    public async Task SwitchingOffEndsTheBlinking()
    {
        var window = Open();
        foreach (var key in new[] { Hp35Key.Digit1, Hp35Key.ChangeSign, Hp35Key.SquareRoot })
        {
            Click(window, key);
        }

        await WaitUntil(window, dark: false);
        await WaitUntil(window, dark: true);
        ClickSwitch(window);
        await AssertStays(window, "");
    }

    /// <summary>The computer key does the same as the calculator key; R↓ then shows what it did to Y.</summary>
    [AvaloniaTheory]
    [InlineData(Key.D0, "0", Hp35Key.Digit0)]
    [InlineData(Key.D1, "1", Hp35Key.Digit1)]
    [InlineData(Key.D2, "2", Hp35Key.Digit2)]
    [InlineData(Key.D3, "3", Hp35Key.Digit3)]
    [InlineData(Key.D4, "4", Hp35Key.Digit4)]
    [InlineData(Key.D5, "5", Hp35Key.Digit5)]
    [InlineData(Key.D6, "6", Hp35Key.Digit6)]
    [InlineData(Key.D7, "7", Hp35Key.Digit7)]
    [InlineData(Key.D8, "8", Hp35Key.Digit8)]
    [InlineData(Key.D9, "9", Hp35Key.Digit9)]
    [InlineData(Key.NumPad0, "0", Hp35Key.Digit0)]
    [InlineData(Key.NumPad9, "9", Hp35Key.Digit9)]
    [InlineData(Key.OemPeriod, ".", Hp35Key.DecimalPoint)]
    [InlineData(Key.OemComma, ",", Hp35Key.DecimalPoint)]
    [InlineData(Key.Decimal, ",", Hp35Key.DecimalPoint)] // Number pad of a German keyboard
    [InlineData(Key.OemPlus, "+", Hp35Key.Add)]
    [InlineData(Key.OemMinus, "-", Hp35Key.Subtract)]
    [InlineData(Key.OemPlus, "*", Hp35Key.Multiply, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D7, "/", Hp35Key.Divide, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D8, "*", Hp35Key.Multiply, RawInputModifiers.Shift)] // US keyboard
    [InlineData(Key.OemPlus, "+", Hp35Key.Add, RawInputModifiers.Shift)] // US keyboard
    [InlineData(Key.Add, "+", Hp35Key.Add)]
    [InlineData(Key.Subtract, "-", Hp35Key.Subtract)]
    [InlineData(Key.Multiply, "*", Hp35Key.Multiply)]
    [InlineData(Key.Divide, "/", Hp35Key.Divide)]
    [InlineData(Key.Enter, "\r", Hp35Key.Enter)]
    [InlineData(Key.Back, "\b", Hp35Key.ClearX)]
    [InlineData(Key.Delete, null, Hp35Key.Clear)]
    [InlineData(Key.E, "e", Hp35Key.EnterExponent)]
    [InlineData(Key.E, "E", Hp35Key.EnterExponent, RawInputModifiers.Shift)]
    [InlineData(Key.N, "n", Hp35Key.ChangeSign)]
    [InlineData(Key.N, "N", Hp35Key.ChangeSign, RawInputModifiers.Shift)]
    [InlineData(Key.P, "p", Hp35Key.Pi)]
    [InlineData(Key.P, "P", Hp35Key.Pi, RawInputModifiers.Shift)]
    public async Task ComputerKeyPressesTheCalculatorKey(
        Key key, string? symbol, Hp35Key expected, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        var typed = Open();
        var clicked = Open();
        foreach (var start in new[] { Hp35Key.Digit8, Hp35Key.Enter, Hp35Key.Digit2 })
        {
            Click(typed, start);
            Click(clicked, start);
        }

        await WaitUntil(typed, dark: false);
        Assert.True(DarkensDisplay(typed, () => Type(typed, key, symbol, modifiers)));
        Click(clicked, expected);
        await AssertSameDisplay();

        Click(typed, Hp35Key.RollDown);
        Click(clicked, Hp35Key.RollDown);
        await AssertSameDisplay();

        async Task AssertSameDisplay()
        {
            await WaitUntil(typed, dark: false);
            await WaitUntil(clicked, dark: false);
            Assert.Equal(Text(clicked), Text(typed));
        }
    }

    [AvaloniaTheory]
    [InlineData(Key.Q, "q", RawInputModifiers.None)]
    [InlineData(Key.E, "e", RawInputModifiers.Control)]
    [InlineData(Key.E, "e", RawInputModifiers.Alt)]
    [InlineData(Key.Enter, "\r", RawInputModifiers.Alt)]
    [InlineData(Key.Space, " ", RawInputModifiers.None)]
    [InlineData(Key.Tab, "\t", RawInputModifiers.None)]
    public async Task OtherComputerKeysDoNothing(Key key, string symbol, RawInputModifiers modifiers)
    {
        var window = Open();
        Click(window, Hp35Key.Digit7);
        await WaitUntil(window, dark: false);

        Type(window, key, symbol, modifiers);

        await AssertStays(window, "7.");
    }

    /// <summary>Our own choice, hp35-behaviour.md, Key press.</summary>
    [AvaloniaFact]
    public async Task HeldComputerKeyCountsOnce()
    {
        var window = Open();
        for (var i = 0; i < 4; i++)
        {
            window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        }

        await WaitUntil(window, dark: false);
        Assert.Equal("5.", Text(window));

        window.KeyRelease(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        await WaitUntil(window, dark: false);
        Assert.Equal("55.", Text(window));
    }

    /// <summary>The key goes up although Shift went up first, so the next press counts again.</summary>
    [AvaloniaFact]
    public void KeyIsDownAsLongAsTheComputerKey()
    {
        var window = Open();
        var divide = FindKey(window, Hp35Key.Divide);

        window.KeyPress(Key.D7, RawInputModifiers.Shift, PhysicalKey.Digit7, "/");
        window.KeyPress(Key.Divide, RawInputModifiers.None, PhysicalKey.NumPadDivide, "/");
        Assert.True(divide.IsDown);

        window.KeyRelease(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.True(divide.IsDown);

        window.KeyRelease(Key.Divide, RawInputModifiers.None, PhysicalKey.NumPadDivide, "/");
        Assert.False(divide.IsDown);
    }

    /// <summary>The window does not hear when the key goes up. Hiding it takes its focus.</summary>
    [AvaloniaFact]
    public async Task HeldComputerKeyGoesUpWhenTheWindowLosesTheFocus()
    {
        var window = Open();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.True(FindKey(window, Hp35Key.Digit5).IsDown);

        window.Hide();
        Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        Assert.False(FindKey(window, Hp35Key.Digit5).IsDown);

        window.Show();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        await WaitUntil(window, dark: false);
        Assert.Equal("55.", Text(window));
    }

    /// <summary>Our own choice, hp35-behaviour.md, Key press.</summary>
    [AvaloniaFact]
    public async Task ClickCountsWhenTheKeyGoesDown()
    {
        var window = Open();
        var key = FindKey(window, Hp35Key.Digit5);

        window.MouseDown(Center(window, key), MouseButton.Left);
        Assert.True(key.IsDown);
        await WaitUntil(window, dark: false);
        Assert.Equal("5.", Text(window));

        window.MouseUp(Center(window, key), MouseButton.Left);
        Assert.False(key.IsDown);
        await AssertStays(window, "5.");
    }
}
