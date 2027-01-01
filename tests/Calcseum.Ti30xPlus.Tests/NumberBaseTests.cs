using System.Globalization;
using System.Numerics;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>REQ-20: the range and the two's complement of HEX, BIN, and OCT, and the operators of LOGIC (Own choices of story 24).</summary>
public class NumberBaseTests
{
    /// <summary>p. 53, 54 and own choice Range: both limits of each base are read and written.</summary>
    [Theory]
    [InlineData(NumberBase.Hexadecimal, "2540BE3FF", "9999999999")]
    [InlineData(NumberBase.Hexadecimal, "FDABF41C01", "-9999999999")]
    [InlineData(NumberBase.Hexadecimal, "FFFFFFFF01", "-255")]
    [InlineData(NumberBase.Octal, "3777777777", "536870911")]
    [InlineData(NumberBase.Octal, "4000000000", "-536870912")]
    [InlineData(NumberBase.Binary, "111111111", "511")]
    [InlineData(NumberBase.Binary, "1000000000", "-512")]
    [InlineData(NumberBase.Binary, "1111110101", "-11")]
    [InlineData(NumberBase.Binary, "0", "0")]
    public void DigitsAndNumberBelongTogether(NumberBase @base, string digits, string number)
    {
        var value = BigInteger.Parse(number, CultureInfo.InvariantCulture);

        Assert.Equal(value, NumberBases.Read(@base, digits));
        Assert.Equal(digits, NumberBases.Write(@base, value));
    }

    /// <summary>Own choice Outside the range: the first number beyond each limit.</summary>
    [Theory]
    [InlineData(NumberBase.Hexadecimal, 10_000_000_000)]
    [InlineData(NumberBase.Octal, 536_870_912)]
    [InlineData(NumberBase.Binary, 512)]
    public void NumberOutsideOfTheRangeIsAnOverflow(NumberBase @base, long number)
    {
        var below = @base == NumberBase.Hexadecimal ? -number : -number - 1;
        Values.AssertError(Ti30xError.Overflow, () => NumberBases.Write(@base, number));
        Values.AssertError(Ti30xError.Overflow, () => NumberBases.Write(@base, below));
    }

    /// <summary>Own choices Range and Digits: typed hexadecimal numbers between the limits, 11 digits, zeros before a number, and a wrong digit.</summary>
    [Fact]
    public void TypedDigitsAreChecked()
    {
        Values.AssertError(Ti30xError.Overflow, () => NumberBases.Read(NumberBase.Hexadecimal, "2540BE400"));
        Values.AssertError(Ti30xError.Overflow, () => NumberBases.Read(NumberBase.Hexadecimal, "FDABF41C00"));
        Values.AssertError(Ti30xError.Overflow, () => NumberBases.Read(NumberBase.Binary, "11111111111"));
        Values.AssertError(Ti30xError.Syntax, () => NumberBases.Read(NumberBase.Binary, "111111111112"));
        Values.AssertError(Ti30xError.Syntax, () => NumberBases.Read(NumberBase.Octal, "8"));
        Assert.Equal(BigInteger.One, NumberBases.Read(NumberBase.Binary, "000000000001"));
        Assert.Equal(BigInteger.Zero, NumberBases.Read(NumberBase.Hexadecimal, "00"));
    }

    /// <summary>p. 53: each operator for all pairs of two bits with a sign, against the operators of int.</summary>
    [Fact]
    public void OperatorsWorkBitByBit()
    {
        for (var a = -8; a < 8; a++)
        {
            Assert.Equal(~a, NumberOf(BitwiseLogic.Complement(Symbol.Not, ValueOf(a), isLimited: true)));
            Assert.Equal(-a, NumberOf(BitwiseLogic.Complement(Symbol.TwosComplement, ValueOf(a), isLimited: true)));
            for (var b = -8; b < 8; b++)
            {
                Assert.Equal(a & b, Combine(Symbol.And));
                Assert.Equal(a | b, Combine(Symbol.Or));
                Assert.Equal(a ^ b, Combine(Symbol.Xor));
                Assert.Equal(~(a ^ b), Combine(Symbol.Xnor));
                Assert.Equal(~(a & b), Combine(Symbol.Nand));

                int Combine(string sign) => NumberOf(BitwiseLogic.Combine(sign, ValueOf(a), ValueOf(b), isLimited: true));
            }
        }

        static Value ValueOf(int number) => Value.Exact(Rational.FromInteger(number));
        static int NumberOf(Value value) => (int)value.Number.Numerator;
    }

    /// <summary>Own choice Logic: a root is not whole, and a decimal operand makes the result decimal.</summary>
    [Fact]
    public void OperandsOfLogicAreWhole()
    {
        Values.AssertError(Ti30xError.Domain, () => BitwiseLogic.Complement(Symbol.Not, Values.Parse("√2"), isLimited: true));
        Values.AssertError(Ti30xError.Domain, () => BitwiseLogic.Combine(Symbol.And, Values.Parse("1"), Values.Parse("1/2"), isLimited: false));
        Assert.True(BitwiseLogic.Combine(Symbol.And, Values.Parse("3.0"), Values.Parse("1"), isLimited: true).IsDecimal);
    }
}
