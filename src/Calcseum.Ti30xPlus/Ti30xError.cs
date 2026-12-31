namespace Calcseum.Ti30xPlus;

/// <summary>The messages of the section Errors of ti30x-behaviour.md that the stories built so far need.</summary>
public enum Ti30xError
{
    /// <summary>
    /// A function has the wrong number of arguments, or the lower bound of a sum or a product is above the upper one (p. 62).
    /// </summary>
    Argument,

    /// <summary>
    /// The sums and products of the entry have more terms than the calculator evaluates, or their terms take too much work
    /// (own choices of story 14).
    /// </summary>
    Break,

    /// <summary>Lists of different lengths (p. 62 to 65).</summary>
    DimensionMismatch,
    DivisionByZero,
    Domain,
    ExpressionTooLong,

    /// <summary>The formula of a list has no name of a list, or leads back to its own list (p. 62 to 65; own choice).</summary>
    Formula,

    /// <summary>A frequency is negative (p. 62 to 65).</summary>
    Frequency,

    /// <summary>The sum of an empty list, or a sequence with no element or more than 50 (p. 62 to 65).</summary>
    ListDimension,

    /// <summary>StatVars, or a name of it that the last statistics do not have, without a calculation for it (p. 62).</summary>
    NothingCalculated,
    Overflow,

    /// <summary>No data points, or a value that is Error (p. 62 to 65; own choice).</summary>
    Statistics,

    /// <summary>The step of a sequence is 0 (p. 62 to 65).</summary>
    StepSize,
    Syntax,
}

/// <summary>An entry that cannot be evaluated.</summary>
internal sealed class Ti30xException(Ti30xError error) : Exception(error.ToString())
{
    public Ti30xError Error { get; } = error;
}
