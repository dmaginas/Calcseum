using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Calcseum.Hp35.Plugin;

/// <summary>
/// Draws the label of a key. The letters x, y, e, and π belong to a formula and are italic serifs;
/// <c>^</c> raises the character after it. Arrows, operation signs, and the root are lines.
/// </summary>
internal static class KeyLabel
{
    private const string AssetFolder = "avares://Calcseum.Hp35.Plugin/Assets/Fonts";

    // Heights of the capital letters and of the letter x in relation to the font size.
    private const double SansCapHeight = 0.688;
    private const double SerifXHeight = 0.459;

    private const double RaisedScale = 0.72;

    /// <summary>Capitals are narrower on the original than in the font, and small letters are larger and wider apart.</summary>
    private const double CapitalWidth = 0.9;
    private const double SmallLetterScale = 1.06;
    private const double SmallLetterSpacing = 6;
    private const double LetterSpacing = 2;

    /// <summary>All measures below belong to letters of this height.</summary>
    private const double UnitCapHeight = 35;

    /// <summary>
    /// The sans letters on the panel are a little heavier than the font. They get an outline, because Avalonia 12.2.2
    /// uses the weight axis of a font only for the widths and not for the shapes.
    /// </summary>
    public const double PanelOutline = 0.8;

    private const double SerifOutline = 1.2;

    private static readonly Typeface Sans = new($"{AssetFolder}#Arimo");

    private static readonly Typeface Serif = new(new FontFamily($"{AssetFolder}#Tinos"), FontStyle.Italic);

    /// <summary>Draws the label with its centre at <paramref name="centerX"/> on the baseline.</summary>
    public static void Draw(
        DrawingContext context, string label, double centerX, double baseline, double capHeight, IBrush brush, double sansOutline = 0)
    {
        var scale = capHeight / UnitCapHeight;
        var parts = Split(label, brush, sansOutline);
        var width = parts.Sum(part => part.Width);
        using (context.PushTransform(
            Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(centerX - width * scale / 2, baseline)))
        {
            var pen = new Pen(brush, 4.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
            var x = 0.0;
            foreach (var part in parts)
            {
                part.Draw(context, pen, x, width);
                x += part.Width;
            }
        }
    }

    /// <summary>Draws a text with a fixed distance between the letters, as on the name plate.</summary>
    public static void DrawSpaced(
        DrawingContext context,
        string text,
        double left,
        double distance,
        double baseline,
        double capHeight,
        IBrush brush,
        double outline = 0)
    {
        for (var i = 0; i < text.Length; i++)
        {
            var letter = Format(text[i].ToString(), Sans, capHeight / SansCapHeight, brush);
            var origin = new Point(left + i * distance - letter.Width / 2, baseline - letter.Baseline);
            DrawText(context, letter, CreateOutline(brush, outline), origin);
        }
    }

    private static List<Part> Split(string label, IBrush brush, double sansOutline)
    {
        var parts = new List<Part>();
        for (var i = 0; i < label.Length; i++)
        {
            if (label[i] == '^')
            {
                i++;
                parts.Add(new Letter(label[i], brush, sansOutline, isRaised: true));
            }
            else
            {
                parts.Add(Sign.Find(label[i]) ?? (Part)new Letter(label[i], brush, sansOutline, isRaised: false));
            }
        }

        return parts;
    }

    private static FormattedText Format(string text, Typeface typeface, double size, IBrush brush) =>
        new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, size, brush);

    private static IPen? CreateOutline(IBrush brush, double width) =>
        width > 0 ? new Pen(brush, width, lineJoin: PenLineJoin.Round) : null;

    private static void DrawText(DrawingContext context, FormattedText text, IPen? outline, Point origin)
    {
        context.DrawText(text, origin);
        if (outline is not null && text.BuildGeometry(origin) is { } shape)
        {
            context.DrawGeometry(null, outline, shape);
        }
    }

    private abstract class Part(double width)
    {
        public double Width { get; } = width;

        public abstract void Draw(DrawingContext context, IPen pen, double x, double labelWidth);
    }

    private sealed class Letter : Part
    {
        private readonly FormattedText _text;
        private readonly IPen? _outline;
        private readonly double _raise;
        private readonly double _spacing;
        private readonly double _widthScale;

        public Letter(char character, IBrush brush, double sansOutline, bool isRaised)
            : this(
                CreateText(character, brush, isRaised),
                CreateOutline(brush, IsFormula(character) ? SerifOutline : sansOutline),
                isRaised ? 24 : 0,
                IsSmallLetter(character) ? SmallLetterSpacing : LetterSpacing,
                char.IsUpper(character) ? CapitalWidth : 1)
        {
        }

        private Letter(FormattedText text, IPen? outline, double raise, double spacing, double widthScale)
            : base(text.WidthIncludingTrailingWhitespace * widthScale + spacing)
        {
            _text = text;
            _outline = outline;
            _raise = raise;
            _spacing = spacing;
            _widthScale = widthScale;
        }

        public override void Draw(DrawingContext context, IPen pen, double x, double labelWidth)
        {
            using (context.PushTransform(
                Matrix.CreateScale(_widthScale, 1) * Matrix.CreateTranslation(x + _spacing / 2, -_raise)))
            {
                DrawText(context, _text, _outline, new Point(0, -_text.Baseline));
            }
        }

        private static bool IsFormula(char character) => character is 'x' or 'y' or 'e' or 'π';

        private static bool IsSmallLetter(char character) => char.IsLower(character) && !IsFormula(character);

        private static FormattedText CreateText(char character, IBrush brush, bool isRaised)
        {
            var isFormula = IsFormula(character);
            var size = isFormula ? 31 / SerifXHeight : UnitCapHeight / SansCapHeight;
            if (IsSmallLetter(character))
            {
                size *= SmallLetterScale;
            }

            return Format(character.ToString(), isFormula ? Serif : Sans, isRaised ? size * RaisedScale : size, brush);
        }
    }

    /// <summary>A sign made of lines; its baseline is at y = 0.</summary>
    private sealed class Sign(double width, string lines) : Part(width)
    {
        private readonly Geometry _lines = Geometry.Parse(lines);

        public static Sign? Find(char character) => character switch
        {
            '−' => Minus,
            '+' => Plus,
            '×' => Times,
            '÷' => DividedBy,
            '.' => Point,
            '↑' => Up,
            '↓' => Down,
            '⇄' => Exchange,
            '√' => Root,
            _ => null,
        };

        private static readonly Sign Minus = new(38, "M 2,-17.5 H 36");
        private static readonly Sign Plus = new(38, "M 2,-17.5 H 36 M 19,-34.5 V -0.5");
        private static readonly Sign Times = new(38, "M 5,-31.5 L 33,-3.5 M 33,-31.5 L 5,-3.5");
        private static readonly Sign DividedBy = new(
            38, "M 2,-17.5 H 36 M 18,-31 a 1,1 0 1 0 2,0 a 1,1 0 1 0 -2,0 M 18,-4 a 1,1 0 1 0 2,0 a 1,1 0 1 0 -2,0");
        private static readonly Sign Point = new(10, "M 4,-17.5 a 1,1 0 1 0 2,0 a 1,1 0 1 0 -2,0");
        private static readonly Sign Up = new(32, "M 17,-1 V -34 M 5,-19 Q 14,-24 17,-34 Q 20,-24 29,-19");
        private static readonly Sign Down = new(26, "M 14,-35 V -2 M 6,-13 L 14,-2 L 22,-13");
        private static readonly Sign Exchange = new(
            34, "M 6,-27 H 28 M 20,-34 L 28,-27 L 20,-20 M 28,-9 H 6 M 14,-16 L 6,-9 L 14,-2");
        private static readonly Sign Root = new(32, "M 2,-23 L 9,-27 L 18,-1 L 29,-47");

        public override void Draw(DrawingContext context, IPen pen, double x, double labelWidth)
        {
            using (context.PushTransform(Matrix.CreateTranslation(x, 0)))
            {
                context.DrawGeometry(null, pen, _lines);
                if (this == Root)
                {
                    // The bar covers the rest of the label.
                    context.DrawLine(pen, new Point(29, -47), new Point(labelWidth - x + 10, -47));
                }
            }
        }
    }
}
