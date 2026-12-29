namespace Calcseum.Ti30xPlus;

/// <summary>The messages of the section Errors of ti30x-behaviour.md that story 1 needs.</summary>
public enum Ti30xError
{
    DivisionByZero,
    Domain,
    ExpressionTooLong,
    Overflow,
    Syntax,
}

/// <summary>An entry that cannot be evaluated.</summary>
internal sealed class Ti30xException(Ti30xError error) : Exception(error.ToString())
{
    public Ti30xError Error { get; } = error;
}
