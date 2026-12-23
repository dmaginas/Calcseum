using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp35.Plugin;

/// <summary>
/// The red digits: one character of the text for each of the 15 positions (hp35-look.md, Display digits).
/// Unlit segments are invisible.
/// </summary>
public sealed class SevenSegmentDisplay : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, string>(nameof(Text), "");

    private const double PositionDistance = 61;
    private const double LineWidth = 5;
    private const double PointDiameter = 11;

    /// <summary>The dark pane in the drawing; the measures of the digits are relative to its corner.</summary>
    private static readonly Rect Pane = new(275, 155, 940, 170);

    private static readonly double FirstCenterX = 337 - Pane.X;
    private static readonly double PointY = 255 - Pane.Y;

    // The middle of the lines of a digit that is 28 wide and 48 high from edge to edge.
    private static readonly double Top = 211 - Pane.Y + LineWidth / 2;
    private static readonly double Bottom = 259 - Pane.Y - LineWidth / 2;
    private static readonly double Middle = (Top + Bottom) / 2;
    private static readonly double Side = (28 - LineWidth) / 2;

    private static readonly double Slant = Math.Tan(5 * Math.PI / 180);

    private static readonly Color Lit = Color.Parse("#FF2A3C");
    private static readonly IBrush LitBrush = new SolidColorBrush(Lit).ToImmutable();
    private static readonly IBrush GlowBrush = new SolidColorBrush(Lit, 0.13).ToImmutable();
    private static readonly IPen LitPen = CreatePen(LitBrush, LineWidth);
    private static readonly IPen[] GlowPens = [CreatePen(GlowBrush, LineWidth * 4), CreatePen(GlowBrush, LineWidth * 2.4)];

    /// <summary>The ends of the segments, from the centre of the position: a to f clockwise from the top, g in the middle.</summary>
    private static readonly Dictionary<char, (Point Start, Point End)> Segments = new()
    {
        ['a'] = (At(-Side, Top), At(Side, Top)),
        ['b'] = (At(Side, Top), At(Side, Middle)),
        ['c'] = (At(Side, Middle), At(Side, Bottom)),
        ['d'] = (At(Side, Bottom), At(-Side, Bottom)),
        ['e'] = (At(-Side, Bottom), At(-Side, Middle)),
        ['f'] = (At(-Side, Middle), At(-Side, Top)),
        ['g'] = (At(-Side, Middle), At(Side, Middle)),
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
        for (var i = 0; i < Text.Length; i++)
        {
            using var position = context.PushTransform(
                Matrix.CreateTranslation(FirstCenterX + i * PositionDistance, 0));
            if (Text[i] == '.')
            {
                var center = new Point(0, PointY);
                context.DrawEllipse(GlowBrush, null, center, PointDiameter, PointDiameter);
                context.DrawEllipse(LitBrush, null, center, PointDiameter / 2, PointDiameter / 2);
            }
            else if (CreateShape(Text[i]) is { } shape)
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

    /// <summary>The digits lean to the right around their middle.</summary>
    private static Point At(double x, double y) => new(x + (Middle - y) * Slant, y);

    private static IPen CreatePen(IBrush brush, double width) =>
        new Pen(brush, width, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round).ToImmutable();
}
