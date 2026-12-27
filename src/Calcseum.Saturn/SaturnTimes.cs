namespace Calcseum.Saturn;

/// <summary>The time of one instruction in quarter cycles.</summary>
internal readonly record struct SaturnTime(int Units, bool IsLongerAtOddAddress)
{
    private const int OddAddress = 5;
    private const int JumpTaken = 19;

    public SaturnTime Taken => this with { Units = Units + JumpTaken };

    public int At(int address) => IsLongerAtOddAddress && (address & 1) != 0 ? Units + OddAddress : Units;
}

/// <summary>
/// The times of all instructions. <see cref="Same"/> is the same at each address of the instruction,
/// <see cref="Odd"/> takes longer at an odd one.
/// </summary>
internal static class SaturnTimes
{
    // Returns, modes, status
    public static SaturnTime Return => Same(28);
    public static SaturnTime Mode => Same(11);
    public static SaturnTime StackTransfer => Same(21);
    public static SaturnTime StatusTransfer => Same(15);
    public static SaturnTime CountPointer => Same(11);

    // Scratch registers and pointers
    public static SaturnTime Scratch => Odd(43);
    public static SaturnTime DataPointer => Odd(21);
    public static SaturnTime DataPointerShort => Odd(19);
    public static SaturnTime DataPointerAdd => Odd(19);
    public static SaturnTime DataPointerLoad2 => Same(18);
    public static SaturnTime DataPointerLoad4 => Same(27);
    public static SaturnTime DataPointerLoad5 => Odd(29);

    // Constants and jumps
    public static SaturnTime LoadPointer => Same(9);
    public static SaturnTime JumpOnCarry => Odd(11);
    public static SaturnTime Goto => Same(37);
    public static SaturnTime Gosub => Same(39);
    public static SaturnTime GotoLong => Same(46);
    public static SaturnTime GotoAbsolute => Odd(48);
    public static SaturnTime GosubLong => Same(48);
    public static SaturnTime GosubAbsolute => Odd(50);
    public static SaturnTime JumpToRegister => Same(47);
    public static SaturnTime ReadProgramCounter => Same(28);

    // System
    public static SaturnTime OutputShort => Odd(13);
    public static SaturnTime Output => Odd(17);
    public static SaturnTime Input => Same(186);
    public static SaturnTime Unconfigure => Odd(34);
    public static SaturnTime Configure => Odd(34);
    public static SaturnTime Identify => Odd(32);
    public static SaturnTime Shutdown => Odd(22);
    public static SaturnTime ResetDevices => Odd(22);
    public static SaturnTime KeyInterrupts => Same(20);
    public static SaturnTime ResetKeyInterrupt => Odd(22);
    public static SaturnTime BusCommand => Same(29);
    public static SaturnTime BusCommandC => Odd(22);
    public static SaturnTime ChangeBit => Odd(22);
    public static SaturnTime TestBit => Odd(33);
    public static SaturnTime AddPointer => Odd(21);
    public static SaturnTime PointerTransfer => Same(22);
    public static SaturnTime ServiceRequest => Odd(24);
    public static SaturnTime Undefined => Same(22);

    // Status bits and pointer tests
    public static SaturnTime ClearHardwareStatus => Odd(11);
    public static SaturnTime TestHardwareStatus => Odd(22);
    public static SaturnTime ChangeStatus => Odd(13);
    public static SaturnTime TestStatus => Odd(24);
    public static SaturnTime TestPointer => Odd(22);

    // Shifts of a whole register
    public static SaturnTime Rotate => Odd(47);
    public static SaturnTime ShiftBit => Odd(45);

    // Fields, by their number of nibbles
    public static SaturnTime Logic(int nibbles) => Same(18 + (2 * nibbles));

    public static SaturnTime AddConstant(int nibbles) => Same(25 + (2 * nibbles));

    public static SaturnTime ShiftFieldBit(int nibbles) => Odd(22 + (2 * nibbles));

    public static SaturnTime ScratchField(int nibbles) => Same(27 + (2 * nibbles));

    public static SaturnTime TestRegister(int nibbles) => Odd(22 + (2 * nibbles));

    /// <summary>Arithmetic, copy, and exchange in the codes with three nibbles.</summary>
    public static SaturnTime Calculate(int nibbles) => Odd(11 + (2 * nibbles));

    /// <summary>The same in the short codes of the field A.</summary>
    public static SaturnTime CalculateAddress => Same(19);

    public static SaturnTime ShiftNibble(int nibbles) => Odd(13 + (2 * nibbles));

    public static SaturnTime ShiftNibbleAddress => Same(21);

    // Constants of 1 to 16 nibbles
    public static SaturnTime LoadC(int nibbles) =>
        IsOdd(nibbles) ? Odd(11 + (9 * ((nibbles - 1) / 2))) : Same(18 + (9 * ((nibbles - 2) / 2)));

    public static SaturnTime LoadA(int nibbles) =>
        IsOdd(nibbles) ? Same(27 + (9 * ((nibbles - 1) / 2))) : Odd(29 + (9 * ((nibbles - 2) / 2)));

    // Memory. The address is that of the data; registers are the memory of the hardware registers.
    public static SaturnTime ReadAddressField(int address, bool isRegister) =>
        Odd(isRegister ? 46 : IsOdd(address) ? 66 : 61);

    public static SaturnTime ReadByte(bool isRegister) => Odd(isRegister ? 40 : 50);

    public static SaturnTime WriteAddressField(bool isRegister) => Odd(isRegister ? 44 : 68);

    public static SaturnTime WriteByte(int address, bool isRegister) =>
        Odd(isRegister ? 38 : IsOdd(address) ? 62 : 44);

    public static SaturnTime Read(int nibbles, int address, bool isRegister)
    {
        if (isRegister)
        {
            return Same(54 + (2 * nibbles));
        }

        return IsOdd(nibbles)
            ? Same((IsOdd(address) ? 66 : 61) + (9 * ((nibbles - 1) / 2)))
            : Same(68 + (9 * ((nibbles - 2) / 2)));
    }

    public static SaturnTime Write(int nibbles, int address, bool isRegister)
    {
        if (isRegister)
        {
            return Same(52 + (2 * nibbles));
        }

        return IsOdd(nibbles)
            ? Same(66 + (5 * (nibbles - 1)))
            : Same((IsOdd(address) ? 80 : 62) + (5 * (nibbles - 2)));
    }

    public static SaturnTime JumpThroughMemory(int address, bool isRegister) =>
        Same(isRegister ? 61 : IsOdd(address) ? 81 : 76);

    private static SaturnTime Same(int units) => new(units, false);

    private static SaturnTime Odd(int units) => new(units, true);

    private static bool IsOdd(int value) => (value & 1) != 0;
}
