using Avalonia;
using Avalonia.Media;
using static Calcseum.CasioCfx400.Plugin.LabelPart;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The labels printed in a key (cfx400-look.md, Keys): F1 at the upper left, F2 at the upper right, or one label for
/// both in the middle above; the main label at the lower left and the base-n label at the lower right. The places are
/// measured from the upper left corner of the key; the widths come from the font, narrower where the room is small.
/// </summary>
internal static class KeyLabels
{
    private const double SmallHeight = 7;
    private const double MainHeight = 12;
    private const double UpperY = 10;
    private const double LowerY = 26;
    private const double F1X = 22;
    private const double F2X = 52;
    private const double BothX = 36;
    private const double MainX = 24;
    private const double BaseNX = 50;

    /// <summary>Own choice: the room of a small label, so that F1 and F2 do not touch.</summary>
    private const double SmallRoom = 26;

    /// <summary>A small raised piece, as in 10ˣ and x²: own choice.</summary>
    private const double ExponentSize = 0.65;

    private const double ExponentRise = 0.55;

    public static readonly IBrush MainBrush = Paint.Solid("#E6E0C4");
    public static readonly IBrush F1Brush = Paint.Solid("#3FA3A0");
    public static readonly IBrush F2Brush = Paint.Solid("#B86A2E");
    public static readonly IBrush BaseNBrush = Paint.Solid("#4FB27E");

    /// <summary>Wide plain letters, as on the front; the outline makes them a little bolder (own choice).</summary>
    private static readonly LetterStyle Sans = new(Paint.Sans, Stroke: 0.35, Wide: 1.1);

    private static readonly LetterStyle Digit = new(Paint.Sans, Stroke: 0.6);

    private static readonly LetterStyle Italic = new(Paint.Serif, Stroke: 0.35);

    /// <summary>The labels of a key whose upper left corner is at the point, in the units of cfx400-look.md.</summary>
    public static Label[] Find(Cfx400Key key, Point corner)
    {
        var (x, y) = (corner.X, corner.Y);
        var labels = new List<Label>();
        void Add(IBrush brush, params LabelPart[] parts) => labels.Add(new Label(brush, parts));
        LabelPart[] Small(double centerX, double centerY, params Run[] runs) =>
            Write(x + centerX, y + centerY + (SmallHeight / 2), SmallHeight, SmallRoom, runs);
        LabelPart[] Word(double centerX, double centerY, string text) => Small(centerX, centerY, new Run(text, Sans));
        void F1(params Run[] runs) => Add(F1Brush, Small(F1X, UpperY, runs));
        void F2(params Run[] runs) => Add(F2Brush, Small(F2X, UpperY, runs));
        void BaseN(string text) => Add(BaseNBrush, Word(BaseNX, LowerY, text));
        void Main(params LabelPart[] parts) => Add(MainBrush, parts);
        void Number(string digit) =>
            Main(Write(x + MainX, y + LowerY + (MainHeight / 2), MainHeight, SmallRoom, new Run(digit, Digit)));
        Run Plain(string text) => new(text, Sans);
        Run Formula(string text) => new(text, Italic);
        Run Raised(string text, LetterStyle style) => new(text, style, ExponentSize, ExponentRise);

        // The signs of the main labels, about 10 wide around the place of the main label: own choice.
        var (mx, my) = (x + MainX, y + LowerY);
        const double half = 5;
        const double bar = 0.8;

        switch (key)
        {
            case Cfx400Key.Digit7:
                // One label for F1 and F2, printed +/_ with its minus low; in the colour of F1 (own choice).
                Add(F1Brush, Small(BothX, UpperY, Plain("+/_")));
                Number("7");
                BaseN("DEC");
                break;
            case Cfx400Key.Digit8:
                F1(Plain("1/"), Formula("x"));
                F2(Formula("x"), Plain("!"));
                Number("8");
                BaseN("BIN");
                break;
            case Cfx400Key.Digit9:
                Add(F1Brush, Root(new Rect(x + F1X - 5, y + UpperY - 3.5, 10, 7), foot: 4.5, thickness: 0.9));
                F2(Formula("x"), Raised("2", Sans));
                Number("9");
                BaseN("OCT");
                break;
            case Cfx400Key.Divide:
                F1(Plain("MR"));
                F2(Plain("DEG"));
                Main(Bar(mx - half, mx + half, my - bar, my + bar), Dot(mx, my - 3.6, 2.2), Dot(mx, my + 3.6, 2.2));
                BaseN("HEX");
                break;
            case Cfx400Key.Digit4:
                F1(Plain("log"));
                F2(Plain("10"), Raised("x", Italic));
                Number("4");
                BaseN("E");
                break;
            case Cfx400Key.Digit5:
                F1(Plain("ln"));
                F2(Formula("e"), Raised("x", Italic));
                Number("5");
                BaseN("F");
                break;
            case Cfx400Key.Digit6:
                F1(Formula("x"), Raised("y", Italic));
                F2(Formula("x"), Raised("1/", Sans), Raised("y", Italic));
                Number("6");
                BaseN("XOR");
                break;
            case Cfx400Key.Multiply:
                F1(Plain("Min"));
                F2(Plain("RAD"));
                Main(
                    Line(1.6, new(mx - 3.8, my - 3.8), new(mx + 3.8, my + 3.8)),
                    Line(1.6, new(mx + 3.8, my - 3.8), new(mx - 3.8, my + 3.8)));
                BaseN("AND");
                break;
            case Cfx400Key.Digit1:
            case Cfx400Key.Digit2:
            case Cfx400Key.Digit3:
                var number = key - Cfx400Key.Digit0;
                F1(Plain(number switch { 1 => "sin", 2 => "cos", _ => "tan" }));
                F2(Raised("-1", Sans)); // Only −1, raised.
                Number(number.ToString(System.Globalization.CultureInfo.InvariantCulture));
                BaseN(number switch { 1 => "B", 2 => "C", _ => "D" });
                break;
            case Cfx400Key.Subtract:
                F1(Plain("M−"));
                F2(Plain("GRA"));
                Main(Bar(mx - half, mx + half, my - bar, my + bar));
                BaseN("NEG");
                break;
            case Cfx400Key.Digit0:
                Add(F1Brush, Degrees(x + F1X, y + UpperY));
                Add(F2Brush, Arrow(x + F2X + 6, x + F2X - 2.5, x + F2X - 6, y + UpperY, 5, 1.2));
                Number("0");
                BaseN("A");
                break;
            case Cfx400Key.Point:
                F1(Plain("EXP"));
                F2(Formula("π"));
                Main(Dot(mx, my + 4.5, 3));
                BaseN("EXP");
                break;
            case Cfx400Key.Equals:
                F1(Plain("["));
                F2(Plain("]"));
                Main(Bar(mx - half, mx + half, my - 2.6, my - 1), Bar(mx - half, mx + half, my + 1, my + 2.6));
                break; // = has no base-n label.
            case Cfx400Key.Add:
                F1(Plain("M+"));
                F2(Plain("%"));
                Main(Bar(mx - half, mx + half, my - bar, my + bar), Bar(mx - bar, mx + bar, my - half, my + half));
                BaseN("OR");
                break;
        }

        return [.. labels];
    }

    /// <summary>The marks ° ′ ″ as a small ring and ticks, 7 high around the centre (cfx400-look.md, Keys).</summary>
    private static LabelPart[] Degrees(double centerX, double centerY)
    {
        var (top, bottom) = (centerY - 3.5, centerY - 0.5);
        return
        [
            new(new EllipseGeometry(new Rect(centerX - 8, top, 3, 3)), 0.8, IsFilled: false),
            Line(0.9, new(centerX + 0.6, top), new(centerX - 0.4, bottom)),
            Line(0.9, new(centerX + 4.6, top), new(centerX + 3.6, bottom)),
            Line(0.9, new(centerX + 6.6, top), new(centerX + 5.6, bottom)),
        ];
    }
}
