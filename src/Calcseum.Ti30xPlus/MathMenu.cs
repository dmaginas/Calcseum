using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <param name="Text">The symbol that the item types; null for an item whose story is not built yet.</param>
/// <param name="FollowsAnswer">On an empty line, the item puts <c>ans</c> before it (own choice).</param>
internal sealed record MathItem(string Label, string? Text = null, bool FollowsAnswer = false);

internal sealed record MathTab(string Title, ImmutableArray<MathItem> Items);

/// <summary>
/// The menu of the key math with its four tabs (section Angles and trigonometry). The items of MATH and NUM come with
/// story 14; until then they are shown and do nothing.
/// </summary>
internal static class MathMenu
{
    public static readonly ImmutableArray<MathTab> Tabs =
    [
        NotBuilt("MATH", "▸n/d◂▸Un/d", "lcm(", "gcd(", "▸Pfactor", "sum(", "prod("),
        NotBuilt("NUM", "abs(", "round(", "iPart(", "fPart(", "int(", "min(", "max(", "mod("),
        new("DMS",
        [
            Sign("°", Symbol.Degree), Sign("′", Symbol.Minute), Sign("″", Symbol.Second),
            Sign("r", Symbol.Radian), Sign("g", Symbol.Gradian), Sign("▸DMS", Symbol.ConvertToDms),
        ]),
        new("R◂▸P",
        [
            Function(Symbol.PolarToX), Function(Symbol.PolarToY), Function(Symbol.RectangularToR), Function(Symbol.RectangularToTheta),
        ]),
    ];

    private static MathItem Sign(string label, string symbol) => new(label, symbol, FollowsAnswer: true);

    private static MathItem Function(string symbol) => new(symbol, symbol);

    private static MathTab NotBuilt(string title, params string[] labels) =>
        new(title, [.. labels.Select(label => new MathItem(label))]);
}
