using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>
/// The LCD: signs at the top, the equation in 12 places of dots, and the number in 11 places of segments with a small
/// exponent or the sign of a number base. Unlit parts are invisible.
/// </summary>
public sealed class LiquidCrystalDisplay : Control
{
    public static readonly StyledProperty<El531thDisplay?> ContentProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, El531thDisplay?>(nameof(Content));

    private const double Left = 20;
    private const double PlaceWidth = 54;

    private const double SignY = 22;
    private const double SignSize = 21;

    private const double DotDistance = 8;
    private const double DotSize = 7;
    private const double DotTop = 50;
    private const double CursorY = DotTop + (DotMatrix.Rows * DotDistance) + 4;
    private const double CursorHeight = 10;

    private const double SegmentWidth = 8;
    private const double NumberMiddle = 192;
    private const double PointDistance = 27;

    // The middle of the lines of a digit, from its centre.
    private const double HalfHeight = 40;
    private const double Side = 15;
    private const double Gap = 5;

    private const double ExponentScale = 0.45;
    private const double ExponentLeft = Left + (El531thDisplay.NumberPlaces * PlaceWidth) + 12;
    private const double ExponentDistance = 22;
    private const double ExponentMiddle = NumberMiddle - HalfHeight + (HalfHeight * ExponentScale);
    private const int ExponentPlaces = 3;
    private const double BaseSignMiddle = NumberMiddle + HalfHeight - (HalfHeight * ExponentScale);

    private static readonly IBrush PaneBrush = Paint.Solid("#B9C2AE");
    private static readonly IBrush DarkBrush = Paint.Solid("#1C211D");
    private static readonly IPen SegmentPen = Paint.Line(DarkBrush, SegmentWidth);
    private static readonly IPen CursorPen = Paint.Line(DarkBrush, 3);

    /// <summary>For the high stroke and the marks of a time.</summary>
    private static readonly IPen MarkPen = Paint.Line(DarkBrush, 3);

    private static readonly (DisplaySigns Sign, string Label, double X)[] Signs =
    [
        (DisplaySigns.MoreLeft, "←", 22),
        (DisplaySigns.MoreAbove, "▲", 50),
        (DisplaySigns.MoreBelow, "▼", 79),
        (DisplaySigns.SecondFunction, "2ndF", 122),
        (DisplaySigns.Hyperbolic, "HYP", 174),
        (DisplaySigns.Alpha, "ALPHA", 237),
        (DisplaySigns.Fix, "FIX", 294),
        (DisplaySigns.Sci, "SCI", 333),
        (DisplaySigns.Eng, "ENG", 379),
        (DisplaySigns.Deg, "DEG", 429),
        (DisplaySigns.Rad, "RAD", 479),
        (DisplaySigns.Grad, "GRAD", 537),
        (DisplaySigns.Statistics, "STAT", 598),
        (DisplaySigns.Memory, "M", 640),
        (DisplaySigns.MoreRight, "→", 668),
    ];

    /// <summary>They stand at the right of the number, because a base needs no exponent.</summary>
    private static readonly (DisplaySigns Sign, char Character)[] BaseSigns =
    [
        (DisplaySigns.Binary, 'b'),
        (DisplaySigns.Pental, 'P'),
        (DisplaySigns.Octal, 'o'),
        (DisplaySigns.Hexadecimal, 'H'),
    ];

    /// <summary>The segments a to f clockwise from the top, and g in the middle. Their ends leave small gaps.</summary>
    private static readonly Dictionary<char, (Point Start, Point End)> Segments = new()
    {
        ['a'] = (new(-Side + Gap, -HalfHeight), new(Side - Gap, -HalfHeight)),
        ['b'] = (new(Side, -HalfHeight + Gap), new(Side, -Gap)),
        ['c'] = (new(Side, Gap), new(Side, HalfHeight - Gap)),
        ['d'] = (new(Side - Gap, HalfHeight), new(-Side + Gap, HalfHeight)),
        ['e'] = (new(-Side, HalfHeight - Gap), new(-Side, Gap)),
        ['f'] = (new(-Side, -Gap), new(-Side, -HalfHeight + Gap)),
        ['g'] = (new(-Side + Gap, 0), new(Side - Gap, 0)),
    };

    static LiquidCrystalDisplay() => AffectsRender<LiquidCrystalDisplay>(ContentProperty);

    public LiquidCrystalDisplay()
    {
        Width = CaseDrawing.DisplayWindow.Width;
        Height = CaseDrawing.DisplayWindow.Height;
        IsHitTestVisible = false;
        Canvas.SetLeft(this, CaseDrawing.DisplayWindow.X);
        Canvas.SetTop(this, CaseDrawing.DisplayWindow.Y);
    }

    /// <summary>What the engine shows.</summary>
    public El531thDisplay? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(PaneBrush, null, new Rect(Bounds.Size));
        if (Content is not { } content)
        {
            return;
        }

        foreach (var (_, label, x) in Signs.Where(sign => content.Signs.HasFlag(sign.Sign)))
        {
            Paint.DrawLabel(context, label, new Point(x, SignY), SignSize, DarkBrush);
        }

        for (var place = 0; place < content.Equation.Length; place++)
        {
            foreach (var (column, row) in DotMatrix.Dots(content.Equation[place]))
            {
                context.DrawRectangle(
                    DarkBrush, null,
                    new Rect(DotLeft(place) + (column * DotDistance), DotTop + (row * DotDistance), DotSize, DotSize));
            }
        }

        if (content.CursorPlace is { } cursor)
        {
            DrawCursor(context, cursor, content.CursorForm);
        }

        DrawNumber(context, content.Number);
        if (content.Exponent.Length > 0)
        {
            DrawExponent(context, content.Exponent);
        }

        foreach (var (_, character) in BaseSigns.Where(sign => content.Signs.HasFlag(sign.Sign)))
        {
            DrawDigit(context, character, new Point(ExponentLeft + ExponentDistance, BaseSignMiddle), ExponentScale);
        }
    }

    private static double DotLeft(int place) => Left + (place * PlaceWidth) + ((PlaceWidth - (DotMatrix.Columns * DotDistance)) / 2);

    /// <summary>The triangle points to one place from below, the rectangle surrounds it.</summary>
    private static void DrawCursor(DrawingContext context, int place, CursorForm form)
    {
        var left = DotLeft(place);
        const double width = DotMatrix.Columns * DotDistance;
        if (form == CursorForm.Overwrite)
        {
            context.DrawRectangle(CursorPen, new Rect(left, DotTop, width, DotMatrix.Rows * DotDistance).Inflate(5));
            return;
        }

        var triangle = new PolylineGeometry(
            [
                new(left + (width / 2), CursorY), new(left + width - 8, CursorY + CursorHeight),
                new(left + 8, CursorY + CursorHeight),
            ],
            isFilled: true);
        context.DrawGeometry(DarkBrush, null, triangle);
    }

    /// <summary>The number ends at the last place. The marks stand behind their digit.</summary>
    private static void DrawNumber(DrawingContext context, string number)
    {
        var place = El531thDisplay.NumberPlaces - number.Count(character => !El531thDisplay.Marks.Contains(character));
        foreach (var character in number)
        {
            if (El531thDisplay.Marks.Contains(character))
            {
                DrawMark(context, character, PlaceCenter(place - 1) + PointDistance);
                continue;
            }

            DrawDigit(context, character, new Point(PlaceCenter(place), NumberMiddle), 1);
            place++;
        }

        static double PlaceCenter(int place) => Left + ((place + 0.5) * PlaceWidth);
    }

    /// <summary>
    /// Draws a character without a place of its own in the middle between two digits. The marks of a time are longer than
    /// the high stroke, so that a time does not look like a number.
    /// </summary>
    private static void DrawMark(DrawingContext context, char mark, double x)
    {
        const double top = NumberMiddle - HalfHeight;
        switch (mark)
        {
            case '.':
                context.DrawEllipse(DarkBrush, null, new Point(x, NumberMiddle + HalfHeight), SegmentWidth / 2, SegmentWidth / 2);
                break;
            case '\'':
                context.DrawLine(MarkPen, new Point(x + 1, top - 4), new Point(x - 1, top + 8));
                break;
            case '°':
                context.DrawEllipse(null, MarkPen, new Point(x, top + 1), 5, 5);
                break;
            case '′':
                DrawStroke(0);
                break;
            case '"':
                DrawStroke(-3.5);
                DrawStroke(3.5);
                break;
        }

        void DrawStroke(double distance) => context.DrawLine(
            MarkPen, new Point(x + distance + 2, top - 5), new Point(x + distance - 2, top + 17));
    }

    private static void DrawExponent(DrawingContext context, string exponent)
    {
        var first = ExponentPlaces - exponent.Length;
        for (var i = 0; i < exponent.Length; i++)
        {
            DrawDigit(
                context, exponent[i], new Point(ExponentLeft + ((first + i) * ExponentDistance), ExponentMiddle), ExponentScale);
        }

        Paint.DrawLabel(
            context, "×10", new Point(ExponentLeft + ExponentDistance, NumberMiddle + HalfHeight - 10), SignSize, DarkBrush);
    }

    private static void DrawDigit(DrawingContext context, char character, Point center, double scale)
    {
        using var place = context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(center.X, center.Y));
        foreach (var segment in LitSegments(character))
        {
            var (start, end) = Segments[segment];
            context.DrawLine(SegmentPen, start, end);
        }
    }

    private static string LitSegments(char character) => character switch
    {
        '0' => "abcdef",
        '1' => "bc",
        '2' => "abged",
        '3' => "abgcd",
        '4' => "fgbc",
        '5' => "afgcd",
        '6' => "afgedc",
        '7' => "abc",
        '8' => "abcdefg",
        '9' => "abcdfg",
        'A' => "abcefg",
        'b' => "cdefg",
        'C' => "adef",
        'd' => "bcdeg",
        'E' => "adefg",
        'F' => "aefg",
        'H' => "bcefg",
        'P' => "abefg",
        'o' => "cdeg",
        '-' => "g",
        'r' => "eg",
        ' ' => "",
        _ => throw new ArgumentOutOfRangeException(nameof(character), character, "The display cannot show this character."),
    };
}
