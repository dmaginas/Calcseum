namespace Calcseum.Saturn;

/// <content>The instructions that calculate with, compare, copy, and shift the fields of the working registers.</content>
public sealed partial class SaturnProcessor
{
    /// <summary>The nibbles that the hardware changes in <c>r=r±CON</c> on a field of one nibble.</summary>
    private const int FaultyConstantNibbles = 17;

    /// <summary>
    /// The second register of A, B, C, and D in all instructions with two registers: B, C, A, and C.
    /// The other four pairs of an instruction are the same ones with the registers exchanged.
    /// </summary>
    private static ReadOnlySpan<byte> Partners => [1, 2, 0, 2];

    // 0E
    private SaturnTime Combine()
    {
        var field = FindFieldOrAddress(Fetch());
        var code = Fetch();
        var (target, source) = FindPair(code & 3, (code & 4) != 0);
        var x = field.Get(_working[target]);
        var y = field.Get(_working[source]);
        _working[target] = field.Set(_working[target], (code & 8) == 0 ? x & y : x | y);
        return SaturnTimes.Logic(field.Count);
    }

    private static (int Target, int Source) FindPair(int register, bool isExchanged) =>
        isExchanged ? (Partners[register], register) : (register, Partners[register]);

    // 9
    private SaturnTime TestRegisters()
    {
        var code = Fetch();
        var field = FindField(code);
        return code < 8 ? TestEquality(Fetch(), field) : TestOrder(Fetch(), field);
    }

    // 8A and 9a
    private SaturnTime TestEquality(int code, SaturnField field)
    {
        var register = code & 3;
        var x = field.Get(_working[register]);
        var y = code < 8 ? field.Get(_working[Partners[register]]) : 0;
        var isTrue = (code & 4) == 0 ? x == y : x != y;
        return Test(isTrue, SaturnTimes.TestRegister(field.Count));
    }

    // 8B and 9b
    private SaturnTime TestOrder(int code, SaturnField field)
    {
        var register = code & 3;
        var x = field.Get(_working[register]);
        var y = field.Get(_working[Partners[register]]);
        var isTrue = (code >> 2) switch
        {
            0 => x > y,
            1 => x < y,
            2 => x >= y,
            _ => x <= y,
        };
        return Test(isTrue, SaturnTimes.TestRegister(field.Count));
    }

    // A and B with a field, C to F with the field A
    private SaturnTime Calculate(int group)
    {
        var isAddress = group >= 0xC;
        var field = SaturnField.Address;
        if (!isAddress)
        {
            var code = Fetch();
            field = FindField(code);
            group = (group == 0xA ? 0xC : 0xE) + (code >> 3);
        }

        var operation = Fetch();
        var register = operation & 3;
        var kind = operation >> 2;
        switch (group)
        {
            case 0xC:
                AddOrDecrement(kind, register, field);
                break;
            case 0xD:
                CopyOrExchange(kind, register, field);
                break;
            case 0xE:
                SubtractOrIncrement(kind, register, field);
                break;
            default:
                if (kind < 2)
                {
                    ShiftNibble(isLeft: kind == 0, register, field);
                    return isAddress ? SaturnTimes.ShiftNibbleAddress : SaturnTimes.ShiftNibble(field.Count);
                }

                Negate(isComplement: kind == 3, register, field);
                break;
        }

        return isAddress ? SaturnTimes.CalculateAddress : SaturnTimes.Calculate(field.Count);
    }

    private void AddOrDecrement(int kind, int register, SaturnField field)
    {
        var value = field.Get(_working[register]);
        switch (kind)
        {
            case 1:
                Store(register, field, Add(value, value, false, field));
                break;
            case 3:
                Store(register, field, Subtract(value, 0, true, field));
                break;
            default:
                var (target, source) = FindPair(register, kind == 2);
                Store(target, field, Add(field.Get(_working[target]), field.Get(_working[source]), false, field));
                break;
        }
    }

    private void CopyOrExchange(int kind, int register, SaturnField field)
    {
        if (kind == 0)
        {
            Store(register, field, 0);
            return;
        }

        var (target, source) = FindPair(register, kind == 2);
        var old = field.Get(_working[target]);
        Store(target, field, field.Get(_working[source]));
        if (kind == 3)
        {
            Store(source, field, old);
        }
    }

    private void SubtractOrIncrement(int kind, int register, SaturnField field)
    {
        if (kind == 1)
        {
            Store(register, field, Add(field.Get(_working[register]), 0, true, field));
            return;
        }

        var (target, source) = FindPair(register, kind == 2);
        var x = field.Get(_working[target]);
        var y = field.Get(_working[source]);
        Store(target, field, kind == 3 ? Subtract(y, x, false, field) : Subtract(x, y, false, field));
    }

    private void Negate(bool isComplement, int register, SaturnField field)
    {
        Store(register, field, Subtract(0, field.Get(_working[register]), isComplement, field));
        Carry = Carry && !isComplement;
    }

    private void ShiftNibble(bool isLeft, int register, SaturnField field)
    {
        var value = field.Get(_working[register]);
        if (!isLeft)
        {
            SetStickyBit(value & 0xF);
        }

        Store(register, field, isLeft ? value << 4 : value >> 4);
    }

    private void ShiftBitRight(int register, SaturnField field)
    {
        var value = field.Get(_working[register]);
        SetStickyBit(value & 1);
        Store(register, field, value >> 1);
    }

    /// <summary>A right shift sets the bit if it loses anything, and never clears it.</summary>
    private void SetStickyBit(ulong lost)
    {
        if (lost != 0)
        {
            HST |= StickyBit;
        }
    }

    private void Store(int register, SaturnField field, ulong value) =>
        _working[register] = field.Set(_working[register], value);

    /// <summary>Adds two values of the field in the current mode, and sets the carry.</summary>
    private ulong Add(ulong x, ulong y, bool carry, SaturnField field) =>
        IsDecimal ? AddDecimal(x, y, carry, field.Count) : AddHexadecimal(x, y, carry, field.Largest);

    /// <summary>Subtracts y from x in the current mode. The carry means a borrow.</summary>
    private ulong Subtract(ulong x, ulong y, bool borrow, SaturnField field) =>
        IsDecimal ? SubtractDecimal(x, y, borrow, field.Count) : SubtractHexadecimal(x, y, borrow, field.Largest);

    private ulong AddHexadecimal(ulong x, ulong y, bool carry, ulong largest)
    {
        // The space above x, so that the comparison also works for a whole register.
        var space = largest - x;
        Carry = carry ? y >= space : y > space;
        return (x + y + (carry ? 1UL : 0UL)) & largest;
    }

    private ulong SubtractHexadecimal(ulong x, ulong y, bool borrow, ulong largest)
    {
        Carry = borrow ? x <= y : x < y;
        return (x - y - (borrow ? 1UL : 0UL)) & largest;
    }

    /// <summary>The digits A to F give the results of our own rule, because no source describes them.</summary>
    private ulong AddDecimal(ulong x, ulong y, bool carry, int digits)
    {
        var result = 0UL;
        for (var shift = 0; shift < 4 * digits; shift += 4)
        {
            var sum = (int)((x >> shift) & 0xF) + (int)((y >> shift) & 0xF) + (carry ? 1 : 0);
            carry = sum > 9;
            result |= (ulong)((carry ? sum - 10 : sum) & 0xF) << shift;
        }

        Carry = carry;
        return result;
    }

    private ulong SubtractDecimal(ulong x, ulong y, bool borrow, int digits)
    {
        var result = 0UL;
        for (var shift = 0; shift < 4 * digits; shift += 4)
        {
            var difference = (int)((x >> shift) & 0xF) - (int)((y >> shift) & 0xF) - (borrow ? 1 : 0);
            borrow = difference < 0;
            result |= (ulong)((borrow ? difference + 10 : difference) & 0xF) << shift;
        }

        Carry = borrow;
        return result;
    }

    // 818: always hexadecimal. Bit 3 of the selection chooses the subtraction.
    private SaturnTime AddConstant(SaturnField field, int selection, int constant)
    {
        var register = selection & 3;
        var isSubtraction = (selection & 8) != 0;
        if (field.Count == 1)
        {
            AddConstantWithFault(register, field.Low, isSubtraction ? -constant : constant);
            return SaturnTimes.AddConstant(FaultyConstantNibbles);
        }

        var value = field.Get(_working[register]);
        Store(register, field, isSubtraction
            ? SubtractHexadecimal(value, (ulong)constant, false, field.Largest)
            : AddHexadecimal(value, (ulong)constant, false, field.Largest));
        return SaturnTimes.AddConstant(field.Count);
    }

    /// <summary>
    /// The error of the hardware with a field of one nibble: the carry does not stop at the end of the field.
    /// It runs through the whole register, from nibble 15 on to 0, and into the first nibble again.
    /// </summary>
    private void AddConstantWithFault(int register, int first, int change)
    {
        for (var i = 0; i < FaultyConstantNibbles; i++)
        {
            var number = (first + i) & 0xF;
            var sum = GetNibble(register, number) + change;
            SetNibble(register, number, sum & 0xF);

            // At most one: the constant is at most 16. The shift keeps the sign of a borrow.
            change = sum >> 4;
        }

        Carry = change != 0;
    }
}
