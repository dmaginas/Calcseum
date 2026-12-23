using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>
/// Everything that does not move, still plain: the case, the frame of the display, and the labels beside the keys.
/// The measures are not those of the original yet.
/// </summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 800;
    public const double DrawingHeight = 1520;

    private const double LabelSize = 19;
    private const double LabelDistance = 15;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 40,0 H 760 Q 800,0 800,40 V 1480 Q 800,1520 760,1520 H 40 Q 0,1520 0,1480 V 40 Q 0,0 40,0 Z");

    internal static readonly Rect DisplayWindow = new(56, 90, 688, 270);

    private static readonly IBrush CaseBrush = Paint.Solid("#22262C");
    private static readonly IBrush FrameBrush = Paint.Solid("#0E1013");
    private static readonly IBrush SecondBrush = Paint.Solid("#F39A45");
    private static readonly IBrush AlphaBrush = Paint.Solid("#7FC8A9");
    private static readonly IBrush NameBrush = Paint.Solid("#E6E8EB");

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(CaseBrush, null, Case);
        context.DrawRectangle(FrameBrush, null, DisplayWindow.Inflate(18), 14, 14);
        Paint.DrawLabel(context, "EL-531TH", new Point(DrawingWidth / 2, 38), 30, NameBrush);
        foreach (var place in KeyPlace.All)
        {
            // A label alone stands in the middle; two share the width between the keys.
            var isAlone = place.Second.Length == 0 || place.Alpha.Length == 0;
            var side = isAlone ? 0 : place.Area.Width / 4;
            var above = place.Area.Top - LabelDistance;
            var middle = place.Area.Center.X;
            Paint.DrawLabel(context, place.Second, new Point(middle - side, above), LabelSize, SecondBrush);
            Paint.DrawLabel(context, place.Alpha, new Point(middle + (side * 1.6), above), LabelSize, AlphaBrush);
            Paint.DrawLabel(context, place.Below, new Point(middle, place.Area.Bottom + LabelDistance), LabelSize, NameBrush);
        }
    }
}
