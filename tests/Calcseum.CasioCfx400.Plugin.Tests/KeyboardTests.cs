using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using static Calcseum.CasioCfx400.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>
/// REQ-21 of the story "Users see a Casio CFX-400 true to the device". The table is our own choice, decided 2026-12-28:
/// cfx400-behaviour.md, Computer keyboard.
/// </summary>
public sealed class KeyboardTests
{
    /// <summary>
    /// The computer key does the same as a click on the key or the button: the whole display is the same. Before it, both
    /// windows calculate 12 + 3 in the scientific mode; after it, = and 4.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(Key.D0, "0", Cfx400Key.Digit0)]
    [InlineData(Key.D1, "1", Cfx400Key.Digit1)]
    [InlineData(Key.D2, "2", Cfx400Key.Digit2)]
    [InlineData(Key.D3, "3", Cfx400Key.Digit3)]
    [InlineData(Key.D4, "4", Cfx400Key.Digit4)]
    [InlineData(Key.D5, "5", Cfx400Key.Digit5)]
    [InlineData(Key.D6, "6", Cfx400Key.Digit6)]
    [InlineData(Key.D7, "7", Cfx400Key.Digit7)]
    [InlineData(Key.D8, "8", Cfx400Key.Digit8)]
    [InlineData(Key.D9, "9", Cfx400Key.Digit9)]
    [InlineData(Key.NumPad0, "0", Cfx400Key.Digit0)]
    [InlineData(Key.NumPad1, "1", Cfx400Key.Digit1)]
    [InlineData(Key.NumPad2, "2", Cfx400Key.Digit2)]
    [InlineData(Key.NumPad3, "3", Cfx400Key.Digit3)]
    [InlineData(Key.NumPad4, "4", Cfx400Key.Digit4)]
    [InlineData(Key.NumPad5, "5", Cfx400Key.Digit5)]
    [InlineData(Key.NumPad6, "6", Cfx400Key.Digit6)]
    [InlineData(Key.NumPad7, "7", Cfx400Key.Digit7)]
    [InlineData(Key.NumPad8, "8", Cfx400Key.Digit8)]
    [InlineData(Key.NumPad9, "9", Cfx400Key.Digit9)]
    [InlineData(Key.OemPeriod, ".", Cfx400Key.Point)]
    [InlineData(Key.OemComma, ",", Cfx400Key.Point)]
    [InlineData(Key.Decimal, ",", Cfx400Key.Point)] // Number pad of a German keyboard
    [InlineData(Key.OemPlus, "+", Cfx400Key.Add)]
    [InlineData(Key.OemMinus, "-", Cfx400Key.Subtract)]
    [InlineData(Key.OemPlus, "*", Cfx400Key.Multiply, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D7, "/", Cfx400Key.Divide, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D0, "=", Cfx400Key.Equals, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.OemPlus, "=", Cfx400Key.Equals)] // US keyboard
    [InlineData(Key.Add, "+", Cfx400Key.Add)]
    [InlineData(Key.Subtract, "-", Cfx400Key.Subtract)]
    [InlineData(Key.Multiply, "*", Cfx400Key.Multiply)]
    [InlineData(Key.Divide, "/", Cfx400Key.Divide)]
    [InlineData(Key.Enter, "\r", Cfx400Key.Equals)] // Also on the number pad
    [InlineData(Key.B, "b", Cfx400Key.B)]
    [InlineData(Key.B, "B", Cfx400Key.B, RawInputModifiers.Shift)]
    [InlineData(Key.Back, "\b", Cfx400Key.B)]
    [InlineData(Key.C, "c", Cfx400Key.C)]
    [InlineData(Key.C, "C", Cfx400Key.C, RawInputModifiers.Shift)]
    [InlineData(Key.Delete, null, Cfx400Key.C)]
    [InlineData(Key.L, "l", Cfx400Key.L)]
    [InlineData(Key.L, "L", Cfx400Key.L, RawInputModifiers.Shift)]
    [InlineData(Key.A, "a", Cfx400Key.A)]
    [InlineData(Key.A, "A", Cfx400Key.A, RawInputModifiers.Shift)]
    public void ComputerKeyPressesTheKeyOrButton(
        Key key, string? symbol, Cfx400Key expected, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        var typed = OpenCalculator();
        var clicked = OpenCalculator();
        ClickBoth("12+3");

        typed.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(expected.ToString(), Assert.Single(Keys(typed), candidate => candidate.IsDown).Name);
        typed.KeyRelease(key, modifiers, PhysicalKey.None, symbol);
        Assert.DoesNotContain(Keys(typed), candidate => candidate.IsDown);
        Click(clicked, expected);
        Assert.Equal(State(clicked), State(typed));

        ClickBoth("=4");

        void ClickBoth(string keys)
        {
            Click(typed, keys);
            Click(clicked, keys);
            Assert.Equal(State(clicked), State(typed));
        }
    }

    /// <summary>
    /// The system repeats a key that is held down; it counts once, as on the other models. The window does not hear when
    /// the key goes up after it lost the focus.
    /// </summary>
    [AvaloniaFact]
    public void HeldComputerKeyCountsOnceAndGoesUpWhenTheWindowLosesTheFocus()
    {
        var window = OpenCalculator();
        for (var i = 0; i < 4; i++)
        {
            window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        }

        Assert.Equal("5.", Display(window).Text);
        Assert.True(FindKey(window, Cfx400Key.Digit5).IsDown);

        window.Hide();
        Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        Assert.False(FindKey(window, Cfx400Key.Digit5).IsDown);

        window.Show();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.Equal("55.", Display(window).Text);
    }

    /// <summary>
    /// REQ-10, decided 2026-12-28: B held 2 s on the computer keyboard starts the setting, also while the system repeats
    /// it; held 1.9 s, it does not.
    /// </summary>
    [AvaloniaFact]
    public void HoldingBOnTheComputerKeyboardStartsTheSetting()
    {
        var model = new TestedModel();
        var window = Open(model);
        HoldB(TimeSpan.FromMilliseconds(1900));
        Assert.Null(State(window).Time!.Setting);

        HoldB(TimeSpan.FromSeconds(2));
        Assert.Equal(Cfx400TimePart.Second, State(window).Time!.Setting);
        model.PassTime(TimeSpan.FromMilliseconds(500));
        AdvanceTime(window);
        Assert.True(Display(window).HidesSetting); // The seconds flash.

        void HoldB(TimeSpan time)
        {
            var step = TimeSpan.FromMilliseconds(100);
            for (var held = TimeSpan.Zero; held < time; held += step)
            {
                window.KeyPress(Key.B, RawInputModifiers.None, PhysicalKey.B, "b");
                model.PassTime(step);
                AdvanceTime(window);
            }

            window.KeyRelease(Key.B, RawInputModifiers.None, PhysicalKey.B, "b");
            AdvanceTime(window);
        }
    }

    /// <summary>The table has no other keys, and a shortcut of the computer is no key of the watch: nothing changes.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Q, "q", RawInputModifiers.None)]
    [InlineData(Key.M, "m", RawInputModifiers.None)]
    [InlineData(Key.D5, "%", RawInputModifiers.Shift)]
    [InlineData(Key.Space, " ", RawInputModifiers.None)]
    [InlineData(Key.Escape, null, RawInputModifiers.None)]
    [InlineData(Key.Tab, "\t", RawInputModifiers.None)]
    [InlineData(Key.D5, "5", RawInputModifiers.Control)]
    [InlineData(Key.D5, "5", RawInputModifiers.Alt)]
    [InlineData(Key.D5, "5", RawInputModifiers.Meta)]
    [InlineData(Key.B, "b", RawInputModifiers.Control)]
    [InlineData(Key.C, "c", RawInputModifiers.Control)] // Copy
    [InlineData(Key.A, "a", RawInputModifiers.Alt)]
    [InlineData(Key.Enter, "\r", RawInputModifiers.Alt)]
    [InlineData(Key.Delete, null, RawInputModifiers.Control)]
    [InlineData(Key.Back, "\b", RawInputModifiers.Alt)]
    public void OtherComputerKeysDoNothing(Key key, string? symbol, RawInputModifiers modifiers)
    {
        var window = OpenCalculator();
        Click(window, "12+3");
        var before = State(window);
        var wasHandled = false;
        window.AddHandler(InputElement.KeyDownEvent, (_, e) => wasHandled |= e.Handled, handledEventsToo: true);

        window.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        Assert.DoesNotContain(Keys(window), other => other.IsDown);
        window.KeyRelease(key, modifiers, PhysicalKey.None, symbol);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(before, State(window));
        Assert.False(wasHandled);
    }
}
