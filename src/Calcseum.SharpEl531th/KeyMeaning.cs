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

/// <summary>The labels of the keys: what a key enters into the equation, alone or after a prefix.</summary>
internal static class KeyMeaning
{
    /// <summary>The operation, parenthesis, or function of a key; null for all other keys.</summary>
    public static SymbolKind? FindSymbol(KeyPrefix prefix, El531thKey key) => (prefix, key) switch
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

    /// <summary>The memory of a key after ALPHA, RCL, or STO. Nothing can be stored in ANS.</summary>
    public static Memory? FindMemory(KeyPrefix prefix, El531thKey key) => key switch
    {
        El531thKey.Power => Memory.A,
        El531thKey.SquareRoot => Memory.B,
        El531thKey.Square => Memory.C,
        El531thKey.Cube => Memory.D,
        El531thKey.Logarithm => Memory.E,
        El531thKey.NaturalLogarithm => Memory.F,
        El531thKey.Recall => Memory.X,
        El531thKey.Store => Memory.Y,
        El531thKey.MemoryAdd => Memory.M,
        El531thKey.Equals when prefix is KeyPrefix.Alpha or KeyPrefix.Recall => Memory.Answer,
        _ => null,
    };

    /// <summary>True if ALPHA chooses a statistics value or a logical operation. They come in later stories.</summary>
    public static bool HasUnusedAlphaLabel(El531thKey key) => key is <= El531thKey.Digit9 or El531thKey.DecimalPoint
        or El531thKey.ChangeSign or El531thKey.Multiply or El531thKey.Divide or El531thKey.OpenParenthesis
        or El531thKey.CloseParenthesis or El531thKey.Hyperbolic or El531thKey.Sine or El531thKey.Cosine
        or El531thKey.Tangent or El531thKey.Pi;
}
