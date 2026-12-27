using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>The display: the picture with the six signs above it, or a notice while there is no program.</summary>
public sealed class LiquidCrystalDisplay : Control
{
    /// <summary>What the calculator shows; null while there is no program. An equal picture does not replace the one before.</summary>
    public static readonly StyledProperty<Hp48gxPicture?> PictureProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, Hp48gxPicture?>(nameof(Picture), coerce: KeepIfEqual);

    /// <summary>The notice while there is no program; the menu names the reason.</summary>
    public static readonly IReadOnlyList<string> Notice = ["ROM FILE MISSING", Hp48gxRomFile.Name];

    public static readonly Rect Area = new(35, 44, 290, 158);

    /// <summary>The place of the first pixel in the display.</summary>
    public static readonly Point PictureOrigin = new(14, 22);

    public const double PixelSize = 2;

    private const double SignTop = 6;

    /// <summary>The distance between the middles of the signs, and the first of them.</summary>
    private const double SignDistance = 44;
    private const double FirstSign = 35;

    private static readonly IBrush GlassBrush = Paint.Solid("#B4C2A2");
    private static readonly IBrush DarkBrush = Paint.Solid("#1C2536");
    private static readonly IPen DarkPen = new Pen(DarkBrush, 1.5).ToImmutable();

    /// <summary>Our own shapes, 12 × 10 units. No source describes them; hp48gx-look.md will.</summary>
    private static readonly (Hp48gxAnnunciators Sign, Geometry Lines)[] Signs =
    [
        (Hp48gxAnnunciators.LeftShift, Geometry.Parse("M 11,10 V 3 H 1 M 4,0 L 1,3 L 4,6")),
        (Hp48gxAnnunciators.RightShift, Geometry.Parse("M 1,10 V 3 H 11 M 8,0 L 11,3 L 8,6")),
        (Hp48gxAnnunciators.Alpha, Geometry.Parse("M 11,1 C 8,8 6,9 4,9 C 0,9 0,2 4,2 C 7,2 8,9 11,9")),
        (Hp48gxAnnunciators.Alert, Geometry.Parse("M 3,1 Q 0,5 3,9 M 9,1 Q 12,5 9,9 M 5,5 H 7")),
        (Hp48gxAnnunciators.Busy, Geometry.Parse("M 2,1 H 10 L 2,9 H 10 Z")),
        (Hp48gxAnnunciators.Transmitting, Geometry.Parse("M 1,3 H 11 L 8,0 M 11,7 H 1 L 4,10")),
    ];

    static LiquidCrystalDisplay() => AffectsRender<LiquidCrystalDisplay>(PictureProperty);

    public LiquidCrystalDisplay()
    {
        Width = Area.Width;
        Height = Area.Height;
        Canvas.SetLeft(this, Area.X);
        Canvas.SetTop(this, Area.Y);
    }

    public Hp48gxPicture? Picture
    {
        get => GetValue(PictureProperty);
        set => SetValue(PictureProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(GlassBrush, null, new Rect(Bounds.Size), 3, 3);
        if (Picture is not { } picture)
        {
            var center = new Rect(Bounds.Size).Center;
            Paint.DrawText(context, Notice[0], center - new Point(0, 16), 22, Bounds.Width - 20, DarkBrush);
            Paint.DrawText(context, Notice[1], center + new Point(0, 16), 16, Bounds.Width - 20, DarkBrush);
            return;
        }

        for (var i = 0; i < Signs.Length; i++)
        {
            if (picture.Annunciators.HasFlag(Signs[i].Sign))
            {
                using var place = context.PushTransform(Matrix.CreateTranslation(FindSign(i).Position));
                context.DrawGeometry(null, DarkPen, Signs[i].Lines);
            }
        }

        context.DrawGeometry(DarkBrush, null, CreatePixels(picture));
    }

    /// <summary>The area of a sign in the display, counted from the left.</summary>
    public static Rect FindSign(int index) => new(FirstSign + (index * SignDistance) - 6, SignTop, 12, 10);

    /// <summary>One shape for all pixels, so that no light lines appear between them in another size of the window.</summary>
    private static StreamGeometry CreatePixels(Hp48gxPicture picture)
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
                    AddRow(shape, start, x, y);
                }
            }
        }

        return geometry;
    }

    private static void AddRow(StreamGeometryContext shape, int start, int end, int y)
    {
        var area = new Rect(
            PictureOrigin + (new Point(start, y) * PixelSize), new Size((end - start) * PixelSize, PixelSize));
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
}
