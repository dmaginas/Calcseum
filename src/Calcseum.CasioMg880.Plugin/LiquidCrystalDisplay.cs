using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>
/// The LCD with 8 positions and, at the top, the signs <c>GAME OVER</c>, <c>M</c>, and <c>K</c>. A decimal point stands
/// in the position of the digit before it. Unlit segments are invisible (mg880-look.md, Display).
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

    private const double CornerRadius = 12;
    private const double PositionDistance = 47.2;
    private const double FirstCenterX = 194;
    private const double DigitCenterY = 161.5;
    private const double PointSize = 8;
    private const double PointDistance = 17;
    private const double Baseline = 192;
    private const double SignCenterY = 109;
    private const double SignHeight = 20;
    private const double SignStroke = 3;

    private static readonly IBrush PaneBrush = Paint.Solid("#A3A88F");
    private static readonly IBrush SegmentBrush = Paint.Solid("#1E231F");

    private static readonly LineLabel GameOverSign = CreateSign("GAME OVER", 240.5, 155);
    private static readonly LineLabel MemorySign = CreateSign("M", 400, 20);
    private static readonly LineLabel ConstantSign = CreateSign("K", 470, 17);

    /// <summary>The digits lean to the right by 8°: what is higher stands further to the right.</summary>
    private static readonly Matrix Slant = new(1, 0, -Math.Tan(8 * Math.PI / 180), 1, 0, 0);

    /// <summary>
    /// The segments a to f clockwise from the top, and g in the middle, around the centre of an upright digit that is
    /// 27.4 wide and 61 high. The ends are cut at an angle, and g only fills the space between the uprights.
    /// </summary>
    private static readonly Dictionary<char, Geometry> Segments = new()
    {
        ['a'] = Geometry.Parse("M -12.7,-30.5 H 12.7 L 5.7,-23.5 H -5.7 Z"),
        ['b'] = Geometry.Parse("M 13.7,-29.5 V -0.8 H 8.5 L 6.7,-3.4 V -22.5 Z"),
        ['c'] = Geometry.Parse("M 13.7,29.5 V 0.8 H 8.5 L 6.7,3.4 V 22.5 Z"),
        ['d'] = Geometry.Parse("M -12.7,30.5 H 12.7 L 5.7,23.5 H -5.7 Z"),
        ['e'] = Geometry.Parse("M -13.7,29.5 V 0.8 H -8.5 L -6.7,3.4 V 22.5 Z"),
        ['f'] = Geometry.Parse("M -13.7,-29.5 V -0.8 H -8.5 L -6.7,-3.4 V -22.5 Z"),
        ['g'] = Geometry.Parse("M -7.4,0 L -5.2,-3.5 H 5.2 L 7.4,0 L 5.2,3.5 H -5.2 Z"),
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
        context.DrawRectangle(PaneBrush, null, new Rect(Bounds.Size), CornerRadius, CornerRadius);
        using var places = context.PushTransform(
            Matrix.CreateTranslation(-CaseDrawing.DisplayWindow.X, -CaseDrawing.DisplayWindow.Y));
        DrawSign(IsGameOver, GameOverSign);
        DrawSign(HasMemory, MemorySign);
        DrawSign(HasConstant, ConstantSign);

        var position = -1;
        foreach (var character in Text)
        {
            if (character != '.')
            {
                position++;
            }

            var centerX = FirstCenterX + position * PositionDistance;
            if (character == '.')
            {
                var point = new Rect(centerX + PointDistance - PointSize / 2, Baseline - PointSize, PointSize, PointSize);
                context.DrawRectangle(SegmentBrush, null, point, 1.5, 1.5);
                continue;
            }

            using var digit = context.PushTransform(Slant * Matrix.CreateTranslation(centerX, DigitCenterY));
            foreach (var segment in LitSegments(character))
            {
                context.DrawGeometry(SegmentBrush, null, Segments[segment]);
            }
        }

        void DrawSign(bool isLit, LineLabel sign)
        {
            if (isLit)
            {
                sign.Draw(context);
            }
        }
    }

    private static LineLabel CreateSign(string text, double centerX, double width) =>
        new(text, new Point(centerX, SignCenterY), new Size(width, SignHeight), SegmentBrush, SignStroke);

    private static string LitSegments(char character) => character switch
    {
        '0' => "abcdef",
        '1' => "bc",
        '2' => "abged",
        '3' => "abgcd",
        '4' => "fgbc",
        '5' => "afgcd",
        '6' => "afgedc",
        '7' => "abcf",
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
