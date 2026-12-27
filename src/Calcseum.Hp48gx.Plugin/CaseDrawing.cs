using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// Everything that does not move: the case, the front, and the labels beside the keys (hp48gx-look.md, Drawing area).
/// </summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 808;
    public const double DrawingHeight = 1797;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 45,0 H 763 A 45,45 0 0 1 808,45 V 1699 C 808,1746 776,1779 728,1781 Q 404,1813 80,1781 " +
        "C 32,1779 0,1746 0,1699 V 45 A 45,45 0 0 1 45,0 Z");

    private const double StepHeight = 5;
    private const double MenuBandTop = 643;
    private const double LowerPartTop = 765;

    /// <summary>The front with the groove around it, and the front alone.</summary>
    private static readonly Geometry Groove = Geometry.Parse(
        "M 57,33 H 763 A 17,17 0 0 1 780,50 V 1677 A 58,58 0 0 1 722,1735 H 98 A 58,58 0 0 1 40,1677 V 50 A 17,17 0 0 1 57,33 Z");

    private static readonly Geometry Front = Geometry.Parse(
        "M 60,36 H 757 A 15,15 0 0 1 772,51 V 1677 A 50,50 0 0 1 722,1727 H 95 A 50,50 0 0 1 45,1677 V 51 A 15,15 0 0 1 60,36 Z");

    /// <summary>Light falls on the lower edge of the groove.</summary>
    private static readonly Geometry GrooveLight = Geometry.Parse("M 42.5,1677 A 55.5,54.5 0 0 0 98,1731.5 H 721 A 55.5,54.5 0 0 0 776.5,1677");

    private static readonly Geometry Notch = Paint.Polygon(new(304.5, 12), new(316, 32), new(293, 32));

    /// <summary>The middle of the dark area; the shadow around it reaches its soft edges.</summary>
    private static readonly Rect RecessTop = new(94, 169, 627, 1);

    private static readonly Geometry Slope = Geometry.Parse("M 90,532 H 722 L 738,561 Q 744,572 733,572 H 86 Q 76,572 80,561 Z");

    private static readonly RoundedRect[] DigitFields =
    [
        new(new Rect(191, 1232, 139, 109), 6, 0, 0, 0), new(new Rect(337, 1232, 135, 109)), new(new Rect(478, 1232, 139, 109), 0, 6, 0, 0),
        new(new Rect(191, 1347, 139, 112)), new(new Rect(337, 1347, 135, 112)), new(new Rect(478, 1347, 139, 112)),
        new(new Rect(191, 1464.5, 139, 109.5)), new(new Rect(337, 1464.5, 135, 109.5)), new(new Rect(478, 1464.5, 139, 109.5), 0, 0, 6, 0),
    ];

    private static readonly RoundedRect ShiftField = new(new Rect(59, 1464.5, 126, 109.5), 6, 0, 0, 6);

    private static readonly IBrush CaseBrush = Paint.Solid("#4C4E51");
    private static readonly IBrush NotchBrush = Paint.Solid("#3B3D42");
    private static readonly IBrush GrooveBrush = Paint.Solid("#393636");
    private static readonly IPen GrooveLine = Paint.Line(Paint.Fade(("#006A6866", 0), ("#6A6866", 0.7)), 3);
    private static readonly IBrush UpperBrush = Paint.Solid("#707978");
    private static readonly IBrush LowerBrush = Paint.Solid("#4F5555");
    private static readonly IBrush UpperStepBrush = Paint.Solid("#545B5D");
    private static readonly IBrush LowerStepBrush = Paint.Solid("#4C5354");
    private static readonly IBrush DigitFieldBrush = Paint.Solid("#6D7474");
    private static readonly IBrush ShiftFieldBrush = Paint.Solid("#717877");
    private static readonly IBrush RecessBrush = Paint.Solid("#42484B");
    private static readonly BoxShadows RecessShadow = new(new BoxShadow { Blur = 12, Spread = 12, Color = Color.Parse("#42484B") });

    private static readonly IBrush SlopeBrush = Paint.Fade(
        ("#A4998B", 0), ("#B1A493", 0.4), ("#C5B4A0", 0.8), ("#CDBEA9", 0.92), ("#8C9596", 1));

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(CaseBrush, null, Case);
        context.DrawGeometry(NotchBrush, null, Notch);
        context.DrawGeometry(GrooveBrush, null, Groove);
        context.DrawGeometry(null, GrooveLine, GrooveLight);
        using (context.PushGeometryClip(Front))
        {
            DrawFront(context);
        }

        foreach (var label in FrontLabels.All)
        {
            label.Draw(context);
        }
    }

    private static void DrawFront(DrawingContext context)
    {
        context.FillRectangle(UpperBrush, new Rect(0, 0, DrawingWidth, LowerPartTop));
        context.FillRectangle(LowerBrush, new Rect(0, LowerPartTop, DrawingWidth, DrawingHeight - LowerPartTop));
        context.FillRectangle(UpperStepBrush, new Rect(0, MenuBandTop, DrawingWidth, StepHeight));
        context.FillRectangle(LowerStepBrush, new Rect(0, LowerPartTop, DrawingWidth, StepHeight));
        context.DrawRectangle(RecessBrush, null, new RoundedRect(RecessTop), RecessShadow);
        context.DrawGeometry(SlopeBrush, null, Slope);
        foreach (var field in DigitFields)
        {
            context.DrawRectangle(DigitFieldBrush, null, field);
        }

        context.DrawRectangle(ShiftFieldBrush, null, ShiftField);
    }
}
