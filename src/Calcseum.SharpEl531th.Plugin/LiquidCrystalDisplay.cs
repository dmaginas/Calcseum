using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using static Calcseum.SharpEl531th.Plugin.LabelPart;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>
/// The LCD (el531th-look.md, Display): signs at the top, the equation in 12 places of dots, and the number in 11 places
/// of slanted segments with a small exponent or the sign of a number base. Unlit parts are invisible.
/// </summary>
public sealed class LiquidCrystalDisplay : Control
{
    public static readonly StyledProperty<El531thDisplay?> ContentProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, El531thDisplay?>(nameof(Content));

    private const double CornerRadius = 10;
    private const double RimWidth = 4;

    // The upper line: the left edge of the first dot in the lowest row, and the distances from place to place.
    private const double FirstPlaceX = 43;
    private const double PlaceDistance = 44.87;
    private const double DotTop = 35;
    private const double ColumnDistance = 7.28;
    private const double RowDistance = 8.6;
    private const double RowShift = 0.45;
    private const double CharacterWidth = ((DotMatrix.Columns - 1) * ColumnDistance) + 7.2;
    private const double CharacterBottom = 94.7;
    private static readonly Size Dot = new(7.2, 8.1);

    private const double TriangleTop = 95;
    private const double TriangleBottom = 99;
    private const double TriangleWidth = 16;
    private const double RectangleDistance = 3;

    // The lower line: the middle of its digits.
    private const double LastDigitX = 518;
    private const double DigitDistance = 49.83;
    private const double DigitMiddle = 151.5;
    private const double MarkDistance = 27.5;

    private const double ExponentScale = 39.5 / (2 * HalfHeight);
    private const double LastExponentX = 605;
    private const double ExponentDistance = 25.5;
    private const double ExponentMiddle = 127.25;
    private const double BaseSignMiddle = 175;

    // A digit from its middle, before it is slanted: its outer edges, the thickness of a segment, and half of the
    // horizontal gap between two of them.
    private const double HalfHeight = 42.5;
    private const double HalfWidth = 17;
    private const double Thickness = 10.5;
    private const double HalfGap = 0.9;

    /// <summary>The digits lean to the right by 6°.</summary>
    private static readonly double Slant = Math.Tan(6 * Math.PI / 180);

    private static readonly IBrush PaneBrush =
        Paint.Gradient("#BBC7AF", "#9FAD93", new RelativePoint(1, 1, RelativeUnit.Relative));

    private static readonly IBrush RimBrush = Paint.Solid("#4E5A46");
    private static readonly IBrush DarkBrush = Paint.Solid("#0A0C0A");
    private static readonly IPen CursorPen = Paint.Line(DarkBrush, 2.5);

    /// <summary>For the marks of a time.</summary>
    private static readonly IPen MarkPen = Paint.Line(DarkBrush, 3);

    /// <summary>The G of DEG is also the first letter of GRAD, as in the drawing of the manual.</summary>
    private static readonly Dictionary<DisplaySigns, Label> Signs = new()
    {
        [DisplaySigns.SecondFunction] = CreateSign(Sign("2ndF", 74, 116)),
        [DisplaySigns.Hyperbolic] = CreateSign(Sign("HYP", 130, 164)),
        [DisplaySigns.Alpha] = CreateSign(Sign("ALPHA", 165.5, 225)),
        [DisplaySigns.Fix] = CreateSign(Sign("FIX", 239, 266)),
        [DisplaySigns.Sci] = CreateSign(Sign("SCI", 268, 296)),
        [DisplaySigns.Eng] = CreateSign(Sign("ENG", 299, 334)),
        [DisplaySigns.Deg] = CreateSign(Sign("DE", 348, 370), Sign("G", 372, 384)),
        [DisplaySigns.Rad] = CreateSign(Sign("RAD", 386, 423)),
        [DisplaySigns.Grad] = CreateSign(Sign("G", 372, 384), Sign("RAD", 386, 423)),
        [DisplaySigns.Statistics] = CreateSign(CutOut(new Rect(535, 12, 53, 18), Text("STAT", Semibold, 539, 584, 27.5, 13))),
        [DisplaySigns.Memory] = CreateSign(Text("M", Semibold, 599, 617, 30, 18)),
        [DisplaySigns.MoreLeft] = CreateSign(Arrow(36, 10, 43.5, 15, 5)),
        [DisplaySigns.MoreRight] = CreateSign(Arrow(590, 616, 43.5, 15, 5)),
        [DisplaySigns.MoreAbove] = CreateSign(new LabelPart(Paint.Polygon(new(23, 59), new(36, 69), new(10, 69)))),
        [DisplaySigns.MoreBelow] = CreateSign(new LabelPart(Paint.Polygon(new(23, 87), new(10, 77), new(36, 77)))),
    };

    private static readonly Label PowerOfTen = CreateSign(Text("×10", Semibold, new Rect(549, 156, 35, 20)));

    /// <summary>They stand at the right of the number, because a base needs no exponent.</summary>
    private static readonly (DisplaySigns Sign, char Character)[] BaseSigns =
    [
        (DisplaySigns.Binary, 'b'),
        (DisplaySigns.Pental, 'P'),
        (DisplaySigns.Octal, 'o'),
        (DisplaySigns.Hexadecimal, 'H'),
    ];

    /// <summary>The segments a to f clockwise from the top, and g in the middle. Their ends are cut at an angle.</summary>
    private static readonly Dictionary<char, Geometry> Segments = CreateSegments();

    /// <summary>The high stroke, drawn as a comma around its middle.</summary>
    private static readonly Geometry HighStroke = Geometry.Parse(
        "M -3.5,-3.2 C -3.5,-5.3 -2,-6.5 0,-6.5 C 2.3,-6.5 3.5,-4.8 3.5,-2.6 C 3.5,1.8 1.2,5.2 -2.6,6.5 L -3.4,5 " +
        "C -1.7,3.9 -0.8,2.3 -0.6,0.3 C -2.4,0.2 -3.5,-1.3 -3.5,-3.2 Z");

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
        DrawPane(context);
        if (Content is not { } content)
        {
            return;
        }

        foreach (var (_, label) in Signs.Where(sign => content.Signs.HasFlag(sign.Key)))
        {
            label.Draw(context);
        }

        for (var place = 0; place < content.Equation.Length; place++)
        {
            foreach (var (column, row) in DotMatrix.Dots(content.Equation[place]))
            {
                context.DrawRectangle(DarkBrush, null, new Rect(FindDot(place, column, row), Dot));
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
            DrawDigit(context, character, new Point(LastExponentX, BaseSignMiddle), ExponentScale);
        }
    }

    private static LabelPart Sign(string text, double left, double right) => Text(text, Semibold, left, right, 29, 13);

    private static LabelPart CutOut(Rect field, LabelPart letters) =>
        new(new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(field), letters.Shape));

    private static Label CreateSign(params LabelPart[] parts) => new(DarkBrush, parts);

    /// <summary>The glass lies deeper than the case, so its rim is dark at the top and at the left.</summary>
    private void DrawPane(DrawingContext context)
    {
        var pane = new RoundedRect(new Rect(Bounds.Size), CornerRadius);
        context.DrawRectangle(RimBrush, null, pane);
        using var clip = context.PushClip(pane);
        context.DrawRectangle(PaneBrush, null, pane.Rect.Translate(new Vector(RimWidth, RimWidth)), CornerRadius, CornerRadius);
    }

    /// <summary>The upper left corner of a dot. Each row stands a little further left than the one above.</summary>
    private static Point FindDot(int place, int column, int row) => new(
        FirstPlaceX + (place * PlaceDistance) + (column * ColumnDistance) + ((DotMatrix.Rows - 1 - row) * RowShift),
        DotTop + (row * RowDistance));

    /// <summary>The triangle points to one place from below, the rectangle surrounds it.</summary>
    private static void DrawCursor(DrawingContext context, int place, CursorForm form)
    {
        var upperLeft = FindDot(place, 0, 0);
        var lowerLeft = FindDot(place, 0, DotMatrix.Rows - 1).X;
        if (form == CursorForm.Overwrite)
        {
            var top = upperLeft.Y - RectangleDistance;
            const double bottom = CharacterBottom + RectangleDistance;
            context.DrawGeometry(null, CursorPen, Paint.Polygon(
                new(upperLeft.X - RectangleDistance, top), new(upperLeft.X + CharacterWidth + RectangleDistance, top),
                new(lowerLeft + CharacterWidth + RectangleDistance, bottom), new(lowerLeft - RectangleDistance, bottom)));
            return;
        }

        var middle = lowerLeft + (CharacterWidth / 2);
        context.DrawGeometry(DarkBrush, null, Paint.Polygon(
            new(middle, TriangleTop), new(middle + (TriangleWidth / 2), TriangleBottom),
            new(middle - (TriangleWidth / 2), TriangleBottom)));
    }

    /// <summary>The number ends at the last place. The marks stand behind their digit.</summary>
    private static void DrawNumber(DrawingContext context, string number)
    {
        var place = El531thDisplay.NumberPlaces - number.Count(character => !El531thDisplay.Marks.Contains(character));
        foreach (var character in number)
        {
            if (El531thDisplay.Marks.Contains(character))
            {
                DrawMark(context, character, FindMiddle(place - 1));
                continue;
            }

            if (place == 0 && character == '-')
            {
                context.DrawRectangle(DarkBrush, null, new Rect(10, 146, 27, 8)); // The sign before 10 digits
            }
            else
            {
                DrawDigit(context, character, new Point(FindMiddle(place), DigitMiddle), 1);
            }

            place++;
        }

        static double FindMiddle(int place) => LastDigitX - ((El531thDisplay.NumberPlaces - 1 - place) * DigitDistance);
    }

    /// <summary>
    /// Draws a character without a place of its own between two digits. The marks of a time are longer than the high
    /// stroke, so that a time does not look like a number.
    /// </summary>
    /// <param name="digit">The middle of the digit before it.</param>
    private static void DrawMark(DrawingContext context, char mark, double digit)
    {
        var x = digit + MarkDistance;
        switch (mark)
        {
            case '.':
                context.DrawRectangle(DarkBrush, null, new Rect(digit + 21.5 - 3.5, 189, 7, 10));
                break;
            case '\'':
                using (context.PushTransform(Matrix.CreateTranslation(x, 107.5)))
                {
                    context.DrawGeometry(DarkBrush, null, HighStroke);
                }

                break;
            case '°':
                context.DrawEllipse(null, MarkPen, new Point(x, 107), 4.5, 5);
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
            MarkPen, new Point(x + distance + 1.5, 101), new Point(x + distance - 1.5, 123));
    }

    private static void DrawExponent(DrawingContext context, string exponent)
    {
        for (var i = 0; i < exponent.Length; i++)
        {
            if (exponent[i] == '-')
            {
                context.DrawRectangle(DarkBrush, null, new Rect(551, 124, 12, 5));
                continue;
            }

            var middle = LastExponentX - ((exponent.Length - 1 - i) * ExponentDistance);
            DrawDigit(context, exponent[i], new Point(middle, ExponentMiddle), ExponentScale);
        }

        PowerOfTen.Draw(context);
    }

    private static void DrawDigit(DrawingContext context, char character, Point middle, double scale)
    {
        using var place = context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(middle.X, middle.Y));
        foreach (var segment in LitSegments(character))
        {
            context.DrawGeometry(DarkBrush, null, Segments[segment]);
        }
    }

    private static Dictionary<char, Geometry> CreateSegments()
    {
        const double innerX = HalfWidth - Thickness;
        const double innerY = HalfHeight - Thickness;
        const double half = Thickness / 2;
        const double tipX = HalfWidth - half;

        // The upper bar and the upper left segment; the others are their mirror images.
        Point[] bar =
        [
            new(-HalfWidth + HalfGap, -HalfHeight), new(HalfWidth - HalfGap, -HalfHeight),
            new(innerX - HalfGap, -innerY), new(-innerX + HalfGap, -innerY),
        ];
        Point[] side =
        [
            new(-HalfWidth, -HalfHeight + HalfGap), new(-innerX, -innerY + HalfGap), new(-innerX, -half - HalfGap),
            new(-tipX, -HalfGap), new(-HalfWidth, -HalfGap),
        ];
        Point[] middle =
        [
            new(-tipX + HalfGap, 0), new(-innerX + HalfGap, -half), new(innerX - HalfGap, -half),
            new(tipX - HalfGap, 0), new(innerX - HalfGap, half), new(-innerX + HalfGap, half),
        ];
        return new()
        {
            ['a'] = Create(bar, 1, 1),
            ['b'] = Create(side, -1, 1),
            ['c'] = Create(side, -1, -1),
            ['d'] = Create(bar, 1, -1),
            ['e'] = Create(side, 1, -1),
            ['f'] = Create(side, 1, 1),
            ['g'] = Create(middle, 1, 1),
        };

        static Geometry Create(Point[] corners, int directionX, int directionY) => Paint.Polygon(
            corners.Select(corner => new Point(corner.X * directionX, corner.Y * directionY))
                .Select(corner => corner.WithX(corner.X - (corner.Y * Slant))).ToArray());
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
        '7' => "abcf",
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
