using Calcseum.Hp35.Emulator;
using static Calcseum.Hp35.Tests.OwnProgram;

namespace Calcseum.Hp35.Tests;

/// <summary>Time, keys, and display of the emulator with programs of our own. The sources are sections of hp35-processor.md.</summary>
public class Hp35EmulatorTests
{
    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);

    /// <summary>
    /// REQ-07, Time and start (L). The program counts every second instruction, so the count with and without a delay
    /// of one instruction shows that there were neither 3570 nor 3572.
    /// </summary>
    [Theory]
    [InlineData(1, 0, "1785")]
    [InlineData(1, 1, "1785")]
    [InlineData(60, 0, "1785")]
    [InlineData(60, 1, "1785")]
    [InlineData(100_000, 0, "1785")]
    [InlineData(100_000, 1, "1785")]
    public void SecondHas3571Instructions(int pieces, int delay, string count)
    {
        var emulator = new Hp35Emulator(CreateCounter(delay).ToRom());
        var done = TimeSpan.Zero;
        for (var i = 1; i <= pieces; i++)
        {
            var next = TimeSpan.FromTicks(Second.Ticks * i / pieces);
            emulator.Advance(next - done);
            done = next;
        }

        Assert.Equal(count.PadLeft(10, '0'), ReadMantissa(emulator));
    }

    /// <summary>REQ-10, Display (P 11). The registers A and B with the sign of the mantissa first.</summary>
    [Theory]
    [InlineData("01234567890012", "00000000000000", " 1234567890  12")]
    [InlineData("91234567890912", "00200000000000", "-12.34567890-12")]
    [InlineData("91234567890912", "02000000000999", "-1.234567890   ")]
    [InlineData("91234567890912", "00000000002000", "-1234567890.-12")]
    [InlineData("04200000000000", "20099999999999", " .42           ")]
    [InlineData("91234567890912", "92999999999999", " 1.            ")]
    [InlineData("91234567890912", "99999999999999", "               ")]
    [InlineData("50000000000500", "00000000000000", " 0000000000  00")] // Own choice: only 9 is a sign.
    [InlineData("01234567890012", "02200000000222", " 1.234567890 12")] // Own choice: the display has one place for a point.
    public void DisplayShowsTheRegisters(string a, string b, string expected)
    {
        var emulator = new Hp35Emulator(new OwnProgram().Load(a, b, a).Add(ToggleDisplay).Stop().ToRom());
        emulator.Advance(Second);

        Assert.Equal(expected, emulator.Display);
    }

    /// <summary>Own choice: the program can load a digit above 9, and the display has no character for it.</summary>
    [Fact]
    public void DigitAboveNineIsDark()
    {
        var emulator = new Hp35Emulator(new OwnProgram()
            .Add(SetPointer(12), LoadDigit(8), LoadDigit(12), Calculate(CopyCToA, W), ToggleDisplay).Stop().ToRom());
        emulator.Advance(Second);

        Assert.Equal(" 8 00000000  00", emulator.Display);
    }

    /// <summary>REQ-10, Display (P 11): dark from the start until the program switches it on, and when it switches it off.</summary>
    [Fact]
    public void DisplayIsDarkWhenTheProgramSwitchesItOff()
    {
        var emulator = new Hp35Emulator(new OwnProgram()
            .Add(new int[20]).Add(ToggleDisplay).Add(new int[20]).Add(DisplayOff).Stop().ToRom());

        Assert.Equal(new string(' ', 15), emulator.Display);
        Advance(emulator, 20);
        Assert.Equal(new string(' ', 15), emulator.Display);
        Advance(emulator, 1);
        Assert.Equal(" 0000000000  00", emulator.Display);
        Advance(emulator, 40);
        Assert.Equal(new string(' ', 15), emulator.Display);
    }

    /// <summary>Display, ROM v2: while a key is held, the program darkens the display for 3 instructions, too short to be seen.</summary>
    [Fact]
    public void ShortDarkMomentIsNotShown()
    {
        var program = new OwnProgram().Add(ToggleDisplay);
        var loop = program.Here;
        program.Add(new int[10]).Add(DisplayOff, NoOperation, NoOperation, ToggleDisplay, GoToIfNoCarry(loop));
        var emulator = new Hp35Emulator(program.ToRom());

        for (var i = 0; i < 100; i++)
        {
            Advance(emulator, 1);
            Assert.Equal(" 0000000000  00", emulator.Display);
        }
    }

    /// <summary>Section Keys (L). The word at the address of the key code switches the display on; all others stop in the dark.</summary>
    [Theory]
    [InlineData(Hp35Key.Power, "06")]
    [InlineData(Hp35Key.CommonLogarithm, "04")]
    [InlineData(Hp35Key.NaturalLogarithm, "03")]
    [InlineData(Hp35Key.Exponential, "02")]
    [InlineData(Hp35Key.Clear, "00")]
    [InlineData(Hp35Key.SquareRoot, "56")]
    [InlineData(Hp35Key.Arc, "54")]
    [InlineData(Hp35Key.Sine, "53")]
    [InlineData(Hp35Key.Cosine, "52")]
    [InlineData(Hp35Key.Tangent, "50")]
    [InlineData(Hp35Key.Reciprocal, "16")]
    [InlineData(Hp35Key.ExchangeXY, "14")]
    [InlineData(Hp35Key.RollDown, "13")]
    [InlineData(Hp35Key.Store, "12")]
    [InlineData(Hp35Key.Recall, "10")]
    [InlineData(Hp35Key.Enter, "76")]
    [InlineData(Hp35Key.ChangeSign, "73")]
    [InlineData(Hp35Key.EnterExponent, "72")]
    [InlineData(Hp35Key.ClearX, "70")]
    [InlineData(Hp35Key.Subtract, "66")]
    [InlineData(Hp35Key.Digit7, "64")]
    [InlineData(Hp35Key.Digit8, "63")]
    [InlineData(Hp35Key.Digit9, "62")]
    [InlineData(Hp35Key.Add, "26")]
    [InlineData(Hp35Key.Digit4, "24")]
    [InlineData(Hp35Key.Digit5, "23")]
    [InlineData(Hp35Key.Digit6, "22")]
    [InlineData(Hp35Key.Multiply, "36")]
    [InlineData(Hp35Key.Digit1, "34")]
    [InlineData(Hp35Key.Digit2, "33")]
    [InlineData(Hp35Key.Digit3, "32")]
    [InlineData(Hp35Key.Divide, "46")]
    [InlineData(Hp35Key.Digit0, "44")]
    [InlineData(Hp35Key.DecimalPoint, "43")]
    [InlineData(Hp35Key.Pi, "42")]
    public void KeyHasItsCode(Hp35Key key, string octalCode)
    {
        // Bank 0 waits for the key; the key instruction is in bank 1, so all codes are free there.
        var program = new OwnProgram()
            .Add(GoToIfNoCarry(100))
            .At(0, 100).Add(TestStatus(0), GoToIfNoCarry(100), SelectBank(1))
            .At(1, 0);
        for (var address = 0; address < 100; address++)
        {
            program.Stop();
        }

        program.At(1, 103).Add(GoToKey).At(1, Convert.ToInt32(octalCode, 8)).Add(ToggleDisplay);
        var emulator = new Hp35Emulator(program.ToRom());
        emulator.Advance(Second);
        Assert.Equal("", emulator.Display.Trim());

        emulator.Press(key);
        emulator.Advance(Second);

        Assert.NotEqual("", emulator.Display.Trim());
    }

    /// <summary>REQ-08, section Keys: the program serves each key once.</summary>
    [Fact]
    public void HeldKeyCountsOnce()
    {
        var emulator = CreateRecorder();

        emulator.Press(Hp35Key.Digit1);
        emulator.Advance(2 * Second);
        Assert.Equal("0000000001", ReadMantissa(emulator));

        emulator.Release(Hp35Key.Digit1);
        emulator.Advance(Second);
        Assert.Equal("0000000001", ReadMantissa(emulator));

        emulator.Press(Hp35Key.Digit1);
        emulator.Advance(Second);
        Assert.Equal("0000000011", ReadMantissa(emulator));
    }

    /// <summary>REQ-09, own choice (decision of 2026-12-23): short and quick presses count, also during a calculation.</summary>
    [Fact]
    public void ShortPressesWaitInTheirOrder()
    {
        var emulator = CreateRecorder();
        foreach (var key in Keys.Parse("1 3 2 2 1"))
        {
            emulator.Press(key);
            emulator.Release(key);
        }

        // The program is busy with the key 3 now.
        emulator.Advance(Second / 4);
        Assert.Equal("0000000013", ReadMantissa(emulator));
        emulator.Press(Hp35Key.Digit3);
        emulator.Release(Hp35Key.Digit3);

        emulator.Advance(3 * Second);
        Assert.Equal("0000132213", ReadMantissa(emulator));
    }

    /// <summary>REQ-08, own choice: the device has one key code, so a second key waits until the first one is up.</summary>
    [Fact]
    public void SecondKeyWaitsForTheFirstOne()
    {
        var emulator = CreateRecorder();
        emulator.Press(Hp35Key.Digit1);
        emulator.Press(Hp35Key.Digit2);
        emulator.Advance(Second);
        Assert.Equal("0000000001", ReadMantissa(emulator));

        emulator.Release(Hp35Key.Digit1);
        emulator.Advance(Second);
        Assert.Equal("0000000012", ReadMantissa(emulator));
    }

    /// <summary>Own choice: a key can go up that was pressed before the switch was ON.</summary>
    [Fact]
    public void ReleaseWithoutAPressDoesNothing()
    {
        var emulator = CreateRecorder();

        emulator.Release(Hp35Key.Digit1);
        emulator.Advance(Second);

        Assert.Equal("0000000000", ReadMantissa(emulator));
    }

    /// <summary>INV-3: there is no global state, and without time nothing happens.</summary>
    [Fact]
    public void TwoEmulatorsAreIndependent()
    {
        var rom = CreateKeyRecorder().ToRom();
        var first = new Hp35Emulator(rom);
        var second = new Hp35Emulator(rom);
        first.Press(Hp35Key.Digit1);
        second.Press(Hp35Key.Digit2);

        first.Advance(Second);

        Assert.Equal("0000000001", ReadMantissa(first));
        Assert.Equal("", second.Display.Trim());
        second.Advance(Second);
        Assert.Equal("0000000002", ReadMantissa(second));
    }

    private static Hp35Emulator CreateRecorder() => new(CreateKeyRecorder().ToRom());

    private static void Advance(Hp35Emulator emulator, int instructions) =>
        emulator.Advance(instructions * Hp35Emulator.InstructionTime);

    private static string ReadMantissa(Hp35Emulator emulator) => emulator.Display[1..11];
}
