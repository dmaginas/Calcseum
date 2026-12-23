using Calcseum.Hp35.Emulator;

namespace Calcseum.Hp35.Tests;

/// <summary>A program of our own for the processor of the HP-35. The words are from hp35-processor.md, Instructions.</summary>
internal sealed class OwnProgram
{
    // Fields. The last three codes of the document: X, MS, and XS.
    public const int P = 0b000, Mantissa = 0b001, X = 0b010, W = 0b011, WP = 0b100, MS = 0b101, XS = 0b110, S = 0b111;

    // Arithmetic operations.
    public const int ClearC = 0b00110, CopyAToB = 0b01001, CopyCToA = 0b01100, IncreaseC = 0b01111,
        ExchangeBAndC = 0b10001, CompareA = 0b10011, ShiftALeft = 0b01000, IncreaseA = 0b11111, DecreaseC = 0b01011;

    // Instructions without a parameter.
    public const int NoOperation = 0, ClearStatus = 0b0000_11_0100, DecreasePointer = 0b01_1100, IncreasePointer = 0b11_1100,
        ToggleDisplay = 0b10_1000, ExchangeCAndM = 0b0010_10_1000, StackUp = 0b0100_10_1000, StackDown = 0b0110_10_1000,
        DisplayOff = 0b1000_10_1000, CopyMToC = 0b1010_10_1000, RotateDown = 0b1100_10_1000, ClearRegisters = 0b1110_10_1000,
        Return = 0b01_10000, GoToKey = 0b1_10_10000;

    private readonly int[] _words = new int[Hp35Rom.Size];
    private int _next;

    /// <summary>The address in the bank where the next word goes.</summary>
    public int Here => _next % Hp35Rom.BankSize;

    public static int Call(int address) => address << 2 | 0b01;

    public static int GoToIfNoCarry(int address) => address << 2 | 0b11;

    public static int Calculate(int operation, int field) => operation << 5 | field << 2 | 0b10;

    public static int SetStatus(int bit) => bit << 6 | 0b00_0100;

    public static int TestStatus(int bit) => bit << 6 | 0b01_0100;

    public static int ResetStatus(int bit) => bit << 6 | 0b10_0100;

    public static int SetPointer(int digit) => digit << 6 | 0b00_1100;

    public static int TestPointer(int digit) => digit << 6 | 0b10_1100;

    public static int LoadDigit(int digit) => digit << 6 | 0b01_1000;

    public static int SelectBank(int bank) => bank << 7 | 0b1_0000;

    public OwnProgram At(int bank, int address)
    {
        _next = bank * Hp35Rom.BankSize + address;
        return this;
    }

    public OwnProgram Add(params int[] words)
    {
        words.CopyTo(_words, _next);
        _next += words.Length;
        return this;
    }

    /// <summary>Loads 14 digits, the sign of the mantissa first. The pointer stands at 15 then.</summary>
    public OwnProgram LoadC(string digits) => Add([SetPointer(13), .. digits.Select(digit => LoadDigit(digit - '0'))]);

    /// <summary>Loads the three registers of the arithmetic operations.</summary>
    public OwnProgram Load(string a, string b, string c) =>
        LoadC(b).Add(Calculate(ExchangeBAndC, W)).LoadC(a).Add(Calculate(CopyCToA, W)).LoadC(c);

    /// <summary>Stays at this address.</summary>
    public OwnProgram Stop() => Add(GoToIfNoCarry(Here));

    public Hp35Rom ToRom() => new(_words);

    /// <summary>The lines of a ROM file (hp35-processor.md, ROM file).</summary>
    public string[] ToLines() =>
        [.. _words.Select((word, i) => $"{Convert.ToString(i, 8).PadLeft(4, '0')}:{Convert.ToString(word, 8).PadLeft(4, '0')}")];

    /// <summary>
    /// Writes the keys 1, 2, and 3 from the right into the ten digits of the display. After the key 3, the program
    /// is busy for about half a second. It serves a key once and waits until the key is up.
    /// </summary>
    public static OwnProgram CreateKeyRecorder()
    {
        const int waitForRelease = 101;
        const int waitForKey = 105;
        var program = new OwnProgram()
            .Add(GoToIfNoCarry(100))
            // The three keys have the octal codes 34, 33, and 32.
            .At(0, 26).Add(GoToIfNoCarry(130), GoToIfNoCarry(120), GoToIfNoCarry(110))
            .At(0, 100).Add(ToggleDisplay)
            .Add(ResetStatus(0), TestStatus(0), GoToIfNoCarry(waitForKey), GoToIfNoCarry(waitForRelease))
            .Add(TestStatus(0), GoToIfNoCarry(waitForKey), GoToKey);
        AddDigit(110, 1);
        AddDigit(120, 2);
        AddDigit(130, 3);
        program.Add(GoToIfNoCarry(140));

        // 1000 times two instructions, until the three digits of X in C are zero again.
        return program.At(0, 140).Add(Calculate(IncreaseC, X), GoToIfNoCarry(140), GoToIfNoCarry(waitForRelease));

        void AddDigit(int address, int digit)
        {
            program.At(0, address).Add(Calculate(ShiftALeft, Mantissa), SetPointer(3));
            for (var i = 0; i < digit; i++)
            {
                program.Add(Calculate(IncreaseA, P));
            }

            if (digit < 3)
            {
                program.Add(GoToIfNoCarry(waitForRelease));
            }
        }
    }

    /// <summary>
    /// Switches the display on and then counts every second instruction. It needs <paramref name="delay"/> more
    /// instructions before.
    /// </summary>
    public static OwnProgram CreateCounter(int delay = 0)
    {
        var program = new OwnProgram().Add(ToggleDisplay).Add(new int[delay]);
        var loop = program.Here;
        return program.Add(Calculate(IncreaseA, Mantissa), GoToIfNoCarry(loop));
    }
}
