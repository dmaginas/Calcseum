using Avalonia;
using Avalonia.Media;
using static Calcseum.SharpEl531th.Plugin.LabelPart;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>The labels of the front and beside the keys (el531th-look.md, Front and Beside the keys).</summary>
internal static class FrontLabels
{
    private const double CapitalHeight = 15.7;

    /// <summary>The small letters of the formulas are larger than those of the other labels.</summary>
    private const double FormulaHeight = 13.8;

    /// <summary>They are also a little bolder than the font.</summary>
    private const double FormulaStroke = 0.5;

    private static readonly IBrush Orange = Paint.Solid("#D58725");
    private static readonly IBrush Green = Paint.Solid("#6DC99C");
    private static readonly IBrush White = Paint.Solid("#D2D1CF");
    private static readonly IBrush FieldBrush = Paint.Solid("#C07A24");
    private static readonly IBrush FieldLetterBrush = Paint.Solid("#141414");

    /// <summary>"Calcseum" stands in place of the logo.</summary>
    private static readonly Label[] Names =
    [
        new(Paint.Solid("#505050"), Text("Calcseum", Semibold, new Rect(95.6, 98.6, 158.8, 22.8)) with { Stroke = 1.2 }),
        new(Paint.Solid("#6C6C6C"), Text("EL-531TH", Regular, 594, 705, 463, 18)),
        new(White, Capitals("RESET", 631, 692, 786.5)),
    ];

    /// <summary>Found by the text in <see cref="KeyPlace"/>.</summary>
    private static readonly Dictionary<string, Label[]> ByText = new()
    {
        ["OFF"] = [new(Orange, Text("OFF", Semibold, 657, 693, 509, 14.3))],
        ["CA"] = [new(Orange, Capitals("CA", 661, 689, 679))],
        ["STAT VAR"] = [new(White, Text("STAT VAR", Semibold, 219, 306, 750.6, 15))],
        ["INS"] = [new(Orange, Capitals("INS", 521, 554, 750.6))],

        ["arc hyp"] = [new(Orange, Capitals("arc hyp", 55, 131, 835))],
        ["sin⁻¹"] = [Inverse("sin", 190, 230)],
        ["cos⁻¹"] = [Inverse("cos", 304, 349)],
        ["tan⁻¹"] = [Inverse("tan", 409, 453)],
        ["DRG▶"] =
        [
            new(Orange, Capitals("DRG", 510, 552.5, 835), new(Paint.Polygon(new(556.5, 820), new(567, 827), new(556.5, 834)))),
        ],
        ["NOT"] = [new(White, Capitals("NOT", 137, 180, 835))],
        ["AND"] = [new(White, Capitals("AND", 235, 280, 835))],
        ["OR"] = [new(White, Capitals("OR", 358, 386, 835))],
        ["XOR"] = [new(White, Capitals("XOR", 460, 501, 835))],
        ["XNOR"] = [new(White, Capitals("XNOR", 568, 626, 835))],

        ["ˣ√"] = [new(Orange, Formula("x", 84, 95, 926.5, 10.5), Root(new Rect(96, 915, 26, 15), 1.8))],
        ["x⁻¹"] =
        [
            new(Orange, Formula("x", 304, 320, 929.8, 14.3), Bar(322.5, 331, 916, 1.8), Text("1", Italic, new Rect(332.5, 910.5, 6.5, 11.5))),
        ],
        ["³√"] = [new(Orange, Text("3", Italic, new Rect(414, 915, 8, 12)), Root(new Rect(423, 915, 26, 15), 1.8))],
        ["10ˣ"] = [new(Orange, Text("10", Semibold, 524, 544.5, 929.8, 15.3, '1'), Formula("x", 546.3, 558, 921.3, 10.5))],
        ["eˣ"] = [new(Orange, Formula("e", 634, 647, 929.8, 15), Formula("x", 647.5, 659, 923, 10.5))],
        ["A"] = [Letter("A", 152, 166, 929.7)],
        ["B"] = [Letter("B", 265, 276, 929.7)],
        ["C"] = [Letter("C", 374, 386, 929.7)],
        ["D"] = [Letter("D", 482, 496, 929.7)],
        ["E"] = [Letter("E", 596, 606, 929.7)],
        ["F"] = [Letter("F", 707, 716, 929.7)],

        ["←,→"] =
        [
            new(
                Orange, Arrow(113.5, 91, 1014.2, 10.4, 2.6), Text(",", Semibold, new Rect(122, 1010, 6.7, 11.2)),
                Arrow(136.5, 159, 1014.2, 10.4, 2.6)),
        ],
        ["d/c"] = [new(Orange, Capitals("d/c", 215, 256, 1021.5))],
        ["↔DEG"] =
        [
            new(
                Orange, Arrow(324, 307, 1013.8, 10.4, 2.6), Arrow(320, 336.5, 1013.8, 10.4, 2.6),
                Capitals("DEG", 341.5, 382, 1021.5)),
        ],
        [","] = [new(Orange, Text(",", Semibold, new Rect(524.3, 1011, 6.7, 11.2)))],
        ["M−"] = [new(Orange, Capitals("M", 634, 651, 1021.5), Bar(653.3, 665.4, 1013.1, 1.9))],
        ["X"] = [Letter("X", 483, 496, 1021.5)],
        ["Y"] = [Letter("Y", 592, 606, 1021.5)],
        ["M"] = [Letter("M", 699, 716, 1021.5)],

        ["(x,y)"] = [new(White, Formula("(x,y)", 541, 589, 1100, 12.2))],
        ["DATA CD"] = [new(White, Text("DATA", Semibold, 636, 681, 1099.5, 13.5)), new(Orange, Text("CD", Semibold, 690, 714, 1099.5, 13.5))],
        ["RANDOM"] = [new(Orange, Capitals("RANDOM", 80, 154, 1115.3))],
        ["→rθ"] =
        [
            new(
                Orange, Arrow(226.3, 246.5, 1109, 9.3, 2.4), Formula("r", 250, 261.5, 1115.4),
                Text("θ", Italic, new Rect(261.8, 1101.5, 13, 14.2))),
        ],
        ["→xy"] = [new(Orange, Arrow(366.3, 386.5, 1109, 9.3, 2.4), Formula("xy", 389, 418, 1115.4))],
        ["ȳ"] = [new(Green, Formula("y", 177, 193, 1115.4), Bar(182, 193, 1096.6, 2.1))],
        ["sy"] = [new(Green, Formula("sy", 308, 333, 1115.4))],
        ["σy"] = [new(Green, Formula("σy", 443, 473, 1115.4))],
        ["x'"] = [new(Orange, Formula("x", 512.5, 527.5, 1128), Prime(528.7))],
        ["y'"] = [new(Orange, Formula("y", 628.8, 644.4, 1128), Prime(645.7))],
        ["a"] = [SmallLetter("a", 585, 596, 1128, 13.4)],
        ["b"] = [SmallLetter("b", 703, 714, 1128, 13.4)],

        ["n!"] = [new(Orange, Formula("n!", 86, 110, 1230))],
        ["nCr"] = [Combination("C", 226)],
        ["nPr"] = [Combination("P", 366)],
        ["x̄"] = [new(Green, Formula("x", 177, 192, 1230), Bar(180.5, 191.7, 1213.3, 2.1))],
        ["sx"] = [new(Green, Formula("sx", 305, 331, 1230))],
        ["σx"] = [new(Green, Formula("σx", 442, 471, 1230))],
        ["▶HEX"] = Field("HEX", new Point(505, 1220), 27, 73.5),
        ["▶BIN"] = Field("BIN", new Point(623, 1220), 29.5, 70.5),
        ["c"] = [SmallLetter("c", 591, 603, 1238.7, 14.8)],
        ["r"] = [SmallLetter("r", 713, 721, 1238.7, 14.8)],

        ["%"] = [new(Orange, Text("%", Semibold, new Rect(86, 1327, 26, 17)))],
        ["Σxy"] = [new(Green, Sum(150), Formula("xy", 167.5, 197, 1343.5))],
        ["Σy"] = [new(Green, Sum(300), Formula("y", 316, 332, 1343.5))],
        ["Σy²"] = [new(Green, Sum(434), Formula("y", 449.5, 465, 1343.5), Text("2", Italic, new Rect(465.5, 1325, 8.7, 11.4)))],
        ["▶PEN"] = Field("PEN", new Point(513, 1334), 28, 74.5),
        ["▶OCT"] = Field("OCT", new Point(631, 1334), 25, 76),

        ["MDF"] = [new(Orange, Capitals("MDF", 86, 131, 1457.4))],
        ["n"] = [SmallLetter("n", 178, 190, 1457.4, 13)],
        ["Σx"] = [new(Green, Sum(299, 1441), Formula("x", 316, 331, 1457.3))],
        ["M-CLR"] = [new(Orange, Capitals("M-CLR", 361, 427, 1457.4))],
        ["Σx²"] = [new(Green, Sum(438, 1441), Formula("x", 454.5, 469.5, 1457.3), Text("2", Italic, new Rect(469.3, 1439, 8.7, 11.4)))],
        ["▶DEC"] = Field("DEC", new Point(513, 1448), 26, 76),
        ["ANS"] = [Letter("ANS", 649, 691, 1466.8)],
        ["NEG"] =
        [
            new(White, Capitals("NEG(−)", 387, 451, 1570.4)), Brackets(373, 465, 1544, 1563, 10.5),
        ],
        ["ENT"] = [new(White, Capitals("ENT", 594, 632, 1559.4)), Brackets(580, 647, 1533, 1552, 10.5)],
    };

    /// <summary>All labels; those of the keys in the order of <see cref="KeyPlace.All"/>.</summary>
    public static IReadOnlyList<Label> All { get; } =
    [
        .. Names,
        .. KeyPlace.All.SelectMany(place => new[] { place.Second, place.Alpha, place.Below })
            .Where(text => text.Length > 0).SelectMany(text => ByText[text]),
    ];

    private static LabelPart Capitals(string text, double left, double right, double baseline) =>
        Text(text, Semibold, left, right, baseline, CapitalHeight);

    private static LabelPart Formula(string text, double left, double right, double baseline, double height = FormulaHeight) =>
        Text(text, Italic, left, right, baseline, height, 'x') with { Stroke = FormulaStroke };

    private static Label Letter(string text, double left, double right, double baseline) =>
        new(Green, Capitals(text, left, right, baseline));

    private static Label SmallLetter(string text, double left, double right, double baseline, double height) =>
        new(Green, Text(text, Semibold, left, right, baseline, height, 'x'));

    /// <summary>A function with a small, raised −1.</summary>
    private static Label Inverse(string function, double left, double right) =>
        new(Orange, Capitals(function, left, right - 11.8, 835), Text("-1", Semibold, right - 10, right, 827.7, 11, '1'));

    /// <summary>nCr and nPr: the capital in the middle is larger and bolder.</summary>
    private static Label Combination(string letter, double left) => new(
        Orange, Formula("n", left, left + 14.5, 1230),
        Text(letter, Italic, new Rect(left + 17, 1212, 17, 18)) with { Stroke = 1 }, Formula("r", left + 36.5, left + 48, 1230));

    private static LabelPart Prime(double left) => Text("′", Italic, new Rect(left, 1113, 6, 6));

    /// <summary>The sum sign is not higher than a capital.</summary>
    private static LabelPart Sum(double left, double top = 1327.2) => Text("Σ", Italic, new Rect(left, top, 17, 16.4));

    /// <summary>An orange field with an arrow and wide letters; their edges count from its left edge.</summary>
    private static Label[] Field(string text, Point corner, double left, double right) =>
    [
        new(FieldBrush, new LabelPart(new RectangleGeometry(new Rect(corner, new Size(82, 21)), 4, 4))),
        new(
            FieldLetterBrush, Arrow(corner.X + left - 20.5, corner.X + left - 4, corner.Y + 10.5, 10, 3.2),
            Text(text, Semibold, corner.X + left, corner.X + right, corner.Y + 17, 12.6) with { Stroke = 0.6 }),
    ];

    /// <summary>Two brackets that lead from the lower edge of a key to its second name.</summary>
    private static Label Brackets(double left, double right, double top, double bottom, double length) => new(
        White, Line(2, new(left, top), new(left, bottom), new(left + length, bottom)),
        Line(2, new(right, top), new(right, bottom), new(right - length, bottom)));
}
