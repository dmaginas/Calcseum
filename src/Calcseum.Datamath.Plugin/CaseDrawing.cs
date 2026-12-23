using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>Everything that does not move: the case, the faceplate, and the name strip (datamath-look.md).</summary>
public sealed class CaseDrawing : Control
{
    /// <summary>10 units for each millimetre of the original. The device is symmetric about its vertical middle.</summary>
    public const double DrawingWidth = 830;

    public const double DrawingHeight = 1460;

    private const double StripTop = 451;
    private const double StripBottom = 555;
    private const double NameBaseline = 530;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 90,35 H 740 Q 765,35 766,60 C 770,140 776,230 780,300 C 788,470 795,640 795,800 V 1000 " +
        "C 795,1140 788,1270 777,1390 Q 775,1425 740,1425 H 90 Q 55,1425 53,1390 " +
        "C 42,1270 35,1140 35,1000 V 800 C 35,640 42,470 50,300 C 54,230 60,140 64,60 Q 65,35 90,35 Z");

    /// <summary>The place of the digits. The window fills the upper end of the faceplate.</summary>
    internal static readonly Rect DisplayWindow = new(120, 293, 590, 82);

    private static readonly Geometry Rim = Geometry.Parse(
        "M 163,266 H 667 C 706,266 733,298 735,345 C 740,430 753,520 753,620 C 753,860 750,1100 747,1367 " +
        "H 83 C 80,1100 77,860 77,620 C 77,520 90,430 95,345 C 97,298 124,266 163,266 Z");

    private static readonly Geometry FrontEdge = Geometry.Parse("M 83,1367 H 747 L 780,1425 H 50 Z");

    private static readonly Geometry Faceplate = Geometry.Parse(
        "M 167,293 H 663 C 688,293 707,313 709,338 L 710,360 C 715,440 728,520 728,620 C 728,860 725,1100 722,1342 " +
        "H 108 C 105,1100 102,860 102,620 C 102,520 115,440 120,360 L 121,338 C 123,313 142,293 167,293 Z");

    private static readonly IBrush CaseBrush = Paint.Horizontal(
        ("#9A8562", 0), ("#B8A078", 0.14), ("#B8A078", 0.86), ("#9A8562", 1));

    private static readonly IBrush RimBrush = Paint.Vertical(("#DCC6A0", 0), ("#C5AC80", 0.25), ("#C5AC80", 1));
    private static readonly IBrush FrontEdgeBrush = Paint.Solid("#A38D68");
    private static readonly IBrush FaceplateBrush = Paint.Solid("#252523");
    private static readonly IBrush WindowBrush = Paint.Solid("#3A0A10");
    private static readonly IBrush RecessBrush = Paint.Solid("#0A0808");
    private static readonly IBrush StripBrush = Paint.Solid("#1D1D1C");
    private static readonly IPen StripPen = Paint.Line(Paint.Solid("#45443F"), 2);
    private static readonly IBrush NameBrush = Paint.Solid("#D9CDA6");

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(CaseBrush, null, Case);
        using (context.PushGeometryClip(Case))
        {
            context.DrawGeometry(FrontEdgeBrush, null, FrontEdge);
        }

        context.DrawGeometry(RimBrush, null, Rim);
        context.DrawGeometry(FaceplateBrush, null, Faceplate);
        using (context.PushGeometryClip(Faceplate))
        {
            FillBand(context, WindowBrush, DisplayWindow.Top, DisplayWindow.Bottom);
            FillBand(context, RecessBrush, DisplayWindow.Bottom, StripTop);
            FillBand(context, StripBrush, StripTop, StripBottom);
            context.DrawLine(StripPen, new Point(0, StripTop), new Point(DrawingWidth, StripTop));
            context.DrawLine(StripPen, new Point(0, StripBottom), new Point(DrawingWidth, StripBottom));
        }

        LineLabel.DrawName(context, new Point(229, NameBaseline), NameBrush);
        LineLabel.DrawTwo(context, new Point(648, NameBaseline), NameBrush);
    }

    private static void FillBand(DrawingContext context, IBrush brush, double top, double bottom) =>
        context.DrawRectangle(brush, null, new Rect(0, top, DrawingWidth, bottom - top));
}
