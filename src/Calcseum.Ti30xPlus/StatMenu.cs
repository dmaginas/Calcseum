using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The menu of 2nd [stat-reg/distr] with its two tabs (section Statistics). The distributions come
/// with story 19; until then, the items of DISTR do nothing.
/// </summary>
internal static class StatMenu
{
    public const int StatisticsTab = 0;

    /// <summary>The items of STAT-REG, counted from 0.</summary>
    public const int Values = 0;
    public const int OneVariable = 1;
    public const int TwoVariables = 2;

    /// <summary>From here on, the items are those of <see cref="Regression.All"/>.</summary>
    public const int FirstRegression = 3;

    public static readonly ImmutableArray<MenuTab> Tabs =
    [
        new("STAT-REG", ["StatVars", "1-VAR STATS", "2-VAR STATS", .. Regression.All.Select(regression => regression.Label)]),
        new("DISTR", ["Normalpdf", "Normalcdf", "invNormal", "Binomialpdf", "Binomialcdf", "Poissonpdf", "Poissoncdf"]),
    ];
}
