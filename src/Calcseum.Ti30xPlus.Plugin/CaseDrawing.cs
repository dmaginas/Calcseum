using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// Everything that does not move, still plain: the case, the frame of the display, and the second functions above the
/// keys. The measures and colours are those of story 7.
/// </summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 700;
    public const double DrawingHeight = 1420;

    private const double LabelSize = 16;
    private const double LabelDistance = 12;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 40,0 H 660 Q 700,0 700,40 V 1380 Q 700,1420 660,1420 H 40 Q 0,1420 0,1380 V 40 Q 0,0 40,0 Z");

    /// <summary>192 × 72 dots of 3.125 units.</summary>
    internal static readonly Rect DisplayWindow = new(50, 90, 600, 225);

    private static readonly IBrush CaseBrush = Paint.Solid("#2A2D33");
    private static readonly IBrush FrameBrush = Paint.Solid("#111316");
    private static readonly IBrush SecondBrush = Paint.Solid("#8CC8EE");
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
        context.DrawRectangle(FrameBrush, null, DisplayWindow.Inflate(16), 12, 12);
        Paint.DrawLabel(context, "TI-30X Plus MathPrint", new Point(DrawingWidth / 2, 40), 26, NameBrush);
        foreach (var place in KeyPlace.All)
        {
            Paint.DrawLabel(
                context, place.Second, new Point(place.Area.Center.X, place.Area.Top - LabelDistance), LabelSize, SecondBrush);
        }
    }
}
