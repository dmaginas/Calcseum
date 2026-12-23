namespace Calcseum.SharpEl531th;

/// <summary>A key that changes the meaning of the next one.</summary>
internal enum KeyPrefix
{
    None,
    SecondFunction,
    Hyperbolic,
    ArcHyperbolic,
    Alpha,
    Store,
    Recall,
}

/// <summary>What the calculator works with: it decides what many keys mean. At most one of the two is not null.</summary>
/// <param name="Base">Null with decimal numbers.</param>
/// <param name="Statistics">Null in the normal mode.</param>
internal readonly record struct CalculatorMode(NumberBase? Base, StatisticsMode? Statistics);

/// <summary>The labels of the keys: what a key enters into the equation, alone or after a prefix.</summary>
internal static class KeyMeaning
{
    /// <summary>The other keys have no second label, so 2ndF changes nothing.</summary>
    public static bool HasSecondFunction(El531thKey key) => key is not (
        El531thKey.Digit2 or El531thKey.Digit3 or El531thKey.DecimalPoint or El531thKey.SquareRoot or El531thKey.Recall
        or El531thKey.Home or El531thKey.SetUp or El531thKey.AngularUnit or El531thKey.Reset or El531thKey.SecondFunction
        or El531thKey.Left or El531thKey.Right or El531thKey.Down);

    /// <summary>
    /// False if a key has no effect in this mode while an equation is shown (el531th-behaviour.md, Own choices for story 6
    /// and story 4).
    /// </summary>
    public static bool HasMeaning(CalculatorMode mode, KeyPrefix prefix, El531thKey key)
    {
        if (mode.Base is not { } numberBase)
        {
            return HasMeaning(mode.Statistics, prefix, key);
        }

        if (prefix is KeyPrefix.Alpha or KeyPrefix.Store or KeyPrefix.Recall && FindMemory(mode, prefix, key) is not null)
        {
            return true;
        }

        if (prefix == KeyPrefix.SecondFunction && HasSecondFunction(key))
        {
            return FindBaseConversion(key) is not null || key is El531thKey.OnClear or El531thKey.Mode
                or El531thKey.ChangeSign or El531thKey.Delete or El531thKey.Up or El531thKey.MemoryAdd;
        }

        return key switch
        {
            <= El531thKey.Digit9 or (>= El531thKey.Power and <= El531thKey.NaturalLogarithm) =>
                FindDigit(numberBase, key) is not null,
            El531thKey.DecimalPoint or El531thKey.Exponent or El531thKey.Fraction or El531thKey.Sexagesimal
                or El531thKey.AngularUnit => false,
            _ => true,
        };
    }

    /// <summary>In the normal mode, x' and y' are the only keys without a meaning. In the statistics, those for bases have none.</summary>
    private static bool HasMeaning(StatisticsMode? statistics, KeyPrefix prefix, El531thKey key) => prefix switch
    {
        KeyPrefix.SecondFunction when FindEstimate(key) is not null =>
            statistics is not (null or StatisticsMode.SingleVariable),
        KeyPrefix.SecondFunction when statistics is not null => FindBaseConversion(key) is null,
        KeyPrefix.Alpha or KeyPrefix.Recall when statistics is { } mode && FindStatisticsLabel(key) is { } value =>
            Statistics.Has(mode, value),
        _ => true,
    };

    /// <summary>The digit of a key; null for all other keys and for a digit that the base does not have.</summary>
    /// <param name="numberBase">Null with decimal numbers.</param>
    public static int? FindDigit(NumberBase? numberBase, El531thKey key)
    {
        int? digit = key switch
        {
            <= El531thKey.Digit9 => (int)key,
            El531thKey.Power => 10,
            El531thKey.SquareRoot => 11,
            El531thKey.Square => 12,
            El531thKey.Cube => 13,
            El531thKey.Logarithm => 14,
            El531thKey.NaturalLogarithm => 15,
            _ => null,
        };
        return digit < (numberBase?.Radix ?? 10) ? digit : null;
    }

    /// <summary>The conversion of a key after 2ndF; null for all other keys.</summary>
    public static Ending? FindBaseConversion(El531thKey key) => key switch
    {
        El531thKey.Divide => new(EndingKind.ConvertBase, Base: NumberBase.Binary),
        El531thKey.Add => new(EndingKind.ConvertBase, Base: NumberBase.Pental),
        El531thKey.Subtract => new(EndingKind.ConvertBase, Base: NumberBase.Octal),
        El531thKey.Multiply => new(EndingKind.ConvertBase, Base: NumberBase.Hexadecimal),
        El531thKey.Equals => new(EndingKind.ConvertBase),
        _ => null,
    };

    /// <summary>x' or y' after 2ndF; null for all other keys.</summary>
    public static Ending? FindEstimate(El531thKey key) => key switch
    {
        El531thKey.OpenParenthesis => new(EndingKind.EstimateX),
        El531thKey.CloseParenthesis => new(EndingKind.EstimateY),
        _ => null,
    };

    /// <summary>
    /// The operation, parenthesis, or function of a key that <see cref="HasMeaning"/>; null for all other keys.
    /// </summary>
    public static SymbolKind? FindSymbol(CalculatorMode mode, KeyPrefix prefix, El531thKey key) => (prefix, key) switch
    {
        (KeyPrefix.None, El531thKey.Store) when mode.Statistics is not null => SymbolKind.Comma, // (x,y)
        (KeyPrefix.None, _) when mode.Base is not null && FindDigit(mode.Base, key) is not null => null,
        (KeyPrefix.None, El531thKey.Hyperbolic) when mode.Base is not null => SymbolKind.Not,
        (KeyPrefix.None, El531thKey.Sine) when mode.Base is not null => SymbolKind.And,
        (KeyPrefix.None, El531thKey.Cosine) when mode.Base is not null => SymbolKind.Or,
        (KeyPrefix.None, El531thKey.Tangent) when mode.Base is not null => SymbolKind.Xor,
        (KeyPrefix.None, El531thKey.Pi) when mode.Base is not null => SymbolKind.Xnor,
        _ => FindDecimalSymbol(prefix, key),
    };

    private static SymbolKind? FindDecimalSymbol(KeyPrefix prefix, El531thKey key) => (prefix, key) switch
    {
        (KeyPrefix.None, El531thKey.Add) => SymbolKind.Add,
        (KeyPrefix.None, El531thKey.Subtract) => SymbolKind.Subtract,
        (KeyPrefix.None, El531thKey.Multiply) => SymbolKind.Multiply,
        (KeyPrefix.None, El531thKey.Divide) => SymbolKind.Divide,
        (KeyPrefix.None, El531thKey.OpenParenthesis) => SymbolKind.Open,
        (KeyPrefix.None, El531thKey.CloseParenthesis) => SymbolKind.Close,
        (KeyPrefix.None, El531thKey.Pi) => SymbolKind.Pi,
        (KeyPrefix.None, El531thKey.Sine) => SymbolKind.Sine,
        (KeyPrefix.None, El531thKey.Cosine) => SymbolKind.Cosine,
        (KeyPrefix.None, El531thKey.Tangent) => SymbolKind.Tangent,
        (KeyPrefix.None, El531thKey.Power) => SymbolKind.Power,
        (KeyPrefix.None, El531thKey.SquareRoot) => SymbolKind.SquareRoot,
        (KeyPrefix.None, El531thKey.Square) => SymbolKind.Square,
        (KeyPrefix.None, El531thKey.Cube) => SymbolKind.Cube,
        (KeyPrefix.None, El531thKey.Logarithm) => SymbolKind.CommonLogarithm,
        (KeyPrefix.None, El531thKey.NaturalLogarithm) => SymbolKind.NaturalLogarithm,
        (KeyPrefix.SecondFunction, El531thKey.Sine) => SymbolKind.ArcSine,
        (KeyPrefix.SecondFunction, El531thKey.Cosine) => SymbolKind.ArcCosine,
        (KeyPrefix.SecondFunction, El531thKey.Tangent) => SymbolKind.ArcTangent,
        (KeyPrefix.SecondFunction, El531thKey.Power) => SymbolKind.Root,
        (KeyPrefix.SecondFunction, El531thKey.Square) => SymbolKind.Reciprocal,
        (KeyPrefix.SecondFunction, El531thKey.Cube) => SymbolKind.CubeRoot,
        (KeyPrefix.SecondFunction, El531thKey.Logarithm) => SymbolKind.PowerOfTen,
        (KeyPrefix.SecondFunction, El531thKey.NaturalLogarithm) => SymbolKind.Exponential,
        (KeyPrefix.SecondFunction, El531thKey.Digit4) => SymbolKind.Factorial,
        (KeyPrefix.SecondFunction, El531thKey.Digit5) => SymbolKind.Combinations,
        (KeyPrefix.SecondFunction, El531thKey.Digit6) => SymbolKind.Permutations,
        (KeyPrefix.SecondFunction, El531thKey.Store) => SymbolKind.Comma,
        (KeyPrefix.Hyperbolic, El531thKey.Sine) => SymbolKind.HyperbolicSine,
        (KeyPrefix.Hyperbolic, El531thKey.Cosine) => SymbolKind.HyperbolicCosine,
        (KeyPrefix.Hyperbolic, El531thKey.Tangent) => SymbolKind.HyperbolicTangent,
        (KeyPrefix.ArcHyperbolic, El531thKey.Sine) => SymbolKind.ArcHyperbolicSine,
        (KeyPrefix.ArcHyperbolic, El531thKey.Cosine) => SymbolKind.ArcHyperbolicCosine,
        (KeyPrefix.ArcHyperbolic, El531thKey.Tangent) => SymbolKind.ArcHyperbolicTangent,
        _ => null,
    };

    /// <summary>
    /// The memory of a key after ALPHA, RCL, or STO. Nothing can be stored in ANS, and the statistics have only this one.
    /// </summary>
    public static Memory? FindMemory(CalculatorMode mode, KeyPrefix prefix, El531thKey key) => key switch
    {
        El531thKey.Equals when prefix is KeyPrefix.Alpha or KeyPrefix.Recall => Memory.Answer,
        _ when mode.Statistics is not null => null,
        El531thKey.Power => Memory.A,
        El531thKey.SquareRoot => Memory.B,
        El531thKey.Square => Memory.C,
        El531thKey.Cube => Memory.D,
        El531thKey.Logarithm => Memory.E,
        El531thKey.NaturalLogarithm => Memory.F,
        El531thKey.Recall => Memory.X,
        El531thKey.Store => Memory.Y,
        El531thKey.MemoryAdd => Memory.M,
        _ => null,
    };

    /// <summary>What ALPHA or RCL enters or shows: a memory or a value of the statistics; null for all other keys.</summary>
    public static Symbol? FindStoredValue(CalculatorMode mode, KeyPrefix prefix, El531thKey key) =>
        FindMemory(mode, prefix, key) is { } memory ? new Symbol(SymbolKind.Memory, Memory: memory)
        : mode.Statistics is not null && FindStatisticsLabel(key) is { } value
            ? new Symbol(SymbolKind.Statistics, Statistic: value)
        : null;

    /// <summary>The label for the statistics, also where the mode does not have this value.</summary>
    private static StatisticsValue? FindStatisticsLabel(El531thKey key) => key switch
    {
        El531thKey.Digit0 => StatisticsValue.Count,
        El531thKey.Digit1 => StatisticsValue.SumXY,
        El531thKey.Digit2 => StatisticsValue.SumY,
        El531thKey.Digit3 => StatisticsValue.SumYSquared,
        El531thKey.Digit4 => StatisticsValue.MeanX,
        El531thKey.Digit5 => StatisticsValue.SampleDeviationX,
        El531thKey.Digit6 => StatisticsValue.PopulationDeviationX,
        El531thKey.Digit7 => StatisticsValue.MeanY,
        El531thKey.Digit8 => StatisticsValue.SampleDeviationY,
        El531thKey.Digit9 => StatisticsValue.PopulationDeviationY,
        El531thKey.DecimalPoint => StatisticsValue.SumX,
        El531thKey.ChangeSign => StatisticsValue.SumXSquared,
        El531thKey.OpenParenthesis => StatisticsValue.CoefficientA,
        El531thKey.CloseParenthesis => StatisticsValue.CoefficientB,
        El531thKey.Multiply => StatisticsValue.CoefficientC,
        El531thKey.Divide => StatisticsValue.Correlation,
        _ => null,
    };

    /// <summary>
    /// True if ALPHA before this key has no effect: it chooses a statistics value in the normal mode, or a logical
    /// operation with decimal numbers. In a base, these operations need no ALPHA, and it changes nothing.
    /// </summary>
    public static bool HasUnusedAlphaLabel(CalculatorMode mode, El531thKey key) => FindStatisticsLabel(key) is not null
        || (mode.Base is null && key is El531thKey.Hyperbolic or El531thKey.Sine or El531thKey.Cosine
            or El531thKey.Tangent or El531thKey.Pi);
}
