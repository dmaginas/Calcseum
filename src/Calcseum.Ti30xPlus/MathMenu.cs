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

/// <summary>The menu of 2nd [base n] with its three tabs (section Number bases, p. 52, 53).</summary>
internal static class BaseMenu
{
    public static readonly ImmutableArray<MathTab> Tabs =
    [
        new("CONVR", [Sign(Symbol.ConvertToHex), Sign(Symbol.ConvertToBinary), Sign(Symbol.ConvertToDecimal), Sign(Symbol.ConvertToOctal)]),
        new("TYPE", [new("h", Symbol.HexSign), new("b", Symbol.BinarySign), new("d", Symbol.DecimalSign), new("o", Symbol.OctalSign)]),
        new("LOGIC",
        [
            Sign(Symbol.And), Sign(Symbol.Or), Sign(Symbol.Xor), Sign(Symbol.Xnor),
            new(Symbol.Not, Symbol.Not), new(Symbol.TwosComplement, Symbol.TwosComplement), Sign(Symbol.Nand),
        ]),
    ];

    /// <summary>The tabs as the screen shows them.</summary>
    public static readonly ImmutableArray<MenuTab> Titles =
        [.. Tabs.Select(tab => new MenuTab(tab.Title, [.. tab.Items.Select(item => item.Label)]))];

    /// <summary>On an empty line, ans stands before it (Own choices of story 24: Menu); the menu leaves out the blanks of an operator.</summary>
    private static MathItem Sign(string symbol) => new(symbol.Trim(), symbol, FollowsAnswer: true);
}

/// <summary>The menu of 2nd [complex] with its eight items (section Complex numbers, p. 60).</summary>
internal static class ComplexMenu
{
    public static readonly ImmutableArray<MathItem> Items =
    [
        new("∠", Symbol.Angle),
        new("polar angle", Symbol.AngleOf),
        new("magnitude", Symbol.Absolute, CreateTemplate: () => new AbsoluteTemplate(new Row())),

        // On an empty line, ans stands before them (Own choices of story 5: Menu).
        new(Symbol.ConvertToPolar, Symbol.ConvertToPolar, FollowsAnswer: true),
        new(Symbol.ConvertToRectangular, Symbol.ConvertToRectangular, FollowsAnswer: true),
        new("conjugate", Symbol.ConjugateOf),
        new("real", Symbol.RealOf),
        new("imaginary", Symbol.ImaginaryOf),
    ];

    public static readonly ImmutableArray<string> Labels = [.. Items.Select(item => item.Label)];
}
