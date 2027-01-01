namespace Calcseum.Ti30xPlus;

/// <summary>The messages of the section Errors of ti30x-behaviour.md that the stories built so far need.</summary>
public enum Ti30xError
{
    /// <summary>The area of invNormal is outside 0 to 1 (p. 62 to 65).</summary>
    Area,

    /// <summary>
    /// A function has the wrong number of arguments, or the lower bound of a sum or a product is above the upper one (p. 62).
    /// </summary>
    Argument,

    /// <summary>The lower bound of Normalcdf is above the upper one (p. 62).</summary>
    Bounds,

    /// <summary>
    /// The sums and products of the entry have more terms than the calculator evaluates, or their terms take too much work
    /// (own choices of story 14); a distribution has more than 10000 trials or events (own choice of story 19).
    /// </summary>
    Break,

    /// <summary>An application that works only in DEC is opened while HEX, BIN, or OCT is set (p. 62).</summary>
    ChangeMode,

    /// <summary>sigma of a normal distribution is not above 0 (p. 63).</summary>
    Deviation,

    /// <summary>Lists of different lengths (p. 62 to 65).</summary>
    DimensionMismatch,
    DivisionByZero,
    Domain,
    ExpressionTooLong,

    /// <summary>The formula of a list has no name of a list, or leads back to its own list (p. 62 to 65; own choice).</summary>
    Formula,

    /// <summary>A frequency is negative (p. 62 to 65).</summary>
    Frequency,

    /// <summary>A cell, a formula, or a field gets a complex value (p. 64; Own choices of story 5).</summary>
    InputMustBeReal,

    /// <summary>A function or a power that takes only real numbers gets a complex argument, as sin(i) (p. 64).</summary>
    InvalidDataType,

    /// <summary>A function f or g is evaluated that has no text, or a table is made without one (p. 64).</summary>
    InvalidFunction,

    /// <summary>
    /// The sum of an empty list, a sequence with no element or more than 50 (p. 62 to 65), or a distribution for an empty list
    /// (own choice).
    /// </summary>
    ListDimension,

    /// <summary>mu of a Poisson distribution is not above 0 (p. 64).</summary>
    Mean,

    /// <summary>f or g uses itself, or they use each other (p. 64).</summary>
    MemoryLimit,

    /// <summary>StatVars, or a name of it that the last statistics do not have, without a calculation for it (p. 62).</summary>
    NothingCalculated,

    /// <summary>2nd [op] without a stored operation (p. 64, 65).</summary>
    OperationNotDefined,
    Overflow,

    /// <summary>p of a binomial distribution is outside 0 to 1 (p. 65).</summary>
    Probability,

    /// <summary>No data points, or a value that is Error (p. 62 to 65; own choice).</summary>
    Statistics,

    /// <summary>The step of a sequence is 0 (p. 62 to 65).</summary>
    StepSize,
    Syntax,

    /// <summary>A binomial distribution for all values has more than 49 trials (p. 65).</summary>
    Trials,

    /// <summary>The trials or x of a distribution are no whole number of 0 or more (p. 64).</summary>
    WholeNumber,
}

/// <summary>An entry that cannot be evaluated.</summary>
internal sealed class Ti30xException(Ti30xError error) : Exception(error.ToString())
{
    public Ti30xError Error { get; } = error;
}
