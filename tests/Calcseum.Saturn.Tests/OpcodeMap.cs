namespace Calcseum.Saturn.Tests;

/// <summary>What the opcode map of hp48gx-processor.md says about the first five nibbles of a code.</summary>
internal static class OpcodeMap
{
    /// <summary>The number of nibbles of the instruction, also of an undefined one.</summary>
    /// <param name="code">The first five nibbles, the first one in the highest place.</param>
    public static int GetLength(int code)
    {
        var second = Nibble(code, 1);
        return Nibble(code, 0) switch
        {
            0x0 => second == 0xE ? 4 : 2,
            0x1 => second switch
            {
                0x5 => 4,
                0x9 or 0xD => 4,
                0xA or 0xE => 6,
                0xB or 0xF => 7,
                _ => 3,
            },
            0x2 => 2,
            0x3 => second + 3,
            0x4 or 0x5 => 3,
            0x6 or 0x7 => 4,
            0x8 => second switch
            {
                0x0 => GetLengthOfSystem(code),
                0x1 => Nibble(code, 2) switch
                {
                    0x8 => 6,
                    0x9 => 5,
                    0xA => 6,
                    0xB => 4,
                    _ => 3,
                },
                0x2 or 0x4 or 0x5 => 3,
                0xC or 0xE => 6,
                0xD or 0xF => 7,
                _ => 5,
            },
            0x9 => 5,
            0xA or 0xB => 3,
            _ => 2,
        };
    }

    /// <summary>The codes of the section "Undefined codes".</summary>
    public static bool IsUndefined(int code) => (code >> 8) switch
    {
        0x808 => Nibble(code, 3) == 0x1 && Nibble(code, 4) != 0,
        0x81A => Nibble(code, 4) >= 0x3,
        0x81B => Nibble(code, 3) is 0x0 or 0x1 or >= 0x8,
        _ => false,
    };

    /// <summary>Whether the instruction can set PC to something else than the address after it.</summary>
    public static bool CanJump(int code) => Nibble(code, 0) switch
    {
        0x0 => Nibble(code, 1) is <= 0x3 or 0xF,
        >= 0x4 and <= 0x7 or 0x9 => true,
        0x8 => Nibble(code, 1) switch
        {
            0x0 => Nibble(code, 2) == 0x8 && Nibble(code, 3) is 0x6 or 0x7 or 0xA or 0xB or 0xC or 0xE,
            0x1 => Nibble(code, 2) == 0xB && Nibble(code, 3) is 0x2 or 0x3 or 0x6 or 0x7,
            0x2 or 0x4 or 0x5 => false,
            _ => true,
        },
        _ => false,
    };

    public static int Nibble(int code, int index) => (code >> (4 * (4 - index))) & 0xF;

    private static int GetLengthOfSystem(int code) => Nibble(code, 2) switch
    {
        0x8 => Nibble(code, 3) switch
        {
            0x1 or 0x4 or 0x5 or 0x8 or 0x9 => 5,
            0x2 => Nibble(code, 4) + 6,
            0x6 or 0x7 or 0xA or 0xB => 7,
            _ => 4,
        },
        0xC or 0xD or 0xF => 4,
        _ => 3,
    };
}
