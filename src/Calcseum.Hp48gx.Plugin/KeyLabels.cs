using Avalonia;
using Avalonia.Media;
using static Calcseum.Hp48gx.Plugin.LabelPart;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>The labels on the keys (hp48gx-look.md, On the keys).</summary>
internal static class KeyLabels
{
    private const double CapitalHeight = 22;
    private const double DigitHeight = 31;
    private const double ArrowStroke = 5.7;

    private static readonly LetterStyle Capital = new(Paint.Sans, Stroke: 1.5, Spacing: 0.12);
    private static readonly LetterStyle Digit = new(Paint.Sans, Stroke: 1.2);
    private static readonly LetterStyle Formula = new(Paint.Serif, Stroke: 0.9);

    private static readonly IBrush White = Paint.Solid("#DDD6CD");
    private static readonly IBrush MenuField = Paint.Solid("#E9E1D6");
    private static readonly IBrush Purple = Paint.Solid("#B5ABD4");
    private static readonly IBrush Turquoise = Paint.Solid("#8EC7C9");

    private static readonly Dictionary<Hp48gxKey, Label[]> ByKey = new()
    {
        [Hp48gxKey.Mth] = Word("MTH", 88, 144.5, 851),
        [Hp48gxKey.Prg] = Word("PRG", 210, 260, 851),
        [Hp48gxKey.Cst] = Word("CST", 328, 381, 851),
        [Hp48gxKey.Var] = Word("VAR", 446.5, 498.5, 851),
        [Hp48gxKey.Up] = Sign(Polygon(new(590.5, 823.5), new(604.5, 855), new(575.5, 855))),
        [Hp48gxKey.Nxt] = Word("NXT", 684, 737, 851),

        [Hp48gxKey.Tick] = Sign(Polygon(new(114, 946), new(118.5, 946), new(117.8, 959.5), new(114.7, 959.5))),
        [Hp48gxKey.Sto] = Word("STO", 210, 260, 967),
        [Hp48gxKey.Eval] = Word("EVAL", 325.5, 383.5, 967),
        [Hp48gxKey.Left] = Sign(Polygon(new(455.5, 956), new(487.5, 942.5), new(487.5, 970.5))),
        [Hp48gxKey.Down] = Sign(Polygon(new(578, 941), new(606.5, 941), new(590.5, 973))),
        [Hp48gxKey.Right] = Sign(Polygon(new(726.5, 955.5), new(693.5, 969.5), new(693.5, 941.5))),

        [Hp48gxKey.Sin] = Word("SIN", 94, 137, 1082),
        [Hp48gxKey.Cos] = Word("COS", 208, 262.5, 1082),
        [Hp48gxKey.Tan] = Word("TAN", 328.5, 377.5, 1082),
        [Hp48gxKey.SquareRoot] = Sign(
            Root(new Rect(451.5, 1059, 41, 23.5), foot: 13, thickness: 2.8, hook: 6.5), Text("x", Formula, new Rect(466, 1065, 19, 17.5))),
        [Hp48gxKey.Power] = Sign(
            Text("y", Formula, new Rect(572, 1061, 19.5, 24)), Text("x", Formula, new Rect(593, 1054.5, 19, 17.5))),
        [Hp48gxKey.Reciprocal] = Sign(
            Text("1", Digit, new Rect(689, 1055, 8.5, 20)), Line(4, new(716, 1055.3), new(698.5, 1086.3)),
            Text("x", Formula, new Rect(711, 1069, 19, 17.5))),

        [Hp48gxKey.Enter] = Sign(Text("ENTER", Capital, 116, 235.5, 1199.5, 25)),
        [Hp48gxKey.ChangeSign] = Sign(
            Bar(328.5, 345.5, 1181.5, 1186), Bar(335, 339.5, 1175, 1192.5), Line(4.2, new(361.6, 1176.2), new(346, 1198.8)),
            Bar(362, 379, 1189.5, 1194)),
        [Hp48gxKey.EnterExponent] = Word("EEX", 448.5, 498.5, 1197),
        [Hp48gxKey.Delete] = Word("DEL", 569, 616.5, 1197),
        [Hp48gxKey.Backspace] = Sign(Arrow(724, 711, 692.5, 1186, 25.5, 12.5)),

        [Hp48gxKey.Alpha] = Sign(Text("α", Formula, new Rect(107, 1291.5, 22, 21))),
        [Hp48gxKey.Digit7] = Number("7", 253.5, 275.5, 1317.5),
        [Hp48gxKey.Digit8] = Number("8", 396.5, 420.5, 1317.5),
        [Hp48gxKey.Digit9] = Number("9", 541.5, 564, 1317.5),
        [Hp48gxKey.Divide] = Sign(Bar(682.5, 711, 1298, 1305), Dot(697, 1290.3, 6.7), Dot(697, 1313.2, 6.7)),

        [Hp48gxKey.LeftShift] = Shift(
            Purple, new Rect(88, 1398.5, 58, 39), new(97.3, 1418.3), new(110, 1406), new(110, 1430.6), 132.5),
        [Hp48gxKey.Digit4] = Number("4", 250, 277.5, 1432.5),
        [Hp48gxKey.Digit5] = Number("5", 396.5, 419.5, 1432.5),
        [Hp48gxKey.Digit6] = Number("6", 542.5, 565, 1432.5),
        [Hp48gxKey.Multiply] = Sign(
            Line(5.5, new(684.5, 1406), new(709, 1428.5)), Line(5.5, new(709, 1406), new(684.5, 1428.5))),

        [Hp48gxKey.RightShift] = Shift(
            Turquoise, new Rect(87, 1512.5, 59, 40), new(136.7, 1532.7), new(124, 1520.5), new(124, 1544.9), 101.3),
        [Hp48gxKey.Digit1] = Number("1", 257, 268, 1547.5),
        [Hp48gxKey.Digit2] = Number("2", 397, 420.5, 1547.5),
        [Hp48gxKey.Digit3] = Number("3", 541, 564, 1547.5),
        [Hp48gxKey.Subtract] = Sign(Bar(682.5, 711, 1527.5, 1534)),

        [Hp48gxKey.On] = Word("ON", 96.5, 135, 1659.5),
        [Hp48gxKey.Digit0] = Number("0", 252, 276, 1663.5),
        [Hp48gxKey.Point] = Sign(Dot(409, 1648, 10)),
        [Hp48gxKey.Space] = Word("SPC", 526, 579.5, 1659.5),
        [Hp48gxKey.Add] = Sign(Bar(680.5, 711.5, 1644, 1650.5), Bar(693, 699.5, 1632, 1663.5)),
    };

    /// <summary>The labels of a key in the order in which they are drawn.</summary>
    public static IReadOnlyList<Label> Find(KeyPlace place) =>
        place.Key <= Hp48gxKey.F ? [CreateMenuField(place.Cap)] : ByKey[place.Key];

    private static Label[] Sign(params LabelPart[] parts) => [new(White, parts)];

    private static Label[] Word(string text, double left, double right, double baseline) =>
        Sign(Text(text, Capital, left, right, baseline, CapitalHeight));

    private static Label[] Number(string digit, double left, double right, double baseline) =>
        Sign(Text(digit, Digit, left, right, baseline, DigitHeight, '7'));

    /// <summary>The menu keys have no label but a light field in the middle of the cap.</summary>
    private static Label CreateMenuField(Rect cap) =>
        new(MenuField, new LabelPart(new RectangleGeometry(cap.CenterRect(new Rect(0, 0, 60, 30)), 5, 5)));

    /// <summary>A coloured field with an arrow in the colour of the key; the stem of the arrow leaves the field at the bottom.</summary>
    private static Label[] Shift(IBrush brush, Rect field, Point tip, Point upperEnd, Point lowerEnd, double stem)
    {
        const double radius = 5.5;
        var turn = stem - (Math.Sign(stem - tip.X) * radius);
        var shaft = new StreamGeometry();
        using (var shape = shaft.Open())
        {
            shape.BeginFigure(tip, isFilled: false);
            shape.LineTo(new(turn, tip.Y));
            shape.QuadraticBezierTo(new(stem, tip.Y), new(stem, tip.Y + radius));
            shape.LineTo(new(stem, field.Bottom + 0.5));
            shape.EndFigure(isClosed: false);
        }

        return
        [
            new(brush, new LabelPart(new RectangleGeometry(field, 6, 6))),
            new(
                CalculatorKey.CapBrush, new LabelPart(shaft, 7, IsFilled: false),
                Line(ArrowStroke, upperEnd, tip, lowerEnd) with { HasRoundEnds = true }),
        ];
    }
}
