using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>How letters look: the font, the outline that makes them bolder, and what the font does not have.</summary>
/// <param name="Stroke">The width of the outline. Avalonia ignores the weight axis of Arimo for shapes.</param>
/// <param name="Spacing">More distance between the letters, in relation to the font size.</param>
/// <param name="Slant">How far the letters lean to the right for each unit of their height.</param>
internal sealed record LetterStyle(Typeface Font, double Stroke = 0, double Spacing = 0, double Slant = 0);

/// <summary>
/// A piece of a label (hp48gx-look.md, Labels): letters stretched to their measured box, or a drawn sign. All places are
/// those of the drawing.
/// </summary>
/// <param name="Stroke">The width of the line along the shape; 0 for none.</param>
/// <param name="IsFilled">False if the shape is only a line.</param>
/// <param name="HasRoundEnds">True if the ends of the line are round.</param>
internal sealed record LabelPart(Geometry Shape, double Stroke = 0, bool IsFilled = true, bool HasRoundEnds = false)
{
    /// <summary>Any size will do, because the outline is scaled.</summary>
    private const double FontSize = 100;

    /// <summary>The 1 and the free space around it.</summary>
    private const double OneWidth = 50;

    /// <summary>Letters on a baseline.</summary>
    /// <param name="height">The height of the letter <paramref name="reference"/> above the baseline.</param>
    public static LabelPart Text(
        string text, LetterStyle style, double left, double right, double baseline, double height, char reference = 'H')
    {
        var scaleY = (height - style.Stroke) / -CreateOutline(reference.ToString(), style).Bounds.Top;
        return Stretch(CreateOutline(text, style), style, left, right, scaleY, baseline - (style.Stroke / 2));
    }

    /// <summary>Letters that fill the box.</summary>
    public static LabelPart Text(string text, LetterStyle style, Rect box)
    {
        var outline = CreateOutline(text, style);
        var scaleY = (box.Height - style.Stroke) / outline.Bounds.Height;
        var baseline = box.Top + (style.Stroke / 2) - (outline.Bounds.Top * scaleY);
        return Stretch(outline, style, box.Left, box.Right, scaleY, baseline);
    }

    /// <summary>A filled rectangle.</summary>
    public static LabelPart Bar(double left, double right, double top, double bottom) =>
        new(new RectangleGeometry(new Rect(new Point(left, top), new Point(right, bottom))));

    /// <summary>A line with the given corners.</summary>
    public static LabelPart Line(double thickness, params Point[] points) =>
        new(new PolylineGeometry(points, isFilled: false), thickness, IsFilled: false);

    public static LabelPart Dot(double x, double y, double diameter) =>
        new(new EllipseGeometry(new Rect(x - (diameter / 2), y - (diameter / 2), diameter, diameter)));

    public static LabelPart Polygon(params Point[] corners) => new(Paint.Polygon(corners));

    /// <summary>A horizontal arrow from its end to its tip.</summary>
    /// <param name="back">Where the head begins.</param>
    public static LabelPart Arrow(double end, double back, double tip, double middle, double height, double shaft) => Polygon(
        new(end, middle - (shaft / 2)), new(back, middle - (shaft / 2)), new(back, middle - (height / 2)), new(tip, middle),
        new(back, middle + (height / 2)), new(back, middle + (shaft / 2)), new(end, middle + (shaft / 2)));

    /// <summary>The sign √ with its bar to the right, which has a small hook at its end.</summary>
    /// <param name="hook">How far the hook hangs down from the top.</param>
    public static LabelPart Root(Rect box, double foot, double thickness, double hook)
    {
        var (bar, right) = (box.Top + (thickness / 2), box.Right - (thickness / 2));
        return Line(
            thickness,
            new(box.Left, box.Top + (box.Height * 0.62)), new(box.Left + (foot * 0.35), box.Top + (box.Height * 0.55)),
            new(box.Left + (foot * 0.58), box.Bottom - (thickness * 1.2)), new(box.Left + foot, bar), new(right, bar),
            new(right, box.Top + hook));
    }

    private static LabelPart Stretch(
        Geometry outline, LetterStyle style, double left, double right, double scaleY, double baseline)
    {
        var bounds = outline.Bounds;
        var scaleX = (right - left - style.Stroke) / bounds.Width;
        var place = new Matrix(scaleX, 0, 0, scaleY, left + (style.Stroke / 2) - (bounds.Left * scaleX), baseline);
        outline.Transform = new MatrixTransform((outline.Transform?.Value ?? Matrix.Identity) * place);
        return new(outline, style.Stroke);
    }

    /// <summary>The 1 of Arimo has a foot, that of the original has none.</summary>
    private static Geometry CreateOne(double x) => Paint.Polygon(
        new(x + 30, -69), new(x + 38, -69), new(x + 38, 0), new(x + 27.5, 0), new(x + 27.5, -49), new(x + 14, -49),
        new(x + 14, -55), new(x + 25, -59));

    /// <summary>The outline with the baseline at y = 0.</summary>
    private static GeometryGroup CreateOutline(string text, LetterStyle style)
    {
        var outline = new GeometryGroup { FillRule = FillRule.NonZero };
        var x = 0.0;
        foreach (var letter in text)
        {
            if (letter == '1')
            {
                outline.Children.Add(CreateOne(x));
                x += OneWidth + (style.Spacing * FontSize);
                continue;
            }

            var format = new FormattedText(
                letter.ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, style.Font, FontSize, Brushes.Black);
            if (format.BuildGeometry(new Point(x, -format.Baseline)) is { } shape)
            {
                outline.Children.Add(shape);
            }

            x += format.WidthIncludingTrailingWhitespace + (style.Spacing * FontSize);
        }

        outline.Transform = new MatrixTransform(new Matrix(1, 0, -style.Slant, 1, 0, 0));
        return outline;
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
        _parts = parts.Select(part => (part, CreatePen(part))).ToArray();
    }

    public void Draw(DrawingContext context)
    {
        foreach (var (part, pen) in _parts)
        {
            context.DrawGeometry(part.IsFilled ? _brush : null, pen, part.Shape);
        }
    }

    private IPen? CreatePen(LabelPart part) => part.Stroke > 0
        ? Paint.Line(_brush, part.Stroke, part.HasRoundEnds ? PenLineCap.Round : PenLineCap.Flat)
        : null;
}
