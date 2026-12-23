namespace Calcseum.Hp35.Emulator;

/// <summary>What the keyboard has to know about an instruction.</summary>
public enum KeyboardEvent
{
    None,

    /// <summary>The program went to the address that is the key code.</summary>
    KeyFetched,

    /// <summary>The program asked for S0, and it was not set: no key is down.</summary>
    NoKeyFound,
}

/// <summary>
/// The processor of the HP-35: each step executes one instruction.
/// The instructions and their sources are in <c>_bmad-output/epic-hp35-emulator/hp35-processor.md</c>.
/// </summary>
public sealed class Hp35Processor(Hp35Rom rom)
{
    /// <summary>The number of digits of a register. Digit 0 is the lowest one.</summary>
    public const int Digits = 14;

    /// <summary>The pointer counts from 0 down to 15, although there are no digits 15 and 14.</summary>
    private const int PointerValues = 16;

    private const int StatusBits = 12;
    private const int KeyStatusBit = 0;

    private static readonly int[] Zero = new int[Digits];

    private readonly int[] _a = new int[Digits];
    private readonly int[] _b = new int[Digits];
    private readonly int[] _c = new int[Digits];
    private readonly int[] _d = new int[Digits];
    private readonly int[] _e = new int[Digits];
    private readonly int[] _f = new int[Digits];
    private readonly int[] _m = new int[Digits];
    private readonly bool[] _status = new bool[StatusBits];

    private int _keyCode;
    private bool _isKeyDown;

    public IReadOnlyList<int> A => _a;

    public IReadOnlyList<int> B => _b;

    /// <summary>X of the stack.</summary>
    public IReadOnlyList<int> C => _c;

    /// <summary>Y of the stack.</summary>
    public IReadOnlyList<int> D => _d;

    /// <summary>Z of the stack.</summary>
    public IReadOnlyList<int> E => _e;

    /// <summary>T of the stack.</summary>
    public IReadOnlyList<int> F => _f;

    /// <summary>The memory of STO and RCL.</summary>
    public IReadOnlyList<int> M => _m;

    public IReadOnlyList<bool> Status => _status;

    public int Pointer { get; private set; }

    public bool Carry { get; private set; }

    public int Bank { get; private set; }

    /// <summary>The address of the next instruction in the bank.</summary>
    public int Address { get; private set; }

    public int ReturnAddress { get; private set; }

    public bool IsDisplayOn { get; private set; }

    public void PressKey(int code)
    {
        _keyCode = code;
        _isKeyDown = true;
    }

    /// <summary>The code stays stored, and S0 stays set until the program resets it.</summary>
    public void ReleaseKey() => _isKeyDown = false;

    public KeyboardEvent Step()
    {
        if (_isKeyDown)
        {
            _status[KeyStatusBit] = true;
        }

        var word = rom.Read(Bank, Address);
        Address = NextAddress(Address);

        var hadCarry = Carry;
        Carry = false;
        switch (word & 0b11)
        {
            case 0b01:
                ReturnAddress = Address;
                Address = word >> 2;
                return KeyboardEvent.None;
            case 0b11:
                Address = hadCarry ? Address : word >> 2;
                return KeyboardEvent.None;
            case 0b10:
                Calculate(word >> 5, FindField((word >> 2) & 0b111));
                return KeyboardEvent.None;
            default:
                return Control(word);
        }
    }

    private static int NextAddress(int address) => (address + 1) % Hp35Rom.BankSize;

    /// <summary>The instructions that end with 00. Words that hp35-processor.md does not list do nothing; that is our own choice.</summary>
    private KeyboardEvent Control(int word)
    {
        var number = word >> 6;
        switch (word & 0b11_1111)
        {
            case 0b00_0100:
                SetStatus(number, true);
                break;
            case 0b01_0100:
                Carry = number < StatusBits && _status[number];
                return number == KeyStatusBit && !Carry ? KeyboardEvent.NoKeyFound : KeyboardEvent.None;
            case 0b10_0100:
                SetStatus(number, false);
                break;
            case 0b11_0100 when number == 0:
                Array.Clear(_status);
                break;
            case 0b00_1100:
                Pointer = number;
                break;
            case 0b10_1100:
                Carry = Pointer == number;
                break;
            case 0b01_1100:
                DecreasePointer();
                break;
            case 0b11_1100:
                Pointer = (Pointer + 1) % PointerValues;
                break;
            case 0b01_1000:
                if (Pointer < Digits)
                {
                    _c[Pointer] = number;
                }

                DecreasePointer();
                break;
            case 0b10_1000 or 0b11_1000:
                MoveRegisters(number);
                break;
            case 0b01_0000 when (word & 0b100_0000) == 0:
                Bank = word >> 7;
                break;
            case 0b11_0000 when (word & 0b100_0000) == 0:
                Address = ReturnAddress;
                break;
            case 0b01_0000 when (word & 0b1000_0000) != 0:
                Address = _keyCode;
                return KeyboardEvent.KeyFetched;
        }

        return KeyboardEvent.None;
    }

    private void SetStatus(int number, bool value)
    {
        if (number < StatusBits)
        {
            _status[number] = value;
        }
    }

    private void DecreasePointer() => Pointer = (Pointer + PointerValues - 1) % PointerValues;

    private void MoveRegisters(int operation)
    {
        switch (operation)
        {
            case 0b0000:
                IsDisplayOn = !IsDisplayOn;
                break;
            case 0b0010:
                Exchange(_c, _m, Whole);
                break;
            case 0b0100:
                _e.CopyTo(_f, 0);
                _d.CopyTo(_e, 0);
                _c.CopyTo(_d, 0);
                break;
            case 0b0110:
                _d.CopyTo(_a, 0);
                _e.CopyTo(_d, 0);
                _f.CopyTo(_e, 0);
                break;
            case 0b1000:
                IsDisplayOn = false;
                break;
            case 0b1010:
                _m.CopyTo(_c, 0);
                break;
            case 0b1100:
                Exchange(_c, _d, Whole);
                Exchange(_d, _e, Whole);
                Exchange(_e, _f, Whole);
                break;
            case 0b1110:
                foreach (var register in new[] { _a, _b, _c, _d, _e, _f, _m })
                {
                    Array.Clear(register);
                }

                break;
        }
    }

    private static Field Whole => new(13, 0);

    private Field FindField(int code) => code switch
    {
        0b000 => new(Pointer, Pointer),
        0b001 => new(12, 3),
        0b010 => new(2, 0),
        0b011 => Whole,
        0b100 => new(Pointer, 0),
        0b101 => new(13, 3),
        0b110 => new(2, 2),
        _ => new(13, 13),
    };

    private void Calculate(int operation, Field field)
    {
        // The pointer can stand at 14 or 15, where no digit is: then P is empty, and WP is the whole register.
        field = field with { High = Math.Min(field.High, Digits - 1) };
        switch (operation)
        {
            case 0b00000: Subtract(Zero, _b, null, field); break;
            case 0b00001: Copy(Zero, _b, field); break;
            case 0b00010: Subtract(_a, _c, null, field); break;
            case 0b00011: Subtract(_c, Zero, null, field, borrow: 1); break;
            case 0b00100: Copy(_b, _c, field); break;
            case 0b00101: Subtract(Zero, _c, _c, field); break;
            case 0b00110: Copy(Zero, _c, field); break;
            case 0b00111: Subtract(Zero, _c, _c, field, borrow: 1); break;
            case 0b01000: ShiftLeft(_a, field); break;
            case 0b01001: Copy(_a, _b, field); break;
            case 0b01010: Subtract(_a, _c, _c, field); break;
            case 0b01011: Subtract(_c, Zero, _c, field, borrow: 1); break;
            case 0b01100: Copy(_c, _a, field); break;
            case 0b01101: Subtract(Zero, _c, null, field); break;
            case 0b01110: Add(_a, _c, _c, field); break;
            case 0b01111: Add(_c, Zero, _c, field, carry: 1); break;
            case 0b10000: Subtract(_a, _b, null, field); break;
            case 0b10001: Exchange(_b, _c, field); break;
            case 0b10010: ShiftRight(_c, field); break;
            case 0b10011: Subtract(_a, Zero, null, field, borrow: 1); break;
            case 0b10100: ShiftRight(_b, field); break;
            case 0b10101: Add(_c, _c, _c, field); break;
            case 0b10110: ShiftRight(_a, field); break;
            case 0b10111: Copy(Zero, _a, field); break;
            case 0b11000: Subtract(_a, _b, _a, field); break;
            case 0b11001: Exchange(_a, _b, field); break;
            case 0b11010: Subtract(_a, _c, _a, field); break;
            case 0b11011: Subtract(_a, Zero, _a, field, borrow: 1); break;
            case 0b11100: Add(_a, _b, _a, field); break;
            case 0b11101: Exchange(_a, _c, field); break;
            case 0b11110: Add(_a, _c, _a, field); break;
            case 0b11111: Add(_a, Zero, _a, field, carry: 1); break;
        }
    }

    private void Add(int[] left, int[] right, int[] target, Field field, int carry = 0)
    {
        for (var i = field.Low; i <= field.High; i++)
        {
            var sum = left[i] + right[i] + carry;
            target[i] = sum % 10;
            carry = sum >= 10 ? 1 : 0;
        }

        Carry = carry == 1;
    }

    /// <summary>Without a target it only compares.</summary>
    private void Subtract(int[] left, int[] right, int[]? target, Field field, int borrow = 0)
    {
        for (var i = field.Low; i <= field.High; i++)
        {
            var difference = left[i] - right[i] - borrow;
            borrow = difference < 0 ? 1 : 0;
            if (target is not null)
            {
                // A loaded digit can be above 9, so the difference can be below -10.
                target[i] = (difference + 20) % 10;
            }
        }

        Carry = borrow == 1;
    }

    private static void Copy(int[] source, int[] target, Field field)
    {
        for (var i = field.Low; i <= field.High; i++)
        {
            target[i] = source[i];
        }
    }

    private static void Exchange(int[] first, int[] second, Field field)
    {
        for (var i = field.Low; i <= field.High; i++)
        {
            (first[i], second[i]) = (second[i], first[i]);
        }
    }

    private static void ShiftLeft(int[] register, Field field)
    {
        for (var i = field.High; i >= field.Low; i--)
        {
            register[i] = i > field.Low ? register[i - 1] : 0;
        }
    }

    private static void ShiftRight(int[] register, Field field)
    {
        for (var i = field.Low; i <= field.High; i++)
        {
            register[i] = i < field.High ? register[i + 1] : 0;
        }
    }

    /// <summary>The digits from <paramref name="High"/> down to <paramref name="Low"/>.</summary>
    private readonly record struct Field(int High, int Low);
}
