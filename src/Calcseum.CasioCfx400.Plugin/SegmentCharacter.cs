using Avalonia;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The segments of one place of the LCD, in a box of its width and height, with ends cut at an angle (cfx400-look.md,
/// Display). The usual names: a at the top, b and c on the right, d at the bottom, e and f on the left, g in the
/// middle. A place of 14 segments splits g into a left half g and a right half h, and adds i above and l below in the
/// middle, the diagonals j (upper left), k (upper right), m (lower left), and n (lower right): own choice, so that the
/// letters of the days and the modes can be read.
/// </summary>
internal sealed class SegmentCharacter
{
    private const double Gap = 0.5;

    private readonly Dictionary<char, Geometry> _segments = [];

    /// <param name="box">Where the place is, in the units of cfx400-look.md.</param>
    /// <param name="stroke">The width of a segment.</param>
    public SegmentCharacter(Rect box, double stroke, bool hasFourteen = false)
    {
        Box = box;
        Stroke = stroke;
        var (left, right) = (box.Left + (stroke / 2), box.Right - (stroke / 2));
        var (top, middle, bottom) = (box.Top + (stroke / 2), box.Center.Y, box.Bottom - (stroke / 2));
        var center = box.Center.X;
        _segments['a'] = Across(left, right, top, stroke);
        _segments['b'] = Upright(right, top, middle, stroke);
        _segments['c'] = Upright(right, middle, bottom, stroke);
        _segments['d'] = Across(left, right, bottom, stroke);
        _segments['e'] = Upright(left, middle, bottom, stroke);
        _segments['f'] = Upright(left, top, middle, stroke);
        if (!hasFourteen)
        {
            _segments['g'] = Across(left, right, middle, stroke);
            return;
        }

        _segments['g'] = Across(left, center, middle, stroke);
        _segments['h'] = Across(center, right, middle, stroke);
        _segments['i'] = Upright(center, top, middle, stroke);
        _segments['l'] = Upright(center, middle, bottom, stroke);
        var thin = stroke * 0.8;
        var (inLeft, inRight) = (left + stroke, right - stroke);
        var (inTop, inBottom) = (top + stroke, bottom - stroke);
        var (nearLeft, nearRight) = (center - stroke, center + stroke);
        var (aboveMiddle, belowMiddle) = (middle - stroke, middle + stroke);
        _segments['j'] = Diagonal(new(inLeft, inTop), new(nearLeft, aboveMiddle), thin);
        _segments['k'] = Diagonal(new(inRight, inTop), new(nearRight, aboveMiddle), thin);
        _segments['m'] = Diagonal(new(inLeft, inBottom), new(nearLeft, belowMiddle), thin);
        _segments['n'] = Diagonal(new(inRight, inBottom), new(nearRight, belowMiddle), thin);
    }

    public Rect Box { get; }

    public double Stroke { get; }

    /// <summary>The segments of 7 places (cfx400-behaviour.md: the hex digits <c>A b C d E F</c>).</summary>
    public static string LitSegments(char character) => character switch
    {
        '0' => "abcdef",
        '1' => "bc",
        '2' => "abdeg",
        '3' => "abcdg",
        '4' => "bcfg",
        '5' => "acdfg",
        '6' => "acdefg",
        '7' => "abcf", // With f, as on the MG-880 of Casio: own choice.
        '8' => "abcdefg",
        '9' => "abcdfg",
        'A' => "abcefg",
        'b' => "cdefg",
        'C' => "adef",
        'd' => "bcdeg",
        'E' => "adefg",
        'F' => "aefg",
        '-' => "g",
        ' ' => "",
        _ => throw new ArgumentOutOfRangeException(nameof(character), character, "The display cannot show this character."),
    };

    /// <summary>The segments of 14 places: the days, the modes, and the digits of <c>C1</c> and <c>C2</c>.</summary>
    public static string LitSegmentsOfFourteen(char character) => character switch
    {
        'A' => "abcefgh",
        'C' => "adef",
        'D' => "abcdil",
        'E' => "adefg",
        'F' => "aefg",
        'H' => "bcefgh",
        'L' => "def",
        'M' => "bcefjk",
        'O' => "abcdef",
        'R' => "abefghn",
        'S' => "acdfgh",
        'T' => "ail",
        'U' => "bcdef",
        'W' => "bcefmn",
        '1' => "bc",
        '2' => "abdegh",
        ' ' => "",
        _ => throw new ArgumentOutOfRangeException(nameof(character), character, "The display cannot show this character."),
    };

    public Geometry this[char segment] => _segments[segment];

    public void Draw(DrawingContext context, IBrush brush, string segments)
    {
        foreach (var segment in segments)
        {
            context.DrawGeometry(brush, null, _segments[segment]);
        }
    }

    /// <summary>A horizontal segment between the middles of the uprights, or a minus sign alone.</summary>
    public static Geometry Across(double left, double right, double y, double stroke)
    {
        var (half, start, end) = (stroke / 2, left + Gap, right - Gap);
        return Paint.Polygon(
            new(start, y), new(start + half, y - half), new(end - half, y - half), new(end, y), new(end - half, y + half),
            new(start + half, y + half));
    }

    private static Geometry Upright(double x, double top, double bottom, double stroke)
    {
        var (half, start, end) = (stroke / 2, top + Gap, bottom - Gap);
        return Paint.Polygon(
            new(x, start), new(x + half, start + half), new(x + half, end - half), new(x, end), new(x - half, end - half),
            new(x - half, start + half));
    }

    private static Geometry Diagonal(Point from, Point to, double width)
    {
        var half = width / 2;
        return Paint.Polygon(new(from.X - half, from.Y), new(from.X + half, from.Y), new(to.X + half, to.Y), new(to.X - half, to.Y));
    }
}
