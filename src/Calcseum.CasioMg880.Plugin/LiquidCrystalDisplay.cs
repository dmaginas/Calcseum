using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>
/// The LCD with 8 positions and, at the top, the signs <c>GAME OVER</c>, <c>M</c>, and <c>K</c>. A decimal point stands
/// in the position of the digit before it. Unlit segments are invisible.
/// </summary>
public sealed class LiquidCrystalDisplay : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, string>(nameof(Text), "");

    public static readonly StyledProperty<bool> IsGameOverProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, bool>(nameof(IsGameOver));

    public static readonly StyledProperty<bool> HasMemoryProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, bool>(nameof(HasMemory));

    public static readonly StyledProperty<bool> HasConstantProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, bool>(nameof(HasConstant));

    private const double PositionDistance = 64;
    private const double FirstCenterX = 44;
    private const double LineWidth = 9;
    private const double PointDistance = 30;
    private const double SignSize = 24;

    // The middle of the lines of a digit, from the upper edge of the display and from the centre of the position.
    private const double Top = 52;
    private const double Bottom = 144;
    private const double Middle = (Top + Bottom) / 2;
    private const double Side = 19;

    private static readonly Point GameOverCenter = new(90, 22);
    private static readonly Point MemoryCenter = new(236, 22);
    private static readonly Point ConstantCenter = new(300, 22);

    private static readonly IBrush PaneBrush = Paint.Solid("#B9C2AE");
    private static readonly IBrush SegmentBrush = Paint.Solid("#1C211D");
    private static readonly IPen SegmentPen = Paint.Line(SegmentBrush, LineWidth);

    /// <summary>The segments a to f clockwise from the top, and g in the middle. Their ends leave small gaps.</summary>
    private static readonly Dictionary<char, (Point Start, Point End)> Segments = new()
    {
        ['a'] = (new(-Side + 6, Top), new(Side - 6, Top)),
        ['b'] = (new(Side, Top + 6), new(Side, Middle - 6)),
        ['c'] = (new(Side, Middle + 6), new(Side, Bottom - 6)),
        ['d'] = (new(Side - 6, Bottom), new(-Side + 6, Bottom)),
        ['e'] = (new(-Side, Bottom - 6), new(-Side, Middle + 6)),
        ['f'] = (new(-Side, Middle - 6), new(-Side, Top + 6)),
        ['g'] = (new(-Side + 6, Middle), new(Side - 6, Middle)),
    };

    static LiquidCrystalDisplay() => AffectsRender<LiquidCrystalDisplay>(
        TextProperty, IsGameOverProperty, HasMemoryProperty, HasConstantProperty);

    public LiquidCrystalDisplay()
    {
        Width = CaseDrawing.DisplayWindow.Width;
        Height = CaseDrawing.DisplayWindow.Height;
        IsHitTestVisible = false;
        Canvas.SetLeft(this, CaseDrawing.DisplayWindow.X);
        Canvas.SetTop(this, CaseDrawing.DisplayWindow.Y);
    }

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsGameOver
    {
        get => GetValue(IsGameOverProperty);
        set => SetValue(IsGameOverProperty, value);
    }

    /// <summary>The sign <c>M</c>.</summary>
    public bool HasMemory
    {
        get => GetValue(HasMemoryProperty);
        set => SetValue(HasMemoryProperty, value);
    }

    /// <summary>The sign <c>K</c>.</summary>
    public bool HasConstant
    {
        get => GetValue(HasConstantProperty);
        set => SetValue(HasConstantProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(PaneBrush, null, new Rect(Bounds.Size));
        DrawSign(IsGameOver, "GAME OVER", GameOverCenter);
        DrawSign(HasMemory, "M", MemoryCenter);
        DrawSign(HasConstant, "K", ConstantCenter);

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
                context.DrawEllipse(SegmentBrush, null, new Point(PointDistance, Bottom), LineWidth / 2, LineWidth / 2);
                continue;
            }

            foreach (var segment in LitSegments(character))
            {
                var (start, end) = Segments[segment];
                context.DrawLine(SegmentPen, start, end);
            }
        }

        void DrawSign(bool isLit, string sign, Point center)
        {
            if (isLit)
            {
                Paint.DrawLabel(context, sign, center, SignSize, SegmentBrush);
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
        'E' => "adefg", // An error.
        'n' => "ceg",
        '≡' => "agd", // Three lives, and the song.
        '=' => "gd", // Two lives: the middle and the lower bar (video B).
        '-' => "g", // One life, and the line in a score.
        ' ' => "",
        _ => throw new ArgumentOutOfRangeException(nameof(character), character, "The display cannot show this character."),
    };
}
