using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Our own characters of 5 × 7 dots (INV-1). The normal font draws each dot as 2 × 2 in a place of 12 × 16, so that a
/// line holds 16 characters; the small font for numerators, denominators, and exponents draws them as they are in a
/// place of 6 × 8 (section Display). <c>⁻</c> is the short high negative sign, <c>ᴇ</c> the small E of EE, and
/// <c>*</c> stands for ×; <c>◂▸</c> is the sign of the toggle, <c>→</c> that of sto→, and <c>↑</c> <c>↓</c> mark the
/// items of a menu that lie above or below; <c>∠</c> and <c>θ</c> stand in the MODE menu; <c>√</c> is the root of a value
/// in one line. Classic has the thick slash <c>⁄</c>, <c>␣</c>, <c>^</c>, <c>²</c>, and the parts of <c>ˣ√</c> and <c>⁻¹</c>;
/// <c>⏨</c> is the narrow 10 of 10□, low in its place (p. 29).
/// <c>Σ</c> and <c>Π</c> are the signs of sum and prod, <c>σ</c>, <c>ȳ</c>, and x with a bar names of the statistics, and <c>³</c> stands in the equation of a cubic. <c>≤</c> and <c>&gt;</c> stand in messages, and <c>…</c> where a sum is cut off. Behind an angle stand <c>°</c>, <c>′</c>, <c>″</c>, and <c>ʳ</c> and <c>ᵍ</c>, small and high in their places.
/// </summary>
internal sealed class DotFont
{
    public const int GlyphColumns = 5;
    public const int GlyphRows = 7;

    /// <summary>◂▸ in one place, as in the menu math and at the end of an entry (p. 20, 23).</summary>
    public const char ToggleInOnePlace = '\uE000';

    /// <summary>⁻¹ in one place, as in the names of functions (p. 27).</summary>
    public const char InverseInOnePlace = '\uE001';

    /// <summary>x with a bar, the mean, in one place (p. 35).</summary>
    public const char MeanInOnePlace = '\uE002';

    public static readonly DotFont Large = new(2, 12, 16, 1, 1);
    public static readonly DotFont Small = new(1, 6, 8, 0, 0);

    /// <summary>The small characters in the wider places of the data editor (section Measures of the data editor).</summary>
    public static readonly DotFont Editor = new(1, 8, 12, 1, 2);

    /// <summary>
    /// The lock before a formula of a list, 9 × 9 dots of our own (INV-1): too wide for a character, it stands one column and
    /// one row inside its place of the edit line (section Measures of the list formulas).
    /// </summary>
    private static readonly ImmutableArray<string> Lock =
    [
        "..#####..",
        ".##...##.",
        ".#.....#.",
        ".#.....#.",
        "#########",
        "####.####",
        "####.####",
        "#########",
        "#########",
    ];

    private static readonly FrozenDictionary<char, string> Glyphs = new Dictionary<char, string[]>
    {
        [' '] = [".....", ".....", ".....", ".....", ".....", ".....", "....."],
        ['0'] = [".###.", "#...#", "#...#", "#.#.#", "#...#", "#...#", ".###."],
        ['1'] = ["..#..", ".##..", "#.#..", "..#..", "..#..", "..#..", "#####"],
        ['2'] = [".###.", "#...#", "....#", "..##.", ".#...", "#....", "#####"],
        ['3'] = [".###.", "#...#", "....#", "..##.", "....#", "#...#", ".###."],
        ['4'] = ["...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#."],
        ['5'] = ["#####", "#....", "####.", "....#", "....#", "#...#", ".###."],
        ['6'] = [".###.", "#....", "#....", "####.", "#...#", "#...#", ".###."],
        ['7'] = ["#####", "....#", "...#.", "..#..", "..#..", "..#..", "..#.."],
        ['8'] = [".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###."],
        ['9'] = [".###.", "#...#", "#...#", ".####", "....#", "....#", ".###."],
        ['.'] = [".....", ".....", ".....", ".....", ".....", ".##..", ".##.."],
        [','] = [".....", ".....", ".....", ".....", ".##..", "..#..", ".#..."],
        [':'] = [".....", ".##..", ".##..", ".....", ".##..", ".##..", "....."],
        ['+'] = [".....", "..#..", "..#..", "#####", "..#..", "..#..", "....."],
        ['-'] = [".....", ".....", ".....", "#####", ".....", ".....", "....."],
        ['⁻'] = [".....", ".....", ".###.", ".....", ".....", ".....", "....."],
        ['*'] = [".....", "..#..", "#.#.#", ".###.", "#.#.#", "..#..", "....."],
        ['/'] = [".....", "....#", "...#.", "..#..", ".#...", "#....", "....."],
        ['('] = ["...#.", "..#..", ".#...", ".#...", ".#...", "..#..", "...#."],
        [')'] = [".#...", "..#..", "...#.", "...#.", "...#.", "..#..", ".#..."],
        ['?'] = [".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.."],
        ['!'] = ["..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#.."],
        ['%'] = ["##...", "##..#", "...#.", "..#..", ".#...", "#..##", "...##"],
        ['▸'] = [".....", "#....", "##...", "###..", "##...", "#....", "....."],
        ['◂'] = [".....", "..#..", ".##..", "###..", ".##..", "..#..", "....."],
        ['→'] = [".....", "..#..", "...#.", "#####", "...#.", "..#..", "....."],
        ['↑'] = ["..#..", ".###.", "#.#.#", "..#..", "..#..", "..#..", "..#.."],
        ['↓'] = ["..#..", "..#..", "..#..", "..#..", "#.#.#", ".###.", "..#.."],
        ['='] = [".....", ".....", "#####", ".....", "#####", ".....", "....."],
        ['√'] = ["..###", "..#..", "..#..", "..#..", "#.#..", ".##..", "..#.."],
        ['⁄'] = ["...##", "...##", "..##.", "..##.", ".##..", "##...", "##..."],
        ['␣'] = [".....", ".....", ".....", ".....", ".....", "#...#", "#####"],
        ['^'] = ["..#..", ".#.#.", "#...#", ".....", ".....", ".....", "....."],
        ['ˣ'] = ["..#.#", "...#.", "..#.#", ".....", ".....", ".....", "....."],
        ['¹'] = [".#...", "##...", ".#...", ".#...", ".....", ".....", "....."],
        ['²'] = ["##...", "..#..", ".#...", "###..", ".....", ".....", "....."],
        ['³'] = ["##...", "..#..", "##...", "..#..", "##...", ".....", "....."],
        ['⏨'] = [".....", ".....", "#.###", "#.#.#", "#.#.#", "#.#.#", "#.###"],
        ['°'] = [".##..", "#..#.", "#..#.", ".##..", ".....", ".....", "....."],
        ['′'] = ["..#..", "..#..", ".#...", ".....", ".....", ".....", "....."],
        ['″'] = [".#.#.", ".#.#.", "#.#..", ".....", ".....", ".....", "....."],
        ['ʳ'] = ["#.#..", "##.#.", "#....", "#....", ".....", ".....", "....."],
        ['ᵍ'] = [".###.", "#..#.", ".###.", "...#.", ".##..", ".....", "....."],
        [MeanInOnePlace] = ["#####", ".....", "#...#", ".#.#.", "..#..", ".#.#.", "#...#"],
        ['ȳ'] = ["#####", ".....", "#...#", "#...#", ".####", "....#", ".###."],
        ['σ'] = [".....", ".....", ".####", "#..#.", "#...#", "#...#", ".###."],
        ['≥'] = ["#....", ".##..", "...##", ".##..", "#....", ".....", "#####"],
        ['≤'] = ["....#", "..##.", "##...", "..##.", "....#", ".....", "#####"],
        ['>'] = ["#....", ".#...", "..#..", "...#.", "..#..", ".#...", "#...."],
        ['…'] = [".....", ".....", ".....", ".....", ".....", ".....", "#.#.#"],
        [ToggleInOnePlace] = [".....", ".#.#.", "##.##", "##.##", "##.##", ".#.#.", "....."],
        [InverseInOnePlace] = ["...#.", "..##.", "##.#.", "...#.", ".....", ".....", "....."],
        ['∠'] = [".....", "....#", "...#.", "..#..", ".#...", "#....", "#####"],
        ['θ'] = [".###.", "#...#", "#...#", "#####", "#...#", "#...#", ".###."],
        ['Σ'] = ["#####", "#...#", ".#...", "..#..", ".#...", "#...#", "#####"],
        ['Π'] = ["#####", ".#.#.", ".#.#.", ".#.#.", ".#.#.", ".#.#.", ".#.#."],
        ['π'] = [".....", "#####", ".#.#.", ".#.#.", ".#.#.", ".#.#.", "#..#."],
        ['ᴇ'] = [".....", ".....", "####.", "#....", "###..", "#....", "####."],
        ['A'] = [".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
        ['B'] = ["####.", "#...#", "#...#", "####.", "#...#", "#...#", "####."],
        ['C'] = [".###.", "#...#", "#....", "#....", "#....", "#...#", ".###."],
        ['D'] = ["###..", "#..#.", "#...#", "#...#", "#...#", "#..#.", "###.."],
        ['E'] = ["#####", "#....", "#....", "####.", "#....", "#....", "#####"],
        ['F'] = ["#####", "#....", "#....", "####.", "#....", "#....", "#...."],
        ['G'] = [".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".####"],
        ['H'] = ["#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
        ['I'] = [".###.", "..#..", "..#..", "..#..", "..#..", "..#..", ".###."],
        ['J'] = ["..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##.."],
        ['K'] = ["#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#"],
        ['L'] = ["#....", "#....", "#....", "#....", "#....", "#....", "#####"],
        ['M'] = ["#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#"],
        ['N'] = ["#...#", "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#"],
        ['O'] = [".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
        ['P'] = ["####.", "#...#", "#...#", "####.", "#....", "#....", "#...."],
        ['Q'] = [".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#"],
        ['R'] = ["####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#"],
        ['S'] = [".####", "#....", "#....", ".###.", "....#", "....#", "####."],
        ['T'] = ["#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.."],
        ['U'] = ["#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
        ['V'] = ["#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#.."],
        ['W'] = ["#...#", "#...#", "#...#", "#.#.#", "#.#.#", "#.#.#", ".#.#."],
        ['X'] = ["#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#"],
        ['Y'] = ["#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.."],
        ['Z'] = ["#####", "....#", "...#.", "..#..", ".#...", "#....", "#####"],
        ['a'] = [".....", ".....", ".###.", "....#", ".####", "#...#", ".####"],
        ['b'] = ["#....", "#....", "#.##.", "##..#", "#...#", "#...#", "####."],
        ['c'] = [".....", ".....", ".###.", "#....", "#....", "#...#", ".###."],
        ['d'] = ["....#", "....#", ".##.#", "#..##", "#...#", "#...#", ".####"],
        ['e'] = [".....", ".....", ".###.", "#...#", "#####", "#....", ".###."],
        ['f'] = ["..##.", ".#..#", ".#...", "###..", ".#...", ".#...", ".#..."],
        ['g'] = [".....", ".####", "#...#", "#...#", ".####", "....#", ".###."],
        ['h'] = ["#....", "#....", "#.##.", "##..#", "#...#", "#...#", "#...#"],
        ['i'] = ["..#..", ".....", ".##..", "..#..", "..#..", "..#..", ".###."],
        ['j'] = ["...#.", ".....", "..##.", "...#.", "...#.", "#..#.", ".##.."],
        ['k'] = ["#....", "#....", "#..#.", "#.#..", "##...", "#.#..", "#..#."],
        ['l'] = [".##..", "..#..", "..#..", "..#..", "..#..", "..#..", ".###."],
        ['m'] = [".....", ".....", "##.#.", "#.#.#", "#.#.#", "#...#", "#...#"],
        ['n'] = [".....", ".....", "#.##.", "##..#", "#...#", "#...#", "#...#"],
        ['o'] = [".....", ".....", ".###.", "#...#", "#...#", "#...#", ".###."],
        ['p'] = [".....", ".....", "####.", "#...#", "####.", "#....", "#...."],
        ['q'] = [".....", ".....", ".####", "#...#", ".####", "....#", "....#"],
        ['r'] = [".....", ".....", "#.##.", "##..#", "#....", "#....", "#...."],
        ['s'] = [".....", ".....", ".####", "#....", ".###.", "....#", "####."],
        ['t'] = [".#...", ".#...", "###..", ".#...", ".#...", ".#..#", "..##."],
        ['u'] = [".....", ".....", "#...#", "#...#", "#...#", "#..##", ".##.#"],
        ['v'] = [".....", ".....", "#...#", "#...#", "#...#", ".#.#.", "..#.."],
        ['w'] = [".....", ".....", "#...#", "#...#", "#.#.#", "#.#.#", ".#.#."],
        ['x'] = [".....", ".....", "#...#", ".#.#.", "..#..", ".#.#.", "#...#"],
        ['y'] = [".....", ".....", "#...#", "#...#", ".####", "....#", ".###."],
        ['z'] = [".....", ".....", "#####", "...#.", "..#..", ".#...", "#####"],
    }.ToFrozenDictionary(glyph => glyph.Key, glyph => string.Concat(glyph.Value));

    private DotFont(int scale, int width, int height, int left, int top)
    {
        Scale = scale;
        Width = width;
        Height = height;
        GlyphLeft = left;
        GlyphTop = top;
    }

    /// <summary>The size of one dot of a character.</summary>
    public int Scale { get; }

    /// <summary>The width of the place of a character.</summary>
    public int Width { get; }

    /// <summary>The height of the place of a character.</summary>
    public int Height { get; }

    /// <summary>The rows of the place above the middle, where fraction bars stand.</summary>
    public int Up => Height / 2;

    /// <summary>The rows of the place from the middle down.</summary>
    public int Down => Height - Up;

    /// <summary>Where the character starts in its place.</summary>
    public int GlyphLeft { get; }

    public int GlyphTop { get; }

    public static bool CanDraw(char character) => Glyphs.ContainsKey(character);

    /// <summary>The text with one character for each place: ◂▸ and x with a bar take one.</summary>
    public static string InPlaces(string text) => text
        .Replace(Symbol.Toggle, $"{ToggleInOnePlace}", StringComparison.Ordinal)
        .Replace(Statistics.MeanX, $"{MeanInOnePlace}", StringComparison.Ordinal);

    /// <summary>The dots of a character, in the units of the 5 × 7 drawing.</summary>
    public static bool IsSet(char character, int column, int row) =>
        (Glyphs.TryGetValue(character, out var rows)
            ? rows
            : throw new ArgumentOutOfRangeException(nameof(character), character, "The font has no such character."))
        [(row * GlyphColumns) + column] == '#';

    /// <summary>Draws a character into its place, whose upper left corner is given.</summary>
    public void Draw(Picture picture, char character, int left, int top)
    {
        for (var row = 0; row < GlyphRows; row++)
        {
            for (var column = 0; column < GlyphColumns; column++)
            {
                if (IsSet(character, column, row))
                {
                    picture.Fill(
                        left + GlyphLeft + (column * Scale), top + GlyphTop + (row * Scale), Scale, Scale);
                }
            }
        }
    }

    /// <summary>Draws the lock into the line of the edit line whose upper left corner is given.</summary>
    public static void DrawLock(Picture picture, int left, int top)
    {
        for (var row = 0; row < Lock.Length; row++)
        {
            for (var column = 0; column < Lock[row].Length; column++)
            {
                if (Lock[row][column] == '#')
                {
                    picture.Set(left + 1 + column, top + 1 + row);
                }
            }
        }
    }

    /// <summary>Draws a text from its left end; returns the width.</summary>
    public int DrawText(Picture picture, string text, int left, int top)
    {
        foreach (var character in text)
        {
            Draw(picture, character, left, top);
            left += Width;
        }

        return text.Length * Width;
    }
}
