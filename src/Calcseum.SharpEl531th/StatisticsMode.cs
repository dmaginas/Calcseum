namespace Calcseum.SharpEl531th;

/// <summary>The sub-modes of the statistics, in the order of their digits in the menu.</summary>
public enum StatisticsMode
{
    /// <summary>SD: only x.</summary>
    SingleVariable,

    /// <summary>LINE: y = a + bx</summary>
    Linear,

    /// <summary>QUAD: y = a + bx + cx²</summary>
    Quadratic,

    /// <summary>EXP: y = a·e^(bx)</summary>
    Exponential,

    /// <summary>LOG: y = a + b·ln x</summary>
    Logarithmic,

    /// <summary>PWR: y = a·x^b</summary>
    Power,

    /// <summary>INV: y = a + b/x</summary>
    Inverse,
}

/// <summary>What the statistics calculate from the data.</summary>
public enum StatisticsValue
{
    // Those of x and n come first: SD has only them.
    Count,
    MeanX,

    /// <summary>sx, with n − 1.</summary>
    SampleDeviationX,

    /// <summary>σx, with n.</summary>
    PopulationDeviationX,
    SumX,
    SumXSquared,

    MeanY,
    SampleDeviationY,
    PopulationDeviationY,
    SumY,
    SumYSquared,
    SumXY,

    /// <summary>r</summary>
    Correlation,

    /// <summary>a</summary>
    CoefficientA,

    /// <summary>b</summary>
    CoefficientB,

    /// <summary>c, only in QUAD.</summary>
    CoefficientC,
}

/// <summary>The part of a data set that an item holds.</summary>
public enum DataItemKind
{
    X,
    Y,

    /// <summary>N, the frequency.</summary>
    Frequency,
}

/// <summary>An item of the data, as the display shows it.</summary>
/// <param name="Set">The number of its data set, from 1.</param>
public readonly record struct DataItem(DataItemKind Kind, int Set, El531thNumber Value)
{
    /// <summary>The name in the upper line: X2, Y2, or N2.</summary>
    public string Name => $"{(Kind == DataItemKind.Frequency ? "N" : Kind.ToString())}{Set}";
}

/// <summary>Why data are rejected. The number is that of the error.</summary>
public enum DataError
{
    /// <summary>Too few or too many values.</summary>
    WrongCount = 1,

    /// <summary>The formula cannot convert the value, or the frequency is not a whole number from 1 on.</summary>
    Unsuitable = 2,

    /// <summary>More than 100 items.</summary>
    TooMany = 3,
}
