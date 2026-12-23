using Avalonia;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>
/// The white label of a key: squared shapes with rounded corners and an even stroke, drawn as lines around the centre of
/// the key (mg880-look.md, Keys).
/// </summary>
internal sealed class KeyLabel
{
    private const double Stroke = 4.5;

    private const string LetterM = "M -26.75,8.75 V -8.75 L -15.4,6 L -4,-8.75 V 8.75";

    private static readonly IBrush LabelBrush = Paint.Solid("#F2F2EE");
    private static readonly IPen LabelPen = Paint.Line(LabelBrush, Stroke);

    private static readonly Dictionary<Mg880Key, KeyLabel> Labels = new()
    {
        [Mg880Key.Digit0] = new(
            "M -8.75,-11.25 H 8.75 Q 12.75,-11.25 12.75,-7.25 V 7.25 Q 12.75,11.25 8.75,11.25 " +
            "H -8.75 Q -12.75,11.25 -12.75,7.25 V -7.25 Q -12.75,-11.25 -8.75,-11.25 Z"),
        [Mg880Key.Digit1] = new("M -2.25,-11.25 H 2.25 V 11.25"),
        [Mg880Key.Digit2] = new(
            "M -12.75,-11.25 H 8.75 Q 12.75,-11.25 12.75,-7.25 V -4 Q 12.75,0 8.75,0 H -8.75 Q -12.75,0 -12.75,4 V 11.25 H 12.75"),
        [Mg880Key.Digit3] = new(
            "M -12,-11.25 H 6.5 Q 10.5,-11.25 10.5,-7.25 V -1 M -5.5,-1 H 8.75 Q 12.75,-1 12.75,3 " +
            "V 7.25 Q 12.75,11.25 8.75,11.25 H -12.75"),
        [Mg880Key.Digit4] = new("M -10.5,-11.25 L -12.75,1 Q -12.75,4.25 -9.5,4.25 H 12.75 M 5.5,-5 V 11.25"),
        [Mg880Key.Digit5] = new(
            "M 12.75,-11.25 H -10.5 V -1.5 H 8.75 Q 12.75,-1.5 12.75,2.5 V 7.25 Q 12.75,11.25 8.75,11.25 H -12.75"),
        [Mg880Key.Digit6] = new(
            "M 11,-11.25 H -8.75 Q -12.75,-11.25 -12.75,-7.25 V 7.25 Q -12.75,11.25 -8.75,11.25 " +
            "H 8.75 Q 12.75,11.25 12.75,7.25 V 2.5 Q 12.75,-1.5 8.75,-1.5 H -12.75"),
        [Mg880Key.Digit7] = new("M -12.75,-11.25 H 9.75 Q 14,-11.25 12,-8 L 0.5,10.6"),
        [Mg880Key.Digit8] = new(
            "M -7,-11.25 H 7 Q 11,-11.25 11,-7.25 V -1 H -11 V -7.25 Q -11,-11.25 -7,-11.25 Z " +
            "M -8.75,-1 H 8.75 Q 12.75,-1 12.75,3 V 7.25 Q 12.75,11.25 8.75,11.25 " +
            "H -8.75 Q -12.75,11.25 -12.75,7.25 V 3 Q -12.75,-1 -8.75,-1 Z"),
        [Mg880Key.Digit9] = new(
            "M -11,11.25 H 8.75 Q 12.75,11.25 12.75,7.25 V -7.25 Q 12.75,-11.25 8.75,-11.25 " +
            "H -8.75 Q -12.75,-11.25 -12.75,-7.25 V -2.5 Q -12.75,1.5 -8.75,1.5 H 12.75"),
        [Mg880Key.DecimalPoint] = new("", new Rect(-3, -3, 6, 6)),
        [Mg880Key.Add] = new("M -15.25,0 H 15.25 M 0,-11.75 V 11.75"),
        [Mg880Key.Subtract] = new("M -14.25,0 H 14.25"),
        [Mg880Key.Multiply] = new("M -10.8,-10.8 L 10.8,10.8 M 10.8,-10.8 L -10.8,10.8"),
        [Mg880Key.Divide] = new("M -16.25,0 H 16.25", new Rect(-3, -14, 6, 6), new Rect(-3, 8, 6, 6)),
        [Mg880Key.Equals] = new("M -14.25,-6.75 H 14.25 M -14.25,6.75 H 14.25"),
        [Mg880Key.Percent] = new(
            "M -15.75,-10.75 H -10 Q -8,-10.75 -8,-8.75 V -4.75 Q -8,-2.75 -10,-2.75 H -15.75 Q -17.75,-2.75 -17.75,-4.75 V -8.75 Q -17.75,-10.75 -15.75,-10.75 Z " +
            "M 15.75,10.75 H 10 Q 8,10.75 8,8.75 V 4.75 Q 8,2.75 10,2.75 H 15.75 Q 17.75,2.75 17.75,4.75 V 8.75 Q 17.75,10.75 15.75,10.75 Z " +
            "M -8,10 L 8,-10"),
        [Mg880Key.Clear] = new(
            "M 11.75,-11.25 H -7.75 Q -11.75,-11.25 -11.75,-7.25 V 7.25 Q -11.75,11.25 -7.75,11.25 H 11.75"),
        [Mg880Key.AllClear] = new(
            "M -19.1,10.6 L -12.3,-8.5 Q -11.3,-11.25 -8.5,-11.25 H -2.5 V 11.25 M -16,4 H -2.5 " +
            "M 19.75,-11.25 H 9 Q 5,-11.25 5,-7.25 V 7.25 Q 5,11.25 9,11.25 H 19.75"),
        [Mg880Key.MemoryRecall] = new(
            LetterM + " M 4.25,8.75 V -8.75 H 22.75 Q 26.75,-8.75 26.75,-5 V -2 Q 26.75,1.5 22.75,1.5 H 4.25 " +
            "M 22.75,1.5 Q 26.75,1.5 26.75,5 V 8.75"),
        [Mg880Key.MemorySubtract] = new(LetterM + " M 6,0 H 26.75"),
        [Mg880Key.MemoryAdd] = new(LetterM + " M 6,0 H 26.75 M 16.4,-8.75 V 8.75"),
        [Mg880Key.Game] = new(
            "M -11.25,-11.25 H 11.25 M 11.25,-11.25 V 11.25 M 11.25,11.25 H -11.25 M -11.25,11.25 V -11.25",
            new Rect(-4, -4, 8, 8)),
    };

    private readonly Geometry? _lines;
    private readonly Rect[] _squares;

    private KeyLabel(string lines, params Rect[] squares)
    {
        _lines = lines.Length > 0 ? Geometry.Parse(lines) : null;
        _squares = squares;
    }

    public static KeyLabel Find(Mg880Key key) => Labels[key];

    public void Draw(DrawingContext context, Point center)
    {
        using var position = context.PushTransform(Matrix.CreateTranslation(center.X, center.Y));
        if (_lines is not null)
        {
            context.DrawGeometry(null, LabelPen, _lines);
        }

        foreach (var square in _squares)
        {
            context.DrawRectangle(LabelBrush, null, square);
        }
    }
}
