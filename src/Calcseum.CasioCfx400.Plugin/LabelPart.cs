using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>How letters look: the font, the outline that makes them bolder, and how wide they are set.</summary>
/// <param name="Stroke">The width of the outline. Avalonia ignores the weight axis of Arimo for shapes.</param>
/// <param name="Spacing">More distance between the letters, in relation to the font size.</param>
/// <param name="Wide">How much wider the letters are than those of the font.</param>
internal sealed record LetterStyle(Typeface Font, double Stroke = 0, double Spacing = 0, double Wide = 1);

/// <summary>A piece of a formula: smaller letters stand higher, as an exponent.</summary>
/// <param name="Size">The height of its letters, in relation to the height of the label.</param>
/// <param name="Rise">How far its baseline stands above that of the label, in relation to the height of the label.</param>
internal sealed record Run(string Text, LetterStyle Style, double Size = 1, double Rise = 0);

/// <summary>
/// A piece of a label (cfx400-look.md, Front labels and Keys): letters stretched to their measured box, or a drawn sign.
/// All places are those of cfx400-look.md. Copied from the HP 48GX and trimmed, because the plugins share no drawing
/// code.
/// </summary>
/// <param name="Stroke">The width of the line along the shape; 0 for none.</param>
/// <param name="IsFilled">False if the shape is only a line.</param>
internal sealed record LabelPart(Geometry Shape, double Stroke = 0, bool IsFilled = true)
{
    /// <summary>Any size will do, because the outline is scaled.</summary>
    private const double FontSize = 100;

    /// <summary>Letters on a baseline, stretched from left to right.</summary>
    /// <param name="height">The height of the letter H above the baseline.</param>
    public static LabelPart Text(string text, LetterStyle style, double left, double right, double baseline, double height)
    {
        var (outline, _) = CreateOutline(text, style);
        var scaleY = (height - style.Stroke) / CapitalHeight(style);
        var bounds = outline.Bounds;
        var scaleX = (right - left - style.Stroke) / bounds.Width;
        return Place(outline, style, new Matrix(
            scaleX, 0, 0, scaleY, left + (style.Stroke / 2) - (bounds.Left * scaleX), baseline - (style.Stroke / 2)));
    }

    /// <summary>Letters that fill the box.</summary>
    public static LabelPart Text(string text, LetterStyle style, Rect box)
    {
        var (outline, _) = CreateOutline(text, style);
        var bounds = outline.Bounds;
        var scaleX = (box.Width - style.Stroke) / bounds.Width;
        var scaleY = (box.Height - style.Stroke) / bounds.Height;
        return Place(outline, style, new Matrix(
            scaleX, 0, 0, scaleY, box.Left + (style.Stroke / 2) - (bounds.Left * scaleX),
            box.Top + (style.Stroke / 2) - (bounds.Top * scaleY)));
    }

    /// <summary>
    /// The pieces side by side in their own width, around a centre, narrower if they need more room than given.
    /// </summary>
    /// <param name="height">The height of the letter H above the baseline.</param>
    public static LabelPart[] Write(double centerX, double baseline, double height, double room, params Run[] runs)
    {
        var pieces = runs.Select(run =>
        {
            var (outline, advance) = CreateOutline(run.Text, run.Style);
            var scale = height * run.Size / CapitalHeight(run.Style);
            return (Run: run, Outline: outline, Scale: scale, Width: advance * scale * run.Style.Wide);
        }).ToList();
        var total = pieces.Sum(piece => piece.Width);
        var squeeze = Math.Min(1, room / total);
        var x = centerX - (total * squeeze / 2);
        var parts = new List<LabelPart>();
        foreach (var piece in pieces)
        {
            var scaleX = piece.Scale * piece.Run.Style.Wide * squeeze;
            parts.Add(Place(piece.Outline, piece.Run.Style, new Matrix(
                scaleX, 0, 0, piece.Scale, x, baseline - (piece.Run.Rise * height) - (piece.Run.Style.Stroke / 2))));
            x += piece.Width * squeeze;
        }

        return [.. parts];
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

    /// <summary>The sign √ with its bar to the right.</summary>
    public static LabelPart Root(Rect box, double foot, double thickness)
    {
        var bar = box.Top + (thickness / 2);
        return Line(
            thickness,
            new(box.Left, box.Top + (box.Height * 0.6)), new(box.Left + (foot * 0.35), box.Top + (box.Height * 0.5)),
            new(box.Left + (foot * 0.6), box.Bottom - (thickness / 2)), new(box.Left + foot, bar), new(box.Right, bar));
    }

    /// <summary>The same part, moved or turned after its place: the turned labels beside the buttons.</summary>
    public LabelPart Turn(Matrix turn)
    {
        Shape.Transform = new MatrixTransform((Shape.Transform?.Value ?? Matrix.Identity) * turn);
        return this;
    }

    private static LabelPart Place(Geometry outline, LetterStyle style, Matrix place)
    {
        outline.Transform = new MatrixTransform(place);
        return new(outline, style.Stroke);
    }

    /// <summary>The height of H in the outline of <see cref="CreateOutline"/>.</summary>
    private static double CapitalHeight(LetterStyle style) => -CreateOutline("H", style).Outline.Bounds.Top;

    /// <summary>The outline with the baseline at y = 0, and the distance to the next letter after it.</summary>
    private static (GeometryGroup Outline, double Advance) CreateOutline(string text, LetterStyle style)
    {
        var outline = new GeometryGroup { FillRule = FillRule.NonZero };
        var x = 0.0;
        foreach (var letter in text)
        {
            var format = new FormattedText(
                letter.ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, style.Font, FontSize, Brushes.Black);
            if (format.BuildGeometry(new Point(x, -format.Baseline)) is { } shape)
            {
                outline.Children.Add(shape);
            }

            x += format.WidthIncludingTrailingWhitespace + (style.Spacing * FontSize);
        }

        return (outline, x - (style.Spacing * FontSize));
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

    private IPen? CreatePen(LabelPart part) => part.Stroke > 0 ? Paint.Line(_brush, part.Stroke) : null;
}
