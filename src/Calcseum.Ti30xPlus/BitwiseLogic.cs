using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The operators of the tab LOGIC on whole numbers, whose negative ones count as their two's complement without an end
/// (p. 53, 54; Own choices of story 24: Logic).
/// </summary>
internal static class BitwiseLogic
{
    /// <summary>and, or, xor, xnor, or nand of two real values.</summary>
    /// <param name="isLimited">In DEC, operands and results have the range of HEX.</param>
    /// <exception cref="Ti30xException">Domain for an operand that is not whole, or Overflow.</exception>
    public static Value Combine(string sign, Value left, Value right, bool isLimited)
    {
        var (a, b) = (Whole(left, isLimited), Whole(right, isLimited));
        var number = sign switch
        {
            Symbol.And => a & b,
            Symbol.Nand => ~(a & b),
            Symbol.Or => a | b,
            Symbol.Xor => a ^ b,
            Symbol.Xnor => ~(a ^ b),
            _ => throw new ArgumentOutOfRangeException(nameof(sign)),
        };
        return Result(number, left.IsDecimal || right.IsDecimal, isLimited);
    }

    /// <summary>not( is −n−1, and 2's( is −n.</summary>
    /// <param name="isLimited">In DEC, operands and results have the range of HEX.</param>
    /// <exception cref="Ti30xException">Domain for an operand that is not whole, or Overflow.</exception>
    public static Value Complement(string function, Value value, bool isLimited)
    {
        var number = Whole(value, isLimited);
        return Result(function == Symbol.Not ? ~number : -number, value.IsDecimal, isLimited);
    }

    private static BigInteger Whole(Value value, bool isLimited) => value.Form is null && value.Number.IsWhole
        ? Check(value.Number.Numerator, isLimited)
        : throw new Ti30xException(Ti30xError.Domain);

    private static Value Result(BigInteger number, bool isDecimal, bool isLimited) =>
        Value.Of(Rational.FromInteger(Check(number, isLimited)), isDecimal);

    private static BigInteger Check(BigInteger number, bool isLimited) => !isLimited || NumberBases.Holds(NumberBase.Hexadecimal, number)
        ? number
        : throw new Ti30xException(Ti30xError.Overflow);
}
