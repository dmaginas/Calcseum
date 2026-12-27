using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// The display: the picture with the six annunciators above it, or a notice while there is no program. Places, sizes, and
/// colours are those of hp48gx-look.md, section Display.
/// </summary>
public sealed class LiquidCrystalDisplay : Control
{
    /// <summary>What the calculator shows; null while there is no program. An equal picture does not replace the one before.</summary>
    public static readonly StyledProperty<Hp48gxPicture?> PictureProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, Hp48gxPicture?>(nameof(Picture), coerce: KeepIfEqual);

    /// <summary>The notice while there is no program; the menu names the reason.</summary>
    public static readonly IReadOnlyList<string> Notice = ["ROM FILE MISSING", Hp48gxRomFile.Name];

    public static readonly Rect Area = new(87, 175, 638, 357);

    /// <summary>The place of the first pixel in the display.</summary>
    public static readonly Point PictureOrigin = new(13, 41);

    /// <summary>The size of a pixel as measured.</summary>
    public const double PixelSize = 4.636;

    /// <summary>A pixel that is so close to a whole number of screen pixels gets exactly this number.</summary>
    private const double Tolerance = 0.01;

    private const double Radius = 8;
    private const double UpperShadow = 7;
    private const double RightShadow = 12;

    private const double SignTop = 11;

    private static readonly IBrush GlassBrush = CreateGradient(1, 0, "#798C7B", "#758275");
    private static readonly IBrush UpperShadowBrush = CreateGradient(0, 1, "#25231F", "#6025231F");
    private static readonly IBrush RightShadowBrush = CreateGradient(1, 0, "#0025231F", "#25231F");
    private static readonly IBrush DarkBrush = Paint.Solid("#4A4D72");

    /// <summary>
    /// The shapes of the User's Guide, p. 1-2, each 22 high, with the distance from the left edge of the display. The
    /// arrows of the shift keys are holes in their rectangles.
    /// </summary>
    private static readonly Annunciator[] Annunciators =
    [
        new(Hp48gxAnnunciators.LeftShift, 24, null, Geometry.Parse(
            "F0 M 2,0 H 41 Q 43,0 43,2 V 20 Q 43,22 41,22 H 2 Q 0,22 0,20 V 2 Q 0,0 2,0 Z "
            + "M 7,10 L 19,4 V 8.3 H 32 Q 35,8.3 35,11.3 V 22 H 31 V 12 H 19 V 16 Z")),
        new(Hp48gxAnnunciators.RightShift, 150, null, Geometry.Parse(
            "F0 M 2,0 H 41 Q 43,0 43,2 V 20 Q 43,22 41,22 H 2 Q 0,22 0,20 V 2 Q 0,0 2,0 Z "
            + "M 36,10 L 24,4 V 8.3 H 11 Q 8,8.3 8,11.3 V 22 H 12 V 12 H 24 V 16 Z")),
        new(Hp48gxAnnunciators.Alpha, 251, CreatePen(4), Geometry.Parse(
            "M 33,2 C 29,14 23,20 13,20 C 5,20 2,16 2,11 C 2,6 6,2 14,2 C 25,2 25,20 32,20 Q 34,20 35,17")),
        new(Hp48gxAnnunciators.Alert, 349, CreatePen(3), Geometry.Parse(
            "M 8,1.5 Q -5,11 8,20.5 M 16,5 Q 8,11 16,17 M 32,5 Q 40,11 32,17 M 40,1.5 Q 53,11 40,20.5 "
            + "M 22.5,11 A 1.5,1.5 0 1 1 25.5,11 A 1.5,1.5 0 1 1 22.5,11 Z")),
        new(Hp48gxAnnunciators.Busy, 471, CreatePen(2.4), Geometry.Parse(
            "M 1.2,1.2 H 33.8 M 1.2,20.8 H 33.8 M 7,1.2 Q 9,8 17.5,11 Q 26,8 28,1.2 M 7,20.8 Q 9,14 17.5,11 Q 26,14 28,20.8 "
            + "M 13,8.5 H 22 L 17.5,11 Z M 11,20 L 17.5,17.5 L 24,20 Z")),
        new(Hp48gxAnnunciators.Transmitting, 568, CreatePen(2.6), Geometry.Parse(
            "M 1.5,6.5 L 12,1.3 L 32,11 L 12,20.7 L 1.5,15.5 M 13,11 H 53 M 43,4.5 L 53.5,11 L 43,17.5")),
    ];

    /// <summary>The first pixel, as the display was drawn last.</summary>
    private Rect _firstPixel;

    static LiquidCrystalDisplay() => AffectsRender<LiquidCrystalDisplay>(PictureProperty);

    public LiquidCrystalDisplay()
    {
        Width = Area.Width;
        Height = Area.Height;
        Canvas.SetLeft(this, Area.X);
        Canvas.SetTop(this, Area.Y);
        UseLayoutRounding = false; // The scale of the window would change the measures.

        // The window scales a finished drawing, so nothing else says that the size or the screen has changed.
        LayoutUpdated += (_, _) =>
        {
            if (FindFirstPixel() != _firstPixel)
            {
                InvalidateVisual();
            }
        };
    }

    public Hp48gxPicture? Picture
    {
        get => GetValue(PictureProperty);
        set => SetValue(PictureProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var area = new Rect(Bounds.Size);
        _firstPixel = FindFirstPixel();
        using (context.PushClip(new RoundedRect(area, Radius)))
        {
            context.DrawRectangle(GlassBrush, null, area);
            context.DrawRectangle(UpperShadowBrush, null, area.WithHeight(UpperShadow));
            context.DrawRectangle(RightShadowBrush, null, new Rect(area.Right - RightShadow, 0, RightShadow, area.Height));
        }

        if (Picture is not { } picture)
        {
            var center = area.Center;
            Paint.DrawText(context, Notice[0], center - new Point(0, 35), 48, area.Width - 60, DarkBrush);
            Paint.DrawText(context, Notice[1], center + new Point(0, 35), 36, area.Width - 60, DarkBrush);
            return;
        }

        foreach (var annunciator in Annunciators)
        {
            if (picture.Annunciators.HasFlag(annunciator.Sign))
            {
                using var place = context.PushTransform(Matrix.CreateTranslation(annunciator.Left, SignTop));
                context.DrawGeometry(annunciator.Pen is null ? DarkBrush : null, annunciator.Pen, annunciator.Shape);
            }
        }

        context.DrawGeometry(DarkBrush, null, CreatePixels(picture, _firstPixel));
    }

    /// <summary>From the top left corner to this relative point.</summary>
    private static IBrush CreateGradient(double x, double y, string first, string last) =>
        new LinearGradientBrush
        {
            StartPoint = RelativePoint.TopLeft,
            EndPoint = new RelativePoint(x, y, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Color.Parse(first), 0), new GradientStop(Color.Parse(last), 1) },
        }.ToImmutable();

    private static IPen CreatePen(double width) => new Pen(DarkBrush, width).ToImmutable();

    /// <summary>
    /// The place and the size of the first pixel. If it almost covers a whole number of screen pixels, it gets exactly this
    /// number and begins at a whole one; in all other sizes of the window, it is as measured (hp48gx-look.md, Drawing area).
    /// </summary>
    private Rect FindFirstPixel()
    {
        var measured = new Rect(PictureOrigin, new Size(PixelSize, PixelSize));
        if (TopLevel.GetTopLevel(this) is not { } window || this.TransformToVisual(window) is not { } transform)
        {
            return measured;
        }

        var scale = transform.M11 * window.RenderScaling;
        var size = Math.Round(PixelSize * scale);
        if (Math.Abs((PixelSize * scale) - size) > Tolerance * size)
        {
            return measured;
        }

        var place = transform.Transform(PictureOrigin) * window.RenderScaling;
        var shift = new Point(Math.Round(place.X), Math.Round(place.Y)) - place;
        return new Rect(PictureOrigin + (shift / scale), new Size(size / scale, size / scale));
    }

    /// <summary>One shape for all pixels, so that no light lines appear between them in another size of the window.</summary>
    private static StreamGeometry CreatePixels(Hp48gxPicture picture, Rect firstPixel)
    {
        var geometry = new StreamGeometry();
        using var shape = geometry.Open();
        for (var y = 0; y < Hp48gxPicture.Height; y++)
        {
            for (var x = 0; x < Hp48gxPicture.Width; x++)
            {
                var start = x;
                while (x < Hp48gxPicture.Width && picture[x, y])
                {
                    x++;
                }

                if (x > start)
                {
                    AddRow(shape, firstPixel, start, x, y);
                }
            }
        }

        return geometry;
    }

    private static void AddRow(StreamGeometryContext shape, Rect firstPixel, int start, int end, int y)
    {
        var size = firstPixel.Width;
        var area = new Rect(
            firstPixel.Position + (new Point(start, y) * size), new Size((end - start) * size, size));
        shape.BeginFigure(area.TopLeft, isFilled: true);
        shape.LineTo(area.TopRight);
        shape.LineTo(area.BottomRight);
        shape.LineTo(area.BottomLeft);
        shape.EndFigure(isClosed: true);
    }

    /// <summary>The picture arrives 60 times a second and rarely changes.</summary>
    private static Hp48gxPicture? KeepIfEqual(AvaloniaObject display, Hp48gxPicture? picture)
    {
        var before = ((LiquidCrystalDisplay)display).Picture;
        return before is not null && picture is not null && AreEqual(before, picture) ? before : picture;
    }

    private static bool AreEqual(Hp48gxPicture first, Hp48gxPicture second)
    {
        if (first.Annunciators != second.Annunciators)
        {
            return false;
        }

        for (var y = 0; y < Hp48gxPicture.Height; y++)
        {
            for (var x = 0; x < Hp48gxPicture.Width; x++)
            {
                if (first[x, y] != second[x, y])
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <param name="Sign">The annunciator of the emulator.</param>
    /// <param name="Left">The distance from the left edge of the display.</param>
    /// <param name="Pen">Draws the lines of the shape; without it, the shape is filled.</param>
    /// <param name="Shape">Begins at (0, 0).</param>
    private sealed record Annunciator(Hp48gxAnnunciators Sign, double Left, IPen? Pen, Geometry Shape);
}
