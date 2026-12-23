namespace Calcseum.SharpEl531th;

internal enum SymbolKind
{
    Digit,
    Point,
    Exponent,

    /// <summary>The minus sign from +/−; the operation − is another symbol.</summary>
    Sign,

    /// <summary>The ° behind degrees, minutes, and seconds.</summary>
    Sexagesimal,

    /// <summary>The <c>r</c> between the parts of a fraction.</summary>
    Fraction,
    Add,
    Subtract,
    Multiply,
    Divide,
    Open,
    Close,

    /// <summary>Between two coordinates.</summary>
    Comma,
    Pi,

    /// <summary>One of the memories, also ANS.</summary>
    Memory,

    /// <summary>The number of a constant calculation.</summary>
    Constant,

    // Functions between two values.
    Power,

    /// <summary>ˣ√</summary>
    Root,
    Permutations,
    Combinations,

    // Logical operations, only in a number base.
    And,
    Or,
    Xor,
    Xnor,

    // Functions after their argument.
    Factorial,
    Square,
    Cube,
    Reciprocal,

    // Functions before their argument, from here to the end.
    SquareRoot,
    CubeRoot,
    CommonLogarithm,
    NaturalLogarithm,
    PowerOfTen,
    Exponential,
    Sine,
    Cosine,
    Tangent,
    ArcSine,
    ArcCosine,
    ArcTangent,
    HyperbolicSine,
    HyperbolicCosine,
    HyperbolicTangent,
    ArcHyperbolicSine,
    ArcHyperbolicCosine,
    ArcHyperbolicTangent,

    /// <summary>NOT, only in a number base.</summary>
    Not,

    /// <summary>NEG, only in a number base; with decimal numbers, <see cref="Sign"/> stands for the key.</summary>
    Negate,
}

/// <summary>What the cursor steps over in the equation.</summary>
/// <param name="Digit">Only for a digit; from 10 to 15 for A to F.</param>
/// <param name="Memory">Only for a memory.</param>
/// <param name="Value">Only for K: it carries its number, so that a recalled equation gives the same answer.</param>
internal readonly record struct Symbol(SymbolKind Kind, int Digit = 0, Memory Memory = default, El531thValue Value = default)
{
    /// <summary>+ − × ÷, which a constant can repeat.</summary>
    public bool IsArithmeticOperation =>
        Kind is SymbolKind.Add or SymbolKind.Subtract or SymbolKind.Multiply or SymbolKind.Divide;

    /// <summary>Of two operations in a row, the later one replaces the earlier one.</summary>
    public bool IsOperation => IsArithmeticOperation
        || Kind is SymbolKind.And or SymbolKind.Or or SymbolKind.Xor or SymbolKind.Xnor;

    /// <summary>A fraction is made of several numbers.</summary>
    public bool IsPartOfNumber =>
        Kind is SymbolKind.Digit or SymbolKind.Point or SymbolKind.Exponent or SymbolKind.Sign or SymbolKind.Sexagesimal;

    public bool IsFunctionAfterArgument =>
        Kind is SymbolKind.Factorial or SymbolKind.Square or SymbolKind.Cube or SymbolKind.Reciprocal;

    public bool IsFunctionBeforeArgument => Kind >= SymbolKind.SquareRoot;

    /// <summary>With an empty display, these symbols continue with the last result.</summary>
    public bool NeedsValueBefore => IsOperation || IsFunctionAfterArgument
        || Kind is SymbolKind.Power or SymbolKind.Root or SymbolKind.Permutations or SymbolKind.Combinations
            or SymbolKind.Comma;

    /// <summary>Its characters in the upper line. <c>⁻</c> stands for ⁻¹, which takes only one place.</summary>
    public string Text => Kind switch
    {
        SymbolKind.Digit => NumberBase.ToCharacter(Digit).ToString(),
        SymbolKind.Point => ".",
        SymbolKind.Exponent => "E",
        SymbolKind.Sign => "-",
        SymbolKind.Sexagesimal => "°",
        SymbolKind.Fraction => "r",
        SymbolKind.Add => "+",
        SymbolKind.Subtract => "−",
        SymbolKind.Multiply => "×",
        SymbolKind.Divide => "÷",
        SymbolKind.Open => "(",
        SymbolKind.Close => ")",
        SymbolKind.Comma => ",",
        SymbolKind.Pi => "π",
        SymbolKind.Memory => Memory == Memory.Answer ? "ANS" : Memory.ToString(),
        SymbolKind.Constant => "K",
        SymbolKind.Power => "^",
        SymbolKind.Root => "x√",
        SymbolKind.Permutations => "P",
        SymbolKind.Combinations => "C",
        SymbolKind.And => "AND",
        SymbolKind.Or => "OR",
        SymbolKind.Xor => "XOR",
        SymbolKind.Xnor => "XNOR",
        SymbolKind.Factorial => "!",
        SymbolKind.Square => "²",
        SymbolKind.Cube => "³",
        SymbolKind.Reciprocal => "⁻",
        SymbolKind.SquareRoot => "√",
        SymbolKind.CubeRoot => "³√",
        SymbolKind.CommonLogarithm => "log",
        SymbolKind.NaturalLogarithm => "ln",
        SymbolKind.PowerOfTen => "10^",
        SymbolKind.Exponential => "e^",
        SymbolKind.Sine => "sin",
        SymbolKind.Cosine => "cos",
        SymbolKind.Tangent => "tan",
        SymbolKind.ArcSine => "sin⁻",
        SymbolKind.ArcCosine => "cos⁻",
        SymbolKind.ArcTangent => "tan⁻",
        SymbolKind.HyperbolicSine => "sinh",
        SymbolKind.HyperbolicCosine => "cosh",
        SymbolKind.HyperbolicTangent => "tanh",
        SymbolKind.ArcHyperbolicSine => "sinh⁻",
        SymbolKind.ArcHyperbolicCosine => "cosh⁻",
        SymbolKind.ArcHyperbolicTangent => "tanh⁻",
        SymbolKind.Not => "NOT",
        SymbolKind.Negate => "NEG",
        _ => throw new InvalidOperationException($"Unknown symbol {Kind}."),
    };
}
