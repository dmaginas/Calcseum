using System.Text;

namespace Calcseum.Hp48gx;

/// <summary>
/// The two kinds of object files of the HP 48 (hp48gx-objects.md, sections 1 and 2): their headers, the size of an object,
/// the packing of nibbles into bytes, and the translation of a text file. It knows nothing of the machine.
/// </summary>
internal static class ObjectFile
{
    /// <summary>Larger files are refused before they are read (hp48gx-objects.md, 9).</summary>
    public const int LongestFile = 512 * 1024;

    public const string BinaryHeader = "HPHP48-";
    public const string TextHeader = "%%HP:";
    private const string Hp49Header = "HPHP49-";

    /// <summary>The header and the revision letter.</summary>
    public const int BinaryHeaderLength = 8;

    public const int Semi = 0x0312B;

    // Prologues (hp48gx-objects.md, 1.3).
    public const int SystemBinary = 0x02911, Real = 0x02933, LongReal = 0x02955, Complex = 0x02977, LongComplex = 0x0299D,
        Character = 0x029BF, Array = 0x029E8, LinkedArray = 0x02A0A, String = 0x02A2C, BinaryInteger = 0x02A4E,
        List = 0x02A74, Directory = 0x02A96, Algebraic = 0x02AB8, Unit = 0x02ADA, Tagged = 0x02AFC, Graphics = 0x02B1E,
        Library = 0x02B40, Backup = 0x02B62, LibraryData = 0x02B88, AccessPointer = 0x02BAA, External2 = 0x02BCC,
        External3 = 0x02BEE, External4 = 0x02C10, Program = 0x02D9D, Code = 0x02DCC, GlobalName = 0x02E48,
        LocalName = 0x02E6D, RomPointer = 0x02E92;

    /// <summary>Where the RAM starts. A composite in a file must not point there (P 2.5; hp48gx-objects.md, 9).</summary>
    private const int RamStart = 0x80000;

    /// <summary>Deeper objects are taken as damaged, so that the walk cannot run out of stack.</summary>
    private const int DeepestNesting = 256;

    /// <summary>The empty directory: prologue, attachments, offset, end marker (hp48gx-objects.md, 1.5).</summary>
    private const int EmptyDirectorySize = 18;

    /// <summary>Trigraphs for the codes 128 to 255 (hp48gx-objects.md, 2.3). Code 216 is read both ways (gap 4).</summary>
    private static readonly Dictionary<string, int> Trigraphs = new()
    {
        ["<)"] = 128, ["x-"] = 129, [".V"] = 130, ["v/"] = 131, [".S"] = 132, ["GS"] = 133, ["|>"] = 134, ["pi"] = 135,
        [".d"] = 136, ["<="] = 137, [">="] = 138, ["=/"] = 139, ["Ga"] = 140, ["->"] = 141, ["<-"] = 142, ["|v"] = 143,
        ["|^"] = 144, ["Gg"] = 145, ["Gd"] = 146, ["Ge"] = 147, ["Gn"] = 148, ["Gh"] = 149, ["Gl"] = 150, ["Gr"] = 151,
        ["Gs"] = 152, ["Gt"] = 153, ["Gw"] = 154, ["GD"] = 155, ["PI"] = 156, ["GW"] = 157, ["[]"] = 158, ["oo"] = 159,
        ["<<"] = 171, ["^o"] = 176, ["Gm"] = 181, [">>"] = 187, [".x"] = 215, ["O/"] = 216, ["0/"] = 216, ["Gb"] = 223,
        [":-"] = 247,
    };

    /// <summary>Reads a file: a binary object, a text to parse, or the reason why it holds no object.</summary>
    public static LoadedFile Read(byte[] file)
    {
        if (file.Length > LongestFile)
        {
            return LoadedFile.Refused($"The file is larger than {LongestFile / 1024} KB.");
        }

        if (StartsWith(file, Hp49Header))
        {
            return LoadedFile.Refused("The file holds an object of the HP 49, not of the HP 48.");
        }

        if (StartsWith(file, BinaryHeader) && file.Length >= BinaryHeaderLength)
        {
            return ReadBinary(file);
        }

        if (StartsWith(file, TextHeader))
        {
            return ReadText(file);
        }

        return LoadedFile.Refused($"The file starts neither with {BinaryHeader} nor with {TextHeader}, so it holds no object of the HP 48.");
    }

    /// <summary>The file of a save: the header with the revision, then the object; an odd count of nibbles ends with a 0.</summary>
    public static byte[] Write(char revision, ReadOnlySpan<byte> nibbles)
    {
        var file = new byte[BinaryHeaderLength + ((nibbles.Length + 1) / 2)];
        Encoding.ASCII.GetBytes(BinaryHeader + revision).CopyTo(file, 0);
        for (var i = 0; i < nibbles.Length; i++)
        {
            file[BinaryHeaderLength + (i / 2)] |= (byte)(nibbles[i] << (4 * (i % 2)));
        }

        return file;
    }

    /// <summary>
    /// The size of the object at this address in nibbles (hp48gx-objects.md, 1.3 to 1.5), or null if a prologue is unknown
    /// or the object reaches the end.
    /// </summary>
    /// <param name="read">Reads the nibble at an address.</param>
    /// <param name="end">The first address that does not belong to the object any more.</param>
    /// <param name="isFromFile">Whether a pointer to the RAM inside a composite makes the object damaged.</param>
    public static int? Size(Func<int, int> read, int address, int end, bool isFromFile) =>
        new Walker(read, end, isFromFile).Size(address, 0);

    /// <summary>Whether the object is a primitive code object: its first 5 nibbles are its address + 5 (P 3.1.16).</summary>
    public static bool IsPrimitive(Func<int, int> read, int address) => ReadNumber(read, address, 5) == address + 5;

    public static int ReadNumber(Func<int, int> read, int address, int nibbles)
    {
        var value = 0;
        for (var i = 0; i < nibbles; i++)
        {
            value |= read(address + i) << (4 * i);
        }

        return value;
    }

    /// <summary>Translates the text after the header by its translation mode (hp48gx-objects.md, 2.2 and 2.3).</summary>
    internal static LoadedFile ReadText(byte[] file)
    {
        var headerEnd = FindHeaderEnd(file);
        var header = Encoding.Latin1.GetString(file, TextHeader.Length, headerEnd - TextHeader.Length);
        var mode = FindField(header, 'T') switch
        {
            null => 1,
            [var digit] when digit is >= '0' and <= '3' => digit - '0',
            _ => -1,
        };
        if (mode < 0)
        {
            return LoadedFile.Refused("The header of the text names an unknown translation mode T.");
        }

        char? mark = FindField(header, 'F') switch
        {
            null => null,
            "." => '.',
            "," => ',',
            _ => '?',
        };
        if (mark == '?')
        {
            return LoadedFile.Refused("The header of the text names an unknown fraction mark F.");
        }

        var start = headerEnd < file.Length && file[headerEnd] == ';' ? headerEnd + 1 : headerEnd;
        var characters = new List<byte>();
        var origins = new List<int>();
        var highest = mode == 2 ? 159 : 255;
        for (var i = start; i < file.Length;)
        {
            var (code, length) = Translate(file, i, mode, highest);
            characters.Add((byte)code);
            origins.Add(i);
            i += length;
        }

        return new LoadedFile(null, new TextFile(file, [.. characters], [.. origins], mark), null);
    }

    private static (int Code, int Length) Translate(byte[] file, int i, int mode, int highest)
    {
        if (mode >= 1 && file[i] == '\r' && i + 1 < file.Length && file[i + 1] == '\n')
        {
            return ('\n', 2);
        }

        if (mode < 2 || file[i] != '\\' || i + 1 >= file.Length)
        {
            return (file[i], 1);
        }

        if (file[i + 1] == '\\')
        {
            return ('\\', 2);
        }

        if (i + 3 < file.Length && IsDigit(file[i + 1]) && IsDigit(file[i + 2]) && IsDigit(file[i + 3]))
        {
            var code = ((file[i + 1] - '0') * 100) + ((file[i + 2] - '0') * 10) + (file[i + 3] - '0');
            if (code <= highest)
            {
                return (code, 4);
            }
        }

        if (i + 2 < file.Length && Trigraphs.TryGetValue(Encoding.Latin1.GetString(file, i + 1, 2), out var trigraph)
            && trigraph <= highest)
        {
            return (trigraph, 3);
        }

        return (file[i], 1);
    }

    private static bool IsDigit(byte character) => character is >= (byte)'0' and <= (byte)'9';

    /// <summary>The header ends at its first semicolon, or at the end of its line if it has none (hp48gx-objects.md, 9).</summary>
    private static int FindHeaderEnd(byte[] file)
    {
        for (var i = TextHeader.Length; i < file.Length; i++)
        {
            if (file[i] is (byte)';' or (byte)'\n' or (byte)'\r')
            {
                return i;
            }
        }

        return file.Length;
    }

    /// <summary>The value in the parentheses of a field such as <c>T(3)</c>, or null if the header does not have it.</summary>
    private static string? FindField(string header, char name)
    {
        for (var i = 0; i + 1 < header.Length; i++)
        {
            if (header[i] == name && header[i + 1] == '(')
            {
                var close = header.IndexOf(')', i + 2);
                return close < 0 ? header[(i + 2)..] + "?" : header[(i + 2)..close];
            }
        }

        return null;
    }

    private static LoadedFile ReadBinary(byte[] file)
    {
        var nibbles = new byte[(file.Length - BinaryHeaderLength) * 2];
        Nibbles.Unpack(file.AsSpan(BinaryHeaderLength), nibbles);
        if (nibbles.Length < 5)
        {
            return LoadedFile.Refused("The file has a header, but no object.");
        }

        var prologue = ReadNumber(i => nibbles[i], 0, 5);
        if (!IsKnownPrologue(prologue))
        {
            return LoadedFile.Refused($"The object in the file has the unknown prologue {prologue:X5}.");
        }

        // The bytes after the object are ignored (decision of the user, gap 2).
        return Size(i => nibbles[i], 0, nibbles.Length, isFromFile: true) is { } size
            ? new LoadedFile(nibbles[..size], null, null)
            : LoadedFile.Refused("The object in the file is damaged: it is shorter than its size, or it holds an unknown prologue or a pointer into the RAM.");
    }

    private static bool StartsWith(byte[] file, string text) =>
        file.Length >= text.Length && file.AsSpan(0, text.Length).SequenceEqual(Encoding.ASCII.GetBytes(text));

    public static bool IsKnownPrologue(int prologue) => prologue is SystemBinary or Real or LongReal or Complex
        or LongComplex or Character or Array or LinkedArray or String or BinaryInteger or List or Directory or Algebraic
        or Unit or Tagged or Graphics or Library or Backup or LibraryData or AccessPointer or External2 or External3
        or External4 or Program or Code or GlobalName or LocalName or RomPointer;

    private static bool IsComposite(int prologue) => prologue is List or Algebraic or Unit or Program;

    private static bool HasSizeField(int prologue) => prologue is Array or LinkedArray or String or BinaryInteger
        or Graphics or Library or Backup or LibraryData or External2 or External3 or External4 or Code;

    private static int? FixedSize(int prologue) => prologue switch
    {
        SystemBinary => 10,
        Real => 21,
        LongReal => 26,
        Complex => 37,
        LongComplex => 47,
        Character => 7,
        AccessPointer => 15,
        RomPointer => 11,
        _ => null,
    };

    private sealed class Walker(Func<int, int> read, int end, bool isFromFile)
    {
        public int? Size(int address, int depth)
        {
            if (depth > DeepestNesting || address + 5 > end)
            {
                return null;
            }

            var prologue = ReadNumber(read, address, 5);
            if (FixedSize(prologue) is { } fixedSize)
            {
                return Fits(address, fixedSize);
            }

            if (HasSizeField(prologue))
            {
                if (address + 10 > end)
                {
                    return null;
                }

                var field = ReadNumber(read, address + 5, 5);
                return field < 5 ? null : Fits(address, 5 + field);
            }

            return prologue switch
            {
                GlobalName or LocalName => NameSize(address),
                Tagged => TaggedSize(address, depth),
                Directory => DirectorySize(address, depth),
                _ when IsComposite(prologue) => CompositeSize(address, depth),
                _ => null,
            };
        }

        private int? Fits(int address, int size) => address + size <= end ? size : null;

        private int? NameSize(int address) =>
            address + 7 > end ? null : Fits(address, 7 + (2 * ReadNumber(read, address + 5, 2)));

        private int? TaggedSize(int address, int depth)
        {
            if (address + 7 > end)
            {
                return null;
            }

            var tag = 7 + (2 * ReadNumber(read, address + 5, 2));
            return Size(address + tag, depth + 1) is { } inner ? tag + inner : null;
        }

        private int? CompositeSize(int address, int depth)
        {
            var position = address + 5;
            while (position + 5 <= end)
            {
                var element = ReadNumber(read, position, 5);
                if (element == Semi)
                {
                    return position + 5 - address;
                }

                if (IsKnownPrologue(element))
                {
                    if (Size(position, depth + 1) is not { } size)
                    {
                        return null;
                    }

                    position += size;
                }
                else if (isFromFile && element >= RamStart)
                {
                    return null;
                }
                else
                {
                    position += 5;
                }
            }

            return null;
        }

        private int? DirectorySize(int address, int depth)
        {
            if (address + EmptyDirectorySize > end)
            {
                return null;
            }

            var offsetField = address + 8;
            var offset = ReadNumber(read, offsetField, 5);
            if (offset == 0)
            {
                return EmptyDirectorySize;
            }

            // The last name lies behind the end marker.
            var name = offsetField + offset;
            if (name < address + EmptyDirectorySize || name + 2 > end)
            {
                return null;
            }

            var content = name + 2 + (2 * ReadNumber(read, name, 2)) + 2;
            return Size(content, depth + 1) is { } size ? content + size - address : null;
        }
    }
}

/// <summary>What a file holds: the nibbles of a binary object, a text to parse, or the reason why it holds no object.</summary>
internal sealed record LoadedFile(byte[]? Nibbles, TextFile? Text, string? Reason)
{
    public static LoadedFile Refused(string reason) => new(null, null, reason);
}

/// <summary>The translated text of a text file, with the place in the file of each character.</summary>
/// <param name="Mark">The fraction mark of the header, or null if the header has none.</param>
internal sealed record TextFile(byte[] File, byte[] Characters, int[] Origins, char? Mark)
{
    /// <summary>The characters for the parser: <c>.</c> and <c>,</c> are swapped outside of strings if the marks differ.</summary>
    public byte[] ForCalculator(char calculatorMark)
    {
        var characters = (byte[])Characters.Clone();
        if (Mark is not { } mark || mark == calculatorMark)
        {
            return characters;
        }

        var isInString = false;
        for (var i = 0; i < characters.Length; i++)
        {
            isInString ^= characters[i] == '"';
            if (!isInString)
            {
                characters[i] = characters[i] switch
                {
                    (byte)'.' => (byte)',',
                    (byte)',' => (byte)'.',
                    var other => other,
                };
            }
        }

        return characters;
    }

    /// <summary>Whether the text holds nothing but spaces and line ends.</summary>
    public bool IsEmpty => Array.TrueForAll(Characters, c => c is (byte)' ' or (byte)'\n' or (byte)'\r' or (byte)'\t');

    /// <summary>The line and the column in the file of the character at this index of <see cref="Characters"/>, from 1.</summary>
    public (int Line, int Column) Position(int index)
    {
        var offset = index < 0 ? 0 : index < Origins.Length ? Origins[index] : File.Length;
        var line = 1;
        var lineStart = 0;
        for (var i = 0; i < offset; i++)
        {
            if (File[i] == '\n')
            {
                line++;
                lineStart = i + 1;
            }
        }

        return (line, offset - lineStart + 1);
    }
}
