using System.Globalization;

namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// A ROM file with a program of our own. It has the text of a version and both checksums, so the engine accepts it.
/// The codes are from hp48gx-processor.md, Opcode map. The tests of the plugin use this file too.
/// </summary>
internal sealed class OwnRom
{
    /// <summary>Where the main program starts, behind the window of the hardware registers.</summary>
    public const int Start = 0x00200;

    /// <summary>Where the processor continues after an interrupt.</summary>
    public const int Interrupt = 0x0000F;

    public const int Registers = 0x00100;
    public const int Ram = 0x80000;

    /// <summary>The nibbles of one row of the picture.</summary>
    public const int Row = 34;

    public const string Reset = "80A", Configure = "805", Sleep = "807", MaskKeys = "808F", ReturnFromInterrupt = "0F",
        SetOutput = "801", ReadInputToC = "803", WriteAddressField = "144", WriteByte = "14C";

    private const int Size = 1 << 20;
    private const int Half = Size / 2;

    // An odd address, as in the original (hp48gx-hardware.md, 9.2).
    private const int VersionAddress = 0x7F001;

    private readonly byte[] _nibbles = new byte[Size];

    /// <summary>The address where the next code goes.</summary>
    public int Here { get; private set; }

    /// <summary>
    /// A valid file with revision Z. Its program shows the keys: the pixel (x, y) is dark while the key at IN bit x and
    /// OUT bit y is down, for ON it is the pixel (15, 9). The pixel (130, 63) is always dark.
    /// </summary>
    public static byte[] Create() => CreateKeyViewer().ToFile();

    /// <summary>
    /// Begins a program: the registers are at 00100, the RAM is at 80000, and the display shows the RAM from its start,
    /// 64 rows without a menu. An interrupt goes to <see cref="Interrupt"/>, where the caller puts a code.
    /// </summary>
    public static OwnRom CreateWithDisplay()
    {
        var rom = new OwnRom().Goto(Start).At(Start).Add("20", Reset);
        foreach (var value in new[] { Registers, 0xC0000, Ram })
        {
            rom.LoadC(value, 5).Add(Configure);
        }

        return rom
            .PointTo(Registers + 0x20).LoadC(Ram, 5).Add(WriteAddressField)
            // No line offset, 64 rows.
            .PointTo(Registers + 0x25).LoadC(0x3F000, 5).Add(WriteAddressField)
            .Store(Registers, 0x8);
    }

    public OwnRom At(int address)
    {
        Here = address;
        return this;
    }

    /// <summary>Adds nibbles in the order of rising addresses.</summary>
    public OwnRom Add(params string[] codes)
    {
        foreach (var digit in string.Concat(codes))
        {
            _nibbles[Here++] = byte.Parse(digit.ToString(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
        }

        return this;
    }

    public OwnRom Goto(int target) => Add("6", LowFirst(target - Here - 1, 3));

    /// <summary>A test with the code of its condition: goes to the target if it is true.</summary>
    public OwnRom GotoIf(string condition, int target)
    {
        Add(condition);
        return Add(LowFirst(target - Here, 2));
    }

    /// <summary>LC. P must be 0.</summary>
    public OwnRom LoadC(int value, int nibbles) => Add("3", LowFirst(nibbles - 1, 1), LowFirst(value, nibbles));

    /// <summary>D0=(5).</summary>
    public OwnRom PointTo(int address) => Add("1B", LowFirst(address, 5));

    /// <summary>Writes one nibble. It changes D0 and C.</summary>
    public OwnRom Store(int address, int nibble) => PointTo(address).LoadC(nibble, 1).Add("15C0");

    /// <summary>The bytes of a ROM file, with the text of the version and both checksums.</summary>
    public byte[] ToFile(char revision = 'Z')
    {
        var nibbles = (byte[])_nibbles.Clone();
        // The original has zeros behind the hardware registers, and the reader puts zeros there (hp48gx-hardware.md, 9.3).
        Array.Clear(nibbles, Registers, 0x40);
        var address = VersionAddress;
        foreach (var letter in $"Version HP48-{revision}")
        {
            nibbles[address++] = (byte)(letter & 0xF);
            nibbles[address++] = (byte)(letter >> 4);
        }

        Seal(nibbles, 0);
        Seal(nibbles, Half);
        return [.. nibbles.Chunk(2).Select(pair => (byte)(pair[0] | (pair[1] << 4)))];
    }

    public Hp48gxRom ToRom() => Hp48gxRomFile.Parse(ToFile()).Rom ?? throw new InvalidOperationException("The file is not valid.");

    private static OwnRom CreateKeyViewer()
    {
        // Each interrupt starts the program again and never returns, so that ON cannot stop it.
        var rom = CreateWithDisplay().Store(Ram + (63 * Row) + 32, 0x4);
        var firstRow = rom.Here;
        rom.PointTo(Ram).LoadC(1, 5);
        var nextRow = rom.Here;
        return rom
            // B keeps OUT, C gets the keys: 2 nibbles for each row of the picture.
            .Add("D5", SetOutput, ReadInputToC, WriteByte)
            // 34 nibbles further, and the next bit of OUT.
            .Add("16F", "16F", "161", "C5", "D9")
            .GotoIf("808A9", nextRow)
            // ON alone, without the other keys of the last row.
            .Add(ReadInputToC, "AB2", "15C3")
            .Goto(firstRow)
            .At(Interrupt).Goto(Start);
    }

    /// <summary>Writes the last 4 nibbles of a half so that its checksum is FFFF (hp48gx-hardware.md, 9.3).</summary>
    private static void Seal(byte[] nibbles, int start)
    {
        const int block = 16;
        const int quarter = Half / 2;
        var crc = 0;
        for (var address = start; address < start + quarter; address += block)
        {
            for (var i = 0; i < 2 * block; i++)
            {
                var from = address + (i < block ? i : quarter + i - block);
                if (from < start + Half - 4)
                {
                    crc = AddToChecksum(crc, nibbles[from]);
                }
            }
        }

        var last = Enumerable.Range(0, 0x10000).First(value =>
            Enumerable.Range(0, 4).Aggregate(crc, (sum, i) => AddToChecksum(sum, (value >> (4 * i)) & 0xF)) == 0xFFFF);
        for (var i = 0; i < 4; i++)
        {
            nibbles[start + Half - 4 + i] = (byte)((last >> (4 * i)) & 0xF);
        }
    }

    private static int AddToChecksum(int crc, int nibble) => (crc >> 4) ^ (((crc ^ nibble) & 0xF) * 0x1081);

    private static string LowFirst(int value, int nibbles) =>
        string.Concat(Enumerable.Range(0, nibbles).Select(i => ((value >> (4 * i)) & 0xF).ToString("X", CultureInfo.InvariantCulture)));
}
