using Avalonia;
using Avalonia.Media;
using static Calcseum.Ti30xPlus.Plugin.LabelPart;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>The labels on the keys (ti30x-look.md, On the keys).</summary>
internal static class KeyLabels
{
    private const double OperationStroke = 4.5;
    private const double BoxStroke = 3.2;
    private const double DigitHeight = 42;
    private const double DigitWidth = 26;

    /// <summary>The digits and the small formulas are a little bolder than the fonts.</summary>
    private const double DigitStroke = 1.2;
    private const double FormulaStroke = 0.5;

    private static readonly IBrush White = Paint.Solid("#FFFFFF");
    private static readonly IBrush Dark = Paint.Solid("#171928");
    private static readonly IBrush Second = Paint.Solid("#32313C");
    private static readonly IBrush Triangle = Paint.Solid("#8D969B");

    private static readonly Dictionary<Ti30xKey, Label> ByKey = new()
    {
        [Ti30xKey.Second] = new(Second, Text("2nd", Regular, Area(124, 172, 713, 737))),
        [Ti30xKey.Mode] = new(White, Word("mode", 239, 313, 712, 736)),
        [Ti30xKey.Delete] = new(White, Word("delete", 361, 440, 712, 736)),
        [Ti30xKey.Logarithm] = new(White, Word("ln log", 116, 183, 812, 842)),
        [Ti30xKey.Math] = new(White, Word("math", 242, 307, 812, 836)),
        [Ti30xKey.Data] = new(White, Word("data", 373, 428, 812, 836)),

        [Ti30xKey.Left] = new(Triangle, Pointer(517.5, 504.5, 775, 20)),
        [Ti30xKey.Right] = new(Triangle, Pointer(662.5, 675.5, 775, 20)),
        [Ti30xKey.Up] = new(Triangle, new LabelPart(Paint.Polygon(new(590, 714.5), new(600, 727.5), new(580, 727.5)))),
        [Ti30xKey.Down] = new(Triangle, new LabelPart(Paint.Polygon(new(590, 834.5), new(580, 821.5), new(600, 821.5)))),

        [Ti30xKey.PowerOfE] = new(
            White, Word("e", 111, 124, 917, 934), Field(125, 903), Word("10", 145, 172, 913.5, 934), Field(175, 903)),
        [Ti30xKey.Exponent] = new(White, Word("EE", 260, 291, 912.5, 935)),
        [Ti30xKey.Probability] = new(
            White, Text("!", Regular, Area(370, 374, 910, 938)) with { Stroke = FormulaStroke },
            Word("nCr", 382, 426, 898, 920), Word("nPr", 382, 426, 925, 947)),
        [Ti30xKey.Table] = new(White, Word("table", 494, 558, 911, 936)),
        [Ti30xKey.Clear] = new(White, Word("clear", 621, 682, 911, 936)),

        [Ti30xKey.Pi] = new(
            White, Formula("π", 125, 152, 1012, 1034), Formula("e", 157, 169, 1002, 1016), Formula("i", 154, 164, 1021, 1044)),
        [Ti30xKey.Sine] = new(White, [Word("sin", 252, 290, 999.5, 1020.5), Word("sin", 252, 290, 1028, 1049), .. Inverse(304)]),
        [Ti30xKey.Cosine] = new(White, [Word("cos", 379, 419, 1002, 1020.5), Word("cos", 379, 419, 1030.5, 1049), .. Inverse(437)]),
        [Ti30xKey.Tangent] = new(White, [Word("tan", 503, 544, 999.5, 1020.5), Word("tan", 503, 544, 1028, 1049), .. Inverse(560)]),
        [Ti30xKey.Divide] = new(White, Bar(635, 668, 1026.5, OperationStroke), Dot(651.5, 1013.5, 7), Dot(651.5, 1039.5, 7)),

        [Ti30xKey.Power] = new(White, Formula("x", 128, 152, 1115.5, 1137), Field(155, 1104)),
        [Ti30xKey.Fraction] = new(White, Field(267, 1104), Bar(263, 285, 1125, BoxStroke), Field(267, 1132)),
        [Ti30xKey.OpenParenthesis] = new(White, Word("(", 398, 404, 1110, 1140)),
        [Ti30xKey.CloseParenthesis] = new(White, Word(")", 523, 530, 1110, 1140)),
        [Ti30xKey.Multiply] = new(
            White, Line(OperationStroke, new(639, 1115), new(664, 1140)), Line(OperationStroke, new(664, 1115), new(639, 1140))),

        [Ti30xKey.Square] = new(White, Formula("x", 128, 152, 1215.5, 1237), Formula("2", 156, 169, 1203, 1219)),
        [Ti30xKey.Subtract] = new(White, Bar(635, 668, 1228.5, OperationStroke)),
        [Ti30xKey.Variable] = new(
            White, Formula("x", 109, 133, 1317, 1338), Formula("yzt", 135, 175, 1305, 1326), Formula("abcd", 132.5, 189, 1325, 1347)),
        [Ti30xKey.Add] = new(
            White, Bar(635, 668, 1329.5, OperationStroke), Line(OperationStroke, new(651.5, 1313), new(651.5, 1346))),
        [Ti30xKey.Store] = new(White, Word("sto", 117, 155, 1418, 1438), Arrow(160, 183, 1428.5, 14, 4.5)),
        [Ti30xKey.Toggle] = new(
            White, Pointer(632, 615, 1428, 17), Pointer(636, 653, 1428, 17), Wave(1422.5), Wave(1433.5)),
        [Ti30xKey.On] = new(White, Word("on", 134, 167, 1519.5, 1538)),
        [Ti30xKey.Enter] = new(White, Word("enter", 618, 684, 1517, 1538.5)),
        [Ti30xKey.DecimalPoint] = new(Dark, Dot(401, 1578, 11)),
        [Ti30xKey.Negative] = new(
            Dark, Text("(", Regular, Area(502, 509.5, 1550, 1581)), Bar(515, 537, 1565.5, 3.2), Text(")", Regular, Area(542.5, 550, 1550, 1581))),
    };

    public static Label Find(KeyPlace place) =>
        place.Label is [>= '0' and <= '9'] ? CreateDigit(place) : ByKey[place.Key];

    private static Label CreateDigit(KeyPlace place)
    {
        var box = place.Area.CenterRect(new Rect(new Size(place.Key == Ti30xKey.Digit1 ? 14 : DigitWidth, DigitHeight)));
        return new Label(Dark, place.Key switch
        {
            Ti30xKey.Digit1 => [CreateOne(box)],
            Ti30xKey.Digit7 => [Digit(), Bar(box.X + 2, box.Right, box.Y + (DigitHeight * 0.47), 3.2)],
            _ => [Digit()],
        });

        LabelPart Digit() => Text(place.Label, Light, box) with { Stroke = DigitStroke };
    }

    /// <summary>The 1 of the font has a foot, that of the original has none.</summary>
    private static LabelPart CreateOne(Rect box) => new(Paint.Polygon(
        new(box.Right - 3, box.Top), box.TopRight, box.BottomRight, new(box.Right - 4, box.Bottom),
        new(box.Right - 4, box.Top + 5), new(box.Left + 1.5, box.Top + 10.5), new(box.Left, box.Top + 7)));

    private static Rect Area(double left, double right, double top, double bottom) => new(new Point(left, top), new Point(right, bottom));

    private static LabelPart Word(string text, double left, double right, double top, double bottom) =>
        Text(text, Semibold, Area(left, right, top, bottom));

    private static LabelPart Formula(string text, double left, double right, double top, double bottom) =>
        Text(text, Italic, Area(left, right, top, bottom)) with { Stroke = FormulaStroke };

    /// <summary>The empty box of a template.</summary>
    private static LabelPart Field(double left, double top) => Box(new Rect(left, top, 14, 14), BoxStroke);

    /// <summary>The raised −1 behind the lower of the two functions.</summary>
    private static LabelPart[] Inverse(double right) =>
        [Bar(right - 13.5, right - 8, 1032, 2.6), Word("1", right - 6.5, right, 1025, 1037)];

    /// <summary>A line of the sign ≈.</summary>
    private static LabelPart Wave(double middle) => new(
        Geometry.Parse(FormattableString.Invariant(
            $"M 660,{middle + 2.5} C 665,{middle - 5} 669,{middle - 2} 673,{middle} S 681,{middle + 5} 686,{middle - 2.5}")),
        4, IsFilled: false);
}
