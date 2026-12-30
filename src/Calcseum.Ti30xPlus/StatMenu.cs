using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The menu of 2nd [stat-reg/distr] with its two tabs (section Statistics). The regressions come with story 17 and the
/// distributions with story 19; until then, only the first three items of STAT-REG do something.
/// </summary>
internal static class StatMenu
{
    public const int StatisticsTab = 0;

    /// <summary>The items of STAT-REG, counted from 0.</summary>
    public const int Values = 0;
    public const int OneVariable = 1;
    public const int TwoVariables = 2;

    public static readonly ImmutableArray<MenuTab> Tabs =
    [
        new("STAT-REG",
        [
            "StatVars", "1-VAR STATS", "2-VAR STATS", "LinReg ax+b", "PropReg ax", "RecipReg a/x+b", "QuadraticReg", "CubicReg",
            "LnReg a+blnx", "PwrReg ax^b", "ExpReg ab^x", "expReg ae^(bx)",
        ]),
        new("DISTR", ["Normalpdf", "Normalcdf", "invNormal", "Binomialpdf", "Binomialcdf", "Poissonpdf", "Poissoncdf"]),
    ];
}
