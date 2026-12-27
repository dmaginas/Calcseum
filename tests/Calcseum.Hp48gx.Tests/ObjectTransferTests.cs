using System.Text;

namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// Loads and saves objects with the ROM of revision K. The objects are typed into the calculator or written by the test
/// (INV-1). Sources: hp48gx-objects.md, sections 1 to 3 and 9; the keys from hp48gx-behaviour.md, section 1.
/// </summary>
public class ObjectTransferTests
{
    private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(25);

    // hp48gx-objects.md, 1.3, M.
    private const string Real42 = "33920 100 000000000524 0";
    private const string TwoTimes = "D9D20 E1632 ED2A2 EEDA1 93632 B2130";

    /// <summary>REQ-18, REQ-19: objects typed and saved by one calculator load into an empty one, equal nibble for nibble.</summary>
    [Fact]
    public void ObjectsGoFromOneCalculatorToAnother()
    {
        var source = OriginalProgram.StartWithEmptyStack();
        var files = new List<byte[]>();
        foreach (var keys in new[]
        {
            "42.5 ENTER",
            "RS(−) α α H I ENTER",
            "LS(−) 2 × ENTER",
            "LS(+) 1 SPC RS(−) α A ENTER",
            "' α D ENTER α α C R D I R ENTER α α D ENTER 7 SPC ' α X STO α α U P D I R ENTER ' α D ENTER α α R C L ENTER",
        })
        {
            source.Press(keys);
            files.Add(Save(source));
        }

        // hp48gx-objects.md, 1.2, 1.3, and 1.5 (M): the layouts that revision K makes.
        Assert.Equal(ObjectFile.Write('K', ObjectFileTests.Parse(Real42)), files[0]);
        Assert.Equal(ObjectFile.Write('K', ObjectFileTests.Parse(TwoTimes)), files[2]);
        Assert.Equal(ObjectFile.Write('K', ObjectFileTests.Parse("69A20 FF7 A0000 00000 10 85 10 33920 000 000000000007 0")), files[4]);

        var target = OriginalProgram.StartWithEmptyStack();
        foreach (var file in files)
        {
            Run(target, target.Emulator.LoadObject(file));
            Assert.Equal(file, Save(target));
        }

        Assert.Equal(5, Depth(target));

        // MEM collects the garbage (3.3), and the objects stay.
        target.Press("α α M E M ENTER ←");
        Assert.Equal(5, Depth(target));
        Assert.Equal(files[4], Save(target));
    }

    /// <summary>REQ-18: a saved program, loaded again, still runs: 5 and EVAL give 10; then MEM collects garbage (3.3, 3.7).</summary>
    [Fact]
    public void ALoadedProgramRuns()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        Run(program, program.Emulator.LoadObject(ObjectFile.Write('K', ObjectFileTests.Parse(TwoTimes))));
        Assert.Equal("1: « 2 * »", program.Read().Lines[^1].Text);

        program.Press("5 ENTER ▶ EVAL");
        Assert.Equal("1: 10", program.Read().Lines[^1].Text);

        program.Press("α α M E M ENTER");
        Assert.Equal(2, Depth(program));
        Assert.Equal(ObjectFile.Real, Prologue(program, 1));
    }

    /// <summary>REQ-18: text is parsed, not evaluated, by palparse (2.4), with the header applied (2.1 to 2.3).</summary>
    [Fact]
    public void TextFilesGiveTheirParsedObject()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("LS(−) 2 × ENTER");
        var typedProgram = Save(program);
        program.Press("' α P STO LS(+) 1 SPC RS(−) α A ENTER");
        var typedList = Save(program);
        program.Press("ON");
        Clear(program);

        // One program: the program itself, not the wrapper of palparse (Design Notes).
        Run(program, LoadText(program, "%%HP: T(3)A(D)F(.);\r\n« 2 * »"));
        Assert.Equal(typedProgram, Save(program));
        Assert.Equal("1: « 2 * »", program.Read().Lines[^1].Text);

        // Several objects: one program-like secondary, not evaluated (2.4).
        Run(program, LoadText(program, "%%HP: T(3);\r\n1 2 +"));
        Assert.Equal(2, Depth(program));
        Assert.Equal(ObjectFile.Program, Prologue(program, 1));
        Assert.Equal("1: 1 2 +", program.Read().Lines[^1].Text);

        Run(program, LoadText(program, "%%HP: T(3);\r\n{ 1 \"A\" }"));
        Assert.Equal(typedList, Save(program));

        // The name of a stored program stays a name; the program does not run.
        Run(program, LoadText(program, "%%HP: T(3);\r\nP"));
        Assert.Equal(4, Depth(program));
        Assert.Equal(ObjectFile.GlobalName, Prologue(program, 1));

        // Trigraphs of mode 3 (2.3).
        Run(program, LoadText(program, "%%HP: T(3);\r\n\\<< 2 * \\>>"));
        Assert.Equal(typedProgram, Save(program));

        // F(,) on a calculator with the dot: 3,5 is 3.5 (2.1).
        Run(program, LoadText(program, "%%HP: T(3)F(,);\r\n3,5"));
        Assert.Equal(ObjectFile.Write('K', ObjectFileTests.Parse("33920 000 000000000053 0")), Save(program));
    }

    /// <summary>
    /// REQ-18: a pending alpha or left shift is the stack state (3.8), but would change EVAL; the engine presses ON first
    /// (4), so the text still gives its parsed object, not evaluated (2.4).
    /// </summary>
    [Fact]
    public void APendingShiftOrAlphaDoesNotChangeTheParse()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("LS(−) 2 × ENTER");
        var typedProgram = Save(program);
        Clear(program);

        program.Press("α");
        Run(program, LoadText(program, "%%HP: T(3);\r\n« 2 * »"));
        Assert.Equal(1, Depth(program));
        Assert.Equal(typedProgram, Save(program));

        program.Press("LS");
        Run(program, LoadText(program, "%%HP: T(3);\r\n1 2 +"));
        Assert.Equal(2, Depth(program));
        Assert.Equal(ObjectFile.Program, Prologue(program, 1));
        Assert.Equal("1: 1 2 +", program.Read().Lines[^1].Text);
    }

    /// <summary>hp48gx-objects.md, 3.1 (M): with flag −51 set, the calculator's mark is the comma, and F(.) is swapped.</summary>
    [Fact]
    public void TheFractionMarkOfTheCalculatorIsFlag51()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("51 +/- SPC α α S F ENTER");

        Run(program, LoadText(program, "%%HP: T(3)F(.);\r\n3.5"));
        Assert.Equal(ObjectFile.Write('K', ObjectFileTests.Parse("33920 000 000000000053 0")), Save(program));

        Run(program, LoadText(program, "%%HP: T(3);\r\n2,5"));
        Assert.Equal(ObjectFile.Write('K', ObjectFileTests.Parse("33920 000 000000000052 0")), Save(program));
    }

    /// <summary>REQ-19: the header HPHP48-K and the object; the stack and the memory stay unchanged (1.1, 1.2).</summary>
    [Fact]
    public void ASaveChangesNothing()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("LS(−) 2 × ENTER");
        var before = Memory(program);

        var file = Save(program);

        Assert.Equal("HPHP48-K", Encoding.ASCII.GetString(file, 0, 8));
        Assert.Equal(ObjectFile.Write('K', ObjectFileTests.Parse(TwoTimes)), file);
        Assert.Equal(before, Memory(program));
    }

    /// <summary>REQ-20: a reason for each refused file, and the stack and the memory stay unchanged.</summary>
    [Fact]
    public void RefusedFilesChangeNothing()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("7 ENTER");
        var before = Memory(program);

        // hp48gx-objects.md, 1.1, 1.3, 2.4, 3.7 step 1, and 9.
        var tooLarge = new byte[5 + 5 + 260_000];
        Nibbles.WriteNumber(tooLarge.AsSpan(0, 5), ObjectFile.String);
        Nibbles.WriteNumber(tooLarge.AsSpan(5, 5), 5 + 260_000);
        foreach (var file in new[]
        {
            Encoding.ASCII.GetBytes("« 2 * »"),
            Encoding.ASCII.GetBytes("HPHP49-C"),
            ObjectFile.Write('K', ObjectFileTests.Parse(TwoTimes)[..20]),
            ObjectFile.Write('K', ObjectFileTests.Parse("12345 00000")),
            ObjectFile.Write('K', tooLarge),
            Encoding.ASCII.GetBytes("%%HP: T(3);\r\n  "),
        })
        {
            var transfer = program.Emulator.LoadObject(file);
            Run(program, transfer);
            Assert.NotNull(transfer.Reason);
            Assert.Equal(before, Memory(program));
        }

        Assert.Equal("1: 7", program.Read().Lines[^1].Text);
    }

    /// <summary>REQ-20: palparse refuses the text (2.4); the reason names the line and the column in the file (9).</summary>
    [Fact]
    public void InvalidTextNamesThePosition()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("7 ENTER");

        var first = Run(program, LoadText(program, "%%HP: T(3);\r\n{ 1 ]"));
        var second = Run(program, LoadText(program, "%%HP: T(3);\r\n1\r\n 2 }"));

        Assert.Contains("line 2, column 5", first.Reason);
        Assert.Contains("line 3, column 4", second.Reason);
        Assert.Equal(1, Depth(program));
        Assert.Equal("1: 7", program.Read().Lines[^1].Text);
    }

    /// <summary>REQ-20: an open command line, the calculator off, and other environments of 3.8 refuse; nothing changes.</summary>
    [Fact]
    public void NotNowGivesAReason()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        var file = ObjectFile.Write('K', ObjectFileTests.Parse(Real42));

        program.Press("1");
        Assert.Contains("command line", Run(program, program.Emulator.LoadObject(file)).Reason);
        Assert.Contains("command line", Run(program, program.Emulator.SaveObject()).Reason);
        program.Press("ON");

        program.Press("RS(ON)");
        Assert.Contains("off", Run(program, program.Emulator.LoadObject(file)).Reason);
        program.Press("ON");

        program.Press("RS(CST)");
        Assert.Contains("stack", Run(program, program.Emulator.LoadObject(file)).Reason);
        program.Press("ON");

        program.Press("RS(ENTER)");
        Assert.Contains("stack", Run(program, program.Emulator.LoadObject(file)).Reason);
        program.Press("ON");

        // 0 WAIT waits for a key in a program (3.8).
        program.Press("0 SPC α α W A I T");
        Tap(program, Hp48gxKey.Enter);
        program.Advance(TimeSpan.FromSeconds(1));
        Assert.Contains("stack", Run(program, program.Emulator.LoadObject(file), waitUntilIdle: false).Reason);
        Tap(program, Hp48gxKey.Digit1);
        program.Press("ON");

        // An empty stack has nothing to save (3.2).
        Clear(program);
        var save = Run(program, program.Emulator.SaveObject());
        Assert.Contains("empty", save.Reason);
        Assert.Null(save.File);
        Assert.Equal(0, Depth(program));
    }

    /// <summary>REQ-20: TRUE is a primitive code object of the ROM (1.3, M), and cannot be saved.</summary>
    [Fact]
    public void APrimitiveCannotBeSaved()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("7 ENTER");

        // Level 1 points to TRUE, as palparse leaves it (2.4); a stack level may point into the ROM (3.2).
        var level1 = Pointer(program, 0x806F8) - 0x80000;
        Nibbles.WriteNumber(program.Emulator.Machine.Ram.Slice(level1, 5), 0x03A81);
        var save = Run(program, program.Emulator.SaveObject());

        Assert.Contains("ROM", save.Reason);
        Assert.Null(save.File);
    }

    /// <summary>REQ-18: during 4 WAIT the program runs (3.6), so the load waits until the program waits for a key.</summary>
    [Fact]
    public void ALoadWaitsForARunningProgram()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("4 SPC α α W A I T");
        Tap(program, Hp48gxKey.Enter);

        var transfer = program.Emulator.LoadObject(ObjectFile.Write('K', ObjectFileTests.Parse(Real42)));
        var waited = TimeSpan.Zero;
        while (!transfer.IsDone)
        {
            Assert.True(waited < TimeSpan.FromSeconds(10));
            program.Advance(Step);
            waited += Step;
        }

        Assert.Null(transfer.Reason);
        Assert.True(waited >= TimeSpan.FromSeconds(3.5), $"Loaded after {waited}.");
        program.WaitUntilIdle();
        Assert.Equal("1: 42.5", program.Read().Lines[^1].Text);
    }

    /// <summary>REQ-18: a halted program allows a load at once, and CONT goes on (3.8, rule 4; decision of the story).</summary>
    [Fact]
    public void AHaltedProgramAllowsALoad()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("LS(−) 1 SPC α α H A L T SPC 2 ENTER EVAL");

        var transfer = program.Emulator.LoadObject(ObjectFile.Write('K', ObjectFileTests.Parse(Real42)));
        program.Advance(TimeSpan.FromMilliseconds(100));
        Assert.True(transfer.IsDone);
        Assert.Null(transfer.Reason);
        program.WaitUntilIdle();
        Assert.Equal("1: 42.5", program.Read().Lines[^1].Text);

        program.Press("LS(ON)");
        Assert.Equal(["3: 1", "2: 42.5", "1: 2"], program.Read().Lines.TakeLast(3).Select(line => line.Text));
    }

    /// <summary>REQ-18: while a key is held, the load waits; keys of the user during a text parse come after it.</summary>
    [Fact]
    public void ATransferWaitsForHeldKeys()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Emulator.Press(Hp48gxKey.Digit7);
        var transfer = program.Emulator.LoadObject(ObjectFile.Write('K', ObjectFileTests.Parse(Real42)));
        program.Advance(TimeSpan.FromSeconds(1));
        Assert.False(transfer.IsDone);

        program.Emulator.Release(Hp48gxKey.Digit7);
        program.Press("ON");
        Run(program, transfer);
        Assert.Null(transfer.Reason);

        var text = LoadText(program, "%%HP: T(3);\r\n« 2 * »");
        program.Advance(TimeSpan.FromMilliseconds(5));
        Tap(program, Hp48gxKey.Digit3);
        Tap(program, Hp48gxKey.Enter);
        Run(program, text);
        program.WaitUntilIdle();

        Assert.Null(text.Reason);
        Assert.Equal(["3: 42.5", "2: « 2 * »", "1: 3"], program.Read().Lines.TakeLast(3).Select(line => line.Text));
    }

    /// <summary>REQ-20: a cancel during a text parse finishes the parse and leaves the stack as before (AC of the plan).</summary>
    [Fact]
    public void ACancelDuringAParseLeavesTheStack()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("7 ENTER");

        var transfer = LoadText(program, "%%HP: T(3);\r\n« 2 * »");
        while (!transfer.IsDone && Depth(program) == 1)
        {
            program.Advance(TimeSpan.FromMilliseconds(1));
        }

        program.Emulator.CancelTransfer();
        Run(program, transfer);

        Assert.Contains("cancelled", transfer.Reason);
        Assert.Equal(1, Depth(program));
        Assert.Equal("1: 7", program.Read().Lines[^1].Text);
    }

    private static Hp48gxTransfer LoadText(OriginalProgram program, string text) =>
        program.Emulator.LoadObject(Encoding.Latin1.GetBytes(text));

    private static byte[] Save(OriginalProgram program)
    {
        var transfer = Run(program, program.Emulator.SaveObject());
        Assert.True(transfer.File is not null, transfer.Reason);
        return transfer.File;
    }

    private static Hp48gxTransfer Run(OriginalProgram program, Hp48gxTransfer transfer, bool waitUntilIdle = true)
    {
        for (var time = TimeSpan.Zero; !transfer.IsDone; time += Step)
        {
            Assert.True(time < TimeSpan.FromSeconds(30), "The transfer did not end.");
            program.Advance(Step);
        }

        if (waitUntilIdle)
        {
            program.WaitUntilIdle();
        }

        return transfer;
    }

    private static void Tap(OriginalProgram program, Hp48gxKey key)
    {
        program.Emulator.Press(key);
        program.Advance(TimeSpan.FromMilliseconds(50));
        program.Emulator.Release(key);
        program.Advance(TimeSpan.FromMilliseconds(100));
    }

    private static void Clear(OriginalProgram program) => program.Press("α α C L E A R ENTER");

    private static int Pointer(OriginalProgram program, int address) =>
        (int)Nibbles.ReadNumber(program.Emulator.Machine.Ram.Slice(address - 0x80000, 5));

    /// <summary>hp48gx-objects.md, 3.2.</summary>
    private static int Depth(OriginalProgram program) => ((Pointer(program, 0x806FD) - Pointer(program, 0x806F8)) / 5) - 1;

    private static int Prologue(OriginalProgram program, int level)
    {
        var address = Pointer(program, Pointer(program, 0x806F8) + (5 * (level - 1)));
        return (int)Enumerable.Range(0, 5).Sum(i => (long)program.Emulator.Machine.Fetch(address + i) << (4 * i));
    }

    /// <summary>
    /// The pointers of 3.1, the temporary objects with the return stack, and the stack with everything above it
    /// (hp48gx-objects.md, 3.1). The free memory between them and the reserved RAM below are left out.
    /// </summary>
    private static string[] Memory(OriginalProgram program)
    {
        var ram = program.Emulator.Machine.Ram.ToArray();
        string Part(int from, int to) => Convert.ToHexString(ram, from - 0x80000, to - from);
        return
        [
            Part(0x806E9, 0x80702),
            Part(Pointer(program, 0x806E9), Pointer(program, 0x806F3)),
            Part(Pointer(program, 0x806F8), 0xC0000),
            Part(0x807ED, 0x807F2),
        ];
    }
}
