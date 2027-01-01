using Avalonia;
using Avalonia.Media;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// The arrow pad: one cap whose diagonals divide it into the four arrow keys (ti30x-look.md, Keys). <see cref="CaseDrawing"/>
/// draws the whole cap, so that no seam shows between the keys.
/// </summary>
internal static class ArrowPad
{
    public static readonly RoundedRect Cap = new(new Rect(490, 700, 199, 149), 21);

    private static readonly Geometry Shape = new RectangleGeometry(Cap.Rect, 21, 21);

    public static bool IsArrow(Ti30xKey key) => key is Ti30xKey.Left or Ti30xKey.Right or Ti30xKey.Up or Ti30xKey.Down;

    /// <summary>The bounds of the quarter; its centre lies inside it.</summary>
    public static Rect FindArea(Ti30xKey key) => FindQuarter(key).Bounds;

    /// <summary>The triangle between the centre of the pad and one side.</summary>
    public static Geometry FindQuarter(Ti30xKey key)
    {
        var pad = Cap.Rect;
        var (from, to) = key switch
        {
            Ti30xKey.Left => (pad.BottomLeft, pad.TopLeft),
            Ti30xKey.Right => (pad.TopRight, pad.BottomRight),
            Ti30xKey.Up => (pad.TopLeft, pad.TopRight),
            _ => (pad.BottomRight, pad.BottomLeft),
        };
        return Paint.Polygon(pad.Center, from, to);
    }

    /// <summary>The arrow key at a point of the drawing; each point of the pad belongs to exactly one.</summary>
    public static Ti30xKey? FindKey(Point point)
    {
        if (!Shape.FillContains(point))
        {
            return null;
        }

        var x = (point.X - Cap.Rect.Center.X) / Cap.Rect.Width;
        var y = (point.Y - Cap.Rect.Center.Y) / Cap.Rect.Height;
        if (Math.Abs(x) > Math.Abs(y))
        {
            return x < 0 ? Ti30xKey.Left : Ti30xKey.Right;
        }

        return y < 0 ? Ti30xKey.Up : Ti30xKey.Down;
    }
}
