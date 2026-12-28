using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// Everything that does not move, drawn plainly: the case with its four buttons at the sides, and the frame of the
/// display. The look true to the watch comes later.
/// </summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 520;

    public const double DrawingHeight = 640;

    /// <summary>The outline of the case and of the buttons that stand out at its sides; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "F1 M 60,0 H 460 Q 500,0 500,40 V 600 Q 500,640 460,640 H 60 Q 20,640 20,600 V 40 Q 20,0 60,0 Z " +
        "M 0,110 H 21 V 170 H 0 Z M 0,470 H 21 V 530 H 0 Z M 499,110 H 520 V 170 H 499 Z M 499,470 H 520 V 530 H 499 Z");

    /// <summary>The LCD.</summary>
    internal static readonly Rect DisplayWindow = new(70, 40, 380, 180);

    private static readonly Rect Face = new(20, 0, 480, 640);
    private static readonly IBrush CaseBrush = Paint.Solid("#2B2D31");
    private static readonly IBrush FaceBrush = Paint.Solid("#3A3D43");
    private static readonly IBrush FrameBrush = Paint.Solid("#16171A");

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(CaseBrush, null, Face, 40, 40);
        context.DrawRectangle(FaceBrush, null, Face.Deflate(14), 30, 30);
        context.DrawRectangle(FrameBrush, null, DisplayWindow.Inflate(8), 10, 10);
    }
}
