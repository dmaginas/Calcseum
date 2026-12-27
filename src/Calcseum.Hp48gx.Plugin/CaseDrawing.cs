using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>Everything that does not move: the case, its name, and the labels beside the keys.</summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 360;
    public const double DrawingHeight = 790;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = new RectangleGeometry(new Rect(0, 0, DrawingWidth, DrawingHeight), 22, 22);

    private const double ShiftLabelSize = 9;

    /// <summary>From the top of a key up to the middle of the labels above it.</summary>
    private const double ShiftLabelDistance = 8;

    /// <summary>Between the labels of the two shift keys.</summary>
    private const double ShiftLabelGap = 5;

    private static readonly IBrush CaseBrush = Paint.Solid("#24282C");

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(CaseBrush, null, Case);
        Paint.DrawText(context, "Calcseum 48GX", new Point(DrawingWidth / 2, 24), 14, DrawingWidth, Paint.Label);
        foreach (var place in KeyPlace.All)
        {
            DrawShiftLabels(context, place);
            Paint.DrawText(
                context, place.Alpha, new Point(place.Area.Right + 7, place.Area.Bottom - 5), 9, 12, Paint.Label);
        }
    }

    /// <summary>The labels stand side by side above the middle of the key. If they are too wide, both get smaller.</summary>
    private static void DrawShiftLabels(DrawingContext context, KeyPlace place)
    {
        var left = Paint.MeasureText(place.LeftShift, ShiftLabelSize);
        var right = Paint.MeasureText(place.RightShift, ShiftLabelSize);
        var gap = left > 0 && right > 0 ? ShiftLabelGap : 0;
        var scale = Math.Min(1, place.LabelWidth / (left + gap + right + 0.01));
        var start = place.Area.Center.X - ((left + gap + right) * scale / 2);
        var y = place.Area.Y - ShiftLabelDistance;
        DrawShiftLabel(place.LeftShift, start, left, Paint.LeftShift);
        DrawShiftLabel(place.RightShift, start + ((left + gap) * scale), right, Paint.RightShift);

        void DrawShiftLabel(string text, double x, double width, IBrush brush) =>
            Paint.DrawText(
                context, text, new Point(x + (width * scale / 2), y), ShiftLabelSize * scale, double.PositiveInfinity, brush);
    }
}
