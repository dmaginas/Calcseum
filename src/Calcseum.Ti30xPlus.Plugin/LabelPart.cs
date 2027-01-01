using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// A piece of a label (ti30x-look.md, Labels): letters stretched to their measured box, or a drawn sign. All places are
/// those of the drawing.
/// </summary>
/// <param name="Stroke">The width of the line along the shape; 0 for none.</param>
/// <param name="IsFilled">False if the shape is only a line.</param>
internal sealed record LabelPart(Geometry Shape, double Stroke = 0, bool IsFilled = true)
{
    private const string AssetFolder = "avares://Calcseum.Ti30xPlus.Plugin/Assets/Fonts";

    /// <summary>Any size will do, because the outline is scaled.</summary>
    private const double FontSize = 100;

    public static readonly Typeface Regular = new($"{AssetFolder}#Source Sans 3");

    public static readonly Typeface Light = new($"{AssetFolder}#Source Sans 3", weight: FontWeight.Light);

    public static readonly Typeface Semibold = new($"{AssetFolder}#Source Sans 3", weight: FontWeight.SemiBold);

    public static readonly Typeface Bold = new($"{AssetFolder}#Source Sans 3", weight: FontWeight.Bold);

    public static readonly Typeface Italic = new($"{AssetFolder}#Source Serif 4", FontStyle.Italic, FontWeight.SemiBold);

    /// <summary>Letters on a baseline.</summary>
    /// <param name="height">The height of the letter <paramref name="reference"/> above the baseline.</param>
    public static LabelPart Text(
        string text, Typeface font, double left, double right, double baseline, double height, char reference = 'H')
    {
        var bounds = CreateOutline(text, font).Bounds;
        var scaleY = height / -CreateOutline(reference.ToString(), font).Bounds.Top;
        return Scale(text, font, (right - left) / bounds.Width, scaleY, left, baseline);
    }

    /// <summary>Letters that fill the box.</summary>
    public static LabelPart Text(string text, Typeface font, Rect box)
    {
        var bounds = CreateOutline(text, font).Bounds;
        var scaleY = box.Height / bounds.Height;
        return Scale(text, font, box.Width / bounds.Width, scaleY, box.Left, box.Top - (bounds.Top * scaleY));
    }

    /// <summary>A horizontal bar.</summary>
    public static LabelPart Bar(double left, double right, double middle, double thickness) =>
        new(new RectangleGeometry(new Rect(left, middle - (thickness / 2), right - left, thickness)));

    /// <summary>A line with the given corners.</summary>
    public static LabelPart Line(double thickness, params Point[] points) =>
        new(new PolylineGeometry(points, isFilled: false), thickness, IsFilled: false);

    public static LabelPart Dot(double x, double y, double diameter) =>
        new(new EllipseGeometry(new Rect(x - (diameter / 2), y - (diameter / 2), diameter, diameter)));

    /// <summary>An arrow from one end to the other, to the left if <paramref name="tip"/> is the smaller one.</summary>
    public static LabelPart Arrow(double end, double tip, double middle, double height, double shaft)
    {
        var back = tip - (Math.Sign(tip - end) * height * 0.95);
        var neck = back + (Math.Sign(tip - end) * height * 0.12);
        return new(Paint.Polygon(
            new(end, middle - (shaft / 2)), new(neck, middle - (shaft / 2)), new(back, middle - (height / 2)), new(tip, middle),
            new(back, middle + (height / 2)), new(neck, middle + (shaft / 2)), new(end, middle + (shaft / 2))));
    }

    /// <summary>An empty box, which stands for a field of a template.</summary>
    public static LabelPart Box(Rect outer, double thickness) =>
        new(new RectangleGeometry(outer.Deflate(thickness / 2)), thickness, IsFilled: false);

    /// <summary>A triangle that points to the left if <paramref name="tip"/> is smaller than <paramref name="back"/>.</summary>
    public static LabelPart Pointer(double back, double tip, double middle, double height) =>
        new(Paint.Polygon(new(back, middle - (height / 2)), new(tip, middle), new(back, middle + (height / 2))));

    private static LabelPart Scale(string text, Typeface font, double scaleX, double scaleY, double left, double baseline)
    {
        var outline = CreateOutline(text, font);
        var x = left - (outline.Bounds.Left * scaleX);
        outline.Transform = new MatrixTransform(new Matrix(scaleX, 0, 0, scaleY, x, baseline));
        return new(outline);
    }

    /// <summary>The outline with the baseline at y = 0.</summary>
    private static Geometry CreateOutline(string text, Typeface font)
    {
        var letters = new FormattedText(
            text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, font, FontSize, Brushes.Black);
        return letters.BuildGeometry(new Point(0, -letters.Baseline))
            ?? throw new InvalidOperationException($"The font has no outline for {text}.");
    }
}

/// <summary>Parts of the same colour.</summary>
internal sealed class Label
{
    private readonly IBrush _brush;
    private readonly (LabelPart Part, IPen? Pen)[] _parts;

    public Label(IBrush brush, params LabelPart[] parts)
    {
        _brush = brush;
        _parts = parts.Select(part => (part, part.Stroke > 0 ? Paint.Line(brush, part.Stroke) : null)).ToArray();
    }

    public void Draw(DrawingContext context)
    {
        foreach (var (part, pen) in _parts)
        {
            context.DrawGeometry(part.IsFilled ? _brush : null, pen, part.Shape);
        }
    }
}
