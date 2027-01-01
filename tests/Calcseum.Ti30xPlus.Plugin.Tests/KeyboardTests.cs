using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using static Calcseum.Ti30xPlus.Plugin.Tests.WindowDriver;

namespace Calcseum.Ti30xPlus.Plugin.Tests;

/// <summary>REQ-27. The assignment is our own choice: ti30x-behaviour.md, Computer keyboard.</summary>
public class KeyboardTests
{
    /// <summary>The states in which each computer key is tried: an entry, a waiting 2nd, a template after a result, and a menu.</summary>
    private static readonly Ti30xKey[][] Preparations =
    [
        [Ti30xKey.Digit8, Ti30xKey.Subtract, Ti30xKey.Digit1, Ti30xKey.Digit5],
        [Ti30xKey.Digit8, Ti30xKey.Subtract, Ti30xKey.Digit1, Ti30xKey.Second],
        [Ti30xKey.Digit7, Ti30xKey.Enter, Ti30xKey.Digit1, Ti30xKey.Fraction, Ti30xKey.Digit2],
        [Ti30xKey.Digit8, Ti30xKey.Math],
    ];

    /// <summary>The computer key does the same as a click on the calculator key. The keys after it show what it did.</summary>
    [AvaloniaTheory]
    [InlineData(Key.D0, "0", Ti30xKey.Digit0)]
    [InlineData(Key.D1, "1", Ti30xKey.Digit1)]
    [InlineData(Key.D2, "2", Ti30xKey.Digit2)]
    [InlineData(Key.D3, "3", Ti30xKey.Digit3)]
    [InlineData(Key.D4, "4", Ti30xKey.Digit4)]
    [InlineData(Key.D5, "5", Ti30xKey.Digit5)]
    [InlineData(Key.D6, "6", Ti30xKey.Digit6)]
    [InlineData(Key.D7, "7", Ti30xKey.Digit7)]
    [InlineData(Key.D8, "8", Ti30xKey.Digit8)]
    [InlineData(Key.D9, "9", Ti30xKey.Digit9)]
    [InlineData(Key.NumPad0, "0", Ti30xKey.Digit0)]
    [InlineData(Key.NumPad1, "1", Ti30xKey.Digit1)]
    [InlineData(Key.NumPad2, "2", Ti30xKey.Digit2)]
    [InlineData(Key.NumPad3, "3", Ti30xKey.Digit3)]
    [InlineData(Key.NumPad4, "4", Ti30xKey.Digit4)]
    [InlineData(Key.NumPad5, "5", Ti30xKey.Digit5)]
    [InlineData(Key.NumPad6, "6", Ti30xKey.Digit6)]
    [InlineData(Key.NumPad7, "7", Ti30xKey.Digit7)]
    [InlineData(Key.NumPad8, "8", Ti30xKey.Digit8)]
    [InlineData(Key.NumPad9, "9", Ti30xKey.Digit9)]
    [InlineData(Key.OemPeriod, ".", Ti30xKey.DecimalPoint)]
    [InlineData(Key.OemComma, ",", Ti30xKey.DecimalPoint)]
    [InlineData(Key.Decimal, ",", Ti30xKey.DecimalPoint)] // Number pad of a German keyboard
    [InlineData(Key.OemPlus, "+", Ti30xKey.Add)]
    [InlineData(Key.OemMinus, "-", Ti30xKey.Subtract)]
    [InlineData(Key.OemPlus, "*", Ti30xKey.Multiply, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D7, "/", Ti30xKey.Divide, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D8, "(", Ti30xKey.OpenParenthesis, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D9, ")", Ti30xKey.CloseParenthesis, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D0, "=", Ti30xKey.Enter, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.OemPlus, "=", Ti30xKey.Enter)] // US keyboard
    [InlineData(Key.Add, "+", Ti30xKey.Add)]
    [InlineData(Key.Subtract, "-", Ti30xKey.Subtract)]
    [InlineData(Key.Multiply, "*", Ti30xKey.Multiply)]
    [InlineData(Key.Divide, "/", Ti30xKey.Divide)]
    [InlineData(Key.Enter, "\r", Ti30xKey.Enter)] // Also on the number pad
    [InlineData(Key.Left, null, Ti30xKey.Left)]
    [InlineData(Key.Right, null, Ti30xKey.Right)]
    [InlineData(Key.Up, null, Ti30xKey.Up)]
    [InlineData(Key.Down, null, Ti30xKey.Down)]
    [InlineData(Key.Back, "\b", Ti30xKey.Delete)]
    [InlineData(Key.Delete, null, Ti30xKey.Clear)]
    [InlineData(Key.Escape, "\u001b", Ti30xKey.Clear)]
    [InlineData(Key.Home, null, Ti30xKey.On)]
    [InlineData(Key.Tab, "\t", Ti30xKey.Second)]
    [InlineData(Key.D6, "^", Ti30xKey.Power, RawInputModifiers.Shift)] // US keyboard
    [InlineData(Key.D1, "!", Ti30xKey.Probability, RawInputModifiers.Shift)]
    [InlineData(Key.A, "a", Ti30xKey.Toggle)]
    [InlineData(Key.B, "b", Ti30xKey.Table)]
    [InlineData(Key.C, "c", Ti30xKey.Cosine)]
    [InlineData(Key.D, "d", Ti30xKey.Data)]
    [InlineData(Key.E, "e", Ti30xKey.Exponent)]
    [InlineData(Key.F, "f", Ti30xKey.Fraction)]
    [InlineData(Key.L, "l", Ti30xKey.Logarithm)]
    [InlineData(Key.M, "m", Ti30xKey.Math)]
    [InlineData(Key.N, "n", Ti30xKey.Negative)]
    [InlineData(Key.O, "o", Ti30xKey.Mode)]
    [InlineData(Key.P, "p", Ti30xKey.Pi)]
    [InlineData(Key.Q, "q", Ti30xKey.Square)]
    [InlineData(Key.R, "r", Ti30xKey.Store)]
    [InlineData(Key.S, "s", Ti30xKey.Sine)]
    [InlineData(Key.T, "t", Ti30xKey.Tangent)]
    [InlineData(Key.W, "w", Ti30xKey.PowerOfE)]
    [InlineData(Key.X, "x", Ti30xKey.Variable)]
    [InlineData(Key.Y, "y", Ti30xKey.Power)]
    public void ComputerKeyPressesTheCalculatorKey(
        Key key, string? symbol, Ti30xKey expected, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        foreach (var preparation in Preparations)
        {
            AssertSame(preparation, key, symbol, modifiers, expected);
        }

        if (symbol is [>= 'a' and <= 'z'])
        {
            AssertSame(Preparations[0], key, symbol.ToUpperInvariant(), RawInputModifiers.Shift, expected);
            AssertSame(Preparations[0], key, symbol.ToUpperInvariant(), RawInputModifiers.None, expected); // Caps Lock
        }
    }

    /// <summary>The check of the story by a person: 1/2 + 1/3 = 5/6.</summary>
    [AvaloniaFact]
    public void FractionsAreTypedOnly()
    {
        var window = Open();
        foreach (var (key, symbol) in new (Key, string?)[]
        {
            (Key.D1, "1"), (Key.F, "f"), (Key.D2, "2"), (Key.Right, null), (Key.OemPlus, "+"), (Key.D1, "1"), (Key.F, "f"), (Key.D3, "3"),
            (Key.Enter, "\r"),
        })
        {
            Type(window, key, symbol);
        }

        Assert.Equal(["{1/2}+{1/3}|{5/6}", ""], Screen(window).Lines);
    }

    /// <summary>The system repeats a held key. The window does not hear when the key goes up, and hiding it takes its focus.</summary>
    [AvaloniaFact]
    public void HeldComputerKeyCountsOnceAndGoesUpWhenTheWindowLosesTheFocus()
    {
        var window = Open();
        for (var i = 0; i < 4; i++)
        {
            window.KeyPress(Key.X, RawInputModifiers.None, PhysicalKey.X, "x");
        }

        Assert.Equal(["x"], Screen(window).Lines); // A second press of the multi-tap would give y.
        Assert.True(FindKey(window, Ti30xKey.Variable).IsDown);

        window.Hide();
        Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        Assert.DoesNotContain(Keys(window), key => key.IsDown);

        window.Show();
        window.KeyPress(Key.X, RawInputModifiers.None, PhysicalKey.X, "x");
        Assert.Equal(["y"], Screen(window).Lines);
        window.KeyRelease(Key.X, RawInputModifiers.None, PhysicalKey.X, "x");
        Assert.DoesNotContain(Keys(window), key => key.IsDown);
    }

    /// <summary>A calculator key that two computer keys hold goes up with the second one.</summary>
    [AvaloniaFact]
    public void TwoComputerKeysHoldTheSameCalculatorKey()
    {
        var window = Open();
        window.KeyPress(Key.OemPlus, RawInputModifiers.None, PhysicalKey.Equal, "=");
        window.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.Enter, "\r");
        window.KeyRelease(Key.OemPlus, RawInputModifiers.None, PhysicalKey.Equal, "=");
        Assert.True(FindKey(window, Ti30xKey.Enter).IsDown);
        window.KeyRelease(Key.Enter, RawInputModifiers.None, PhysicalKey.Enter, "\r");
        Assert.False(FindKey(window, Ti30xKey.Enter).IsDown);
    }

    /// <summary>REQ-23 and REQ-24 hold for the computer keyboard too: only on works while it is off, and a key after three minutes comes too late.</summary>
    [AvaloniaFact]
    public void KeyboardKnowsOffAndTheThreeMinutes()
    {
        var model = new TestedModel();
        var window = Open(model);
        Type(window, Key.Tab, "\t");
        Type(window, Key.Home, null);
        Assert.True(Screen(window).IsOff);
        Type(window, Key.X, "x");
        Assert.True(Screen(window).IsOff);
        Type(window, Key.Home, null);
        Assert.Equal([""], Screen(window).Lines);

        Type(window, Key.D1, "1");
        model.PassTime(TimeSpan.FromMinutes(3));
        Type(window, Key.D2, "2");
        Assert.True(Screen(window).IsOff);
        Type(window, Key.Home, null);
        Assert.Equal(["1"], Screen(window).Lines);
    }

    /// <summary>The table has no other keys, and a shortcut of the computer is no key of the calculator.</summary>
    [AvaloniaTheory]
    [InlineData(Key.G, "g", RawInputModifiers.None)]
    [InlineData(Key.Z, "z", RawInputModifiers.None)]
    [InlineData(Key.Space, " ", RawInputModifiers.None)]
    [InlineData(Key.End, null, RawInputModifiers.None)]
    [InlineData(Key.F5, null, RawInputModifiers.None)]
    [InlineData(Key.D5, "%", RawInputModifiers.Shift)]
    [InlineData(Key.D5, "5", RawInputModifiers.Control)]
    [InlineData(Key.D5, "5", RawInputModifiers.Alt)]
    [InlineData(Key.C, "c", RawInputModifiers.Control)]
    [InlineData(Key.E, "e", RawInputModifiers.Alt)]
    [InlineData(Key.Tab, "\t", RawInputModifiers.Alt)]
    [InlineData(Key.Tab, "\t", RawInputModifiers.Control)]
    [InlineData(Key.Left, null, RawInputModifiers.Alt)]
    [InlineData(Key.Delete, null, RawInputModifiers.Control)]
    public void OtherComputerKeysDoNothing(Key key, string? symbol, RawInputModifiers modifiers)
    {
        var window = Open();
        Click(window, Ti30xKey.Digit8, Ti30xKey.Subtract, Ti30xKey.Digit2);
        var before = Screen(window);

        window.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        Assert.DoesNotContain(Keys(window), other => other.IsDown);
        window.KeyRelease(key, modifiers, PhysicalKey.None, symbol);

        Assert.Same(before, Screen(window));
    }

    /// <summary>These keys usually move the focus or press the button that has it.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Tab, "\t", Ti30xKey.Second)]
    [InlineData(Key.Left, null, Ti30xKey.Left)]
    [InlineData(Key.Right, null, Ti30xKey.Right)]
    [InlineData(Key.Up, null, Ti30xKey.Up)]
    [InlineData(Key.Down, null, Ti30xKey.Down)]
    public void NavigationKeysMoveNoFocus(Key key, string? symbol, Ti30xKey expected)
    {
        var window = Open();
        var focused = window.FocusManager!.GetFocusedElement();
        var wasHandled = false;
        window.AddHandler(InputElement.KeyDownEvent, (_, e) => wasHandled = e.Handled, handledEventsToo: true);

        for (var i = 0; i < 3; i++)
        {
            window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, symbol);
            Assert.Equal(expected.ToString(), Assert.Single(Keys(window), candidate => candidate.IsDown).Name);
            Assert.True(wasHandled);
            window.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, symbol);
            Assert.Same(focused, window.FocusManager!.GetFocusedElement());
        }
    }

    private static void AssertSame(
        Ti30xKey[] preparation, Key key, string? symbol, RawInputModifiers modifiers, Ti30xKey expected)
    {
        var typed = Open();
        var clicked = Open();
        ClickBoth(preparation);

        typed.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        Assert.Equal(expected.ToString(), Assert.Single(Keys(typed), candidate => candidate.IsDown).Name);
        typed.KeyRelease(key, modifiers, PhysicalKey.None, symbol);
        Assert.DoesNotContain(Keys(typed), candidate => candidate.IsDown);
        Click(clicked, expected);
        AssertSameDisplay();

        ClickBoth(Ti30xKey.Digit3, Ti30xKey.Enter);
        typed.Close();
        clicked.Close();

        void ClickBoth(params Ti30xKey[] keys)
        {
            foreach (var next in keys)
            {
                Click(typed, next);
                Click(clicked, next);
                AssertSameDisplay();
            }
        }

        void AssertSameDisplay() => Assert.True(Screen(clicked).Shows(Screen(typed)), $"{key} {symbol}");
    }
}
