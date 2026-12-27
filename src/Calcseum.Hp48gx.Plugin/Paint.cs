using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>Creates the fonts, brushes, pens, and simple texts of the drawing.</summary>
internal static class Paint
{
    private const string AssetFolder = "avares://Calcseum.Hp48gx.Plugin/Assets/Fonts";

    public static readonly Typeface Sans = new($"{AssetFolder}#Arimo");

    public static readonly Typeface Serif = new($"{AssetFolder}#Tinos", FontStyle.Italic);

    public static IBrush Solid(string color) => new SolidColorBrush(Color.Parse(color)).ToImmutable();

    /// <summary>A brush that changes from the top to the bottom of a shape.</summary>
    public static IBrush Fade(params (string Color, double Offset)[] stops)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = RelativePoint.TopLeft,
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        };
        brush.GradientStops.AddRange(stops.Select(stop => new GradientStop(Color.Parse(stop.Color), stop.Offset)));
        return brush.ToImmutable();
    }

    /// <summary>A line with sharp corners. The limit cuts the thorns that an outline would give to M and N.</summary>
    public static IPen Line(IBrush brush, double width, PenLineCap cap = PenLineCap.Flat) =>
        new Pen(brush, width, lineCap: cap, lineJoin: PenLineJoin.Miter, miterLimit: 2).ToImmutable();

    public static Geometry Polygon(params Point[] corners) => new PolylineGeometry(corners, isFilled: true);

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

    private static FormattedText Format(string text, double size, IBrush brush) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Sans, size, brush);
}
