using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Sound;
using static Calcseum.CasioMg880.Mg880SwitchPosition;
using static Calcseum.CasioMg880.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>REQ-20. The assignment is our own choice, see mg880-behaviour.md, Computer keyboard.</summary>
public sealed class KeyboardTests : IDisposable
{
    private readonly TestedModel _model = new();

    public void Dispose() => _model.Dispose();

    /// <summary>
    /// The computer key does the same as a click on the calculator key. The keys after it show what it did to 8 − 2 and to
    /// a memory with 5.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(Key.D0, "0", Mg880Key.Digit0)]
    [InlineData(Key.D1, "1", Mg880Key.Digit1)]
    [InlineData(Key.D2, "2", Mg880Key.Digit2)]
    [InlineData(Key.D3, "3", Mg880Key.Digit3)]
    [InlineData(Key.D4, "4", Mg880Key.Digit4)]
    [InlineData(Key.D5, "5", Mg880Key.Digit5)]
    [InlineData(Key.D6, "6", Mg880Key.Digit6)]
    [InlineData(Key.D7, "7", Mg880Key.Digit7)]
    [InlineData(Key.D8, "8", Mg880Key.Digit8)]
    [InlineData(Key.D9, "9", Mg880Key.Digit9)]
    [InlineData(Key.NumPad0, "0", Mg880Key.Digit0)]
    [InlineData(Key.NumPad1, "1", Mg880Key.Digit1)]
    [InlineData(Key.NumPad2, "2", Mg880Key.Digit2)]
    [InlineData(Key.NumPad3, "3", Mg880Key.Digit3)]
    [InlineData(Key.NumPad4, "4", Mg880Key.Digit4)]
    [InlineData(Key.NumPad5, "5", Mg880Key.Digit5)]
    [InlineData(Key.NumPad6, "6", Mg880Key.Digit6)]
    [InlineData(Key.NumPad7, "7", Mg880Key.Digit7)]
    [InlineData(Key.NumPad8, "8", Mg880Key.Digit8)]
    [InlineData(Key.NumPad9, "9", Mg880Key.Digit9)]
    [InlineData(Key.OemPeriod, ".", Mg880Key.DecimalPoint)]
    [InlineData(Key.OemComma, ",", Mg880Key.DecimalPoint)]
    [InlineData(Key.Decimal, ",", Mg880Key.DecimalPoint)] // Number pad of a German keyboard
    [InlineData(Key.OemPlus, "+", Mg880Key.Add)]
    [InlineData(Key.OemMinus, "-", Mg880Key.Subtract)]
    [InlineData(Key.OemPlus, "*", Mg880Key.Multiply, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D7, "/", Mg880Key.Divide, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D0, "=", Mg880Key.Equals, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D5, "%", Mg880Key.Percent, RawInputModifiers.Shift)]
    [InlineData(Key.D8, "*", Mg880Key.Multiply, RawInputModifiers.Shift)] // US keyboard
    [InlineData(Key.OemPlus, "=", Mg880Key.Equals)] // US keyboard
    [InlineData(Key.Add, "+", Mg880Key.Add)]
    [InlineData(Key.Subtract, "-", Mg880Key.Subtract)]
    [InlineData(Key.Multiply, "*", Mg880Key.Multiply)]
    [InlineData(Key.Divide, "/", Mg880Key.Divide)]
    [InlineData(Key.Enter, "\r", Mg880Key.Equals)] // Also on the number pad
    [InlineData(Key.Back, "\b", Mg880Key.Clear)]
    [InlineData(Key.Delete, null, Mg880Key.AllClear)]
    [InlineData(Key.G, "g", Mg880Key.Game)]
    [InlineData(Key.G, "G", Mg880Key.Game, RawInputModifiers.Shift)]
    [InlineData(Key.R, "r", Mg880Key.MemoryRecall)]
    [InlineData(Key.R, "R", Mg880Key.MemoryRecall, RawInputModifiers.Shift)]
    [InlineData(Key.M, "m", Mg880Key.MemoryAdd)]
    [InlineData(Key.M, "M", Mg880Key.MemoryAdd, RawInputModifiers.Shift)]
    [InlineData(Key.N, "n", Mg880Key.MemorySubtract)]
    [InlineData(Key.N, "N", Mg880Key.MemorySubtract, RawInputModifiers.Shift)]
    public void ComputerKeyPressesTheCalculatorKey(
        Key key, string? symbol, Mg880Key expected, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        using var other = new TestedModel();
        var typed = Open(_model);
        var clicked = Open(other);
        ClickBoth(Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Digit8, Mg880Key.Subtract, Mg880Key.Digit2);

        TypeKey();
        Click(clicked, expected);
        AssertSame();

        ClickBoth(Mg880Key.Digit3, Mg880Key.Equals, Mg880Key.MemoryRecall);

        void TypeKey()
        {
            typed.KeyPress(key, modifiers, PhysicalKey.None, symbol);
            Assert.Equal(expected.ToString(), Assert.Single(Keys(typed), candidate => candidate.IsDown).Name);
            typed.KeyRelease(key, modifiers, PhysicalKey.None, symbol);
            Assert.DoesNotContain(Keys(typed), candidate => candidate.IsDown);
        }

        void ClickBoth(params Mg880Key[] keys)
        {
            foreach (var next in keys)
            {
                Click(typed, next);
                Click(clicked, next);
                AssertSame();
            }
        }

        void AssertSame()
        {
            Assert.Equal(Display(clicked).Text, Display(typed).Text);
            Assert.Equal(Display(clicked).HasMemory, Display(typed).HasMemory);
        }
    }

    /// <summary>The start of the game: SL-880. AIM and FIRE: mg880-behaviour.md, Game.</summary>
    [AvaloniaFact]
    public void GameIsPlayedWithoutTheMouse()
    {
        using var model = new TestedModel { Invader = 1 };
        var window = Open(model);
        Type(window, Key.G, "g");
        Assert.Equal("000000", Text(window));
        for (var i = 0; i < 40; i++)
        {
            model.PassTime(TimeSpan.FromMilliseconds(100));
            Type(window, Key.D5, "%"); // Without a meaning in the game; it only passes the time.
        }

        Assert.Equal("0≡     1", Text(window));
        Type(window, Key.OemPeriod, ".");
        Assert.Equal("1≡     1", Text(window));
        Type(window, Key.OemPlus, "+");
        Assert.Equal("", Text(window)); // Dark after the hit

        Type(window, Key.Delete, null);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>mg880-behaviour.md, Melody mode: the eleven notes. A note lasts as long as its key is held.</summary>
    [AvaloniaTheory]
    [InlineData(Key.OemPeriod, PhysicalKey.Period, ".", 420)]
    [InlineData(Key.D0, PhysicalKey.Digit0, "0", 472)]
    [InlineData(Key.D1, PhysicalKey.Digit1, "1", 500)]
    [InlineData(Key.D2, PhysicalKey.Digit2, "2", 564)]
    [InlineData(Key.D3, PhysicalKey.Digit3, "3", 632)]
    [InlineData(Key.D4, PhysicalKey.Digit4, "4", 672)]
    [InlineData(Key.D5, PhysicalKey.Digit5, "5", 752)]
    [InlineData(Key.D6, PhysicalKey.Digit6, "6", 840)]
    [InlineData(Key.D7, PhysicalKey.Digit7, "7", 944)]
    [InlineData(Key.D8, PhysicalKey.Digit8, "8", 1008)]
    [InlineData(Key.D9, PhysicalKey.Digit9, "9", 1128)]
    public void NoteLastsUntilTheComputerKeyGoesUp(Key key, PhysicalKey place, string symbol, double frequency)
    {
        var window = OpenInMelodyMode();
        for (var i = 0; i < 3; i++) // The system repeats a key that is held down.
        {
            window.KeyPress(key, RawInputModifiers.None, place, symbol);
        }

        Assert.Equal(frequency, Assert.Single(_model.Tones).Parts[0].StartFrequency);
        window.KeyRelease(key, RawInputModifiers.None, place, symbol);
        Assert.Equal(2, _model.Tones.Count);
        Assert.Same(Tone.Silence, _model.Tones[1]);
    }

    /// <summary>The song shows three bars (video A, 14 to 30 s). MELODY stops it: own choice.</summary>
    [AvaloniaFact]
    public void MelodyKeyStartsAndStopsTheSong()
    {
        var window = OpenInMelodyMode();
        Type(window, Key.G, "g");
        Assert.Equal("≡", Text(window));
        Assert.Equal(500, Assert.Single(_model.Tones).Parts[0].StartFrequency);

        Type(window, Key.G, "g");
        Assert.Equal("0.", Text(window));
        Assert.Same(Tone.Silence, _model.Tones[^1]);
    }

    /// <summary>The table has no other keys, and a shortcut of the computer is no key of the calculator.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Q, "q", RawInputModifiers.None)]
    [InlineData(Key.C, "c", RawInputModifiers.None)]
    [InlineData(Key.Space, " ", RawInputModifiers.None)]
    [InlineData(Key.Escape, null, RawInputModifiers.None)]
    [InlineData(Key.Tab, "\t", RawInputModifiers.None)]
    [InlineData(Key.G, "g", RawInputModifiers.Control)]
    [InlineData(Key.G, "g", RawInputModifiers.Alt)]
    [InlineData(Key.D5, "5", RawInputModifiers.Control)]
    [InlineData(Key.D5, "5", RawInputModifiers.Alt)]
    [InlineData(Key.Enter, "\r", RawInputModifiers.Alt)]
    [InlineData(Key.Delete, null, RawInputModifiers.Control)]
    public void OtherComputerKeysDoNothing(Key key, string? symbol, RawInputModifiers modifiers)
    {
        var window = OpenInMelodyMode(); // Each key of the calculator would sound here.
        Click(window, Mg880Key.Digit7);
        _model.Tones.Clear();

        window.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        Assert.DoesNotContain(Keys(window), other => other.IsDown);
        window.KeyRelease(key, modifiers, PhysicalKey.None, symbol);

        Assert.Equal("7.", Text(window));
        Assert.Equal(Melody, Switch(window).Position);
        Assert.Empty(_model.Tones);
    }

    /// <summary>The window does not hear when the key goes up. Hiding it takes its focus.</summary>
    [AvaloniaFact]
    public void HeldComputerKeyCountsOnceAndGoesUpWhenTheWindowLosesTheFocus()
    {
        var window = Open(_model);
        for (var i = 0; i < 4; i++)
        {
            window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        }

        Assert.Equal("5.", Text(window));
        Assert.True(FindKey(window, Mg880Key.Digit5).IsDown);

        window.Hide();
        Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        Assert.False(FindKey(window, Mg880Key.Digit5).IsDown);

        window.Show();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.Equal("55.", Text(window));
    }

    private App.MainWindow OpenInMelodyMode()
    {
        var window = Open(_model);
        ClickSwitch(window, Melody);
        _model.Tones.Clear();
        return window;
    }
}
