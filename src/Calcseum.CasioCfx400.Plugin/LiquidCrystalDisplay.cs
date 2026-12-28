using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The LCD, drawn plainly (cfx400-behaviour.md, Display): the angle unit and the exponent in the top row, <c>M</c> and
/// <c>K</c> one above the other at the left, the key function indicator with its four quarters in the middle, and the
/// digits in the lower row, with <c>E</c> at its left after an error. The marks of °′″ ← are small.
/// </summary>
public sealed class LiquidCrystalDisplay : Control
{
    public static readonly StyledProperty<Cfx400Display?> StateProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, Cfx400Display?>(nameof(State));

    /// <summary>The key function indicator, in the coordinates of the display.</summary>
    internal static readonly Rect IndicatorArea = new(170, 18, 40, 30);

    internal static readonly Rect MemoryArea = new(10, 50, 28, 30);
    internal static readonly Rect ConstantArea = new(10, 86, 28, 30);
    internal static readonly Rect UnitArea = new(60, 14, 70, 36);
    internal static readonly Rect ExponentArea = new(300, 14, 70, 36);
    internal static readonly Rect ErrorArea = new(44, 100, 30, 60);
    internal static readonly Rect DigitArea = new(80, 96, 290, 70);

    private const double DigitSize = 46;
    private const double MarkSize = 30;

    private static readonly IBrush PaneBrush = Paint.Solid("#A9B09A");
    private static readonly IBrush SegmentBrush = Paint.Solid("#1E231F");
    private static readonly IPen FramePen = new Pen(SegmentBrush, 1.5).ToImmutable();

    static LiquidCrystalDisplay() => AffectsRender<LiquidCrystalDisplay>(StateProperty);

    public LiquidCrystalDisplay()
    {
        Width = CaseDrawing.DisplayWindow.Width;
        Height = CaseDrawing.DisplayWindow.Height;
        IsHitTestVisible = false;
        Canvas.SetLeft(this, CaseDrawing.DisplayWindow.X);
        Canvas.SetTop(this, CaseDrawing.DisplayWindow.Y);
    }

    public Cfx400Display? State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>The digits as the display shows them, for tests: <c>E 0.</c> after an error.</summary>
    public string Text => State is { } state ? (state.IsError ? "E " : "") + state.Digits : "";

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(PaneBrush, null, new Rect(Bounds.Size), 8, 8);
        if (State is not { } state)
        {
            return;
        }

        if (state.HasMemory)
        {
            Paint.DrawText(context, "M", MemoryArea.Center, 22, MemoryArea.Width, SegmentBrush);
        }

        if (state.HasConstant)
        {
            Paint.DrawText(context, "K", ConstantArea.Center, 22, ConstantArea.Width, SegmentBrush);
        }

        Paint.DrawText(context, state.Unit.ToString().ToUpperInvariant(), UnitArea.Center, 22, UnitArea.Width, SegmentBrush);
        DrawIndicator(context, state.Position);
        DrawRightAligned(context, state.Exponent, ExponentArea, 30);
        if (state.IsError)
        {
            Paint.DrawText(context, "E", ErrorArea.Center, DigitSize, ErrorArea.Width, SegmentBrush);
        }

        DrawDigits(context, state.Digits);
    }

    private static void DrawIndicator(DrawingContext context, Cfx400KeyPosition position)
    {
        context.DrawRectangle(null, FramePen, IndicatorArea);
        var (width, height) = (IndicatorArea.Width / 2, IndicatorArea.Height / 2);
        var quarter = position switch
        {
            Cfx400KeyPosition.F1 => new Rect(IndicatorArea.X, IndicatorArea.Y, width, height),
            Cfx400KeyPosition.F2 => new Rect(IndicatorArea.X + width, IndicatorArea.Y, width, height),
            _ => new Rect(IndicatorArea.X, IndicatorArea.Y + height, width, height),
        };
        context.DrawRectangle(SegmentBrush, null, quarter.Deflate(3));
    }

    private static void DrawRightAligned(DrawingContext context, string text, Rect area, double size)
    {
        if (text.Length > 0)
        {
            var line = Paint.Format(text, size, SegmentBrush);
            context.DrawText(line, new Point(area.Right - line.Width, area.Center.Y - line.Height / 2));
        }
    }

    /// <summary>The digits from the right; the marks ° and ′ are smaller and stand at the top.</summary>
    private static void DrawDigits(DrawingContext context, string digits)
    {
        var right = DigitArea.Right;
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var character = digits[i].ToString();
            var isMark = character is "°" or "′";
            var line = Paint.Format(character, isMark ? MarkSize : DigitSize, SegmentBrush);
            right -= line.Width;
            var top = isMark ? DigitArea.Y : DigitArea.Center.Y - line.Height / 2;
            context.DrawText(line, new Point(right, top));
        }
    }
}
