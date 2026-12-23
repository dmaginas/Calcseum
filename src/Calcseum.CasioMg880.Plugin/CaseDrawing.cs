using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>Everything that does not move: the case, the frame of the display, and the labels of the front (mg880-look.md).</summary>
public sealed class CaseDrawing : Control
{
    /// <summary>10 units for each millimetre of the original, which is 68 × 114 mm.</summary>
    public const double DrawingWidth = 680;

    public const double DrawingHeight = 1140;

    private const double FrontTop = 11;
    private const double FrontBottom = 1129;
    private const double CapitalHeight = 12;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 10,0 H 670 Q 680,0 680,10 V 1130 Q 680,1140 670,1140 H 10 Q 0,1140 0,1130 V 10 Q 0,0 10,0 Z");

    /// <summary>The LCD.</summary>
    internal static readonly Rect DisplayWindow = new(113, 85, 454, 123);

    private static readonly Rect Panel = new(30, 25, 620, 255);
    private static readonly Rect Bezel = new(75, 45, 530, 204);
    private static readonly Rect DisplayFrame = new(91, 62, 498, 176);
    private static readonly Rect Stripe = new(30, 433, 620, 10);
    private static readonly Rect Badge = new(528, 330, 95, 79);

    /// <summary>Around the blue key, AIM, and FIRE.</summary>
    private static readonly Rect[] KeyFrames = [new(43, 672, 110, 107), new(285, 1004, 110, 108), new(527, 1004, 110, 108)];

    private static readonly IBrush BlackBrush = Paint.Solid("#22221E");

    /// <summary>The front is rounded off at both sides, 25 units wide.</summary>
    private static readonly IBrush FrontBrush = Paint.Horizontal(
        ("#A3A5A2", 0), ("#E9EAE6", 0.013), ("#E9EAE6", 0.022), ("#C8CAC7", 0.037),
        ("#C8CAC7", 0.963), ("#E9EAE6", 0.978), ("#E9EAE6", 0.987), ("#A3A5A2", 1));

    private static readonly IPen LightScratchPen = Paint.Line(Paint.Solid("#FFFFFF", 0.07), 1);
    private static readonly IPen DarkScratchPen = Paint.Line(Paint.Solid("#000000", 0.025), 1);
    private static readonly IBrush PanelBrush = Paint.Solid("#B4B6AF");
    private static readonly IPen PanelPen = Paint.Line(Paint.Solid("#6F716C"), 1.5);
    private static readonly IBrush BezelBrush = Paint.Solid("#191A16");
    private static readonly IBrush DisplayFrameBrush = Paint.Solid("#6E776F");
    private static readonly IBrush LabelBrush = Paint.Solid("#2A2B2A");
    private static readonly IPen FrontPen = Paint.Line(LabelBrush, 2.5);
    private static readonly IPen SeparatorPen = Paint.Line(LabelBrush, 2);
    private static readonly IBrush StripeBrush = Paint.Solid("#7A7458");
    private static readonly IBrush BlueBrush = Paint.Solid("#40609A");
    private static readonly IPen BluePen = Paint.Line(BlueBrush, 1.5, PenLineJoin.Miter);
    private static readonly IBrush NoteBrush = Paint.Solid("#E04E0A");
    private static readonly IPen StemPen = Paint.Line(NoteBrush, 3);
    private static readonly IBrush LightBrush = Paint.Solid("#F2F2EE");

    /// <summary>The blue part of the badge, with the round corners of the badge at the bottom.</summary>
    private static readonly Geometry BadgeFoot = Geometry.Parse("M 528,391 H 623 V 403 Q 623,409 617,409 H 534 Q 528,409 528,403 Z");

    /// <summary>The beam of the two notes; it rises a little.</summary>
    private static readonly Geometry Beam = Geometry.Parse("M 561.5,346 L 600.5,340 V 349 L 561.5,355 Z");

    private static readonly LineLabel[] Labels =
    [
        new("Calcseum", new(111.5, 371.5), new(121, 21), LabelBrush, stroke: 3.8, gap: 2.2),
        new("ELECTRONIC CALCULATOR", new(290, 372), new(216, CapitalHeight), LabelBrush),
        new("MG-880", new(461, 372), new(70, 14), LabelBrush, stroke: 2.7, gap: 2),
        new("GAME", new(576.5, 400), new(72, 11), LightBrush, stroke: 2, gap: 6),
        new("GAME", new(318.5, 496), new(49, CapitalHeight), Paint.Solid("#7483A0")),
        new("AUTO POWER-OFF", new(551.5, 497), new(147, CapitalHeight), LabelBrush),
        BesideKey("MELODY", 0, 662, 65),
        BesideKey("GAME", 0, 768, 49),
        BesideKey("Si", 1, 671, 14),
        BesideKey("Do", 2, 671, 21),
        BesideKey("Re", 3, 671, 20),
        BesideKey("Fa", 1, 782, 17),
        BesideKey("Sol", 2, 782, 24),
        BesideKey("La", 3, 782, 17),
        BesideKey("Do", 1, 892, 21),
        BesideKey("Re", 2, 892, 20),
        BesideKey("Mi", 3, 892, 17),
        BesideKey("Si", 1, 1003, 14),
        BesideKey("La", 2, 994, 17),
        BesideKey("ON", 0, 1101, 24),
        BesideKey("AIM", 2, 1101, 29),
        BesideKey("FIRE", 4, 1101, 32),
    ];

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(BlackBrush, null, Case);
        context.DrawRectangle(FrontBrush, null, new Rect(0, FrontTop, DrawingWidth, FrontBottom - FrontTop));
        DrawBrushedSilver(context);

        context.DrawRectangle(PanelBrush, PanelPen, Panel, 18, 18);
        context.DrawRectangle(BezelBrush, null, Bezel, 10, 10);
        context.DrawRectangle(DisplayFrameBrush, null, DisplayFrame, 4, 4);
        context.DrawLine(FrontPen, new Point(31.25, 301), new Point(648.75, 301));
        context.DrawRectangle(StripeBrush, null, Stripe);

        context.DrawLine(SeparatorPen, new Point(412, 365), new Point(412, 379));
        DrawBadge(context);
        foreach (var frame in KeyFrames)
        {
            context.DrawRectangle(BluePen, frame.Deflate(BluePen.Thickness / 2));
        }

        foreach (var label in Labels)
        {
            label.Draw(context);
        }
    }

    /// <summary>Very faint lines in an uneven, but fixed pattern.</summary>
    private static void DrawBrushedSilver(DrawingContext context)
    {
        for (var i = 0; FrontTop + 2 + i * 3 < FrontBottom; i++)
        {
            var y = FrontTop + 2 + i * 3;
            if (i * i % 7 is var pattern and < 3)
            {
                context.DrawLine(pattern == 1 ? DarkScratchPen : LightScratchPen, new Point(1, y), new Point(DrawingWidth - 1, y));
            }
        }
    }

    /// <summary>Our own drawing in the place of the original one: two notes joined by a beam, above GAME.</summary>
    private static void DrawBadge(DrawingContext context)
    {
        context.DrawGeometry(BlueBrush, null, BadgeFoot);
        context.DrawRectangle(null, BluePen, Badge.Deflate(BluePen.Thickness / 2), 6, 6);
        context.DrawGeometry(NoteBrush, null, Beam);
        context.DrawLine(StemPen, new Point(563, 352), new Point(563, 375));
        context.DrawLine(StemPen, new Point(599, 346), new Point(599, 369));
        context.DrawEllipse(NoteBrush, null, new Point(555.5, 376.5), 9, 7);
        context.DrawEllipse(NoteBrush, null, new Point(591.5, 370.5), 9, 7);
    }

    private static LineLabel BesideKey(string text, int column, double y, double width) =>
        new(text, new Point(KeyPlace.FindCenterX(column), y), new Size(width, CapitalHeight), LabelBrush);
}
