using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Hp48gx.Tests;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>REQ-16. The assignment is our own choice: hp48gx-behaviour.md, section 6.</summary>
public sealed class KeyboardTests : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>Each line of section 6, letters in both cases.</summary>
    [AvaloniaTheory]
    [InlineData(Key.D0, "0", Hp48gxKey.Digit0)]
    [InlineData(Key.D1, "1", Hp48gxKey.Digit1)]
    [InlineData(Key.D2, "2", Hp48gxKey.Digit2)]
    [InlineData(Key.D3, "3", Hp48gxKey.Digit3)]
    [InlineData(Key.D4, "4", Hp48gxKey.Digit4)]
    [InlineData(Key.D5, "5", Hp48gxKey.Digit5)]
    [InlineData(Key.D6, "6", Hp48gxKey.Digit6)]
    [InlineData(Key.D7, "7", Hp48gxKey.Digit7)]
    [InlineData(Key.D8, "8", Hp48gxKey.Digit8)]
    [InlineData(Key.D9, "9", Hp48gxKey.Digit9)]
    [InlineData(Key.NumPad0, "0", Hp48gxKey.Digit0)]
    [InlineData(Key.NumPad1, "1", Hp48gxKey.Digit1)]
    [InlineData(Key.NumPad2, "2", Hp48gxKey.Digit2)]
    [InlineData(Key.NumPad3, "3", Hp48gxKey.Digit3)]
    [InlineData(Key.NumPad4, "4", Hp48gxKey.Digit4)]
    [InlineData(Key.NumPad5, "5", Hp48gxKey.Digit5)]
    [InlineData(Key.NumPad6, "6", Hp48gxKey.Digit6)]
    [InlineData(Key.NumPad7, "7", Hp48gxKey.Digit7)]
    [InlineData(Key.NumPad8, "8", Hp48gxKey.Digit8)]
    [InlineData(Key.NumPad9, "9", Hp48gxKey.Digit9)]
    [InlineData(Key.OemPeriod, ".", Hp48gxKey.Point)]
    [InlineData(Key.OemComma, ",", Hp48gxKey.Point)]
    [InlineData(Key.Decimal, ",", Hp48gxKey.Point)] // Number pad of a German keyboard
    [InlineData(Key.OemPlus, "+", Hp48gxKey.Add)]
    [InlineData(Key.OemMinus, "-", Hp48gxKey.Subtract)]
    [InlineData(Key.OemPlus, "*", Hp48gxKey.Multiply, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D7, "/", Hp48gxKey.Divide, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.Add, "+", Hp48gxKey.Add)]
    [InlineData(Key.Subtract, "-", Hp48gxKey.Subtract)]
    [InlineData(Key.Multiply, "*", Hp48gxKey.Multiply)]
    [InlineData(Key.Divide, "/", Hp48gxKey.Divide)]
    [InlineData(Key.A, "a", Hp48gxKey.A)]
    [InlineData(Key.B, "b", Hp48gxKey.B)]
    [InlineData(Key.C, "c", Hp48gxKey.C)]
    [InlineData(Key.D, "d", Hp48gxKey.D)]
    [InlineData(Key.E, "e", Hp48gxKey.E)]
    [InlineData(Key.F, "f", Hp48gxKey.F)]
    [InlineData(Key.G, "g", Hp48gxKey.Mth)]
    [InlineData(Key.H, "h", Hp48gxKey.Prg)]
    [InlineData(Key.I, "i", Hp48gxKey.Cst)]
    [InlineData(Key.J, "j", Hp48gxKey.Var)]
    [InlineData(Key.K, "k", Hp48gxKey.Up)]
    [InlineData(Key.L, "l", Hp48gxKey.Nxt)]
    [InlineData(Key.M, "m", Hp48gxKey.Tick)]
    [InlineData(Key.N, "n", Hp48gxKey.Sto)]
    [InlineData(Key.O, "o", Hp48gxKey.Eval)]
    [InlineData(Key.P, "p", Hp48gxKey.Left)]
    [InlineData(Key.Q, "q", Hp48gxKey.Down)]
    [InlineData(Key.R, "r", Hp48gxKey.Right)]
    [InlineData(Key.S, "s", Hp48gxKey.Sin)]
    [InlineData(Key.T, "t", Hp48gxKey.Cos)]
    [InlineData(Key.U, "u", Hp48gxKey.Tan)]
    [InlineData(Key.V, "v", Hp48gxKey.SquareRoot)]
    [InlineData(Key.W, "w", Hp48gxKey.Power)]
    [InlineData(Key.X, "x", Hp48gxKey.Reciprocal)]
    [InlineData(Key.Y, "y", Hp48gxKey.ChangeSign)]
    [InlineData(Key.Z, "z", Hp48gxKey.EnterExponent)]
    [InlineData(Key.OemQuotes, "'", Hp48gxKey.Tick)]
    [InlineData(Key.OemQuestion, "'", Hp48gxKey.Tick, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.Space, " ", Hp48gxKey.Space)]
    [InlineData(Key.Enter, "\r", Hp48gxKey.Enter)] // Also on the number pad
    [InlineData(Key.Back, "\b", Hp48gxKey.Backspace)]
    [InlineData(Key.Delete, null, Hp48gxKey.Delete)]
    [InlineData(Key.Left, null, Hp48gxKey.Left)]
    [InlineData(Key.Right, null, Hp48gxKey.Right)]
    [InlineData(Key.Up, null, Hp48gxKey.Up)]
    [InlineData(Key.Down, null, Hp48gxKey.Down)]
    [InlineData(Key.PageUp, null, Hp48gxKey.LeftShift)]
    [InlineData(Key.PageDown, null, Hp48gxKey.RightShift)]
    [InlineData(Key.Home, null, Hp48gxKey.Alpha)]
    [InlineData(Key.Escape, "\u001b", Hp48gxKey.On)]
    public void ComputerKeyHoldsTheCalculatorKey(
        Key key, string? symbol, Hp48gxKey expected, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        var window = OpenWithoutRom();
        AssertHolds(symbol, modifiers);
        if (symbol is [>= 'a' and <= 'z'])
        {
            AssertHolds(symbol.ToUpperInvariant(), RawInputModifiers.Shift);
        }

        void AssertHolds(string? character, RawInputModifiers held)
        {
            window.KeyPress(key, held, PhysicalKey.None, character);
            Assert.Equal([expected], FindDownKeys(window));
            window.KeyRelease(key, held, PhysicalKey.None, character);
            Assert.Empty(FindDownKeys(window));
        }
    }

    /// <summary>Section 6 has no other keys, and a shortcut of the computer is no key of the calculator.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Tab, "\t", RawInputModifiers.None)]
    [InlineData(Key.End, null, RawInputModifiers.None)]
    [InlineData(Key.F1, null, RawInputModifiers.None)]
    [InlineData(Key.D5, "%", RawInputModifiers.Shift)]
    [InlineData(Key.OemOpenBrackets, "ß", RawInputModifiers.None)]
    [InlineData(Key.C, "c", RawInputModifiers.Control)]
    [InlineData(Key.C, "\u0003", RawInputModifiers.Control)]
    [InlineData(Key.A, "a", RawInputModifiers.Alt)]
    [InlineData(Key.E, "e", RawInputModifiers.Meta)]
    [InlineData(Key.Q, "@", RawInputModifiers.Control | RawInputModifiers.Alt)] // AltGr on a German keyboard
    [InlineData(Key.Left, null, RawInputModifiers.Alt)]
    [InlineData(Key.Escape, null, RawInputModifiers.Control)]
    public void OtherComputerKeysDoNothing(Key key, string? symbol, RawInputModifiers modifiers)
    {
        var window = OpenWithoutRom();
        var wasHandled = false;
        window.AddHandler(InputElement.KeyDownEvent, (_, e) => wasHandled = e.Handled, handledEventsToo: true);

        window.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        Assert.Empty(FindDownKeys(window));
        Assert.False(wasHandled);
        window.KeyRelease(key, modifiers, PhysicalKey.None, symbol);
        Assert.Empty(FindDownKeys(window));
    }

    /// <summary>These keys usually move the focus or press the button that has it.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Space, " ", Hp48gxKey.Space)]
    [InlineData(Key.Enter, "\r", Hp48gxKey.Enter)]
    [InlineData(Key.Home, null, Hp48gxKey.Alpha)]
    [InlineData(Key.Left, null, Hp48gxKey.Left)]
    [InlineData(Key.Right, null, Hp48gxKey.Right)]
    [InlineData(Key.Up, null, Hp48gxKey.Up)]
    [InlineData(Key.Down, null, Hp48gxKey.Down)]
    public void NavigationKeysMoveNoFocus(Key key, string? symbol, Hp48gxKey expected)
    {
        var window = OpenWithoutRom();
        var focused = window.FocusManager!.GetFocusedElement();
        var wasHandled = false;
        window.AddHandler(InputElement.KeyDownEvent, (_, e) => wasHandled = e.Handled, handledEventsToo: true);

        for (var i = 0; i < 3; i++)
        {
            window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, symbol);
            Assert.Equal([expected], FindDownKeys(window));
            Assert.True(wasHandled);
            window.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, symbol);
            Assert.Same(focused, window.FocusManager!.GetFocusedElement());
        }
    }

    /// <summary>The character of the key is another one when it goes up.</summary>
    [AvaloniaFact]
    public void KeyGoesUpAlsoIfShiftWentUpFirst()
    {
        var window = OpenWithoutRom();
        window.KeyPress(Key.D7, RawInputModifiers.Shift, PhysicalKey.Digit7, "/");
        Assert.Equal([Hp48gxKey.Divide], FindDownKeys(window));

        window.KeyRelease(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");

        Assert.Empty(FindDownKeys(window));
    }

    /// <summary>The user lets Ctrl go and still holds the letter, which the system then repeats.</summary>
    [AvaloniaFact]
    public void ShortcutDoesNotBecomeAKey()
    {
        var window = OpenWithoutRom();
        window.KeyPress(Key.C, RawInputModifiers.Control, PhysicalKey.C, "c");
        window.KeyPress(Key.C, RawInputModifiers.None, PhysicalKey.C, "c");
        Assert.Empty(FindDownKeys(window));

        window.KeyRelease(Key.C, RawInputModifiers.None, PhysicalKey.C, "c");
        window.KeyPress(Key.C, RawInputModifiers.None, PhysicalKey.C, "c");
        Assert.Equal([Hp48gxKey.C], FindDownKeys(window));
    }

    /// <summary>The menu takes the keyboard.</summary>
    [AvaloniaFact]
    public void KeysGoUpWhenTheMenuOpens()
    {
        var window = OpenWithoutRom();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        Assert.Equal([Hp48gxKey.Digit5, Hp48gxKey.On], FindDownKeys(window).Order());

        window.ContextMenu!.Open(window);
        Dispatcher.UIThread.RunJobs();

        Assert.Empty(FindDownKeys(window));
        window.ContextMenu.Close();
    }

    /// <summary>
    /// The emulator sees the same. Its program is our own and shows the key matrix (<see cref="ProgramTests"/>). A repeated
    /// key stays down, and it goes up when the window loses the focus.
    /// </summary>
    [AvaloniaFact]
    public async Task HeldKeyIsPressedOnceAndGoesUpWithoutTheKeyboard()
    {
        var window = OpenWithOwnRom();
        await ProgramTests.WaitForPixels(window, ProgramTests.Running);
        for (var i = 0; i < 4; i++)
        {
            window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
            await AssertDown(window, Hp48gxKey.Digit5);
        }

        window.Hide();
        Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        Assert.Empty(FindDownKeys(window));
        window.Show();
        await AssertDown(window);

        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        await AssertDown(window, Hp48gxKey.Digit5);
    }

    [AvaloniaFact]
    public async Task KeyGoesUpWhenTheLastComputerKeyLetsGo()
    {
        var window = OpenWithOwnRom();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        window.KeyPress(Key.NumPad5, RawInputModifiers.None, PhysicalKey.NumPad5, "5");
        window.KeyRelease(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        await AssertDown(window, Hp48gxKey.Digit5);

        window.KeyRelease(Key.NumPad5, RawInputModifiers.None, PhysicalKey.NumPad5, "5");
        await AssertDown(window);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task KeyGoesUpWhenMouseAndComputerKeyLetGo(bool isMouseFirst)
    {
        var window = OpenWithOwnRom();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        HoldKey(window, Hp48gxKey.Digit5);
        await AssertDown(window, Hp48gxKey.Digit5);

        if (isMouseFirst)
        {
            LetKeyGo(window, Hp48gxKey.Digit5);
            await AssertDown(window, Hp48gxKey.Digit5);
            window.KeyRelease(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        }
        else
        {
            window.KeyRelease(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
            await AssertDown(window, Hp48gxKey.Digit5);
            LetKeyGo(window, Hp48gxKey.Digit5);
        }

        await AssertDown(window);
    }

    /// <summary>Section 6: Esc and C together are ON-C.</summary>
    [AvaloniaFact]
    public async Task SeveralComputerKeysHoldAllTheirKeys()
    {
        var window = OpenWithOwnRom();
        window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        await AssertDown(window, Hp48gxKey.On);
        window.KeyPress(Key.C, RawInputModifiers.None, PhysicalKey.C, "c");
        await AssertDown(window, Hp48gxKey.C, Hp48gxKey.On);

        window.KeyRelease(Key.C, RawInputModifiers.None, PhysicalKey.C, "c");
        await AssertDown(window, Hp48gxKey.On);
        window.KeyRelease(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        await AssertDown(window);
    }

    /// <summary>
    /// The original program, only from the computer keyboard: UG 3-2 (power), UG 5-12 (a name in quotes), and UG 5-16 (ON-C
    /// clears the stack and keeps the variables).
    /// </summary>
    [AvaloniaFact]
    public async Task OriginalProgramIsOperatedWithTheComputerKeyboard()
    {
        Assert.NotNull(OriginalProgram.ReadFile().Rom); // Skips the test without the file.
        var clock = new SteadyClock(100);
        var window = Open(File.ReadAllBytes(Path.Combine(MemoryTests.FindRepository(), "roms", "gxrom-k")), clock);
        await MemoryTests.Run(window, clock, TimeSpan.FromSeconds(3));
        await Type("f");
        await MemoryTests.Run(window, clock, TimeSpan.FromSeconds(5));
        await Type("Escape");

        await Type("4 . 7 Enter 2 . 1 w");
        MemoryTests.AssertLastLine("1: 25.7872779682", window);

        await Type("' Home Home O P T I O N Enter");
        MemoryTests.AssertLastLine("1: 'OPTION'", window);

        await Type("5 Enter ' Home x n");
        MemoryTests.AssertLastLine("1: 'OPTION'", window);
        window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        await MemoryTests.Run(window, clock, TimeSpan.FromMilliseconds(200));
        window.KeyPress(Key.C, RawInputModifiers.None, PhysicalKey.C, "c");
        await MemoryTests.Run(window, clock, TimeSpan.FromMilliseconds(200));
        window.KeyRelease(Key.C, RawInputModifiers.None, PhysicalKey.C, "c");
        window.KeyRelease(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        await MemoryTests.Run(window, clock, TimeSpan.FromSeconds(3));
        Assert.Equal(["4:", "3:", "2:", "1:"], MemoryTests.ReadText(window).Lines.TakeLast(4).Select(line => line.Text));
        await Type("Home x Enter");
        MemoryTests.AssertLastLine("1: 5", window);

        async Task Type(string keys)
        {
            foreach (var name in keys.Split(' '))
            {
                var (key, symbol) = name.Length == 1 ? (Key.None, name) : (Enum.Parse<Key>(name), null);
                window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, symbol);
                window.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, symbol);
                await MemoryTests.Run(window, clock, TimeSpan.FromMilliseconds(100));
            }
        }
    }

    private static List<Hp48gxKey> FindDownKeys(Window window) =>
    [
        .. window.GetVisualDescendants().OfType<CalculatorKey>()
            .Where(key => key.IsDown).Select(key => Enum.Parse<Hp48gxKey>(key.Name!)),
    ];

    /// <summary>These keys are down in the drawing and, after a moment, for the emulator, and no others.</summary>
    private static async Task AssertDown(Window window, params Hp48gxKey[] keys)
    {
        Assert.Equal(keys.Order(), FindDownKeys(window).Order());
        await ProgramTests.WaitForPixels(window, [ProgramTests.Running, .. keys.Select(ProgramTests.FindPixel)]);
    }

    private MainWindow OpenWithoutRom() =>
        WindowDriver.Open(new TestedModel(Path.Combine(_folder.FullName, "missing"), _folder.FullName, TimeProvider.System));

    private MainWindow OpenWithOwnRom() => Open(OwnRom.Create(), TimeProvider.System);

    private MainWindow Open(byte[] rom, TimeProvider clock)
    {
        var folder = _folder.CreateSubdirectory("rom").FullName;
        File.WriteAllBytes(Path.Combine(folder, "hp-48gx.rom"), rom);
        return WindowDriver.Open(new TestedModel(folder, _folder.FullName, clock));
    }
}
