using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// Everything that does not move: the case, the front with its labels, the solar cell, and the arrow pad (ti30x-look.md,
/// Drawing area).
/// </summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 800;
    public const double DrawingHeight = 1702;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 99,0 H 701 A 99,99 0 0 1 800,99 V 1603 A 99,99 0 0 1 701,1702 H 99 A 99,99 0 0 1 0,1603 V 99 A 99,99 0 0 1 99,0 Z");

    internal static readonly Rect DisplayWindow = new(103, 364.5, 594, 243.5);

    private const double SeamY = 644;
    private const double ThinLine = 2;
    private const double GapWidth = 4;

    private static readonly RoundedRect Front = new(new Rect(9, 16, 782, 1668), 85);
    private static readonly RoundedRect SolarCell = new(new Rect(103, 100, 594, 127), 22, 22, 5, 5);
    private static readonly double[] SolarLines = [187, 272, 357, 443, 528, 614];
    private static readonly RoundedRect Guard = new(new Rect(91, 1496, 9, 66), 3);

    /// <summary>The white edge is lighter at the top, down to the end of the round corners.</summary>
    private static readonly IBrush EdgeBrush = Paint.Gradient("#FAFAFA", "#D9DBDA", 99 / DrawingHeight);

    private static readonly IBrush FrontBrush = Paint.Solid("#252734");
    private static readonly IBrush SeamBrush = Paint.Solid("#171923");
    private static readonly IBrush SolarBrush = Paint.Solid("#20090A");
    private static readonly IBrush SolarLineBrush = Paint.Solid("#3B2D2C");
    private static readonly IBrush GapBrush = Paint.Solid("#0F0F11");
    private static readonly IBrush PadBrush = Paint.Solid("#636D74");

    /// <summary>The ridge beside the key on has the colour of the front; its lighter edge is that of the dark keys.</summary>
    private static readonly IPen GuardEdge = Paint.Line(Paint.Solid("#797980", 0.5), 1.5);

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(EdgeBrush, null, Case);
        context.DrawRectangle(FrontBrush, null, Front);
        context.DrawRectangle(SeamBrush, null, new Rect(Front.Rect.X, SeamY - (ThinLine / 2), Front.Rect.Width, ThinLine));
        context.DrawRectangle(SolarBrush, null, SolarCell);
        foreach (var x in SolarLines)
        {
            context.DrawRectangle(
                SolarLineBrush, null, new Rect(x - (ThinLine / 2), SolarCell.Rect.Y, ThinLine, SolarCell.Rect.Height));
        }

        foreach (var place in KeyPlace.All.Where(place => !ArrowPad.IsArrow(place.Key)))
        {
            context.DrawRectangle(GapBrush, null, place.Cap.Inflate(GapWidth, GapWidth));
        }

        context.DrawRectangle(GapBrush, null, ArrowPad.Cap.Inflate(GapWidth, GapWidth));
        context.DrawRectangle(PadBrush, null, ArrowPad.Cap);
        context.DrawRectangle(FrontBrush, null, Guard);
        context.DrawRectangle(null, GuardEdge, Guard.Deflate(0.75, 0.75));
        foreach (var label in FrontLabels.All)
        {
            label.Draw(context);
        }
    }
}
