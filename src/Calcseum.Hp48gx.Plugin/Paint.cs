using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>The common brushes of the drawing, and its texts in the font of the system.</summary>
internal static class Paint
{
    public static readonly IBrush Label = Solid("#F2F2EC");
    public static readonly IBrush LeftShift = Solid("#B9A2EE");
    public static readonly IBrush RightShift = Solid("#62CDA4");

    public static IBrush Solid(string color) => new SolidColorBrush(Color.Parse(color)).ToImmutable();

    /// <summary>Draws a line of text around its centre, smaller if it is wider than the room.</summary>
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

    public static double MeasureText(string text, double size) => text.Length == 0 ? 0 : Format(text, size, Label).Width;

    private static FormattedText Format(string text, double size, IBrush brush) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, size, brush);
}
