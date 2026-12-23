using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>
/// The red digits in 9 positions (datamath-look.md, Display). A decimal point stands in the position of the digit
/// before it. Unlit segments are invisible.
/// </summary>
public sealed class SevenSegmentDisplay : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, string>(nameof(Text), "");

    private const double PositionDistance = 48;
    private const double LineWidth = 5;
    private const double PointDistance = 17;
    private const double PointRadius = 4;

    /// <summary>The dark red window in the drawing; the measures of the digits are relative to its corner.</summary>
    private static readonly Rect Pane = CaseDrawing.DisplayWindow;

    private static readonly double FirstCenterX = 223 - Pane.X;
    private static readonly double PointY = 358 - Pane.Y - PointRadius;

    // The middle of the lines of a digit that is 25 wide and 40 high from edge to edge.
    private static readonly double Top = 318 - Pane.Y + LineWidth / 2;
    private static readonly double Bottom = 358 - Pane.Y - LineWidth / 2;
    private static readonly double Middle = (Top + Bottom) / 2;
    private static readonly double Side = (25 - LineWidth) / 2;

    private static readonly IBrush LitBrush = Paint.Solid("#FF2A2A");
    private static readonly IBrush GlowBrush = Paint.Solid("#FF2A2A", 0.12);
    private static readonly IPen LitPen = Paint.Line(LitBrush, LineWidth);
    private static readonly IPen[] GlowPens = [Paint.Line(GlowBrush, LineWidth * 4), Paint.Line(GlowBrush, LineWidth * 2.4)];

    /// <summary>The ends of the segments, from the centre of the position: a to f clockwise from the top, g in the middle.</summary>
    private static readonly Dictionary<char, (Point Start, Point End)> Segments = new()
    {
        ['a'] = (new(-Side, Top), new(Side, Top)),
        ['b'] = (new(Side, Top), new(Side, Middle)),
        ['c'] = (new(Side, Middle), new(Side, Bottom)),
        ['d'] = (new(Side, Bottom), new(-Side, Bottom)),
        ['e'] = (new(-Side, Bottom), new(-Side, Middle)),
        ['f'] = (new(-Side, Middle), new(-Side, Top)),
        ['g'] = (new(-Side, Middle), new(Side, Middle)),
    };

    static SevenSegmentDisplay() => AffectsRender<SevenSegmentDisplay>(TextProperty);

    public SevenSegmentDisplay()
    {
        Width = Pane.Width;
        Height = Pane.Height;
        IsHitTestVisible = false;
        Canvas.SetLeft(this, Pane.X);
        Canvas.SetTop(this, Pane.Y);
    }

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var position = -1;
        foreach (var character in Text)
        {
            if (character != '.')
            {
                position++;
            }

            using var shift = context.PushTransform(
                Matrix.CreateTranslation(FirstCenterX + position * PositionDistance, 0));
            if (character == '.')
            {
                var center = new Point(PointDistance, PointY);
                context.DrawEllipse(GlowBrush, null, center, PointRadius * 2, PointRadius * 2);
                context.DrawEllipse(LitBrush, null, center, PointRadius, PointRadius);
            }
            else if (CreateShape(character) is { } shape)
            {
                foreach (var pen in GlowPens)
                {
                    context.DrawGeometry(null, pen, shape);
                }

                context.DrawGeometry(null, LitPen, shape);
            }
        }
    }

    private static string LitSegments(char character) => character switch
    {
        '0' => "abcdef",
        '1' => "bc",
        '2' => "abged",
        '3' => "abgcd",
        '4' => "fgbc",
        '5' => "afgcd",
        '6' => "afgedc",
        '7' => "abc",
        '8' => "abcdefg",
        '9' => "abcdfg",
        '-' => "g",
        'C' => "ged", // The sign of an overflow is a low, square C (M p. 3).
        'E' => "afged",
        ' ' => "",
        _ => throw new ArgumentOutOfRangeException(nameof(character), character, "The display cannot show this character."),
    };

    private static StreamGeometry? CreateShape(char character)
    {
        var segments = LitSegments(character);
        if (segments.Length == 0)
        {
            return null;
        }

        var shape = new StreamGeometry();
        using var lines = shape.Open();
        foreach (var segment in segments)
        {
            var (start, end) = Segments[segment];
            lines.BeginFigure(start, isFilled: false);
            lines.LineTo(end);
            lines.EndFigure(false);
        }

        return shape;
    }
}
