using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <param name="Text">The symbol that the item types.</param>
/// <param name="FollowsAnswer">On an empty line, the item puts <c>ans</c> before it (own choice).</param>
/// <param name="CreateTemplate">Creates the empty template that the item types in MATHPRINT in place of the symbol.</param>
internal sealed record MathItem(string Label, string Text, bool FollowsAnswer = false, Func<Template>? CreateTemplate = null);

internal sealed record MathTab(string Title, ImmutableArray<MathItem> Items);

/// <summary>
/// The menu of the key math with its four tabs (sections Angles and trigonometry and Menus MATH and NUM).
/// </summary>
internal static class MathMenu
{
    public static readonly ImmutableArray<MathTab> Tabs =
    [
        new("MATH",
        [
            Sign(Symbol.ConvertToMixed, Symbol.ConvertToMixed), Function(Symbol.LeastCommonMultiple), Function(Symbol.GreatestCommonDivisor),
            Sign(Symbol.ConvertToFactors, Symbol.ConvertToFactors),
            Function(Symbol.Sum, () => new SeriesTemplate(isProduct: false, new Row(), new Row(), new Row())),
            Function(Symbol.Product, () => new SeriesTemplate(isProduct: true, new Row(), new Row(), new Row())),
        ]),
        new("NUM",
        [
            Function(Symbol.Absolute, () => new AbsoluteTemplate(new Row())), Function(Symbol.Round), Function(Symbol.WholePart),
            Function(Symbol.FractionalPart), Function(Symbol.Floor), Function(Symbol.Minimum), Function(Symbol.Maximum), Function(Symbol.Modulo),
        ]),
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

    /// <summary>The tabs as the screen shows them.</summary>
    public static readonly ImmutableArray<MenuTab> Titles =
        [.. Tabs.Select(tab => new MenuTab(tab.Title, [.. tab.Items.Select(item => item.Label)]))];

    private static MathItem Sign(string label, string symbol) => new(label, symbol, FollowsAnswer: true);

    private static MathItem Function(string symbol, Func<Template>? createTemplate = null) =>
        new(symbol, symbol, CreateTemplate: createTemplate);
}
