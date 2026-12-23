using Calcseum.Hp35.Emulator;
using static Calcseum.Hp35.Tests.OwnProgram;

namespace Calcseum.Hp35.Tests;

/// <summary>
/// Small programs of our own for each instruction. The source of each test is a section of hp35-processor.md:
/// "P" is the patent, "L" is Jacques Laporte, "ROM v2" is a rule that the original program showed.
/// </summary>
public class Hp35ProcessorTests
{
    private const string Digits = "91234567890123";

    /// <summary>
    /// P 17, 20, Arithmetic operations. The registers A, B, and C before and after; the operation works on the field M,
    /// so the first and the last three digits stay. The results were calculated separately with whole numbers.
    /// </summary>
    [Theory]
    [InlineData("0 - B, compare", 0b00000, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000005693", true)]
    [InlineData("0 - B, compare", 0b00000, "70000000000471 80000000000582 60000000000693", "70000000000471 80000000000582 60000000000693", false)]
    [InlineData("0 to B", 0b00001, "71234567890471 80987654321582 66000000005693", "71234567890471 80000000000582 66000000005693", false)]
    [InlineData("A - C, compare", 0b00010, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000005693", true)]
    [InlineData("A - C, compare", 0b00010, "79999999999471 80000000001582 60000000001693", "79999999999471 80000000001582 60000000001693", false)]
    [InlineData("C - 1, compare", 0b00011, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000005693", false)]
    [InlineData("C - 1, compare", 0b00011, "70000000000471 80000000000582 60000000000693", "70000000000471 80000000000582 60000000000693", true)]
    [InlineData("B to C", 0b00100, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 60987654321693", false)]
    [InlineData("0 - C to C", 0b00101, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 63999999995693", true)]
    [InlineData("0 - C to C", 0b00101, "70000000000471 80000000000582 60000000000693", "70000000000471 80000000000582 60000000000693", false)]
    [InlineData("0 to C", 0b00110, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 60000000000693", false)]
    [InlineData("0 - C - 1 to C", 0b00111, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 63999999994693", true)]
    [InlineData("shift A left", 0b01000, "71234567890471 80987654321582 66000000005693", "72345678900471 80987654321582 66000000005693", false)]
    [InlineData("A to B", 0b01001, "71234567890471 80987654321582 66000000005693", "71234567890471 81234567890582 66000000005693", false)]
    [InlineData("A - C to C", 0b01010, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 65234567885693", true)]
    [InlineData("A - C to C", 0b01010, "79999999999471 80000000001582 60000000001693", "79999999999471 80000000001582 69999999998693", false)]
    [InlineData("C - 1 to C", 0b01011, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000004693", false)]
    [InlineData("C - 1 to C", 0b01011, "70000000000471 80000000000582 60000000000693", "70000000000471 80000000000582 69999999999693", true)]
    [InlineData("C to A", 0b01100, "71234567890471 80987654321582 66000000005693", "76000000005471 80987654321582 66000000005693", false)]
    [InlineData("0 - C, compare", 0b01101, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000005693", true)]
    [InlineData("0 - C, compare", 0b01101, "70000000000471 80000000000582 60000000000693", "70000000000471 80000000000582 60000000000693", false)]
    [InlineData("A + C to C", 0b01110, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 67234567895693", false)]
    [InlineData("A + C to C", 0b01110, "79999999999471 80000000001582 60000000001693", "79999999999471 80000000001582 60000000000693", true)]
    [InlineData("C + 1 to C", 0b01111, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000006693", false)]
    [InlineData("C + 1 to C", 0b01111, "70000000000471 80987654321582 69999999999693", "70000000000471 80987654321582 60000000000693", true)]
    [InlineData("A - B, compare", 0b10000, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000005693", false)]
    [InlineData("A - B, compare", 0b10000, "70000000000471 80987654321582 69999999999693", "70000000000471 80987654321582 69999999999693", true)]
    [InlineData("exchange B and C", 0b10001, "71234567890471 80987654321582 66000000005693", "71234567890471 86000000005582 60987654321693", false)]
    [InlineData("shift C right", 0b10010, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 60600000000693", false)]
    [InlineData("A - 1, compare", 0b10011, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 66000000005693", false)]
    [InlineData("A - 1, compare", 0b10011, "70000000000471 80000000000582 60000000000693", "70000000000471 80000000000582 60000000000693", true)]
    [InlineData("shift B right", 0b10100, "71234567890471 80987654321582 66000000005693", "71234567890471 80098765432582 66000000005693", false)]
    [InlineData("C + C to C", 0b10101, "71234567890471 80987654321582 66000000005693", "71234567890471 80987654321582 62000000010693", true)]
    [InlineData("C + C to C", 0b10101, "79999999999471 80000000001582 60000000001693", "79999999999471 80000000001582 60000000002693", false)]
    [InlineData("shift A right", 0b10110, "71234567890471 80987654321582 66000000005693", "70123456789471 80987654321582 66000000005693", false)]
    [InlineData("0 to A", 0b10111, "71234567890471 80987654321582 66000000005693", "70000000000471 80987654321582 66000000005693", false)]
    [InlineData("A - B to A", 0b11000, "71234567890471 80987654321582 66000000005693", "70246913569471 80987654321582 66000000005693", false)]
    [InlineData("A - B to A", 0b11000, "70000000000471 80987654321582 69999999999693", "79012345679471 80987654321582 69999999999693", true)]
    [InlineData("exchange A and B", 0b11001, "71234567890471 80987654321582 66000000005693", "70987654321471 81234567890582 66000000005693", false)]
    [InlineData("A - C to A", 0b11010, "71234567890471 80987654321582 66000000005693", "75234567885471 80987654321582 66000000005693", true)]
    [InlineData("A - C to A", 0b11010, "79999999999471 80000000001582 60000000001693", "79999999998471 80000000001582 60000000001693", false)]
    [InlineData("A - 1 to A", 0b11011, "71234567890471 80987654321582 66000000005693", "71234567889471 80987654321582 66000000005693", false)]
    [InlineData("A - 1 to A", 0b11011, "70000000000471 80000000000582 60000000000693", "79999999999471 80000000000582 60000000000693", true)]
    [InlineData("A + B to A", 0b11100, "71234567890471 80987654321582 66000000005693", "72222222211471 80987654321582 66000000005693", false)]
    [InlineData("A + B to A", 0b11100, "79999999999471 80000000001582 60000000001693", "70000000000471 80000000001582 60000000001693", true)]
    [InlineData("exchange A and C", 0b11101, "71234567890471 80987654321582 66000000005693", "76000000005471 80987654321582 61234567890693", false)]
    [InlineData("A + C to A", 0b11110, "71234567890471 80987654321582 66000000005693", "77234567895471 80987654321582 66000000005693", false)]
    [InlineData("A + C to A", 0b11110, "79999999999471 80000000001582 60000000001693", "70000000000471 80000000001582 60000000001693", true)]
    [InlineData("A + 1 to A", 0b11111, "71234567890471 80987654321582 66000000005693", "71234567891471 80987654321582 66000000005693", false)]
    [InlineData("A + 1 to A", 0b11111, "79999999999471 80000000001582 60000000001693", "70000000000471 80000000001582 60000000001693", true)]
    public void ArithmeticOperationWorksOnItsField(string name, int operation, string before, string after, bool carry)
    {
        var registers = before.Split(' ');
        var processor = Run(new OwnProgram()
            .Load(registers[0], registers[1], registers[2])
            .Add(Calculate(operation, Mantissa)));

        var actual = $"{Text(processor.A)} {Text(processor.B)} {Text(processor.C)}";
        Assert.True(after == actual, $"{name}: expected {after}, actual {actual}");
        Assert.Equal(carry, processor.Carry);
    }

    /// <summary>Section Fields: 0 to C clears the digits of the field. The pointer stands at 5.</summary>
    [Theory]
    [InlineData("L", P, "91234567090123")]
    [InlineData("L", Mantissa, "90000000000123")]
    [InlineData("ROM v2", X, "91234567890000")]
    [InlineData("L", W, "00000000000000")]
    [InlineData("L", WP, "91234567000000")]
    [InlineData("ROM v2", MS, "00000000000123")]
    [InlineData("ROM v2", XS, "91234567890023")]
    [InlineData("L", S, "01234567890123")]
    public void FieldHasItsDigits(string source, int field, string expected)
    {
        var processor = Run(new OwnProgram().LoadC(Digits).Add(SetPointer(5), Calculate(ClearC, field)));

        Assert.True(expected == Text(processor.C), $"{source}: {Text(processor.C)}");
    }

    /// <summary>P 17: the carry comes out of the highest digit of the field, not of the register.</summary>
    [Theory]
    [InlineData(X, "00000000000999", true)]
    [InlineData(X, "00000000000899", false)]
    [InlineData(XS, "00000000000900", true)]
    [InlineData(W, "00000000000999", false)]
    public void CarryComesOutOfTheField(int field, string c, bool carry) =>
        Assert.Equal(carry, Run(new OwnProgram().LoadC(c).Add(Calculate(IncreaseC, field))).Carry);

    /// <summary>Own choice: at 14 and 15 is no digit, so P is empty and WP is the whole register.</summary>
    [Theory]
    [InlineData(P, Digits)]
    [InlineData(WP, "00000000000000")]
    public void PointerCanStandAboveTheDigits(int field, string expected) =>
        Assert.Equal(expected, Text(Run(new OwnProgram().LoadC(Digits).Add(SetPointer(14), Calculate(ClearC, field))).C));

    /// <summary>P 18, 19: load a digit at the pointer, then pointer - 1.</summary>
    [Fact]
    public void LoadDigitMovesThePointer()
    {
        var processor = Run(new OwnProgram().Add(SetPointer(12), LoadDigit(4), LoadDigit(7)));

        Assert.Equal(("04700000000000", 10), (Text(processor.C), processor.Pointer));
    }

    /// <summary>ROM v2: the pointer counts from 0 down to 15, and a digit that is loaded there is lost.</summary>
    [Fact]
    public void PointerCountsFromZeroDownToFifteen()
    {
        var processor = Run(new OwnProgram().Add(SetPointer(0), LoadDigit(4), LoadDigit(7), LoadDigit(8), LoadDigit(9)));

        Assert.Equal(("90000000000004", 12), (Text(processor.C), processor.Pointer));
    }

    /// <summary>P 17 to 19, section Instructions.</summary>
    [Theory]
    [InlineData(7, new[] { 0b0111_00_1100 })]
    [InlineData(6, new[] { 0b0111_00_1100, DecreasePointer })]
    [InlineData(8, new[] { 0b0111_00_1100, IncreasePointer })]
    [InlineData(15, new[] { 0b0000_00_1100, DecreasePointer })] // ROM v2
    [InlineData(0, new[] { 0b1111_00_1100, IncreasePointer })] // Own choice, the reverse of the line before.
    public void PointerIsSetAndMoves(int expected, int[] words) =>
        Assert.Equal(expected, Run(new OwnProgram().Add(words)).Pointer);

    /// <summary>P 17 to 19.</summary>
    [Theory]
    [InlineData(6, false)]
    [InlineData(7, true)]
    [InlineData(8, false)]
    public void PointerIsCompared(int digit, bool carry) =>
        Assert.Equal(carry, Run(new OwnProgram().Add(SetPointer(7), TestPointer(digit))).Carry);

    /// <summary>P 17, 18.</summary>
    [Fact]
    public void StatusBitsAreSetAndReset()
    {
        var program = new OwnProgram();
        for (var bit = 0; bit < 12; bit++)
        {
            program.Add(SetStatus(bit));
        }

        Assert.All(Run(program).Status, Assert.True);
        Assert.Equal([7], Unset(Run(program.Add(ResetStatus(7)))));
        Assert.All(Run(program.Add(ClearStatus)).Status, Assert.False);

        static IEnumerable<int> Unset(Hp35Processor processor) =>
            Enumerable.Range(0, 12).Where(bit => !processor.Status[bit]);
    }

    /// <summary>P 17, 18. The question does not change the bit.</summary>
    [Fact]
    public void StatusBitGoesIntoTheCarry()
    {
        var set = Run(new OwnProgram().Add(SetStatus(11), TestStatus(11)));
        Assert.Equal((true, true), (set.Carry, set.Status[11]));

        Assert.False(Run(new OwnProgram().Add(SetStatus(11), TestStatus(10))).Carry);
    }

    /// <summary>P 18, REQ-01: the next instruction resets the carry, so only a jump directly after it stays away.</summary>
    [Fact]
    public void JumpNeedsAResetCarry()
    {
        var withCarry = new OwnProgram().Add(SetPointer(3), TestPointer(3), GoToIfNoCarry(200));
        Assert.Equal(3, Run(withCarry).Address);

        var withInstructionBetween = new OwnProgram()
            .Add(SetPointer(3), TestPointer(3), NoOperation, GoToIfNoCarry(200));
        Assert.Equal(200, Run(withInstructionBetween).Address);

        var secondJump = new OwnProgram().Add(SetPointer(3), TestPointer(3), GoToIfNoCarry(200), GoToIfNoCarry(201));
        Assert.Equal(201, Run(secondJump).Address);
    }

    /// <summary>P 18: every instruction resets the carry, except those that set it.</summary>
    [Theory]
    [InlineData(NoOperation)]
    [InlineData(0b0011_00_0100)] // Set status bit 3
    [InlineData(0b0011_10_0100)] // Reset status bit 3
    [InlineData(ClearStatus)]
    [InlineData(0b0011_00_1100)] // Pointer = 3
    [InlineData(DecreasePointer)]
    [InlineData(IncreasePointer)]
    [InlineData(0b0011_01_1000)] // Load 3
    [InlineData(ToggleDisplay)]
    [InlineData(DisplayOff)]
    [InlineData(ExchangeCAndM)]
    [InlineData(StackUp)]
    [InlineData(StackDown)]
    [InlineData(CopyMToC)]
    [InlineData(RotateDown)]
    [InlineData(ClearRegisters)]
    [InlineData(0b001_00_10000)] // Select bank 1
    [InlineData(Return)]
    [InlineData(GoToKey)]
    [InlineData(0b00001010_01)] // Call 10
    [InlineData(CopyAToB << 5 | W << 2 | 0b10)]
    [InlineData(ShiftALeft << 5 | W << 2 | 0b10)]
    public void OtherInstructionsResetTheCarry(int word)
    {
        var program = new OwnProgram().Add(SetPointer(3), TestPointer(3), word);

        Assert.True(Run(program, steps: 2).Carry);
        Assert.False(Run(program).Carry);
    }

    /// <summary>P 15, 16: the subroutine returns to the word after the call. A call does not ask for the carry.</summary>
    [Fact]
    public void SubroutineReturnsToTheNextWord()
    {
        var program = new OwnProgram()
            .Add(SetPointer(3), TestPointer(3), Call(100), SetStatus(5))
            .At(0, 100).Add(SetStatus(4), Return);

        var called = Run(program, steps: 3);
        Assert.Equal((100, 3), (called.Address, called.ReturnAddress));

        var returned = Run(program, steps: 6);
        Assert.Equal((4, true, true), (returned.Address, returned.Status[4], returned.Status[5]));
    }

    /// <summary>Section Instructions: the address goes on with the next word. Calls and jumps stay in the bank.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void SelectedBankGoesOnWithTheNextWord(int bank)
    {
        var program = new OwnProgram()
            .Add(NoOperation, SelectBank(bank))
            .At(bank, 2).Add(SetStatus(bank), Call(50), GoToIfNoCarry(60))
            .At(bank, 50).Add(Return)
            .At(bank, 60).Add(SetStatus(bank + 5), SelectBank(0))
            .At(0, 62).Add(SetStatus(9));

        var processor = Run(program, steps: 9);

        Assert.Equal((0, 63), (processor.Bank, processor.Address));
        Assert.Equal([bank, bank + 5, 9], Enumerable.Range(0, 12).Where(bit => processor.Status[bit]));
    }

    /// <summary>Own choice: a bank without a ROM contains only "no operation".</summary>
    [Fact]
    public void MissingBankDoesNothing()
    {
        var processor = Run(new OwnProgram().Add(SelectBank(7)), steps: 1000);

        Assert.Equal((7, false), (processor.Bank, processor.IsDisplayOn));
    }

    /// <summary>
    /// P 22, 26, section Instructions. The program loads 1 into C, 2 into D, 3 into E, 4 into F, 5 into M, 6 into A,
    /// and 7 into B, each at digit 0.
    /// </summary>
    [Theory]
    [InlineData(NoOperation, "6712345")]
    [InlineData(ExchangeCAndM, "6752341")]
    [InlineData(StackUp, "6711235")]
    [InlineData(StackDown, "2713445")]
    [InlineData(CopyMToC, "6752345")]
    [InlineData(RotateDown, "6723415")]
    [InlineData(ClearRegisters, "0000000")]
    public void RegistersMove(int word, string expected)
    {
        var program = new OwnProgram();
        foreach (var (digit, copy) in new[]
        {
            (7, Calculate(ExchangeBAndC, W)), (6, Calculate(CopyCToA, W)), (5, ExchangeCAndM),
            (4, StackUp), (3, StackUp), (2, StackUp), (1, NoOperation),
        })
        {
            program.Add(SetPointer(0), LoadDigit(digit), copy);
        }

        var processor = Run(program.Add(word));

        IReadOnlyList<int>[] registers =
            [processor.A, processor.B, processor.C, processor.D, processor.E, processor.F, processor.M];
        Assert.Equal(expected, string.Concat(registers.Select(register => register[0])));
    }

    /// <summary>Section Instructions: toggle and off.</summary>
    [Theory]
    [InlineData(new int[0], false)]
    [InlineData(new[] { ToggleDisplay }, true)]
    [InlineData(new[] { ToggleDisplay, ToggleDisplay }, false)]
    [InlineData(new[] { ToggleDisplay, DisplayOff }, false)]
    [InlineData(new[] { DisplayOff, DisplayOff }, false)]
    public void ProgramSwitchesTheDisplay(int[] words, bool isOn) =>
        Assert.Equal(isOn, Run(new OwnProgram().Add(words)).IsDisplayOn);

    /// <summary>P 21: S0 is set again with every instruction while the key is down. The code stays stored.</summary>
    [Fact]
    public void KeySetsItsStatusBitWhileItIsDown()
    {
        var processor = new Hp35Processor(
            new OwnProgram().Add(NoOperation, ResetStatus(0), NoOperation, TestStatus(0), ResetStatus(0), TestStatus(0), GoToKey).ToRom());
        processor.PressKey(33);

        processor.Step();
        Assert.True(processor.Status[0]);
        processor.Step();
        Assert.False(processor.Status[0]);
        processor.Step();
        Assert.True(processor.Status[0]);

        processor.ReleaseKey();
        Assert.Equal((KeyboardEvent.None, true), (processor.Step(), processor.Carry));
        processor.Step();
        Assert.Equal((KeyboardEvent.NoKeyFound, false), (processor.Step(), processor.Carry));
        Assert.Equal((KeyboardEvent.KeyFetched, 33), (processor.Step(), processor.Address));
    }

    /// <summary>Address 0 of bank 0: L, P 13. The rest: own choice, section Time and start.</summary>
    [Fact]
    public void EverythingStartsWithZero()
    {
        var processor = Run(new OwnProgram());

        Assert.Equal((0, 0, 0), (processor.Bank, processor.Address, processor.Pointer));
        Assert.Equal((false, false), (processor.Carry, processor.IsDisplayOn));
        Assert.All(processor.Status, Assert.False);
        Assert.All(
            [processor.A, processor.B, processor.C, processor.D, processor.E, processor.F, processor.M],
            register => Assert.Equal(new string('0', 14), Text(register)));
    }

    /// <summary>Executes the words that the program has added, or as many instructions as the test says.</summary>
    private static Hp35Processor Run(OwnProgram program, int? steps = null)
    {
        var processor = new Hp35Processor(program.ToRom());
        for (var i = steps ?? program.Here; i > 0; i--)
        {
            processor.Step();
        }

        return processor;
    }

    /// <summary>The highest digit first.</summary>
    private static string Text(IReadOnlyList<int> register) => string.Concat(register.Reverse());
}
