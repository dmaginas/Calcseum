using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The LCD, drawn plainly (cfx400-behaviour.md, Display): the angle unit and the exponent in the top row, <c>M</c> and
/// <c>K</c> one above the other at the left, the key function indicator with its four quarters in the middle, and the
/// digits in the lower row, with <c>E</c> at its left after an error. The marks of °′″ ← are small. In the base-n mode,
/// the digits stand higher, with the base below them, and no unit, exponent, or <c>M</c>; INV lights the lower right
/// quarter of the indicator. With the name of a mode, only the name and the indicator are shown. In the time mode, the
/// upper row shows the day of the week and the date, the lower row the hours and minutes with the seconds smaller at
/// their right, and <c>AM</c> or <c>PM</c> at its left (p. 2); in the setting, the flashing position is dark while
/// <see cref="HidesSetting"/> is true.
/// </summary>
public sealed class LiquidCrystalDisplay : Control
{
    public static readonly StyledProperty<Cfx400Display?> StateProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, Cfx400Display?>(nameof(State));

    public static readonly StyledProperty<bool> HidesSettingProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, bool>(nameof(HidesSetting));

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

    internal static readonly Rect DayArea = new(60, 14, 70, 36);
    internal static readonly Rect DateArea = new(200, 14, 170, 36);
    internal static readonly Rect HalfArea = new(10, 104, 50, 30);
    internal static readonly Rect ClockArea = new(80, 96, 220, 70);
    internal static readonly Rect SecondsArea = new(300, 110, 70, 50);

    private const double DigitSize = 46;
    private const double MarkSize = 30;
    private const double DateSize = 30;
    private const double SecondsSize = 34;

    private static readonly IBrush PaneBrush = Paint.Solid("#A9B09A");
    private static readonly IBrush SegmentBrush = Paint.Solid("#1E231F");
    private static readonly IPen FramePen = new Pen(SegmentBrush, 1.5).ToImmutable();

    static LiquidCrystalDisplay() => AffectsRender<LiquidCrystalDisplay>(StateProperty, HidesSettingProperty);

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

    /// <summary>The flashing position of the setting is dark: in the second half of each second.</summary>
    public bool HidesSetting
    {
        get => GetValue(HidesSettingProperty);
        set => SetValue(HidesSettingProperty, value);
    }

    /// <summary>
    /// The digits as the display shows them, for tests: <c>E 0.</c> after an error, the name of a mode, or the time:
    /// <c>TU 6-30 10:58 50 PM</c>, and while the year flashes <c>TU 6-30 2026 PM</c>.
    /// </summary>
    public string Text => State is not { } state ? ""
        : state.Time is { } time ? string.Join(' ', new[] { time.Day, time.Date, time.Clock, time.Seconds, time.Half }
            .Where(part => part.Length > 0))
        : state.ModeName.Length > 0 ? state.ModeName
        : (state.IsError ? "E " : "") + state.Digits;

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(PaneBrush, null, new Rect(Bounds.Size), 8, 8);
        if (State is not { } state)
        {
            return;
        }

        if (state.Time is { } time)
        {
            DrawTime(context, time, HidesSetting ? time.Setting : null);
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

    /// <summary>The time; the hidden position, if any, is left dark in its place.</summary>
    private static void DrawTime(DrawingContext context, Cfx400Time time, Cfx400TimePart? hidden)
    {
        Paint.DrawText(context, time.Day, DayArea.Center, 26, DayArea.Width, SegmentBrush);
        var date = time.Date.Split('-');
        DrawPieces(
            context,
            DateArea,
            DateSize,
            (date[0], hidden == Cfx400TimePart.Month),
            ("-", false),
            (date[1], hidden == Cfx400TimePart.Date));
        Paint.DrawText(context, time.Half, HalfArea.Center, 20, HalfArea.Width, SegmentBrush);
        if (time.Setting == Cfx400TimePart.Year)
        {
            DrawPieces(context, ClockArea, DigitSize, (time.Clock, hidden == Cfx400TimePart.Year));
            return;
        }

        var clock = time.Clock.Split(':');
        DrawPieces(
            context,
            ClockArea,
            DigitSize,
            (clock[0], hidden == Cfx400TimePart.Hour),
            (":", false),
            (clock[1], hidden == Cfx400TimePart.Minute));
        DrawPieces(context, SecondsArea, SecondsSize, (time.Seconds, hidden == Cfx400TimePart.Second));
    }

    /// <summary>Texts side by side, right-aligned in the area; a hidden one keeps its room.</summary>
    private static void DrawPieces(DrawingContext context, Rect area, double size, params (string Text, bool IsHidden)[] pieces)
    {
        var right = area.Right;
        foreach (var (text, isHidden) in pieces.Reverse())
        {
            if (text.Length == 0)
            {
                continue;
            }

            var line = Paint.Format(text, size, SegmentBrush);
            right -= line.Width;
            if (!isHidden)
            {
                context.DrawText(line, new Point(right, area.Center.Y - line.Height / 2));
            }
        }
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
