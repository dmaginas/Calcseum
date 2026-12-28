using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using static Calcseum.CasioCfx400.Plugin.LabelPart;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// Everything that does not move (cfx400-look.md): the two parts of the watch head with the bar between them, the black
/// panel around the LCD with its labels and colour strips, and the key panel with its rim and grid. The bracelet is
/// not drawn. All places are in the units of cfx400-look.md, 10 for each millimetre; the drawing moves them by
/// <see cref="Origin"/> to the right, because the buttons stand out at the left.
/// </summary>
public sealed class CaseDrawing : Control
{
    /// <summary>x −22 to 362 of cfx400-look.md, Drawing area.</summary>
    public const double DrawingWidth = 384;

    public const double DrawingHeight = 425;

    /// <summary>Where x = 0 of cfx400-look.md is in the drawing.</summary>
    public const double Origin = 22;

    /// <summary>The LCD (cfx400-look.md, Drawing area), in the units of the drawing.</summary>
    internal static readonly Rect DisplayWindow = new(57 + Origin, 39, 226, 113);

    /// <summary>The words of the front. CASIO and JAPAN N are not drawn (decided 2026-12-28).</summary>
    internal static readonly string[] FrontWords =
        ["Calcseum", "CFX-400", "SCIENTIFIC CALCULATOR", "C/ADJ", "MODE/AC", "LIGHT/F1", "F2/INV"];

    /// <summary>The columns and rows of the grid of the keys (cfx400-look.md, Keys). Before the outline, which needs the
    /// places of the keys.</summary>
    internal static readonly double[] GridColumns = [33, 101.5, 170, 238.5, 307];

    internal static readonly double[] GridRows = [243, 281, 319.5, 357.5, 395.5];

    /// <summary>
    /// The outline of the whole device; the window is cut to it: the upper part, the bar, the lower part, and the
    /// buttons, as one line round all of them.
    /// </summary>
    internal static readonly Geometry Case = CreateOutline();

    private static readonly IBrush ChromeBrush = Paint.Solid("#CFCFCA");
    private static readonly IBrush LightBrush = Paint.Solid("#F2F2EE");
    private static readonly IBrush DarkEdgeBrush = Paint.Solid("#7E807C");
    private static readonly IPen EdgePen = Paint.Line(DarkEdgeBrush, 1);
    private static readonly IBrush BevelBrush = Paint.Solid("#EDEDE8");
    private static readonly IBrush PanelBrush = Paint.Solid("#262624");
    private static readonly IPen SilverPen = Paint.Line(Paint.Solid("#D8D8D0"), 1.5);
    private static readonly IBrush CyanBrush = Paint.Solid("#7FD6CF");
    private static readonly IBrush OrangeBrush = Paint.Solid("#E2A070");
    private static readonly IPen RimPen = Paint.Line(Paint.Solid("#A89F6A"), 7);
    private static readonly IBrush KeyPanelBrush = Paint.Solid("#2E302F");
    private static readonly IPen GridPen = Paint.Line(Paint.Solid("#B8B595"), 1.3);

    private static readonly Geometry UpperPart = Paint.RoundedRect(new Rect(0, 0, 340, 191), 13, 10);
    private static readonly Geometry LowerPart = Paint.RoundedRect(new Rect(0, 213, 340, 212), 10, 23);

    /// <summary>The silver line 5 inside the black panel, 1.5 wide; on the right side the colour strips replace it.</summary>
    private static readonly Geometry SilverLine = CreateSilverLine();

    /// <summary>The colour strips at x 305 to 311, from the top down: top, bottom, and colour.</summary>
    private static readonly (double Top, double Bottom, bool IsCyan, bool IsWhite)[] Strips =
        [(41, 66, true, false), (69, 95, false, true), (100, 126, true, false), (129, 155, false, false)];

    private static readonly Point[] SquareCenters = [new(46, 43), new(46, 149), new(298, 44), new(298, 153)];

    private static readonly Label[] FrontLabels = CreateFrontLabels();

    public CaseDrawing()
    {
        Width = DrawingWidth;
        Height = DrawingHeight;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        using var origin = context.PushTransform(Matrix.CreateTranslation(Origin, 0));

        // The bar: chrome, then two light stripes with dark lines between them (cfx400-look.md, Drawing area).
        context.DrawRectangle(DarkEdgeBrush, null, new Rect(10, 191, 320, 22));
        context.DrawRectangle(ChromeBrush, null, new Rect(10, 191, 320, 7));
        context.DrawRectangle(LightBrush, null, new Rect(10, 199, 320, 8));
        context.DrawRectangle(LightBrush, null, new Rect(10, 210, 320, 3));
        context.DrawGeometry(ChromeBrush, EdgePen, UpperPart);
        context.DrawGeometry(ChromeBrush, EdgePen, LowerPart);

        context.DrawRectangle(BevelBrush, null, new Rect(24.5, 8.5, 291, 169), 20.5, 20.5);
        context.DrawRectangle(PanelBrush, null, new Rect(27, 11, 286, 164), 18, 18);
        context.DrawGeometry(null, SilverPen, SilverLine);
        foreach (var (stripTop, stripBottom, isCyan, isWhite) in Strips)
        {
            var brush = isCyan ? CyanBrush : isWhite ? LightBrush : OrangeBrush;
            context.DrawRectangle(brush, null, new Rect(305, stripTop, 6, stripBottom - stripTop));
        }

        foreach (var center in SquareCenters)
        {
            context.DrawRectangle(LightBrush, null, new Rect(center.X - 3.5, center.Y - 3.5, 7, 7));
        }

        foreach (var label in FrontLabels)
        {
            label.Draw(context);
        }

        // The rim, 7 wide, drawn as a line along its middle; the key panel; the grid of thin lines (cfx400-look.md, Keys).
        context.DrawRectangle(null, RimPen, new Rect(23.5, 229.5, 293, 178), 9.5, 9.5);
        context.DrawRectangle(KeyPanelBrush, null, new Rect(27, 235, 286, 167), 8, 8);
        var (left, right, top, bottom) = (GridColumns[0], GridColumns[^1], GridRows[0], GridRows[^1]);
        context.DrawRectangle(null, GridPen, new Rect(left, top, right - left, bottom - top), 3, 3);
        foreach (var x in GridColumns[1..^1])
        {
            context.DrawLine(GridPen, new Point(x, top), new Point(x, bottom));
        }

        foreach (var y in GridRows[1..^1])
        {
            context.DrawLine(GridPen, new Point(left, y), new Point(right, y));
        }
    }

    private static Geometry CreateSilverLine()
    {
        const double inset = 5.75; // The middle of the line.
        var (left, top, right, bottom, radius) = (27 + inset, 11 + inset, 313 - inset, 175 - inset, 18 - inset);
        var shape = new StreamGeometry();
        using var context = shape.Open();
        context.BeginFigure(new Point(right, top + radius), isFilled: false);
        context.ArcTo(new Point(right - radius, top), new Size(radius, radius), 0, false, SweepDirection.CounterClockwise);
        context.LineTo(new Point(left + radius, top));
        context.ArcTo(new Point(left, top + radius), new Size(radius, radius), 0, false, SweepDirection.CounterClockwise);
        context.LineTo(new Point(left, bottom - radius));
        context.ArcTo(new Point(left + radius, bottom), new Size(radius, radius), 0, false, SweepDirection.CounterClockwise);
        context.LineTo(new Point(right - radius, bottom));
        context.ArcTo(new Point(right, bottom - radius), new Size(radius, radius), 0, false, SweepDirection.CounterClockwise);
        context.EndFigure(isClosed: false);
        return shape;
    }

    /// <summary>
    /// cfx400-look.md, Front labels: "Calcseum" in the place of the logo, white, bold; the button names turned beside
    /// the buttons. The widths of the strokes are our own choice.
    /// </summary>
    private static Label[] CreateFrontLabels()
    {
        var bold = new LetterStyle(Paint.Sans, Stroke: 1);
        var wide = new LetterStyle(Paint.Sans, Stroke: 0.5, Spacing: 0.15);
        var small = new LetterStyle(Paint.Sans, Stroke: 0.4, Spacing: 0.08);
        var white = LightBrush;

        // Turned 90° clockwise, the text reads downward and its tops point to the right; anticlockwise, the opposite.
        var clockwise = new Matrix(0, 1, -1, 0, 0, 0);
        var anticlockwise = new Matrix(0, -1, 1, 0, 0, 0);
        LabelPart Down(string text, double top, double bottom) =>
            Text(text, small, top, bottom, -(46 - 3.5), 7).Turn(clockwise);
        LabelPart Up(string text, double top, double bottom) =>
            Text(text, small, -bottom, -top, 298 + 3.5, 7).Turn(anticlockwise);

        return
        [
            new(white, Text(FrontWords[0], bold, 79, 135, 34, 9)),
            new(Paint.Solid("#C9B26A"), Text(FrontWords[1], bold, 192, 267, 35, 9)),
            new(Paint.Solid("#D9CBA2"), Text(FrontWords[2], wide, 85, 262, 168, 9)),
            new(white, Down(FrontWords[3], 49, 80), Down(FrontWords[4], 96, 143), Up(FrontWords[5], 49, 95),
                Up(FrontWords[6], 105, 149)),
        ];
    }

    /// <summary>One line clockwise round the parts and the buttons (cfx400-look.md, Drawing area and Buttons).</summary>
    private static Geometry CreateOutline()
    {
        var shape = new StreamGeometry();
        using var context = shape.Open();
        Point At(double x, double y) => new(x + Origin, y);
        void Line(double x, double y) => context.LineTo(At(x, y));
        void Arc(double x, double y, double radius, bool isLarge = false) =>
            context.ArcTo(At(x, y), new Size(radius, radius), 0, isLarge, SweepDirection.Clockwise);

        context.BeginFigure(At(13, 0), isFilled: true);
        Line(327, 0);
        Arc(340, 13, 13);
        AddButton(KeyPlace.LookArea(Cfx400Key.L), isLeft: false);
        AddButton(KeyPlace.LookArea(Cfx400Key.A), isLeft: false);
        Line(340, 181);
        Arc(330, 191, 10);
        Line(330, 213);
        Arc(340, 223, 10);
        Line(340, 402);
        Arc(317, 425, 23);
        Line(23, 425);
        Arc(0, 402, 23);
        Line(0, 223);
        Arc(10, 213, 10);
        Line(10, 191);
        Arc(0, 181, 10);
        AddButton(KeyPlace.LookArea(Cfx400Key.C), isLeft: true);

        // The round pusher of B, which stands out from x −8 to 0.
        var (center, radius) = (KeyPlace.PusherCenter, KeyPlace.PusherRadius);
        var reach = Math.Sqrt((radius * radius) - (center.X * center.X));
        Line(0, center.Y + reach);
        Arc(0, center.Y - reach, radius, isLarge: true);
        Line(0, 13);
        Arc(13, 0, 13);
        context.EndFigure(isClosed: true);
        return shape;

        void AddButton(Rect button, bool isLeft)
        {
            const double r = KeyPlace.ButtonRadius;
            if (isLeft)
            {
                Line(0, button.Bottom);
                Line(button.Left + r, button.Bottom);
                Arc(button.Left, button.Bottom - r, r);
                Line(button.Left, button.Top + r);
                Arc(button.Left + r, button.Top, r);
                Line(0, button.Top);
            }
            else
            {
                Line(340, button.Top);
                Line(button.Right - r, button.Top);
                Arc(button.Right, button.Top + r, r);
                Line(button.Right, button.Bottom - r);
                Arc(button.Right - r, button.Bottom, r);
                Line(340, button.Bottom);
            }
        }
    }
}
