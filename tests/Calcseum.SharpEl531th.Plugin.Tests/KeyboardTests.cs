using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using static Calcseum.SharpEl531th.Plugin.Tests.WindowDriver;

namespace Calcseum.SharpEl531th.Plugin.Tests;

/// <summary>REQ-24. The assignment is our own choice: el531th-behaviour.md, Computer keyboard.</summary>
public class KeyboardTests
{
    /// <summary>The states in which each computer key is tried: an entry, a waiting ALPHA, STO, and RCL, HEX, and statistics.</summary>
    private static readonly El531thKey[][] Preparations =
    [
        [El531thKey.Digit8, El531thKey.Subtract, El531thKey.Digit1, El531thKey.DecimalPoint, El531thKey.Digit5],
        [El531thKey.Digit8, El531thKey.Subtract, El531thKey.Alpha],
        [El531thKey.Digit8, El531thKey.Store],
        [El531thKey.Digit8, El531thKey.Store, El531thKey.Logarithm, El531thKey.OnClear, El531thKey.Recall],
        [El531thKey.SecondFunction, El531thKey.Multiply, El531thKey.Digit1],
        [El531thKey.Mode, El531thKey.Digit1, El531thKey.Digit1, El531thKey.Digit2],
    ];

    /// <summary>The computer key does the same as a click on the calculator key. The keys after it show what it did.</summary>
    [AvaloniaTheory]
    [InlineData(Key.D0, "0", El531thKey.Digit0)]
    [InlineData(Key.D1, "1", El531thKey.Digit1)]
    [InlineData(Key.D2, "2", El531thKey.Digit2)]
    [InlineData(Key.D3, "3", El531thKey.Digit3)]
    [InlineData(Key.D4, "4", El531thKey.Digit4)]
    [InlineData(Key.D5, "5", El531thKey.Digit5)]
    [InlineData(Key.D6, "6", El531thKey.Digit6)]
    [InlineData(Key.D7, "7", El531thKey.Digit7)]
    [InlineData(Key.D8, "8", El531thKey.Digit8)]
    [InlineData(Key.D9, "9", El531thKey.Digit9)]
    [InlineData(Key.NumPad0, "0", El531thKey.Digit0)]
    [InlineData(Key.NumPad1, "1", El531thKey.Digit1)]
    [InlineData(Key.NumPad2, "2", El531thKey.Digit2)]
    [InlineData(Key.NumPad3, "3", El531thKey.Digit3)]
    [InlineData(Key.NumPad4, "4", El531thKey.Digit4)]
    [InlineData(Key.NumPad5, "5", El531thKey.Digit5)]
    [InlineData(Key.NumPad6, "6", El531thKey.Digit6)]
    [InlineData(Key.NumPad7, "7", El531thKey.Digit7)]
    [InlineData(Key.NumPad8, "8", El531thKey.Digit8)]
    [InlineData(Key.NumPad9, "9", El531thKey.Digit9)]
    [InlineData(Key.OemPeriod, ".", El531thKey.DecimalPoint)]
    [InlineData(Key.OemComma, ",", El531thKey.DecimalPoint)]
    [InlineData(Key.Decimal, ",", El531thKey.DecimalPoint)] // Number pad of a German keyboard
    [InlineData(Key.OemPlus, "+", El531thKey.Add)]
    [InlineData(Key.OemMinus, "-", El531thKey.Subtract)]
    [InlineData(Key.OemPlus, "*", El531thKey.Multiply, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D7, "/", El531thKey.Divide, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D8, "(", El531thKey.OpenParenthesis, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D9, ")", El531thKey.CloseParenthesis, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D0, "=", El531thKey.Equals, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.OemPlus, "=", El531thKey.Equals)] // US keyboard
    [InlineData(Key.Add, "+", El531thKey.Add)]
    [InlineData(Key.Subtract, "-", El531thKey.Subtract)]
    [InlineData(Key.Multiply, "*", El531thKey.Multiply)]
    [InlineData(Key.Divide, "/", El531thKey.Divide)]
    [InlineData(Key.Enter, "\r", El531thKey.Equals)] // Also on the number pad
    [InlineData(Key.Left, null, El531thKey.Left)]
    [InlineData(Key.Right, null, El531thKey.Right)]
    [InlineData(Key.Up, null, El531thKey.Up)]
    [InlineData(Key.Down, null, El531thKey.Down)]
    [InlineData(Key.Back, "\b", El531thKey.Delete)]
    [InlineData(Key.Delete, null, El531thKey.OnClear)]
    [InlineData(Key.Home, null, El531thKey.Home)]
    [InlineData(Key.Tab, "\t", El531thKey.SecondFunction)]
    [InlineData(Key.Space, " ", El531thKey.Alpha)]
    [InlineData(Key.A, "a", El531thKey.Power)]
    [InlineData(Key.B, "b", El531thKey.SquareRoot)]
    [InlineData(Key.C, "c", El531thKey.Square)]
    [InlineData(Key.D, "d", El531thKey.Cube)]
    [InlineData(Key.F, "f", El531thKey.NaturalLogarithm)]
    [InlineData(Key.X, "x", El531thKey.Recall)]
    [InlineData(Key.Y, "y", El531thKey.Store)]
    [InlineData(Key.M, "m", El531thKey.MemoryAdd)]
    [InlineData(Key.S, "s", El531thKey.Sine)]
    [InlineData(Key.O, "o", El531thKey.Cosine)]
    [InlineData(Key.T, "t", El531thKey.Tangent)]
    [InlineData(Key.H, "h", El531thKey.Hyperbolic)]
    [InlineData(Key.L, "l", El531thKey.Logarithm)]
    [InlineData(Key.P, "p", El531thKey.Pi)]
    [InlineData(Key.N, "n", El531thKey.ChangeSign)]
    public void ComputerKeyPressesTheCalculatorKey(
        Key key, string? symbol, El531thKey expected, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        foreach (var preparation in Preparations)
        {
            AssertSame(preparation, key, symbol, modifiers, expected);
        }

        if (symbol is [>= 'a' and <= 'z'])
        {
            AssertSame(Preparations[0], key, symbol.ToUpperInvariant(), RawInputModifiers.Shift, expected);
        }
    }

    /// <summary>E is the exponent, but the key of the letter E while a memory or a digit of HEX is meant.</summary>
    [AvaloniaTheory]
    [InlineData(0, El531thKey.Exponent)]
    [InlineData(1, El531thKey.Logarithm)]
    [InlineData(2, El531thKey.Logarithm)]
    [InlineData(3, El531thKey.Logarithm)]
    [InlineData(4, El531thKey.Logarithm)]
    [InlineData(5, El531thKey.Exponent)]
    public void LetterEDependsOnTheDisplay(int preparation, El531thKey expected)
    {
        AssertSame(Preparations[preparation], Key.E, "e", RawInputModifiers.None, expected);
        AssertSame(Preparations[preparation], Key.E, "E", RawInputModifiers.Shift, expected);
    }

    /// <summary>M [4]: ( hyp cos 1.5 + hyp sin 1.5 ) x² = shows 20.08553692.</summary>
    [AvaloniaFact]
    public void ExampleOfTheManualIsTypedOnly()
    {
        var window = Open();
        foreach (var character in "(ho1.5+hs1.5)c")
        {
            Type(window, char.IsLetter(character) ? Enum.Parse<Key>(character.ToString(), ignoreCase: true) : Key.None, character.ToString());
        }

        Type(window, Key.Enter, "\r");
        Assert.Equal("20.08553692", Text(window).Number);
    }

    /// <summary>The window does not hear when the key goes up. Hiding it takes its focus.</summary>
    [AvaloniaFact]
    public void HeldComputerKeyCountsOnceAndGoesUpWhenTheWindowLosesTheFocus()
    {
        var window = Open();
        for (var i = 0; i < 4; i++) // The system repeats a key that is held down.
        {
            window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        }

        Assert.Equal(("", "5."), Text(window));
        Assert.True(FindKey(window, El531thKey.Digit5).IsDown);

        window.Hide();
        Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        Assert.False(FindKey(window, El531thKey.Digit5).IsDown);

        window.Show();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.Equal(("", "55."), Text(window));
    }

    /// <summary>A calculator key that two computer keys hold goes up with the second one.</summary>
    [AvaloniaFact]
    public void TwoComputerKeysHoldTheSameCalculatorKey()
    {
        var window = Open();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        window.KeyPress(Key.NumPad5, RawInputModifiers.None, PhysicalKey.NumPad5, "5");
        window.KeyRelease(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.True(FindKey(window, El531thKey.Digit5).IsDown);
        window.KeyRelease(Key.NumPad5, RawInputModifiers.None, PhysicalKey.NumPad5, "5");
        Assert.False(FindKey(window, El531thKey.Digit5).IsDown);
        Assert.Equal(("", "55."), Text(window));
    }

    /// <summary>The table has no other keys, and a shortcut of the computer is no key of the calculator.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Q, "q", RawInputModifiers.None)]
    [InlineData(Key.Escape, null, RawInputModifiers.None)]
    [InlineData(Key.End, null, RawInputModifiers.None)]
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
        Click(window, El531thKey.Digit8, El531thKey.Subtract, El531thKey.Digit2);
        var before = Display(window).Content;

        window.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        Assert.DoesNotContain(Keys(window), other => other.IsDown);
        window.KeyRelease(key, modifiers, PhysicalKey.None, symbol);

        Assert.Equal(before, Display(window).Content);
    }

    /// <summary>These keys usually move the focus or press the button that has it.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Tab, "\t", El531thKey.SecondFunction)]
    [InlineData(Key.Space, " ", El531thKey.Alpha)]
    [InlineData(Key.Left, null, El531thKey.Left)]
    [InlineData(Key.Right, null, El531thKey.Right)]
    [InlineData(Key.Up, null, El531thKey.Up)]
    [InlineData(Key.Down, null, El531thKey.Down)]
    public void NavigationKeysMoveNoFocus(Key key, string? symbol, El531thKey expected)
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
        El531thKey[] preparation, Key key, string? symbol, RawInputModifiers modifiers, El531thKey expected)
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

        ClickBoth(El531thKey.Digit3, El531thKey.Equals);
        typed.Close();
        clicked.Close();

        void ClickBoth(params El531thKey[] keys)
        {
            foreach (var next in keys)
            {
                Click(typed, next);
                Click(clicked, next);
                AssertSameDisplay();
            }
        }

        void AssertSameDisplay() => Assert.Equal(Display(clicked).Content, Display(typed).Content);
    }
}
