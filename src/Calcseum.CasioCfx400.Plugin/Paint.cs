using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>Creates the brushes and the texts of the plain drawing. The texts use the font of the system.</summary>
internal static class Paint
{
    public static IBrush Solid(string color) => new SolidColorBrush(Color.Parse(color)).ToImmutable();

    public static FormattedText Format(string text, double size, IBrush brush) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, brush);

    /// <summary>Draws a line of text around a point, smaller if it is wider than the room.</summary>
    public static void DrawText(DrawingContext context, string text, Point center, double size, double room, IBrush brush)
    {
        if (text.Length == 0)
        {
            return;
        }

        var line = Format(text, size, brush);
        if (line.Width > room)
        {
            line = Format(text, size * room / line.Width, brush);
        }

        context.DrawText(line, new Point(center.X - (line.Width / 2), center.Y - (line.Height / 2)));
    }
}
