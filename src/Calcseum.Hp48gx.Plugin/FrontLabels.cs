using Avalonia;
using Avalonia.Media;
using static Calcseum.Hp48gx.Plugin.LabelPart;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>The labels of the front and beside the keys (hp48gx-look.md, Front and Beside the keys).</summary>
internal static class FrontLabels
{
    private const double CapitalHeight = 18;
    private const double LetterHeight = 17.5;

    /// <summary>Tinos has only an italic here; the Greek letters of the original stand upright.</summary>
    private const double Upright = -0.29;

    private static readonly LetterStyle Bold = new(Paint.Sans, Stroke: 1.5, Spacing: 0.02);
    private static readonly LetterStyle Bracket = new(Paint.Sans, Stroke: 1.1);
    private static readonly LetterStyle Formula = new(Paint.Serif, Stroke: 1.2);
    private static readonly LetterStyle Greek = new(Paint.Serif, Stroke: 1.2, Slant: Upright);

    private static readonly IBrush Silver = Paint.Solid("#E6EAEB");
    private static readonly IBrush Cream = Paint.Solid("#E2D7CB");
    private static readonly IBrush White = Paint.Solid("#D8CEC2");
    private static readonly IBrush Purple = Paint.Solid("#C0B3DD");
    private static readonly IBrush Turquoise = Paint.Solid("#8FD5D7");

    /// <summary>"Calcseum" stands in place of the logo and of the name of the manufacturer.</summary>
    private static readonly Label[] Names =
    [
        new(Silver, Text("Calcseum", new(Paint.Sans, Stroke: 1), new Rect(87, 66, 192, 31))),
        new(Silver, Text("48GX", new(Paint.Sans, Stroke: 1.9, Spacing: 0.04, Slant: 0.22), new Rect(301, 69.5, 79, 28))),
        new(Cream, Text("128K RAM", new(Paint.Sans, Stroke: 1.3, Spacing: 0.04, Slant: 0.22), new Rect(635, 124, 98, 17.5))),
    ];

    private static readonly Label[] WhiteLabels =
    [
        Letter("A", 165.5, 177.5, 749.5), Letter("B", 283.5, 294, 749.5), Letter("C", 401.5, 412, 749.5),
        Letter("D", 519, 530, 749.5), Letter("E", 636, 645, 749.5), Letter("F", 752.5, 762, 749.5),
        Letter("G", 164.5, 175.5, 874.5), Letter("H", 283, 294, 874.5), Letter("I", 402, 405, 874.5),
        Letter("J", 517.5, 526, 874.5), Letter("K", 634, 644.5, 874.5), Letter("L", 750.5, 760, 874.5),
        Letter("M", 164, 179, 989.5), Letter("N", 283, 294, 989.5), Letter("O", 400.5, 412, 989.5),
        Letter("P", 518, 528.5, 989.5), Letter("Q", 634, 646, 989.5), Letter("R", 750.5, 762, 989.5),
        Letter("S", 165, 175.5, 1104.5), Letter("T", 282.5, 293, 1104.5), Letter("U", 400.5, 411.5, 1104.5),
        Letter("V", 518, 529, 1104.5), Letter("W", 634.5, 652, 1104.5), Letter("X", 751.5, 762.5, 1104.5),
        Letter("Y", 401, 412, 1220.5), Letter("Z", 518, 528, 1220.5),
        new(White, Text("CANCEL", Bold, 78, 155, 1701.5, 18.5)),
    ];

    /// <summary>For the left shift key.</summary>
    private static readonly Label PurpleLabels = new(
        Purple,
        [
            Word("RAD", 59.5, 98.5, 796.5), Word("PREV", 646.5, 696, 796.5),
            Word("UP", 70.5, 94.5, 912), Word("DEF", 192.5, 229, 912),
            Arrow(289.5, 296, 303.5, 903.3, 14, 5), Word("NUM", 305, 347.5, 912),
            Word("PICTURE", 428, 512, 912), Word("VIEW", 563.5, 610.5, 912), Word("SWAP", 676.5, 730.5, 912),
            Word("ASIN", 80, 124.5, 1026.5), Word("ACOS", 196, 248, 1026.5), Word("ATAN", 313.5, 362.5, 1026.5),
            Text("x", Formula, new Rect(426.5, 1010, 18.5, 16.5)), Text("2", Bold, new Rect(446, 998, 8.5, 11.8)),
            Word("10", 542, 565, 1026.5, 16.5), Text("x", Formula, new Rect(566, 998, 14.5, 12)),
            Text("e", Formula, new Rect(674, 1010.5, 15, 16.5)), Text("x", Formula, new Rect(687.5, 998, 14.5, 12)),
            Word("EQUATION", 82, 181.5, 1142), Word("EDIT", 304.5, 347, 1142), Word("PURG", 418.5, 472, 1142),
            Word("CLEAR", 555, 620, 1142), Word("DROP", 678.5, 730, 1142),
            Word("USER", 61, 110, 1257.5), Sign("(", 654, 661.5, 1235, 1258), Sign(")", 689.5, 697.5, 1235, 1258),
            Sign("[", 651.5, 660.5, 1349, 1373.5), Sign("]", 674, 683, 1349, 1373.5),
            Angle(649.5, 637.5), Angle(662, 650), Angle(671.5, 683.5), Angle(684, 696),
            Word("CONT", 66.5, 121, 1603), Bar(232.5, 249.5, 1590, 1593.7), Bar(232.5, 249.5, 1597.3, 1601),
            Sign(",", 375.5, 382, 1591.5, 1603.5), Curve("M 519.2,1588.8 C 519.8,1587.2 521,1586.8 523,1586.8 H 532 C 534,1586.8 535.4,1586.8 536.1,1586.5", 3),
            Bar(522.5, 526.3, 1587, 1602), Bar(529.3, 533, 1587, 1602),
            Sign("{", 646.5, 657.5, 1579, 1603), Sign("}", 679, 690.5, 1579, 1603),
        ]);

    /// <summary>For the right shift key.</summary>
    private static readonly Label TurquoiseLabels = new(
        Turquoise,
        [
            Word("POLAR", 110, 174, 796.5), Word("CHARS", 201.5, 267.5, 796.5), Word("MODES", 317, 387, 796.5),
            Word("MEMORY", 426.5, 513, 796.5), Word("STACK", 556, 617, 796.5), Word("MENU", 707, 760, 796.5),
            Word("HOME", 107, 163.5, 912), Word("RCL", 239.5, 277.5, 912), Word("UNDO", 358, 413.5, 912),
            Text("∂", Greek, new Rect(143, 1007, 10.5, 19.5)),
            Curve("M 271.8,1009.8 C 270.8,1006.3 267.3,1006.8 266.8,1011 L 265.7,1021 C 265.1,1025.8 261.8,1026.2 260.7,1022.8", 2.6),
            Text("Σ", Greek, new Rect(374.5, 1008.5, 16.5, 18)),
            Text("x", Formula, new Rect(468, 998, 15, 12)), Root(new Rect(477, 1005.5, 35, 19.5), foot: 9, thickness: 2.3, hook: 5),
            Text("y", Formula, new Rect(488.5, 1011.5, 17, 17)),
            Word("LOG", 591.5, 628.5, 1026.5), Word("LN", 712, 735, 1026.5),
            Word("MATRIX", 197.5, 271, 1142), Word("CMD", 356.5, 400.5, 1142), Word("ARG", 480.5, 520.5, 1142),
            Word("ENTRY", 122, 185.5, 1257.5), Word("SOLVE", 232.5, 293, 1257.5), Word("PLOT", 381.5, 431, 1257.5),
            Word("SYMBOLIC", 497, 599, 1257.5), Sign("#", 712, 728.5, 1237.5, 1258.5),
            Word("TIME", 239, 286, 1373), Word("STAT", 381.5, 430, 1373), Word("UNITS", 520, 576.5, 1373),
            Bar(702.5, 728.5, 1369.5, 1373.5),
            Word("I/O", 248.5, 277.5, 1488), Word("LIBRARY", 365, 447, 1488), Word("EQ", 515.5, 540, 1488), Word("LIB", 552, 581, 1488),
            Bar(709, 713.2, 1468.5, 1479), Bar(715.6, 720, 1468.5, 1479),
            Bar(730, 734.3, 1468.5, 1479), Bar(736.3, 740.5, 1468.5, 1479),
            Word("OFF", 131.5, 168, 1603), Arrow(264, 288, 308, 1595.5, 16, 3.2),
            Arrow(446.4, 424, 404.5, 1595, 16, 4), Bar(444.3, 448, 1584.5, 1597),
            Bar(556, 583, 1599.8, 1603), Line(3.2, new(558, 1601.4), new(577, 1583.8)),
            Curve("M 570.5,1590.5 C 576,1592 578.8,1596 578.8,1601", 3),
            Bar(705, 709.5, 1588, 1592.3), Bar(705, 709.5, 1596.2, 1600.5),
            Bar(728, 732.5, 1588, 1592.3), Bar(728, 732.5, 1596.2, 1600.5),
        ]);

    public static IReadOnlyList<Label> All { get; } = [.. Names, .. WhiteLabels, PurpleLabels, TurquoiseLabels];

    private static Label Letter(string text, double left, double right, double baseline) =>
        new(White, Text(text, Bold, left, right, baseline, LetterHeight));

    private static LabelPart Word(string text, double left, double right, double baseline, double height = CapitalHeight) =>
        Text(text, Bold, left, right, baseline, height);

    private static LabelPart Sign(string text, double left, double right, double top, double bottom) =>
        Text(text, Bracket, new Rect(new Point(left, top), new Point(right, bottom)));

    private static LabelPart Curve(string path, double thickness) =>
        new(Geometry.Parse(path), thickness, IsFilled: false, HasRoundEnds: true);

    /// <summary>One half of « or »: it opens on the side of <paramref name="open"/>.</summary>
    private static LabelPart Angle(double open, double tip)
    {
        var side = Math.Sign(tip - open);
        return Polygon(
            new(open, 1473), new(tip, 1478), new(tip, 1481), new(open, 1486), new(open, 1482.3), new(tip - (side * 4.5), 1479.5),
            new(open, 1476.7));
    }
}
