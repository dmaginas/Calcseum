using Avalonia;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>Creates the fonts, brushes, pens, and shapes of the drawing.</summary>
internal static class Paint
{
    private const string AssetFolder = "avares://Calcseum.CasioCfx400.Plugin/Assets/Fonts";

    /// <summary>The plain sans serif of the labels; the same on every system.</summary>
    public static readonly Typeface Sans = new($"{AssetFolder}#Arimo");

    /// <summary>The italic letters of the formulas: x, y, e.</summary>
    public static readonly Typeface Serif = new($"{AssetFolder}#Tinos", FontStyle.Italic);

    public static IBrush Solid(string color, double opacity = 1) =>
        new SolidColorBrush(Color.Parse(color), opacity).ToImmutable();

    public static IPen Line(IBrush brush, double width, PenLineCap cap = PenLineCap.Flat) =>
        new Pen(brush, width, lineCap: cap, lineJoin: PenLineJoin.Miter, miterLimit: 2).ToImmutable();

    public static Geometry Polygon(params Point[] corners) => new PolylineGeometry(corners, isFilled: true);

    /// <summary>A rectangle whose upper corners have another radius than its lower ones.</summary>
    public static Geometry RoundedRect(Rect area, double top, double bottom)
    {
        var shape = new StreamGeometry();
        using var context = shape.Open();
        context.BeginFigure(new Point(area.Left + top, area.Top), isFilled: true);
        context.LineTo(new Point(area.Right - top, area.Top));
        Corner(context, new Point(area.Right, area.Top + top), top);
        context.LineTo(new Point(area.Right, area.Bottom - bottom));
        Corner(context, new Point(area.Right - bottom, area.Bottom), bottom);
        context.LineTo(new Point(area.Left + bottom, area.Bottom));
        Corner(context, new Point(area.Left, area.Bottom - bottom), bottom);
        context.LineTo(new Point(area.Left, area.Top + top));
        Corner(context, new Point(area.Left + top, area.Top), top);
        context.EndFigure(isClosed: true);
        return shape;
    }

    /// <summary>A quarter circle, clockwise, to the point given; nothing if the radius is 0.</summary>
    public static void Corner(StreamGeometryContext context, Point end, double radius)
    {
        if (radius > 0)
        {
            context.ArcTo(end, new Size(radius, radius), 0, isLargeArc: false, SweepDirection.Clockwise);
        }
        else
        {
            context.LineTo(end);
        }
    }
}
