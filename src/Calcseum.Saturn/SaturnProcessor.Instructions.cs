namespace Calcseum.Saturn;

/// <content>
/// The instructions apart from the arithmetic. Each method reads the rest of its code, has the effect, and returns the time.
/// The comments name the nibbles of the codes in the order of rising addresses.
/// </content>
public sealed partial class SaturnProcessor
{
    private const int StatusRegister = 0xFFF;

    private SaturnTime Execute(int start)
    {
        var group = Fetch();
        switch (group)
        {
            case 0x0:
                return ExecuteReturnsAndStatus();
            case 0x1:
                return ExecuteDataPointers();
            case 0x2:
                P = Fetch();
                return SaturnTimes.LoadPointer;
            case 0x3:
                return SaturnTimes.LoadC(LoadConstant(RegisterC));
            case 0x4:
                return JumpIf(Carry, SaturnTimes.JumpOnCarry);
            case 0x5:
                return JumpIf(!Carry, SaturnTimes.JumpOnCarry);
            case 0x6:
                PC = start + 1 + FetchOffset(3);
                return SaturnTimes.Goto;
            case 0x7:
                Call(FetchOffset(3));
                return SaturnTimes.Gosub;
            case 0x8:
                return ExecuteGroup8(start);
            case 0x9:
                return TestRegisters();
            default:
                return Calculate(group);
        }
    }

    /// <summary>Reads the next nibble of the code.</summary>
    private int Fetch()
    {
        var nibble = bus.Fetch(PC) & 0xF;
        PC++;
        return nibble;
    }

    /// <summary>Reads a constant or an address, the lowest nibble first.</summary>
    private int Fetch(int nibbles)
    {
        var value = 0;
        for (var i = 0; i < nibbles; i++)
        {
            value |= Fetch() << (4 * i);
        }

        return value;
    }

    /// <summary>Reads an offset in two's complement.</summary>
    private int FetchOffset(int nibbles)
    {
        var unused = 32 - (4 * nibbles);
        return Fetch(nibbles) << unused >> unused;
    }

    /// <summary>The fields of the forms a and b.</summary>
    private SaturnField FindField(int code) => (code & 7) switch
    {
        0 => new SaturnField(P, 1),
        1 => new SaturnField(0, P + 1),
        2 => new SaturnField(2, 1),
        3 => new SaturnField(0, 3),
        4 => new SaturnField(15, 1),
        5 => new SaturnField(3, 12),
        6 => new SaturnField(0, 2),
        _ => SaturnField.Whole,
    };

    /// <summary>The fields of the form f, which has the field A too.</summary>
    private SaturnField FindFieldOrAddress(int code) => code == 0xF ? SaturnField.Address : FindField(code);

    private int GetAddress(int register) => (int)(_working[register] & AddressMask);

    private void SetAddress(int register, int value) =>
        _working[register] = SaturnField.Address.Set(_working[register], (ulong)value);

    /// <summary>The offset counts from the end of the code, which is also the return address.</summary>
    private void Call(int offset)
    {
        Push(PC);
        PC += offset;
    }

    /// <summary>Two nibbles follow: an offset from the first of them, or 00 for a return.</summary>
    private SaturnTime JumpIf(bool isTaken, SaturnTime time)
    {
        var origin = PC;
        var offset = FetchOffset(2);
        if (!isTaken)
        {
            return time;
        }

        PC = offset == 0 ? Pop() : origin + offset;
        return time.Taken;
    }

    private SaturnTime Test(bool isTrue, SaturnTime time)
    {
        Carry = isTrue;
        return JumpIf(isTrue, time);
    }

    // 0
    private SaturnTime ExecuteReturnsAndStatus()
    {
        switch (Fetch())
        {
            case 0x0:
                HST |= ModuleMissing;
                return Return();
            case 0x1:
                return Return();
            case 0x2:
                Carry = true;
                return Return();
            case 0x3:
                Carry = false;
                return Return();
            case 0x4:
                IsDecimal = false;
                return SaturnTimes.Mode;
            case 0x5:
                IsDecimal = true;
                return SaturnTimes.Mode;
            case 0x6:
                Push(GetAddress(RegisterC));
                return SaturnTimes.StackTransfer;
            case 0x7:
                SetAddress(RegisterC, Pop());
                return SaturnTimes.StackTransfer;
            case 0x8:
                ST &= ~StatusRegister;
                return SaturnTimes.StatusTransfer;
            case 0x9:
                C = (C & ~(ulong)StatusRegister) | (uint)(ST & StatusRegister);
                return SaturnTimes.StatusTransfer;
            case 0xA:
                ST = (ST & ~StatusRegister) | (int)(C & StatusRegister);
                return SaturnTimes.StatusTransfer;
            case 0xB:
                var status = ST & StatusRegister;
                ST = (ST & ~StatusRegister) | (int)(C & StatusRegister);
                C = (C & ~(ulong)StatusRegister) | (uint)status;
                return SaturnTimes.StatusTransfer;
            case 0xC:
                P++;
                Carry = P == 0;
                return SaturnTimes.CountPointer;
            case 0xD:
                P--;
                Carry = P == 0xF;
                return SaturnTimes.CountPointer;
            case 0xE:
                return Combine();
            default:
                IsInInterrupt = false;
                return Return();
        }
    }

    private SaturnTime Return()
    {
        PC = Pop();
        return SaturnTimes.Return;
    }

    // 1
    private SaturnTime ExecuteDataPointers()
    {
        var code = Fetch();
        switch (code)
        {
            case 0x0 or 0x1 or 0x2:
                MoveScratch(code, Fetch(), SaturnField.Whole);
                return SaturnTimes.Scratch;
            case 0x3:
                return MoveDataPointer(Fetch());
            case 0x4:
                return MoveAddressOrByte(Fetch());
            case 0x5:
                return MoveField(Fetch(), Fetch());
            case 0x6:
                D0 = AddToPointer(D0, Fetch() + 1);
                return SaturnTimes.DataPointerAdd;
            case 0x7:
                D1 = AddToPointer(D1, Fetch() + 1);
                return SaturnTimes.DataPointerAdd;
            case 0x8:
                D0 = AddToPointer(D0, -(Fetch() + 1));
                return SaturnTimes.DataPointerAdd;
            case 0xC:
                D1 = AddToPointer(D1, -(Fetch() + 1));
                return SaturnTimes.DataPointerAdd;
            case 0x9:
                D0 = (D0 & ~0xFF) | Fetch(2);
                return SaturnTimes.DataPointerLoad2;
            case 0xD:
                D1 = (D1 & ~0xFF) | Fetch(2);
                return SaturnTimes.DataPointerLoad2;
            case 0xA:
                D0 = (D0 & ~0xFFFF) | Fetch(4);
                return SaturnTimes.DataPointerLoad4;
            case 0xE:
                D1 = (D1 & ~0xFFFF) | Fetch(4);
                return SaturnTimes.DataPointerLoad4;
            case 0xB:
                D0 = Fetch(5);
                return SaturnTimes.DataPointerLoad5;
            default:
                D1 = Fetch(5);
                return SaturnTimes.DataPointerLoad5;
        }
    }

    /// <summary>Always hexadecimal. The setter of the pointer cuts the result to 20 bits.</summary>
    private int AddToPointer(int pointer, int change)
    {
        var result = pointer + change;
        Carry = result is < 0 or > AddressMask;
        return result;
    }

    /// <summary>Kind 0 is Rn=r, 1 is r=Rn, and 2 is rRnEX. Bit 3 of the selection chooses C instead of A.</summary>
    private void MoveScratch(int kind, int selection, SaturnField field)
    {
        ref var register = ref _working[selection < 8 ? RegisterA : RegisterC];
        var number = selection & 7;
        ref var scratch = ref R[number < ScratchRegisters ? number : number - 4];

        var value = field.Get(register);
        if (kind != 0)
        {
            register = field.Set(register, field.Get(scratch));
        }

        if (kind != 1)
        {
            scratch = field.Set(scratch, value);
        }
    }

    /// <summary>Bit 0 chooses D1, bit 1 an exchange, bit 2 C, and bit 3 the short form with 4 nibbles.</summary>
    private SaturnTime MoveDataPointer(int code)
    {
        var isSecond = (code & 1) != 0;
        var isShort = (code & 8) != 0;
        var mask = isShort ? 0xFFFF : AddressMask;
        ref var register = ref _working[FindDataRegister(code)];

        var pointer = isSecond ? D1 : D0;
        var changed = (pointer & ~mask) | ((int)(register & AddressMask) & mask);
        if ((code & 2) != 0)
        {
            register = (register & ~(ulong)mask) | (uint)(pointer & mask);
        }

        if (isSecond)
        {
            D1 = changed;
        }
        else
        {
            D0 = changed;
        }

        return isShort ? SaturnTimes.DataPointerShort : SaturnTimes.DataPointer;
    }

    private static int FindDataRegister(int code) => (code & 4) == 0 ? RegisterA : RegisterC;

    // 14: bit 0 chooses D1, bit 1 a read, bit 2 C, and bit 3 the field B instead of A.
    private SaturnTime MoveAddressOrByte(int code)
    {
        var isByte = (code & 8) != 0;
        var isRead = (code & 2) != 0;
        var address = (code & 1) == 0 ? D0 : D1;
        var isRegister = bus.IsRegisterMemory(address);
        Transfer(isRead, FindDataRegister(code), address, isByte ? new SaturnField(0, 2) : SaturnField.Address);

        if (isRead)
        {
            return isByte ? SaturnTimes.ReadByte(isRegister) : SaturnTimes.ReadAddressField(address, isRegister);
        }

        return isByte ? SaturnTimes.WriteByte(address, isRegister) : SaturnTimes.WriteAddressField(isRegister);
    }

    // 15: as 14, but bit 3 chooses a number of nibbles instead of a field.
    private SaturnTime MoveField(int code, int size)
    {
        var field = (code & 8) == 0 ? FindField(size) : new SaturnField(0, size + 1);
        var isRead = (code & 2) != 0;
        var address = (code & 1) == 0 ? D0 : D1;
        var isRegister = bus.IsRegisterMemory(address);
        Transfer(isRead, FindDataRegister(code), address, field);
        return isRead
            ? SaturnTimes.Read(field.Count, address, isRegister)
            : SaturnTimes.Write(field.Count, address, isRegister);
    }

    /// <summary>The address belongs to the lowest nibble of the field.</summary>
    private void Transfer(bool isRead, int register, int address, SaturnField field)
    {
        if (isRead)
        {
            _working[register] = field.Set(_working[register], ReadMemory(address, field.Count));
            return;
        }

        var value = field.Get(_working[register]);
        for (var i = 0; i < field.Count; i++)
        {
            bus.Write((address + i) & AddressMask, (int)(value >> (4 * i)) & 0xF);
        }
    }

    private ulong ReadMemory(int address, int nibbles)
    {
        var value = 0UL;
        for (var i = 0; i < nibbles; i++)
        {
            value |= (ulong)(bus.Read((address + i) & AddressMask) & 0xF) << (4 * i);
        }

        return value;
    }

    /// <summary>LC and LA: the constant starts at nibble P and goes on from nibble 15 to 0. Returns the number of nibbles.</summary>
    private int LoadConstant(int register)
    {
        var nibbles = Fetch() + 1;
        for (var i = 0; i < nibbles; i++)
        {
            SetNibble(register, (P + i) & 0xF, Fetch());
        }

        return nibbles;
    }

    private int GetNibble(int register, int number) => (int)(_working[register] >> (4 * number)) & 0xF;

    private void SetNibble(int register, int number, int value) =>
        _working[register] = new SaturnField(number, 1).Set(_working[register], (ulong)value);

    // 8
    private SaturnTime ExecuteGroup8(int start)
    {
        var code = Fetch();
        switch (code)
        {
            case 0x0:
                return ExecuteSystem();
            case 0x1:
                return ExecuteGroup81(start);
            case 0x2:
                HST &= ~Fetch();
                return SaturnTimes.ClearHardwareStatus;
            case 0x3:
                return Test((HST & Fetch()) == 0, SaturnTimes.TestHardwareStatus);
            case 0x4:
                ST &= ~(1 << Fetch());
                return SaturnTimes.ChangeStatus;
            case 0x5:
                ST |= 1 << Fetch();
                return SaturnTimes.ChangeStatus;
            case 0x6:
                return Test((ST & (1 << Fetch())) == 0, SaturnTimes.TestStatus);
            case 0x7:
                return Test((ST & (1 << Fetch())) != 0, SaturnTimes.TestStatus);
            case 0x8:
                return Test(P != Fetch(), SaturnTimes.TestPointer);
            case 0x9:
                return Test(P == Fetch(), SaturnTimes.TestPointer);
            case 0xA:
                return TestEquality(Fetch(), SaturnField.Address);
            case 0xB:
                return TestOrder(Fetch(), SaturnField.Address);
            case 0xC:
                PC = start + 2 + FetchOffset(4);
                return SaturnTimes.GotoLong;
            case 0xD:
                PC = Fetch(5);
                return SaturnTimes.GotoAbsolute;
            case 0xE:
                Call(FetchOffset(4));
                return SaturnTimes.GosubLong;
            default:
                var address = Fetch(5);
                Push(PC);
                PC = address;
                return SaturnTimes.GosubAbsolute;
        }
    }

    // 80
    private SaturnTime ExecuteSystem()
    {
        switch (Fetch())
        {
            case 0x0:
                Out = (Out & ~0xF) | GetNibble(RegisterC, 0);
                bus.SetOutput(Out);
                return SaturnTimes.OutputShort;
            case 0x1:
                Out = (int)(C & 0xFFF);
                bus.SetOutput(Out);
                return SaturnTimes.Output;
            case 0x2:
                ReadInput(RegisterA);
                return SaturnTimes.Input;
            case 0x3:
                ReadInput(RegisterC);
                return SaturnTimes.Input;
            case 0x4:
                bus.Unconfigure(GetAddress(RegisterC));
                return SaturnTimes.Unconfigure;
            case 0x5:
                bus.Configure(GetAddress(RegisterC));
                return SaturnTimes.Configure;
            case 0x6:
                SetAddress(RegisterC, bus.Identify());
                return SaturnTimes.Identify;
            case 0x7:
                IsAsleep = !_isWakeLevelActive;
                return SaturnTimes.Shutdown;
            case 0x8:
                return ExecuteGroup808();
            case 0x9:
                var sum = GetAddress(RegisterC) + P + 1;
                Carry = sum > AddressMask;
                SetAddress(RegisterC, sum);
                return SaturnTimes.AddPointer;
            case 0xA:
                bus.Reset();
                return SaturnTimes.ResetDevices;
            case 0xB:
                return SaturnTimes.BusCommandC;
            case 0xC:
                SetNibble(RegisterC, Fetch(), P);
                return SaturnTimes.PointerTransfer;
            case 0xD:
                P = GetNibble(RegisterC, Fetch());
                return SaturnTimes.PointerTransfer;
            case 0xE:
                var answers = bus.RequestService() & 0xF;
                SetNibble(RegisterC, 0, answers);
                if (answers != 0)
                {
                    HST |= ServiceRequest;
                }

                return SaturnTimes.ServiceRequest;
            default:
                var number = Fetch();
                var pointer = P;
                P = GetNibble(RegisterC, number);
                SetNibble(RegisterC, number, pointer);
                return SaturnTimes.PointerTransfer;
        }
    }

    /// <summary>Four nibbles. The bits 9 to 14 do not exist and read as 0.</summary>
    private void ReadInput(int register) =>
        _working[register] = new SaturnField(0, 4).Set(
            _working[register],
            (ulong)(bus.ReadInput(Out) & (KeyLines | OnLine)));

    // 808
    private SaturnTime ExecuteGroup808()
    {
        var code = Fetch();
        switch (code)
        {
            case 0x0:
                AreKeyInterruptsOn = true;
                return SaturnTimes.KeyInterrupts;
            case 0x1:
                if (Fetch() != 0)
                {
                    return SkipUndefined(5);
                }

                KeyInterruptState = KeyInterruptState.Waiting;
                return SaturnTimes.ResetKeyInterrupt;
            case 0x2:
                return SaturnTimes.LoadA(LoadConstant(RegisterA));
            case 0x3 or 0xD:
                return SaturnTimes.BusCommand;
            case 0x4 or 0x8:
                _working[FindBitRegister(code)] &= ~(1UL << Fetch());
                return SaturnTimes.ChangeBit;
            case 0x5 or 0x9:
                _working[FindBitRegister(code)] |= 1UL << Fetch();
                return SaturnTimes.ChangeBit;
            case 0x6 or 0xA:
                return Test((_working[FindBitRegister(code)] & (1UL << Fetch())) == 0, SaturnTimes.TestBit);
            case 0x7 or 0xB:
                return Test((_working[FindBitRegister(code)] & (1UL << Fetch())) != 0, SaturnTimes.TestBit);
            case 0xC:
                return JumpThroughMemory(GetAddress(RegisterA));
            case 0xE:
                return JumpThroughMemory(GetAddress(RegisterC));
            default:
                AreKeyInterruptsOn = false;
                return SaturnTimes.KeyInterrupts;
        }
    }

    private static int FindBitRegister(int code) => code < 8 ? RegisterA : RegisterC;

    private SaturnTime JumpThroughMemory(int address)
    {
        var isRegister = bus.IsRegisterMemory(address);
        PC = (int)ReadMemory(address, 5);
        return SaturnTimes.JumpThroughMemory(address, isRegister);
    }

    /// <summary>No source describes the code, so it changes nothing. Its nibbles are read already.</summary>
    private SaturnTime SkipUndefined(int length)
    {
        UndefinedCodeFound?.Invoke((PC - length) & AddressMask);
        return SaturnTimes.Undefined;
    }

    // 81
    private SaturnTime ExecuteGroup81(int start)
    {
        var code = Fetch();
        switch (code)
        {
            case <= 0x3:
                _working[code] = ulong.RotateLeft(_working[code], 4);
                return SaturnTimes.Rotate;
            case <= 0x7:
                ref var register = ref _working[code & 3];
                SetStickyBit(register & 0xF);
                register = ulong.RotateRight(register, 4);
                return SaturnTimes.Rotate;
            case 0x8:
                return AddConstant(FindFieldOrAddress(Fetch()), Fetch(), Fetch() + 1);
            case 0x9:
                var shifted = FindFieldOrAddress(Fetch());
                ShiftBitRight(Fetch() & 3, shifted);
                return SaturnTimes.ShiftFieldBit(shifted.Count);
            case 0xA:
                var moved = FindFieldOrAddress(Fetch());
                var kind = Fetch();
                var selection = Fetch();
                if (kind > 2)
                {
                    return SkipUndefined(6);
                }

                MoveScratch(kind, selection, moved);
                return SaturnTimes.ScratchField(moved.Count);
            case 0xB:
                return MoveProgramCounter(Fetch(), start + 4);
            default:
                ShiftBitRight(code & 3, SaturnField.Whole);
                return SaturnTimes.ShiftBit;
        }
    }

    // 81B: bit 0 chooses C instead of A.
    private SaturnTime MoveProgramCounter(int code, int next)
    {
        var register = (code & 1) == 0 ? RegisterA : RegisterC;
        var target = GetAddress(register);
        switch (code)
        {
            case 0x2 or 0x3:
                PC = target;
                return SaturnTimes.JumpToRegister;
            case 0x4 or 0x5:
                SetAddress(register, next);
                return SaturnTimes.ReadProgramCounter;
            case 0x6 or 0x7:
                SetAddress(register, next);
                PC = target;
                return SaturnTimes.JumpToRegister;
            default:
                return SkipUndefined(4);
        }
    }
}
