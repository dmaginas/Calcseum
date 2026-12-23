using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>The red digits in 9 positions. A decimal point stands in the position of the digit before it.</summary>
public sealed class SevenSegmentDisplay : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, string>(nameof(Text), "");

    /// <summary>The dark pane in the drawing.</summary>
    internal static readonly Rect Pane = new(75, 130, 680, 200);

    private const double PositionDistance = 70;
    private const double FirstCenterX = 55;
    private const double Side = 18;
    private const double Top = 62;
    private const double Middle = 100;
    private const double Bottom = 138;
    private const double PointDistance = 34;
    private const double PointRadius = 6;

    private static readonly IBrush LitBrush = new SolidColorBrush(Color.Parse("#FF2A3C")).ToImmutable();
    private static readonly IPen LitPen = new Pen(LitBrush, 8, lineCap: PenLineCap.Round).ToImmutable();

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
            if (character == '.')
            {
                var center = new Point(FirstCenterX + position * PositionDistance + PointDistance, Bottom);
                context.DrawEllipse(LitBrush, null, center, PointRadius, PointRadius);
                continue;
            }

            position++;
            using var shift = context.PushTransform(
                Matrix.CreateTranslation(FirstCenterX + position * PositionDistance, 0));
            foreach (var segment in LitSegments(character))
            {
                context.DrawLine(LitPen, Segments[segment].Start, Segments[segment].End);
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
        'C' => "afed",
        'E' => "afged",
        ' ' => "",
        _ => throw new ArgumentOutOfRangeException(nameof(character), character, "The display cannot show this character."),
    };
}
