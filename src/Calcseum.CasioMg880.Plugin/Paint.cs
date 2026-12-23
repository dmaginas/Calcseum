using Avalonia;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>Creates the brushes and pens of the drawing.</summary>
internal static class Paint
{
    public static IBrush Solid(string color, double opacity = 1) =>
        new SolidColorBrush(Color.Parse(color), opacity).ToImmutable();

    /// <summary>A gradient from the left (0) to the right (1).</summary>
    public static IBrush Horizontal(params (string Color, double Offset)[] stops)
    {
        var brush = new LinearGradientBrush { StartPoint = RelativePoint.TopLeft, EndPoint = new(1, 0, RelativeUnit.Relative) };
        foreach (var (color, offset) in stops)
        {
            brush.GradientStops.Add(new GradientStop(Color.Parse(color), offset));
        }

        return brush.ToImmutable();
    }

    /// <summary>A line with square ends, which reach half of its width beyond its points, like those of the original.</summary>
    public static IPen Line(IBrush brush, double width, PenLineJoin join = PenLineJoin.Round) =>
        new Pen(brush, width, lineCap: PenLineCap.Square, lineJoin: join).ToImmutable();
}
