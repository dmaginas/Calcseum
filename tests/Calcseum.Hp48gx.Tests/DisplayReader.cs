using System.Numerics;
using System.Text;

namespace Calcseum.Hp48gx.Tests;

/// <summary>The display over a short time: its last picture, and the pixels that blinked.</summary>
internal sealed class Screen
{
    private readonly bool[,] _isBlinking = new bool[Hp48gxPicture.Width, Hp48gxPicture.Height];

    public Screen(IReadOnlyList<Hp48gxPicture> pictures)
    {
        Picture = pictures[^1];
        for (var x = 0; x < Hp48gxPicture.Width; x++)
        {
            for (var y = 0; y < Hp48gxPicture.Height; y++)
            {
                _isBlinking[x, y] = pictures.Any(picture => picture[x, y] != Picture[x, y]);
            }
        }
    }

    public Hp48gxPicture Picture { get; }

    /// <summary>The pixels of one column from top to bottom, bit 0 is the first. Outside of the display all is light.</summary>
    public int Column(int x, int top, int height, bool isInverted = false) =>
        ReadBits(x, top, height, isInverted ? (column, row) => !Picture[column, row] : (column, row) => Picture[column, row]);

    public bool IsBlinking(int left, int width, int top, int height) =>
        Enumerable.Range(left, width).Any(x => ReadBits(x, top, height, (column, row) => _isBlinking[column, row]) != 0);

    public bool IsLight =>
        Enumerable.Range(0, Hp48gxPicture.Width).All(x => Column(x, 0, 32) == 0 && Column(x, 32, 32) == 0);

    /// <summary>The picture as text, for the message of a failed test.</summary>
    public string Draw()
    {
        var text = new StringBuilder();
        for (var y = 0; y < Hp48gxPicture.Height; y += 2)
        {
            for (var x = 0; x < Hp48gxPicture.Width; x++)
            {
                text.Append(" ▀▄█"[Column(x, y, 2)]);
            }

            text.AppendLine();
        }

        return text.ToString();
    }

    private static int ReadBits(int x, int top, int height, Func<int, int, bool> isSet)
    {
        var bits = 0;
        for (var row = 0; row < height; row++)
        {
            if (x < Hp48gxPicture.Width && top + row < Hp48gxPicture.Height && isSet(x, top + row))
            {
                bits |= 1 << row;
            }
        }

        return bits;
    }
}

/// <summary>The shape of a character as the program has drawn it, column by column.</summary>
internal sealed record Glyph(char Character, int[] Columns)
{
    public bool IsBlank => Array.TrueForAll(Columns, column => column == 0);
}

/// <summary>One of the three fonts of the program. The shapes are only in memory.</summary>
internal sealed class Font
{
    private readonly Dictionary<char, char> _sameShape = [];
    private readonly Dictionary<char, Glyph> _glyphs = [];

    /// <param name="glyphs">The first one of equal shapes stands for all of them.</param>
    public Font(int height, IEnumerable<Glyph> glyphs)
    {
        Height = height;
        var first = new Dictionary<string, char>();
        foreach (var glyph in glyphs)
        {
            var shape = string.Join(',', glyph.Columns);
            first.TryAdd(shape, glyph.Character);
            _sameShape[glyph.Character] = first[shape];
            _glyphs[glyph.Character] = glyph;
        }

        Shapes = [.. first.Values.Select(character => _glyphs[character])];
    }

    /// <summary>The distance of two lines.</summary>
    public int Height { get; }

    public IReadOnlyList<Glyph> Shapes { get; }

    /// <summary>The text as the reader gives it back: a zero and the letter O can have the same shape.</summary>
    public string Simplify(string text) => string.Concat(text.Select(c => _sameShape.GetValueOrDefault(c, c)));

    /// <summary>The columns of a text without the light ones at both ends; null if the font lacks a character.</summary>
    public int[]? Draw(string text)
    {
        if (!text.All(_glyphs.ContainsKey))
        {
            return null;
        }

        var columns = text.SelectMany(c => _glyphs[c].Columns).SkipWhile(column => column == 0).ToList();
        while (columns.Count > 0 && columns[^1] == 0)
        {
            columns.RemoveAt(columns.Count - 1);
        }

        return [.. columns];
    }
}

/// <summary>A line of text, with one space instead of several.</summary>
internal sealed record TextLine(string Text, Font Font);

/// <summary>
/// What the display says. <see cref="Lines"/> are the lines between the status area and the menu without the empty
/// ones, <see cref="Menu"/> the six labels. <c>▯</c> is a cell with an unknown shape, <c>◆</c> one that blinks.
/// </summary>
internal sealed record DisplayText(Screen Screen, TextLine[] Lines, string[] Menu, Font[] Fonts)
{
    /// <summary>
    /// Compares a label. In CANCL, the program draws each C as narrow as an opening parenthesis, so that the five
    /// letters fit; no label of the guides has a parenthesis.
    /// </summary>
    public Predicate<string> IsLabel(string label) =>
        actual => actual.Replace('(', 'C') == Fonts[0].Simplify(label).Replace('(', 'C');

    /// <summary>Whether a text stands anywhere in the display, in one of the fonts, dark or light.</summary>
    public bool Shows(string text) => Fonts.Any(font => font.Draw(text) is { Length: > 0 } columns
        && Enumerable.Range(0, Hp48gxPicture.Height - font.Height + 2).Any(top =>
            IsAt(columns, top, font.Height, isInverted: false) || IsAt(columns, top, font.Height, isInverted: true)));

    public override string ToString() =>
        $"{string.Join('\n', Lines.Select(line => line.Text))}\nmenu {string.Join(" | ", Menu)}\n{Screen.Draw()}";

    private bool IsAt(int[] columns, int top, int height, bool isInverted)
    {
        // The last row of a cell is the gap to the next line. A frame or a line may stand there.
        var mask = (1 << (height - 1)) - 1;
        var row = Enumerable.Range(0, Hp48gxPicture.Width)
            .Select(x => Screen.Column(x, top, height - 1, isInverted)).ToArray();
        return Enumerable.Range(0, Math.Max(0, row.Length - columns.Length + 1))
            .Any(left => !columns.Where((column, i) => row[left + i] != (column & mask)).Any());
    }
}

/// <summary>
/// Reads the text of the display. No document names the place of the fonts in the ROM, so the program itself draws
/// its characters first, and the reader compares the display with them (story 1 of the HP 48GX, Design Notes).
/// </summary>
internal sealed class DisplayReader
{
    private const char Unknown = '▯';
    private const char Cursor = '◆';
    private const int CellWidth = 6;
    private const int StackTop = 16;
    private const int MenuTop = 56;
    private const int MenuKeyWidth = 22;
    private const int LabelWidth = 21;

    /// <summary>
    /// The characters 128 to 159 of the HP 48; from 160 on they are those of Latin-1. 129, an x with a bar, is one
    /// character on the calculator but not here, so it is left out. A wrong one cannot make a case
    /// pass, because the cases have the characters of the guides.
    /// </summary>
    private const string SpecialCharacters = "∠▯∇√∫Σ▶π∂≤≥≠α→←↓↑γδεηθλρστωΔΠΩ■∞";

    private readonly Font[] _fonts;

    private DisplayReader(Font[] fonts) => _fonts = fonts;

    /// <summary>
    /// Types and runs a small program that draws characters in a line at the top of the display. It takes the first and
    /// the last code, a text that stands behind each character, and the size of the font.
    /// </summary>
    public static DisplayReader Learn(OriginalProgram program)
    {
        program.Press(
            "LS(−) α α RS(0) SPC A SPC B SPC T SPC S SPC LS(−) RS(−) RS(−) SPC "
            + "A SPC B SPC F O R SPC J SPC J SPC C H R SPC + SPC T SPC + SPC N E X T SPC "
            + "S SPC RS(0) G R O B SPC RS(0) L C D SPC 7 SPC F R E E Z E ENTER ' α Q STO");
        return new DisplayReader(
        [
            new Font(6, Sort(LearnSmallFont(program))),
            new Font(8, Sort(LearnFont(program, size: 2, height: 8))),
            new Font(10, Sort(LearnFont(program, size: 3, height: 10))),
        ]);
    }

    public DisplayText Read(Screen screen) => new(
        screen,
        ReadLines(screen),
        [.. Enumerable.Range(0, 6).Select(key => ReadLabel(screen, key * MenuKeyWidth))],
        _fonts);

    /// <summary>The cells of the two larger fonts all have the same width.</summary>
    private static List<Glyph> LearnFont(OriginalProgram program, int size, int height)
    {
        const int perPage = Hp48gxPicture.Width / CellWidth;
        var glyphs = new List<Glyph>();
        for (var first = 31; first < 256; first += perPage)
        {
            var last = Math.Min(first + perPage, 256) - 1;
            var screen = Draw(program, first, last, "", size);
            glyphs.AddRange(Enumerable.Range(first, last - first + 1).Select(code =>
                new Glyph(ToCharacter(code), ReadColumns(screen, (code - first) * CellWidth, CellWidth, 0, height))));
        }

        var shapes = glyphs.Where(glyph => char.IsAsciiLetterOrDigit(glyph.Character)).Select(glyph => string.Join(',', glyph.Columns));
        Assert.True(shapes.Distinct().Count() == 62, $"The characters of size {size} were not drawn as expected.");
        return glyphs;
    }

    /// <summary>
    /// The characters of the small font differ in width, so the text <c>|-|</c> stands behind each of them. A bar with
    /// this text shows how it looks.
    /// </summary>
    private static List<Glyph> LearnSmallFont(OriginalProgram program)
    {
        const int height = 6;
        const int perPage = 9;
        const string end = "α α RS(J) − RS(J) α";
        var sample = ReadColumns(Draw(program, '|', '|', end, size: 1), 0, Hp48gxPicture.Width, 0, height);
        var bar = Math.Max(1, Array.FindIndex(sample, 1, column => column != 0));
        var endColumns = sample[bar..(Array.FindLastIndex(sample, column => column != 0) + bar)];

        var glyphs = new List<Glyph>();
        for (var first = 32; first < 160; first += perPage)
        {
            var last = Math.Min(first + perPage, 160) - 1;
            var screen = Draw(program, first, last, end, size: 1);
            var columns = ReadColumns(screen, 0, Hp48gxPicture.Width + CellWidth, 0, height);
            var left = 0;
            for (var code = first; code <= last; code++)
            {
                var width = Enumerable.Range(1, CellWidth)
                    .FirstOrDefault(width => columns.AsSpan(Math.Min(left + width, columns.Length)).StartsWith(endColumns));
                Assert.True(width > 0, $"The small character {code} was not drawn as expected.\n{screen.Draw()}");
                glyphs.Add(new Glyph(ToCharacter(code), columns[left..(left + width)]));
                left += width + endColumns.Length;
            }
        }

        return glyphs;
    }

    private static Screen Draw(OriginalProgram program, int first, int last, string end, int size)
    {
        program.Press($"{first} SPC {last} SPC RS(−) {end} ▶ SPC {size} SPC α Q ENTER");
        var screen = new Screen([program.Emulator.ReadPicture()]);
        program.Press("ON");
        return screen;
    }

    private static int[] ReadColumns(Screen screen, int left, int width, int top, int height) =>
        [.. Enumerable.Range(left, width).Select(x => screen.Column(x, top, height))];

    /// <summary>The usual characters first: they stand for others with the same shape.</summary>
    private static IEnumerable<Glyph> Sort(IEnumerable<Glyph> glyphs) => glyphs
        .Where(glyph => glyph.Columns.Length > 0 && glyph.Character != Unknown)
        .OrderBy(glyph => glyph.Character switch
        {
            ' ' => 0,
            >= '0' and <= '9' => 1,
            >= 'A' and <= 'Z' => 2,
            < (char)127 => 3,
            _ => 4,
        });

    private static char ToCharacter(int code) => code switch
    {
        31 => '…',
        < 32 or 127 => Unknown,
        >= 128 and < 160 => SpecialCharacters[code - 128],
        _ => (char)code,
    };

    /// <summary>
    /// The lines have one of the two larger fonts, and small gaps can stand between them. Of all ways to divide the
    /// area, the one with the fewest unknown cells is right.
    /// </summary>
    private TextLine[] ReadLines(Screen screen)
    {
        var best = new (int Cost, TextLine[] Lines)?[MenuTop + 1];
        best[StackTop] = (0, []);
        for (var top = StackTop; top < MenuTop; top++)
        {
            if (best[top] is not var (cost, lines))
            {
                continue;
            }

            var dark = Enumerable.Range(0, Hp48gxPicture.Width).Count(x => screen.Column(x, top, 1) != 0);
            Improve(top + 1, cost + (100 * dark) + 1, lines);
            foreach (var font in _fonts.Skip(1).Where(font => top + font.Height <= MenuTop))
            {
                var text = ReadCells(screen, top, font);
                var next = text.Length == 0 ? lines : [.. lines, new TextLine(text, font)];
                Improve(top + font.Height, cost + (100 * text.Count(c => c == Unknown)) + 1, next);
            }
        }

        return best[MenuTop]!.Value.Lines;

        void Improve(int top, int cost, TextLine[] lines)
        {
            if (best[top] is not { } old || cost < old.Cost)
            {
                best[top] = (cost, lines);
            }
        }
    }

    private static string ReadCells(Screen screen, int top, Font font)
    {
        var text = new StringBuilder();
        for (var left = 0; left < Hp48gxPicture.Width; left += CellWidth)
        {
            var columns = ReadColumns(screen, left, CellWidth, top, font.Height);
            text.Append(screen.IsBlinking(left, CellWidth, top, font.Height)
                ? Cursor
                : font.Shapes.FirstOrDefault(glyph => glyph.Columns.AsSpan().SequenceEqual(columns))?.Character ?? Unknown);
        }

        return string.Join(' ', text.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// A label is light on dark, in the small font, somewhere in the middle of its field. The field of NO after the
    /// first start is one column narrower, so a light column at its right end is no bar.
    /// </summary>
    private string ReadLabel(Screen screen, int left)
    {
        var font = _fonts[0];
        if (ReadColumns(screen, left, LabelWidth, MenuTop, Hp48gxPicture.Height - MenuTop).All(column => column == 0))
        {
            return "";
        }

        var width = screen.Column(left + LabelWidth - 1, MenuTop, Hp48gxPicture.Height - MenuTop) == 0 ? LabelWidth - 1 : LabelWidth;
        return Enumerable.Range(MenuTop, Hp48gxPicture.Height - MenuTop - font.Height + 2)
            .Select(top => ReadLabel(font, [.. Enumerable.Range(left, width)
                .Select(x => screen.Column(x, top, font.Height - 1, isInverted: true))]))
            .MinBy(label => label.Cost).Text;
    }

    /// <summary>Finds the characters that explain all columns; as few as possible, because one can look like two others.</summary>
    private static (int Cost, string Text) ReadLabel(Font font, int[] columns)
    {
        var mask = (1 << (font.Height - 1)) - 1;
        var best = new (int Cost, string Text)[columns.Length + 1];
        best[^1] = (0, "");
        for (var x = columns.Length - 1; x >= 0; x--)
        {
            var rest = best[x + 1];
            best[x] = columns[x] == 0
                ? rest
                : (rest.Cost + (100 * BitOperations.PopCount((uint)columns[x])), Unknown + rest.Text);
            foreach (var glyph in font.Shapes.Where(glyph => !glyph.IsBlank))
            {
                var isHere = !glyph.Columns
                    .Where((column, i) => (column & mask) != (x + i < columns.Length ? columns[x + i] : 0)).Any();
                var after = best[Math.Min(x + glyph.Columns.Length, columns.Length)];
                if (isHere && after.Cost + 1 < best[x].Cost)
                {
                    best[x] = (after.Cost + 1, glyph.Character + after.Text);
                }
            }
        }

        return best[0];
    }
}
