using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>Everything that does not move, still plain: the case, the frame of the display, and the labels beside the keys.</summary>
public sealed class CaseDrawing : Control
{
    /// <summary>10 units for each millimetre of the original, which is 68 × 114 mm.</summary>
    public const double DrawingWidth = 680;

    public const double DrawingHeight = 1140;

    private const double GameLabelDistance = 17;
    private const double GameLabelSize = 24;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 30,0 H 650 Q 680,0 680,30 V 1110 Q 680,1140 650,1140 H 30 Q 0,1140 0,1110 V 30 Q 0,0 30,0 Z");

    internal static readonly Rect DisplayWindow = new(70, 130, 540, 170);

    private static readonly IBrush CaseBrush = Paint.Solid("#C9CBCC");
    private static readonly IBrush FrameBrush = Paint.Solid("#26282B");
    private static readonly IBrush GameLabelBrush = Paint.Solid("#1F4E9E");

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(CaseBrush, null, Case);
        context.DrawRectangle(FrameBrush, null, DisplayWindow.Inflate(20), 14, 14);
        foreach (var place in KeyPlace.All.Where(place => place.GameLabel.Length > 0))
        {
            var center = new Point(place.Area.Center.X, place.Area.Top - GameLabelDistance);
            Paint.DrawLabel(context, place.GameLabel, center, GameLabelSize, GameLabelBrush);
        }
    }
}
