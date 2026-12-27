namespace Calcseum.Saturn;

/// <summary>
/// The Saturn processor, core 1LT8: each step executes one instruction. It has no clock; <see cref="Time"/> says how long
/// the instructions take. The README of the repository links the document with the instructions, their sources, and our own choices.
/// </summary>
public sealed partial class SaturnProcessor(ISaturnBus bus)
{
    private const int AddressMask = 0xF_FFFF;
    private const int InterruptAddress = 0x0000F;
    private const int ReturnLevels = 8;
    private const int ScratchRegisters = 5;

    private const int KeyLines = 0x01FF;
    private const int OnLine = 0x8000;

    private const int ModuleMissing = 1;
    private const int StickyBit = 2;
    private const int ServiceRequest = 4;
    private const int ModulePulled = 8;

    // Indexes of the working registers, as the codes of the instructions count them.
    private const int RegisterA = 0;
    private const int RegisterC = 2;

    private readonly ulong[] _working = new ulong[4];

    /// <summary>Whether a source that wakes by its level is active in this step.</summary>
    private bool _isWakeLevelActive;

    /// <summary>The program came to a code that no source describes. The argument is the address of the code.</summary>
    public event Action<int>? UndefinedCodeFound;

    public ulong A
    {
        get => _working[0];
        set => _working[0] = value;
    }

    public ulong B
    {
        get => _working[1];
        set => _working[1] = value;
    }

    public ulong C
    {
        get => _working[2];
        set => _working[2] = value;
    }

    public ulong D
    {
        get => _working[3];
        set => _working[3] = value;
    }

    /// <summary>The scratch registers R0 to R4.</summary>
    public ulong[] R
    {
        get;
        set => field = CheckLength(value, ScratchRegisters);
    } = new ulong[ScratchRegisters];

    public int D0
    {
        get;
        set => field = value & AddressMask;
    }

    public int D1
    {
        get;
        set => field = value & AddressMask;
    }

    /// <summary>The address of the next instruction.</summary>
    public int PC
    {
        get;
        set => field = value & AddressMask;
    }

    public int P
    {
        get;
        set => field = value & 0xF;
    }

    /// <summary>The 16 status bits of the program.</summary>
    public int ST
    {
        get;
        set => field = value & 0xFFFF;
    }

    /// <summary>The hardware status: bit 0 XM, 1 SB, 2 SR, 3 MP.</summary>
    public int HST
    {
        get;
        set => field = value & 0xF;
    }

    public bool Carry { get; set; }

    public bool IsDecimal { get; set; }

    public int Out
    {
        get;
        set => field = value & 0xFFF;
    }

    /// <summary>The 8 levels of the return stack. Level 0 is the newest.</summary>
    public int[] ReturnStack
    {
        get;
        set => field = CheckLength(value, ReturnLevels);
    } = new int[ReturnLevels];

    /// <summary>The sum of the times of all instructions, in quarter cycles.</summary>
    public long Time { get; set; }

    /// <summary>After SHUTDN, until a wake-up.</summary>
    public bool IsAsleep { get; set; }

    /// <summary>In the interrupt routine, until RTI. There is no further interrupt in it.</summary>
    public bool IsInInterrupt { get; set; }

    /// <summary>INTON and INTOFF. ON and the lines interrupt in any case.</summary>
    public bool AreKeyInterruptsOn { get; set; } = true;

    public KeyInterruptState KeyInterruptState { get; set; }

    /// <summary>NINTX in the last step. MP is set only when the line becomes active.</summary>
    public bool WasNintActive { get; set; }

    /// <summary>ON in the last step. ON wakes the processor only when it goes down.</summary>
    public bool WasOnActive { get; set; }

    /// <summary>The state after a hardware reset. The devices are reset too.</summary>
    public void Reset()
    {
        Array.Clear(_working);
        Array.Clear(R);
        Array.Clear(ReturnStack);
        D0 = 0;
        D1 = 0;
        PC = 0;
        P = 0;
        ST = 0;
        HST = 0;
        Carry = false;
        IsDecimal = false;
        Out = 0;
        Time = 0;
        IsAsleep = false;
        IsInInterrupt = false;
        AreKeyInterruptsOn = true;
        KeyInterruptState = KeyInterruptState.Waiting;
        WasNintActive = false;
        WasOnActive = false;
        bus.Reset();
    }

    /// <summary>Takes an interrupt that is due, or executes one instruction. Asleep without a wake-up, it does nothing.</summary>
    public void Step()
    {
        var lines = bus.Lines;
        var input = bus.ReadInput(Out);
        var isNintActive = (lines & SaturnLines.Nint) != 0;
        var isNint2Active = (lines & SaturnLines.Nint2) != 0;
        var isOnActive = (input & OnLine) != 0;
        var isKeyActive = (input & KeyLines) != 0;

        if (isNintActive && !WasNintActive)
        {
            HST |= ModulePulled;
        }

        var isOnPressed = isOnActive && !WasOnActive;
        WasNintActive = isNintActive;
        WasOnActive = isOnActive;
        FollowKeys(isOnActive || isKeyActive);

        _isWakeLevelActive = isKeyActive || isNint2Active || (lines & SaturnLines.Wake) != 0;
        if (IsAsleep)
        {
            if (!_isWakeLevelActive && !isOnPressed)
            {
                return;
            }

            IsAsleep = false;
        }

        var isKeyInterruptAllowed = isOnActive || AreKeyInterruptsOn;
        var isKeyInterruptDue = KeyInterruptState == KeyInterruptState.Requested && isKeyInterruptAllowed;
        if (!IsInInterrupt && (isNintActive || isNint2Active || isOnActive || isKeyInterruptDue))
        {
            // A request that is not allowed now stays, so that the interrupt of a device loses no key.
            if (isKeyInterruptDue)
            {
                KeyInterruptState = KeyInterruptState.Served;
            }

            IsInInterrupt = true;
            Push(PC);
            PC = InterruptAddress;
            return;
        }

        var start = PC;
        Time += Execute(start).At(start);
    }

    private static T[] CheckLength<T>(T[] values, int length) =>
        values.Length == length
            ? values
            : throw new ArgumentException($"{length} values are needed, not {values.Length}.", nameof(values));

    /// <summary>The state changes only outside of the interrupt routine, so that the routine can scan the keys.</summary>
    private void FollowKeys(bool isAnyKeyActive)
    {
        if (IsInInterrupt)
        {
            return;
        }

        if (!isAnyKeyActive)
        {
            KeyInterruptState = KeyInterruptState.Waiting;
        }
        else if (KeyInterruptState == KeyInterruptState.Waiting)
        {
            KeyInterruptState = KeyInterruptState.Requested;
        }
    }

    private void Push(int address)
    {
        Array.Copy(ReturnStack, 0, ReturnStack, 1, ReturnLevels - 1);
        ReturnStack[0] = address & AddressMask;
    }

    /// <summary>An empty stack gives 0.</summary>
    private int Pop()
    {
        var address = ReturnStack[0];
        Array.Copy(ReturnStack, 1, ReturnStack, 0, ReturnLevels - 1);
        ReturnStack[ReturnLevels - 1] = 0;
        return address;
    }
}
