using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>Creates the brushes and labels of the plain drawing.</summary>
internal static class Paint
{
    public static IBrush Solid(string color, double opacity = 1) =>
        new SolidColorBrush(Color.Parse(color), opacity).ToImmutable();

    /// <summary>The labels of the plain drawing use a font of the system.</summary>
    public static void DrawLabel(DrawingContext context, string label, Point center, double size, IBrush brush)
    {
        var text = Format(label, size, brush);
        context.DrawText(text, center - new Point(text.Width / 2, text.Height / 2));
    }

    /// <summary>The width that <see cref="DrawLabel"/> takes.</summary>
    public static double MeasureLabel(string label, double size) => Format(label, size, null).Width;

    private static FormattedText Format(string label, double size, IBrush? brush) =>
        new(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, brush);
}
