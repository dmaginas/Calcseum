using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>A plain case, 10 units for each millimetre of the original (139 × 76 mm), with a margin around it.</summary>
public sealed class CaseDrawing : Control
{
    public const double DrawingWidth = 760 + 2 * CaseMargin;

    public const double DrawingHeight = 1390 + 2 * CaseMargin;

    private const double CaseMargin = 35;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 75,35 H 755 Q 795,35 795,75 V 1385 Q 795,1425 755,1425 H 75 Q 35,1425 35,1385 V 75 Q 35,35 75,35 Z");

    private static readonly IBrush CaseBrush = new SolidColorBrush(Color.Parse("#26262A")).ToImmutable();
    private static readonly IBrush PaneBrush = new SolidColorBrush(Color.Parse("#1A0303")).ToImmutable();

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(CaseBrush, null, Case);
        context.DrawRectangle(PaneBrush, null, SevenSegmentDisplay.Pane, 12, 12);
    }
}
