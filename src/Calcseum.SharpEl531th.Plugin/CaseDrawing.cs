using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>
/// Everything that does not move: the case, the front, and the labels beside the keys (el531th-look.md, Drawing area).
/// </summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 800;
    public const double DrawingHeight = 1610;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 78,7 Q 400,-7 722,7 C 765,9 800,44 800,87 V 1523 C 800,1566 765,1601 722,1603 " +
        "Q 400,1617 78,1603 C 35,1601 0,1566 0,1523 V 87 C 0,44 35,9 78,7 Z");

    internal static readonly Rect DisplayWindow = new(86, 203, 628, 208);

    private const double FrontLineWidth = 2.5;
    private const double ArrowFieldWidth = 8;

    /// <summary>The white upper part of the front; its outline is the thin dark line.</summary>
    private static readonly Geometry UpperPart = Geometry.Parse(
        "M 21,479 C 22,440 24,400 24,360 V 87 C 24,56 48,31 78,30 Q 400,18 722,30 C 752,31 776,56 776,87 V 360 " +
        "C 776,400 778,440 779,479 Z");

    private static readonly Geometry BlackField = Geometry.Parse(
        "M 21,479 H 779 C 780,520 786,560 786,600 V 1520 C 786,1556 757,1584 721,1585 " +
        "Q 400,1599 79,1585 C 43,1584 14,1556 14,1520 V 600 C 14,560 20,520 21,479 Z");

    private static readonly IBrush WhiteBrush = Paint.Solid("#FFFFFF");

    /// <summary>The edge of the case gets darker towards the outside: lines along the outline, of which half is visible.</summary>
    private static readonly IPen[] EdgeSteps =
    [
        Paint.Line(Paint.Solid("#F0F0F0"), 20), Paint.Line(Paint.Solid("#DFDFDF"), 16), Paint.Line(Paint.Solid("#D4D4D4"), 8),
    ];

    private static readonly IBrush UpperBrush = Paint.Solid("#F6F6F5");
    private static readonly IPen UpperShade = Paint.Line(Paint.Solid("#A0A0A0", 0.15), 20);
    private static readonly IPen NarrowUpperShade = Paint.Line(Paint.Solid("#A0A0A0", 0.25), 11);
    private static readonly IPen FrontLine = Paint.Line(Paint.Solid("#303030"), FrontLineWidth);
    private static readonly IBrush BlackBrush = Paint.Solid("#282A29");
    private static readonly IBrush ArrowFieldBrush = Paint.Solid("#101010");
    private static readonly IPen BlackLine = Paint.Line(ArrowFieldBrush, FrontLineWidth);
    private static readonly IPen ArrowField = new Pen(
        ArrowFieldBrush, 2 * ArrowFieldWidth, lineJoin: PenLineJoin.Round).ToImmutable();

    /// <summary>The space between the arrow keys is not darker than the front.</summary>
    private static readonly Rect ArrowCentre = new(new Point(305, 590), new Point(497, 654));

    /// <summary>Around each key, the black field is a little darker.</summary>
    private static readonly BoxShadows KeyShadow = new(
        new BoxShadow { Blur = 10, Spread = 3, OffsetY = 2, Color = Color.FromArgb(150, 0, 0, 0) });

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        DrawEdge(context);
        DrawUpperPart(context);
        context.DrawGeometry(BlackBrush, BlackLine, BlackField);
        foreach (var place in KeyPlace.All.Where(place => KeyShape.IsArrow(place.Key)))
        {
            context.DrawGeometry(ArrowFieldBrush, ArrowField, KeyShape.Find(place));
        }

        context.DrawRectangle(BlackBrush, null, ArrowCentre);
        foreach (var place in KeyPlace.All.Where(place => place.Radius > 0))
        {
            context.DrawRectangle(BlackBrush, null, new RoundedRect(place.Area, place.Radius), KeyShadow);
        }

        foreach (var label in FrontLabels.All)
        {
            label.Draw(context);
        }
    }

    private static void DrawEdge(DrawingContext context)
    {
        context.DrawGeometry(WhiteBrush, null, Case);
        using var clip = context.PushGeometryClip(Case);
        foreach (var step in EdgeSteps)
        {
            context.DrawGeometry(null, step, Case);
        }
    }

    private static void DrawUpperPart(DrawingContext context)
    {
        context.DrawGeometry(UpperBrush, null, UpperPart);
        using (context.PushGeometryClip(UpperPart))
        {
            context.DrawGeometry(null, UpperShade, UpperPart);
            context.DrawGeometry(null, NarrowUpperShade, UpperPart);
        }

        context.DrawGeometry(null, FrontLine, UpperPart);
    }
}
