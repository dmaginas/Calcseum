using Avalonia;
using Avalonia.Media;
using static Calcseum.SharpEl531th.Plugin.LabelPart;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>The labels on the keys (el531th-look.md, On the keys).</summary>
internal static class KeyLabels
{
    private const double OperationStroke = 6;

    /// <summary>The formulas are a little bolder than the font.</summary>
    private const double FormulaStroke = 0.7;

    private static readonly IBrush Function = Paint.Solid("#D2D1CF");
    private static readonly IBrush Digit = Paint.Solid("#FFFFFF");
    private static readonly IBrush Orange = Paint.Solid("#D58725");
    private static readonly IBrush Green = Paint.Solid("#6DC99C");
    private static readonly IBrush OnClear = Paint.Solid("#FF66AA");
    private static readonly IBrush Triangle = Paint.Solid("#686868");

    private static readonly Dictionary<El531thKey, Label> ByKey = new()
    {
        [El531thKey.Home] = new(Function, Capitals("HOME", 89, 161, 547, 20)),
        [El531thKey.OnClear] = new(
            OnClear, Capitals("ON", 641, 675, 547, 17.5), Text("/", Semibold, new Rect(679, 525, 12, 24)),
            Capitals("C", 692.5, 708, 548, 22.5)),
        [El531thKey.SecondFunction] = new(Orange, Capitals("2nd F", 95, 155, 716.5, 19)),
        [El531thKey.Mode] = new(Function, Capitals("MODE", 639, 711, 717, 20.3)),
        [El531thKey.Alpha] = new(Green, Capitals("ALPHA", 227, 298, 788, 19)),
        [El531thKey.SetUp] = new(Function, Capitals("SET UP", 364, 436, 788.7, 20.3)),
        [El531thKey.Delete] = new(Function, Capitals("DEL", 513, 562, 788.7, 20.3)),

        [El531thKey.Up] = Pointer(new(401, 554), new(410, 564), new(392, 564)),
        [El531thKey.Down] = Pointer(new(401, 690), new(392, 680), new(410, 680)),
        [El531thKey.Left] = Pointer(new(170, 622), new(180, 614), new(180, 630)),
        [El531thKey.Right] = Pointer(new(632, 622), new(622, 630), new(622, 614)),

        [El531thKey.Hyperbolic] = new(Function, Capitals("hyp", 100, 150, 877, 21.5)),
        [El531thKey.Sine] = new(Function, Capitals("sin", 214, 256, 878, 21.5)),
        [El531thKey.Cosine] = new(Function, Capitals("cos", 321, 369, 878, 21.5)),
        [El531thKey.Tangent] = new(Function, Capitals("tan", 431, 479, 878, 21.5)),
        [El531thKey.Pi] = new(
            Function, new(Geometry.Parse("M 554,866 Q 556,861.7 561,861.7 H 578"), 3.4, IsFilled: false),
            new(Geometry.Parse("M 563.5,862 Q 562.5,872 557,879"), 3.4, IsFilled: false),
            new(Geometry.Parse("M 572,862 L 570,874 Q 569.5,878.5 576,878.2"), 3.4, IsFilled: false)),
        [El531thKey.AngularUnit] = new(Function, Capitals("DRG", 648, 702, 880, 20)),

        [El531thKey.Power] = new(Function, Formula("y", 107, 129.5, 971.5, 20), Formula("x", 129, 145, 960.3, 14.5)),
        [El531thKey.SquareRoot] = new(Function, Root(new Rect(218, 952, 34, 20), 3)),
        [El531thKey.Square] = new(Function, Formula("x", 327, 350.3, 972, 20.7), Raised("2", 350.6)),
        [El531thKey.Cube] = new(Function, Formula("x", 436, 459.3, 972, 20.7), Raised("3", 459.6)),
        [El531thKey.Logarithm] = new(Function, Text("log", Semibold, 545, 585, 969.5, 22.5, 'l')),
        [El531thKey.NaturalLogarithm] = new(Function, Text("ln", Semibold, 664, 686, 972.8, 22.5, 'l')),

        [El531thKey.Exponent] = new(
            Function, Text("E", Semibold, new Rect(100.2, 1040.2, 16.6, 19.6)) with { Stroke = 2.4 },
            Formula("xp", 120, 151, 1060.8, 14.6)),
        [El531thKey.Fraction] = new(
            Function, Small("a", 208, 226, 1064, 20.7), Text("b", Semibold, 231, 244, 1059.5, 19.3, 'b'),
            Line(2.4, new(242.5, 1065), new(254.5, 1043.5)), Small("c", 251, 262, 1066.8, 14)),
        [El531thKey.Sexagesimal] = new(Function, Capitals("D°M′S", 315, 375, 1063.7, 20.3)),
        [El531thKey.Recall] = new(Green, Capitals("RCL", 432, 478, 1063.7, 20.3)),
        [El531thKey.Store] = new(Green, Capitals("STO", 540, 590, 1063.7, 20.3)),
        [El531thKey.MemoryAdd] = new(Green, Capitals("M+", 655, 695, 1063.7, 20.3)),

        [El531thKey.OpenParenthesis] = new(Digit, Text("(", Semibold, new Rect(548, 1143, 13, 41))),
        [El531thKey.CloseParenthesis] = new(Digit, Text(")", Semibold, new Rect(665, 1143, 13, 41))),
        [El531thKey.Multiply] = new(
            Digit, Line(OperationStroke, new(538, 1262), new(571, 1293)), Line(OperationStroke, new(571, 1262), new(538, 1293))),
        [El531thKey.Divide] = new(
            Digit, Bar(651, 693, 1277.5, OperationStroke), Dot(672, 1263, 10), Dot(672, 1292, 10)),
        [El531thKey.Add] = new(
            Digit, Bar(533, 575, 1391, OperationStroke), Line(OperationStroke, new(554, 1370), new(554, 1412))),
        [El531thKey.Subtract] = new(Digit, Bar(651, 693, 1391, OperationStroke)),
        [El531thKey.Equals] = new(Digit, Bar(592, 634, 1496, OperationStroke), Bar(592, 634, 1513, OperationStroke)),
        [El531thKey.DecimalPoint] = new(Digit, Dot(279, 1505, 16)),
        [El531thKey.ChangeSign] = new(
            Digit, Bar(381, 412, 1498.5, 4.5), Line(4.5, new(396.5, 1483), new(396.5, 1514)),
            Line(4.5, new(405, 1527), new(432.5, 1488)), Bar(426, 457, 1518, 4.5)),
    };

    /// <summary>The label of a key; RESET has none on it.</summary>
    public static Label? Find(KeyPlace place) => place.Key switch
    {
        <= El531thKey.Digit9 => CreateDigit(place),
        El531thKey.Reset => null,
        var key => ByKey[key],
    };

    private static Label CreateDigit(KeyPlace place)
    {
        var box = place.Area.CenterRect(new Rect(new Size(place.Key == El531thKey.Digit1 ? 16 : 33, 50)));
        return new(Digit, place.Key == El531thKey.Digit1 ? CreateOne(box) : Text(place.Label, Regular, box));
    }

    /// <summary>The 1 of the font has a foot, that of the original has none.</summary>
    private static LabelPart CreateOne(Rect box) => new(Paint.Polygon(
        new(box.Right - 4.5, box.Top), box.TopRight, box.BottomRight, new(box.Right - 5.5, box.Bottom),
        new(box.Right - 5.5, box.Top + 6.5), new(box.Left + 1.2, box.Top + 11), new(box.Left, box.Top + 6.5)));

    private static Label Pointer(params Point[] corners) => new(Triangle, new LabelPart(Paint.Polygon(corners)));

    private static LabelPart Capitals(string text, double left, double right, double baseline, double height) =>
        Text(text, Semibold, left, right, baseline, height);

    private static LabelPart Small(string text, double left, double right, double baseline, double height) =>
        Text(text, Semibold, left, right, baseline, height, 'x');

    private static LabelPart Formula(string text, double left, double right, double baseline, double height) =>
        Text(text, Italic, left, right, baseline, height, 'x') with { Stroke = FormulaStroke };

    private static LabelPart Raised(string digit, double left) => Text(digit, Italic, new Rect(left, 948, 11.5, 16));
}
