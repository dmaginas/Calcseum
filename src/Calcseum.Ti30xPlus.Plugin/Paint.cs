using Avalonia;
using Avalonia.Media;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>Creates the brushes, pens, and areas of the drawing.</summary>
internal static class Paint
{
    public static IBrush Solid(string color, double opacity = 1) =>
        new SolidColorBrush(Color.Parse(color), opacity).ToImmutable();

    /// <summary>A brush that changes evenly from the upper edge of the area down to a part of its height.</summary>
    public static IBrush Gradient(string top, string below, double end) => new LinearGradientBrush
    {
        StartPoint = RelativePoint.TopLeft,
        EndPoint = new RelativePoint(0, end, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Color.Parse(top), 0), new GradientStop(Color.Parse(below), 1) },
    }.ToImmutable();

    /// <summary>A line whose ends are cut straight.</summary>
    public static IPen Line(IBrush brush, double width) =>
        new Pen(brush, width, lineJoin: PenLineJoin.Miter, miterLimit: 3).ToImmutable();

    public static Geometry Polygon(params Point[] corners) => new PolylineGeometry(corners, isFilled: true);
}
