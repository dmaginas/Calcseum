using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>Creates the brushes, pens, and labels of the drawing.</summary>
internal static class Paint
{
    public static IBrush Solid(string color, double opacity = 1) =>
        new SolidColorBrush(Color.Parse(color), opacity).ToImmutable();

    /// <summary>A line with round ends.</summary>
    public static IPen Line(IBrush brush, double width) =>
        new Pen(brush, width, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round).ToImmutable();

    /// <summary>The labels of the plain drawing use a font of the system.</summary>
    public static void DrawLabel(DrawingContext context, string label, Point center, double size, IBrush brush)
    {
        var text = new FormattedText(
            label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, brush);
        context.DrawText(text, center - new Point(text.Width / 2, text.Height / 2));
    }
}
