using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The LCD, drawn plainly (cfx400-behaviour.md, Display): the angle unit and the exponent in the top row, <c>M</c> and
/// <c>K</c> one above the other at the left, the key function indicator with its four quarters in the middle, and the
/// digits in the lower row, with <c>E</c> at its left after an error. The marks of °′″ ← are small. In the base-n mode,
/// the digits stand higher, with the base below them, and no unit, exponent, or <c>M</c>; INV lights the lower right
/// quarter of the indicator. With the name of a mode, only the name and the indicator are shown.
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

    /// <summary>In base-n, the digits stand higher, so that the base fits below them (p. 11).</summary>
    internal static readonly Rect BaseNDigitArea = new(80, 70, 290, 70);

    internal static readonly Rect BaseArea = new(290, 144, 80, 30);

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

    /// <summary>The digits as the display shows them, for tests: <c>E 0.</c> after an error, or the name of a mode.</summary>
    public string Text => State is not { } state ? ""
        : state.ModeName.Length > 0 ? state.ModeName
        : (state.IsError ? "E " : "") + state.Digits;

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(PaneBrush, null, new Rect(Bounds.Size), 8, 8);
        if (State is not { } state)
        {
            return;
        }

        DrawIndicator(context, state.Position);
        if (state.ModeName.Length > 0)
        {
            DrawDigits(context, state.ModeName, DigitArea);
            return;
        }

        var isBaseN = state.Base is not null;
        if (state.HasMemory && !isBaseN)
        {
            Paint.DrawText(context, "M", MemoryArea.Center, 22, MemoryArea.Width, SegmentBrush);
        }

        if (state.HasConstant)
        {
            Paint.DrawText(context, "K", ConstantArea.Center, 22, ConstantArea.Width, SegmentBrush);
        }

        var digitArea = DigitArea;
        if (state.Base is { } numberBase)
        {
            digitArea = BaseNDigitArea;
            DrawRightAligned(context, numberBase.ToString().ToUpperInvariant(), BaseArea, 22);
        }
        else
        {
            Paint.DrawText(context, state.Unit.ToString().ToUpperInvariant(), UnitArea.Center, 22, UnitArea.Width, SegmentBrush);
            DrawRightAligned(context, state.Exponent, ExponentArea, 30);
        }

        if (state.IsError)
        {
            var errorArea = ErrorArea.Translate(new Vector(0, digitArea.Y - DigitArea.Y));
            Paint.DrawText(context, "E", errorArea.Center, DigitSize, errorArea.Width, SegmentBrush);
        }

        DrawDigits(context, state.Digits, digitArea);
    }

    private static void DrawIndicator(DrawingContext context, Cfx400KeyPosition position)
    {
        context.DrawRectangle(null, FramePen, IndicatorArea);
        var (width, height) = (IndicatorArea.Width / 2, IndicatorArea.Height / 2);
        var quarter = position switch
        {
            Cfx400KeyPosition.F1 => new Rect(IndicatorArea.X, IndicatorArea.Y, width, height),
            Cfx400KeyPosition.F2 => new Rect(IndicatorArea.X + width, IndicatorArea.Y, width, height),
            Cfx400KeyPosition.Inv => new Rect(IndicatorArea.X + width, IndicatorArea.Y + height, width, height),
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
    private static void DrawDigits(DrawingContext context, string digits, Rect area)
    {
        var right = area.Right;
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var character = digits[i].ToString();
            var isMark = character is "°" or "′";
            var line = Paint.Format(character, isMark ? MarkSize : DigitSize, SegmentBrush);
            right -= line.Width;
            var top = isMark ? area.Y : area.Center.Y - line.Height / 2;
            context.DrawText(line, new Point(right, top));
        }
    }
}
