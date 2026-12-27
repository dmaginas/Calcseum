namespace Calcseum.Hp48gx;

/// <summary>
/// Puts an object on level 1 of the stack, or reads it from there, by the RAM of revision K (hp48gx-objects.md, 3.7 and
/// 3.8). It waits until the program waits for a key at the stack; text goes through the parser of the ROM.
/// </summary>
internal sealed class ObjectTransfer(Hp48gxMachine machine, KeyQueue keys, char revision)
{
    // Pointers in the RAM (hp48gx-objects.md, 3.1).
    private const int TempTop = 0x806EE, ReturnTop = 0x806F3, StackTop = 0x806F8, StackBottom = 0x806FD,
        FreeMemory = 0x807ED;

    /// <summary>System flag −51, the fraction mark: bit 2 of this nibble, set for a comma (hp48gx-objects.md, 3.1).</summary>
    private const int FractionMarkFlag = 0x8084F, FractionMarkBit = 0x4;

    /// <summary>The nibbles that are set while a command line is open (hp48gx-objects.md, 3.8, rule 3).</summary>
    private const int CommandLine1 = 0x80805, CommandLine2 = 0x8080A;

    private const int RamStart = 0x80000;

    /// <summary>The awake state of the key wait (hp48gx-objects.md, 3.6).</summary>
    private const int AwakeOut = 0x1FF;

    private const int Palparse = 0x238A4, True = 0x03A81, False = 0x03AC0, ProgramStart = 0x2349C;

    /// <summary>2 s: after this time at the key wait with the helper still on level 1, EVAL has failed.</summary>
    private const long LongestEval = 2 * Hp48gxMachine.UnitsPerSecond;

    /// <summary>A margin for one stack level and 5 nibbles (hp48gx-objects.md, 3.7, step 1).</summary>
    private const int Margin = 10;

    /// <summary>The top six entries of the RPL return stack at the key wait of the stack (hp48gx-objects.md, 3.8, rule 2).</summary>
    private static readonly int[] StackWait = [0x385B6, 0x385CA, 0x4204B, 0x420AF, 0x42190, 0x421C2];

    /// <summary>The secondary that runs palparse: <c>:: palparse ;</c> (hp48gx-objects.md, 2.4).</summary>
    private static readonly byte[] Helper = ToNibbles(ObjectFile.Program, Palparse, ObjectFile.Semi);

    private Hp48gxTransfer? _current;
    private Work? _work;
    private LoadedFile? _loaded;

    /// <summary>The text parse that has started: the depth before it and the text.</summary>
    private Parse? _parse;

    /// <summary>The user keys wait until the keys of the engine are done.</summary>
    private bool _isReleasingKeys;

    /// <summary>ON was pressed before a text parse, so that no shift or alpha waits when EVAL comes.</summary>
    private bool _hasPressedOnFirst;

    private enum Work
    {
        Load,
        Save,
    }

    private enum State
    {
        Wait,
        Ready,
        Off,
        OtherEnvironment,
        CommandLine,
    }

    public Hp48gxTransfer Load(byte[] file)
    {
        if (Refuse() is { } refused)
        {
            return refused;
        }

        var loaded = ObjectFile.Read(file);
        if (loaded.Reason is { } reason)
        {
            return Hp48gxTransfer.Refused(reason);
        }

        if (loaded.Text is { IsEmpty: true })
        {
            return Hp48gxTransfer.Refused("The text in the file holds no object.");
        }

        _work = Work.Load;
        _loaded = loaded;
        return _current = new Hp48gxTransfer();
    }

    public Hp48gxTransfer Save()
    {
        if (Refuse() is { } refused)
        {
            return refused;
        }

        _work = Work.Save;
        return _current = new Hp48gxTransfer();
    }

    /// <summary>Ends a transfer that waits with a reason. A started text parse is finished first.</summary>
    public void Cancel()
    {
        if (_parse is { } parse)
        {
            parse.IsCancelled = true;
        }
        else if (_current is not null)
        {
            Finish(reason: "The transfer was cancelled.");
        }
    }

    /// <summary>Goes on with the transfer, if the program allows it now. It runs before each step.</summary>
    public void Update()
    {
        if (_isReleasingKeys && !keys.HasOwnKeys)
        {
            _isReleasingKeys = false;
            keys.IsHoldingUserKeys = false;
        }

        if (_current is null)
        {
            return;
        }

        var state = FindState();
        if (_parse is { } parse)
        {
            // EVAL has not run while the helper is still on level 1; this cannot last long.
            if (state != State.Wait
                && (parse.IsRecovering || Depth != parse.Depth + 2 || Level(1) != parse.Helper || machine.Time >= parse.Start + LongestEval))
            {
                EndParse(parse, state);
            }

            return;
        }

        switch (state)
        {
            case State.Wait:
                return;
            case State.Off:
                Finish(reason: "The calculator is off. Switch it on with ON first.");
                return;
            case State.OtherEnvironment:
                Finish(reason: "The calculator does not show the stack, for example because an input form or a program waits for a key. Leave it with ON first.");
                return;
            case State.CommandLine:
                Finish(reason: "A command line is open. Enter it or cancel it with ON first.");
                return;
        }

        if (_work == Work.Save)
        {
            SaveLevel1();
        }
        else if (_loaded!.Nibbles is { } nibbles)
        {
            if (Push(nibbles) is { } reason)
            {
                Finish(reason: reason);
            }
            else
            {
                PressOn();
                Finish();
            }
        }
        else if (!_hasPressedOnFirst)
        {
            // A pending shift or alpha (3.8 counts them as the stack) would change EVAL; ON clears them (4).
            _hasPressedOnFirst = true;
            _isReleasingKeys = false;
            keys.IsHoldingUserKeys = true;
            keys.Tap(Hp48gxKey.On);
        }
        else
        {
            StartParse(_loaded.Text!);
        }
    }

    private Hp48gxTransfer? Refuse()
    {
        if (revision != 'K')
        {
            return Hp48gxTransfer.Refused($"Objects can be loaded and saved only with revision K of the ROM; this one is revision {revision}.");
        }

        return _current is not null ? Hp48gxTransfer.Refused("Another load or save waits.") : null;
    }

    private void SaveLevel1()
    {
        if (Depth == 0)
        {
            Finish(reason: "The stack is empty, so there is nothing to save.");
            return;
        }

        var address = Level(1);
        if (ObjectFile.IsPrimitive(machine.Fetch, address))
        {
            Finish(reason: "The object on level 1 is a part of the ROM that cannot be saved.");
            return;
        }

        if (ObjectFile.Size(machine.Fetch, address, 1 << 20, isFromFile: false) is not { } size)
        {
            Finish(reason: "The object on level 1 has an unknown size, so it cannot be saved.");
            return;
        }

        var nibbles = new byte[size];
        for (var i = 0; i < size; i++)
        {
            nibbles[i] = (byte)machine.Fetch(address + i);
        }

        Finish(file: ObjectFile.Write(revision, nibbles));
    }

    private void StartParse(TextFile text)
    {
        var characters = text.ForCalculator(IsCommaMark ? ',' : '.');
        var depth = Depth;
        var length = 5 + (2 * characters.Length);
        var textObject = new byte[5 + length];
        Nibbles.WriteNumber(textObject.AsSpan(0, 5), ObjectFile.String);
        Nibbles.WriteNumber(textObject.AsSpan(5, 5), length);
        for (var i = 0; i < characters.Length; i++)
        {
            textObject[10 + (2 * i)] = (byte)(characters[i] & 0xF);
            textObject[11 + (2 * i)] = (byte)(characters[i] >> 4);
        }

        // Two entries, two stack levels, and the margin.
        if (!HasRoomFor(textObject.Length + 6 + Helper.Length + 6 + 10 + Margin))
        {
            Finish(reason: InsufficientMemory);
            return;
        }

        if ((Push(textObject) ?? Push(Helper)) is { } reason)
        {
            if (Depth > depth)
            {
                Drop(Depth - depth);
            }

            Finish(reason: reason);
            return;
        }

        _hasPressedOnFirst = false;
        _parse = new Parse(depth, text, Level(1), machine.Time);
        _isReleasingKeys = false;
        keys.IsHoldingUserKeys = true;
        keys.Tap(Hp48gxKey.Eval);
    }

    /// <summary>The program waits for a key again after EVAL: it takes the result of palparse from the stack.</summary>
    private void EndParse(Parse parse, State state)
    {
        if (state != State.Ready)
        {
            if (!parse.IsRecovering)
            {
                // Not at the key wait of the stack, for example after an error of the ROM: ON leads back to it.
                parse.IsRecovering = true;
                keys.Tap(Hp48gxKey.On);
                return;
            }

            // Still not at the stack: the stack cannot be put back safely, so it stays as it is.
            _parse = null;
            Finish(reason: "The calculator could not read the text.");
            return;
        }

        _parse = null;
        var reason = parse.IsCancelled ? "The transfer was cancelled."
            : parse.IsRecovering ? "The calculator could not read the text." : null;
        var depth = Depth;
        if (reason is null && depth == parse.Depth + 2 && Level(1) == True)
        {
            Drop(1);
            reason = Unwrap(parse.Depth);
        }
        else if (reason is null && depth == parse.Depth + 4 && Level(1) == False)
        {
            var (line, column) = parse.Text.Position(ErrorIndex());
            reason = $"The text is not valid at line {line}, column {column}.";
        }
        else
        {
            reason ??= "The calculator could not read the text.";
        }

        if (reason is not null && Depth > parse.Depth)
        {
            Drop(Depth - parse.Depth);
        }

        PressOn();
        Finish(reason: reason);
    }

    /// <summary>
    /// The parsed object is on level 1. A single program comes as <c>:: 2349C program ;</c>; it is replaced by a copy of
    /// the program, and an empty secondary is refused (Design Notes of the story).
    /// </summary>
    private string? Unwrap(int oldDepth)
    {
        var address = Level(1);
        if (Read(address, 5) != ObjectFile.Program)
        {
            return null;
        }

        if (Read(address + 5, 5) == ObjectFile.Semi)
        {
            return "The text in the file holds no object.";
        }

        if (Read(address + 5, 5) != ProgramStart || Read(address + 10, 5) != ObjectFile.Program
            || ObjectFile.Size(machine.Fetch, address + 10, 1 << 20, isFromFile: false) is not { } size
            || Read(address + 10 + size, 5) != ObjectFile.Semi)
        {
            return null;
        }

        var program = new byte[size];
        for (var i = 0; i < size; i++)
        {
            program[i] = (byte)machine.Fetch(address + 10 + i);
        }

        Drop(Depth - oldDepth);
        return Push(program);
    }

    /// <summary>The index in the text of the token that palparse refused: the position on level 3 is behind it.</summary>
    private int ErrorIndex()
    {
        var position = Read(Level(3) + 5, 5);
        var token = Level(2);
        var tokenLength = Read(token, 5) == ObjectFile.String ? (Read(token + 5, 5) - 5) / 2 : 0;
        var index = position - 1 - tokenLength;
        return index >= 0 ? index : Math.Max(0, position - 1);
    }

    private const string InsufficientMemory =
        "The object does not fit into the free memory of the calculator (Insufficient Memory). Run MEM or delete objects, then try again.";

    /// <summary>Puts an object on level 1 (hp48gx-objects.md, 3.7). The result is the reason if it does not fit.</summary>
    private string? Push(byte[] nibbles)
    {
        var entry = nibbles.Length + 6;
        if (!HasRoomFor(entry + Margin))
        {
            return InsufficientMemory;
        }

        var tempTop = Pointer(TempTop);
        var returnTop = Pointer(ReturnTop);
        var ram = machine.Ram;
        ram[(tempTop - RamStart)..(returnTop - RamStart)].CopyTo(ram[(tempTop - RamStart + entry)..]);
        ram[tempTop - RamStart] = 0;
        nibbles.CopyTo(ram[(tempTop + 1 - RamStart)..]);
        Nibbles.WriteNumber(ram.Slice(tempTop + 1 + nibbles.Length - RamStart, 5), entry);
        SetPointer(TempTop, tempTop + entry);
        SetPointer(ReturnTop, returnTop + entry);
        var stackTop = Pointer(StackTop) - 5;
        SetPointer(StackTop, stackTop);
        SetPointer(stackTop, tempTop + 1);
        UpdateRegisters();
        return null;
    }

    private void Drop(int levels)
    {
        SetPointer(StackTop, Pointer(StackTop) + (5 * levels));
        UpdateRegisters();
    }

    /// <summary>AVMEM in 5-nibble units, and B(A) and D(A) as the program keeps them (hp48gx-objects.md, 3.6 and 3.7).</summary>
    private void UpdateRegisters()
    {
        var returnTop = Pointer(ReturnTop);
        var free = (Pointer(StackTop) - returnTop) / 5;
        SetPointer(FreeMemory, free);
        var processor = machine.Processor;
        processor.B = (processor.B & ~0xFFFFFUL) | (uint)returnTop;
        processor.D = (processor.D & ~0xFFFFFUL) | (uint)free;
    }

    private bool HasRoomFor(int nibbles) => Pointer(StackTop) - Pointer(ReturnTop) >= nibbles;

    private void PressOn()
    {
        keys.IsHoldingUserKeys = true;
        keys.Tap(Hp48gxKey.On);
        _isReleasingKeys = true;
    }

    private void Finish(string? reason = null, byte[]? file = null)
    {
        var transfer = _current!;
        _current = null;
        _hasPressedOnFirst = false;
        if (keys.IsHoldingUserKeys)
        {
            _isReleasingKeys = true;
        }

        _loaded = null;
        _work = null;
        transfer.Complete(reason, file);
    }

    private State FindState()
    {
        var processor = machine.Processor;
        if (machine.IsSwitchedOff)
        {
            return State.Off;
        }

        // While the engine holds the keys of the user back, only its own keys must be done.
        var areKeysDone = keys.IsHoldingUserKeys ? keys.AreOwnKeysDone : keys.IsIdle;
        if (processor is not { IsAsleep: true, IsInInterrupt: false, Out: AwakeOut, AreKeyInterruptsOn: true } || !areKeysDone)
        {
            return State.Wait;
        }

        var returnTop = Pointer(ReturnTop);
        if (returnTop - (5 * StackWait.Length) < Pointer(TempTop))
        {
            return State.OtherEnvironment;
        }

        for (var i = 0; i < StackWait.Length; i++)
        {
            if (Read(returnTop - (5 * (StackWait.Length - i)), 5) != StackWait[i])
            {
                return State.OtherEnvironment;
            }
        }

        return (Read(CommandLine1, 1) & 0x2) != 0 || (Read(CommandLine2, 1) & 0x1) != 0 ? State.CommandLine : State.Ready;
    }

    private bool IsCommaMark => (Read(FractionMarkFlag, 1) & FractionMarkBit) != 0;

    /// <summary>The depth of the stack (hp48gx-objects.md, 3.2).</summary>
    private int Depth => ((Pointer(StackBottom) - Pointer(StackTop)) / 5) - 1;

    /// <summary>The address of the object on this level.</summary>
    private int Level(int level) => Pointer(Pointer(StackTop) + (5 * (level - 1)));

    private int Pointer(int address) => Read(address, 5);

    private int Read(int address, int nibbles) => ObjectFile.ReadNumber(machine.Fetch, address, nibbles);

    private void SetPointer(int address, int value) => Nibbles.WriteNumber(machine.Ram.Slice(address - RamStart, 5), value);

    private static byte[] ToNibbles(params int[] numbers)
    {
        var nibbles = new byte[5 * numbers.Length];
        for (var i = 0; i < numbers.Length; i++)
        {
            Nibbles.WriteNumber(nibbles.AsSpan(5 * i, 5), numbers[i]);
        }

        return nibbles;
    }

    private sealed class Parse(int depth, TextFile text, int helper, long start)
    {
        public long Start { get; } = start;

        public int Depth { get; } = depth;

        public TextFile Text { get; } = text;

        /// <summary>The address of the helper secondary: while it is on level 1, EVAL has not run.</summary>
        public int Helper { get; } = helper;

        public bool IsCancelled { get; set; }

        /// <summary>The program did not come back to the stack, and ON was pressed to lead it there.</summary>
        public bool IsRecovering { get; set; }
    }
}

/// <summary>A load or a save of an object. It is done when the program allowed it, or at once if it is refused.</summary>
public sealed class Hp48gxTransfer
{
    internal Hp48gxTransfer()
    {
    }

    public bool IsDone { get; private set; }

    /// <summary>Why the transfer was refused, or null if it worked.</summary>
    public string? Reason { get; private set; }

    /// <summary>The bytes of the file of a save that worked.</summary>
    public byte[]? File { get; private set; }

    internal static Hp48gxTransfer Refused(string reason)
    {
        var transfer = new Hp48gxTransfer();
        transfer.Complete(reason, null);
        return transfer;
    }

    internal void Complete(string? reason, byte[]? file)
    {
        (IsDone, Reason, File) = (true, reason, file);
    }
}
