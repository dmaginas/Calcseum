using Avalonia;
using Avalonia.Media;
using static Calcseum.Ti30xPlus.Plugin.LabelPart;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>The labels of the front and above the keys (ti30x-look.md, Front and Above the keys).</summary>
internal static class FrontLabels
{
    private const double CapitalHeight = 15;
    private const double SignStroke = 2.8;
    private const double SmallStroke = 1.8;

    private static readonly IBrush White = Paint.Solid("#FFFFFF");
    private static readonly IBrush Blue = Paint.Solid("#91BBDC");

    /// <summary>"Calcseum" stands in place of the logo and the name of the manufacturer.</summary>
    private static readonly Label[] Names =
    [
        new(
            White, Text("TI-30X", Bold, new Rect(243, 251, 193, 47.5)), Text("Plus", Light, new Rect(455.5, 249.5, 99, 49)) with { Stroke = 1.2 },
            Text("MathPrint", Regular, new Rect(329, 317, 145, 26)), Text("Calcseum", Semibold, new Rect(337, 1628, 126, 22))),
    ];

    /// <summary>The words: their width, measured in photo F, and their baseline. They stand centred above their keys.</summary>
    private static readonly Dictionary<string, (double Width, double Baseline)> Words = new()
    {
        ["quit"] = (41, 680), ["insert"] = (57, 680),
        ["stat-reg/distr"] = (132, 782),
        ["random"] = (78, 880.5), ["expr-eval"] = (93, 880.5),
        ["complex"] = (87, 980), ["%"] = (23, 980.5),
        ["constants"] = (98, 1082.5), ["op"] = (27, 1082.5), ["set op"] = (61, 1082.5),
        ["convert"] = (76, 1184), ["base n"] = (64, 1184),
        ["clear var"] = (85, 1284), ["D"] = (13.5, 1295), ["E"] = (11, 1295), ["F"] = (10.5, 1295),
        ["recall"] = (52, 1385), ["A"] = (15.5, 1405), ["B"] = (12.5, 1405), ["C"] = (13.5, 1405),
        ["off"] = (27, 1485), ["reset"] = (48, 1516), ["answer"] = (74, 1516),
    };

    private static readonly Dictionary<string, LabelPart[]> Signs = new()
    {
        ["ⁿ√"] =
        [
            Box(new Rect(130.5, 1066, 11, 11), 2.2),
            Line(SignStroke, new(135, 1078.5), new(140.5, 1085), new(149.5, 1071), new(168, 1071)),
        ],
        ["1/□"] =
        [
            Text("1", Semibold, new Rect(272.9, 1066, 4.5, 8.5)), Bar(269.5, 281, 1076, SmallStroke),
            Box(new Rect(270.2, 1077.5, 10, 9.5), 2),
        ],
        ["√"] = [Line(SignStroke, new(134.5, 1177.5), new(140.5, 1185.5), new(149.5, 1169.5), new(168, 1169.5))],
        ["U □/□"] =
        [
            Box(new Rect(258.5, 1167.5, 16, 19), 2.6), Box(new Rect(280, 1167, 10, 9), 2), Bar(279, 291, 1177.5, SmallStroke),
            Box(new Rect(280, 1179, 10, 9), 2),
        ],
        ["◂◐"] = [Pointer(634, 621, 1177.5, 13), .. Contrast(649, 1177.5)],
        ["◑▸"] = [.. Contrast(649, 1277), Pointer(667, 680, 1277, 13)],
        ["f◂▸d"] =
        [
            Text("f", Semibold, 623, 631, 1385, CapitalHeight), Pointer(646, 634, 1377, 12), Pointer(651, 663, 1377, 12),
            Text("d", Semibold, 668, 681.5, 1385, CapitalHeight),
        ],
        [","] = [Text(",", Semibold, new Rect(398.3, 1502, 6.5, 13.5))],
    };

    /// <summary>All labels; those of the keys in the order of <see cref="KeyPlace.All"/>.</summary>
    public static IReadOnlyList<Label> All { get; } =
        [.. Names, .. KeyPlace.All.Where(place => place.Second.Length > 0).Select(place => new Label(Blue, FindParts(place)))];

    private static LabelPart[] FindParts(KeyPlace place)
    {
        if (!Words.TryGetValue(place.Second, out var word))
        {
            return Signs[place.Second];
        }

        var left = place.Area.Center.X - (word.Width / 2);
        return [Text(place.Second, Semibold, left, left + word.Width, word.Baseline, CapitalHeight)];
    }

    /// <summary>The sign of the contrast: a circle whose right half is filled.</summary>
    private static LabelPart[] Contrast(double x, double y) =>
    [
        new(new EllipseGeometry(new Rect(x - 8.9, y - 8.9, 17.8, 17.8)), 2.2, IsFilled: false),
        new(Geometry.Parse(FormattableString.Invariant($"M {x},{y - 10} A 10,10 0 0 1 {x},{y + 10} Z"))),
    ];
}
