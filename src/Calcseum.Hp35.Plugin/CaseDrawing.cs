using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp35.Plugin;

/// <summary>Everything that does not move: the case with its labels, the frame, and the name plate (hp35-look.md).</summary>
public sealed class CaseDrawing : Control
{
    /// <summary>The size of the drawing area. The device is symmetric about its vertical middle.</summary>
    public const double DrawingWidth = 1490;

    public const double DrawingHeight = 2470;

    private const double LabelCapHeight = 35;
    private const double LabelDistance = 16;

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    internal static readonly Geometry Case = Geometry.Parse(
        "M 230,62 H 1260 Q 1280,62 1292,78 Q 1326,112 1330,150 C 1346,290 1358,440 1370,600 C 1388,900 1395,1200 1395,1500 " +
        "V 2380 Q 1395,2400 1375,2400 H 115 Q 95,2400 95,2380 " +
        "V 1500 C 95,1200 102,900 120,600 C 132,440 144,290 160,150 Q 164,112 198,78 Q 210,62 230,62 Z");

    private static readonly Geometry Rim = Geometry.Parse(
        "M 232,66 H 1258 Q 1281,66 1284,88 C 1300,260 1322,420 1336,600 C 1356,900 1366,1200 1368,1500 L 1376,2220 V 2396 " +
        "H 114 V 2220 L 122,1500 C 124,1200 134,900 154,600 C 168,420 190,260 206,88 Q 209,66 232,66 Z");

    /// <summary>The groove between the rim and the display window and frame.</summary>
    private static readonly Geometry Groove = Geometry.Parse(
        "M 246,96 H 1244 Q 1264,96 1266,116 L 1272,430 L 1328,2384 H 162 L 218,430 L 224,116 Q 226,96 246,96 Z");

    private static readonly Geometry[] Feet =
    [
        Geometry.Parse("M 98,2226 Q 98,2206 118,2204 L 150,2200 Q 160,2200 161,2212 L 170,2398 H 118 Q 106,2398 104,2386 Z"),
        Geometry.Parse("M 1392,2226 Q 1392,2206 1372,2204 L 1340,2200 Q 1330,2200 1329,2212 L 1320,2398 H 1372 Q 1384,2398 1386,2386 Z"),
    ];

    private static readonly Geometry[] FeetLights =
    [
        Geometry.Parse("M 150,2212 L 158,2384"),
        Geometry.Parse("M 1340,2212 L 1332,2384"),
    ];

    private static readonly Geometry DisplayWindow = Geometry.Parse("M 240,112 H 1250 L 1260,385 H 230 Z");
    private static readonly Rect Pane = new(275, 155, 940, 170);
    private static readonly Geometry SilverBar = Geometry.Parse("M 230,392 H 1260 L 1261,420 H 229 Z");

    private static readonly Geometry Frame = Geometry.Parse(
        "M 252,430 H 1238 Q 1257.5,430 1258,450 L 1314.5,2350 Q 1315,2370 1295,2370 H 195 Q 175,2370 175.5,2350 L 232,450 Q 232.5,430 252,430 Z");

    private static readonly Geometry PanelBevel = Geometry.Parse(
        "M 260,438 H 1230 Q 1249,438 1250,456 L 1304,2288 H 186 L 240,456 Q 241,438 260,438 Z");

    private static readonly Geometry Panel = Geometry.Parse(
        "M 272,458 H 1218 Q 1232,458 1233,474 L 1284,2276 H 206 L 257,474 Q 258,458 272,458 Z");

    private static readonly Rect NamePlate = new(230, 2295, 1030, 70);

    private static readonly IBrush CaseBrush = Gradient(
        RelativePoint.TopLeft, new RelativePoint(1, 0, RelativeUnit.Relative),
        ("#5A5852", 0), ("#32312D", 0.045), ("#32312D", 0.955), ("#5A5852", 1));

    private static readonly IBrush RimBrush = Solid("#1E1B18");
    private static readonly IPen RimPen = Line("#6E6A62", 3);
    private static readonly IPen RimShadowPen = Line("#0C0B0A", 8);
    private static readonly IBrush GrooveBrush = Solid("#100E0D");
    private static readonly IPen GroovePen = Line("#4A463F", 2.5);
    private static readonly IBrush FootBrush = Solid("#0D0C0C");
    private static readonly IPen FootLight = Line("#55524C", 4);

    private static readonly IBrush WindowBrush = Solid("#2B1919");
    private static readonly IPen WindowPen = Line("#4C3434", 2);
    private static readonly IBrush PaneBrush = Solid("#100202");
    private static readonly IPen PanePen = Line("#5A1119", 3);

    private static readonly IBrush SilverBrush = Vertical(("#A79F8C", 0), ("#E2DAC5", 0.35), ("#C9C1AD", 0.7), ("#8B8373", 1));
    private static readonly IPen SilverPen = new Pen(
        Gradient(
            RelativePoint.TopLeft, RelativePoint.BottomRight,
            ("#E2DAC5", 0), ("#A79F8C", 0.35), ("#D5CDB8", 0.7), ("#A79F8C", 1)),
        12).ToImmutable();

    private static readonly IBrush BevelBrush = Gradient(
        RelativePoint.TopLeft, new RelativePoint(1, 0, RelativeUnit.Relative),
        ("#5C564D", 0), ("#4A453D", 0.03), ("#4A453D", 0.96), ("#1F1C19", 1));

    private static readonly IBrush PanelBrush = Solid("#3B3731");
    private static readonly IPen PanelPen = Line("#332F2A", 4);
    private static readonly IBrush LightGrain = new SolidColorBrush(Color.Parse("#8A8274"), 0.22).ToImmutable();
    private static readonly IBrush DarkGrain = new SolidColorBrush(Colors.Black, 0.25).ToImmutable();
    private static readonly IBrush LabelBrush = Solid("#E6DFC4");
    private static readonly IBrush PlateBrush = Solid("#141316");
    private static readonly IBrush PlateLabelBrush = Solid("#D8D4C8");

    private static readonly Geometry LightGrains = CreateGrain(seed: 35);
    private static readonly Geometry DarkGrains = CreateGrain(seed: 1972);

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        context.DrawGeometry(CaseBrush, null, Case);
        context.DrawGeometry(RimBrush, RimShadowPen, Rim);
        context.DrawGeometry(null, RimPen, Rim);
        context.DrawGeometry(GrooveBrush, GroovePen, Groove);
        for (var i = 0; i < Feet.Length; i++)
        {
            context.DrawGeometry(FootBrush, null, Feet[i]);
            context.DrawGeometry(null, FootLight, FeetLights[i]);
        }

        context.DrawGeometry(WindowBrush, WindowPen, DisplayWindow);
        context.DrawRectangle(PaneBrush, PanePen, Pane, 12, 12);
        context.DrawGeometry(SilverBrush, null, SilverBar);

        context.DrawGeometry(BevelBrush, null, PanelBevel);
        context.DrawGeometry(PanelBrush, PanelPen, Panel);
        using (context.PushGeometryClip(Panel))
        {
            context.DrawGeometry(LightGrain, null, LightGrains);
            context.DrawGeometry(DarkGrain, null, DarkGrains);
        }

        DrawNamePlate(context);
        context.DrawGeometry(null, SilverPen, Frame);
        DrawLabels(context);
    }

    private static void DrawNamePlate(DrawingContext context)
    {
        const double baseline = 2338;
        const double capHeight = 24;
        context.DrawRectangle(PlateBrush, null, NamePlate);
        KeyLabel.DrawSpaced(context, "CALCSEUM", 420, 78, baseline, capHeight, PlateLabelBrush);
        KeyLabel.DrawSpaced(context, "35", 1150, 26, baseline, capHeight, PlateLabelBrush);
    }

    private static void DrawLabels(DrawingContext context)
    {
        KeyLabel.DrawSpaced(context, "OFF", 313, 25, 523, 24, LabelBrush, KeyLabel.PanelOutline);
        KeyLabel.DrawSpaced(context, "ON", 566, 26, 523, 24, LabelBrush, KeyLabel.PanelOutline);
        foreach (var place in KeyPlace.All.Where(place => !place.HasLabelOnKey))
        {
            KeyLabel.Draw(
                context,
                place.Label,
                place.X,
                place.Opening.Y - LabelDistance,
                LabelCapHeight,
                LabelBrush,
                KeyLabel.PanelOutline);
        }
    }

    /// <summary>Small spots all over the panel. The seed makes each start of the app look the same.</summary>
    private static StreamGeometry CreateGrain(int seed)
    {
        const int spots = 4000;
        const double size = 4;
        var random = new Random(seed);
        var area = Panel.Bounds;
        var grain = new StreamGeometry();
        using var figures = grain.Open();
        for (var i = 0; i < spots; i++)
        {
            var x = area.X + random.NextDouble() * area.Width;
            var y = area.Y + random.NextDouble() * area.Height;
            figures.BeginFigure(new Point(x, y), isFilled: true);
            figures.LineTo(new Point(x + size, y + size / 3));
            figures.LineTo(new Point(x + size / 3, y + size));
            figures.EndFigure(true);
        }

        return grain;
    }

    private static IBrush Solid(string color) => new SolidColorBrush(Color.Parse(color)).ToImmutable();

    private static IPen Line(string color, double width) =>
        new Pen(Solid(color), width, lineCap: PenLineCap.Round).ToImmutable();

    private static IBrush Vertical(params (string Color, double Offset)[] stops) =>
        Gradient(RelativePoint.TopLeft, new RelativePoint(0, 1, RelativeUnit.Relative), stops);

    private static IBrush Gradient(RelativePoint start, RelativePoint end, params (string Color, double Offset)[] stops)
    {
        var brush = new LinearGradientBrush { StartPoint = start, EndPoint = end };
        brush.GradientStops.AddRange(stops.Select(stop => new GradientStop(Color.Parse(stop.Color), stop.Offset)));
        return brush.ToImmutable();
    }
}
