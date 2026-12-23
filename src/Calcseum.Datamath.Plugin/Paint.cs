using Avalonia;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>Creates the brushes and pens of the drawing.</summary>
internal static class Paint
{
    public static IBrush Solid(string color, double opacity = 1) =>
        new SolidColorBrush(Color.Parse(color), opacity).ToImmutable();

    /// <summary>A line with round ends.</summary>
    public static IPen Line(IBrush brush, double width) =>
        new Pen(brush, width, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round).ToImmutable();

    public static IBrush Vertical(params (string Color, double Offset)[] stops) =>
        Gradient(new RelativePoint(0, 1, RelativeUnit.Relative), stops);

    public static IBrush Horizontal(params (string Color, double Offset)[] stops) =>
        Gradient(new RelativePoint(1, 0, RelativeUnit.Relative), stops);

    private static IBrush Gradient(RelativePoint end, (string Color, double Offset)[] stops)
    {
        var brush = new LinearGradientBrush { StartPoint = RelativePoint.TopLeft, EndPoint = end };
        brush.GradientStops.AddRange(stops.Select(stop => new GradientStop(Color.Parse(stop.Color), stop.Offset)));
        return brush.ToImmutable();
    }
}
