using System.Diagnostics;
using System.Globalization;
using System.Numerics;

namespace Calcseum.Hp35.Tests;

/// <summary>
/// Calculation rule of the plan, not behaviour of the original: exact, then rounded to 10 digits, ties away from zero.
/// The expected values were calculated with mpmath 1.3.0 and 330 digits.
/// </summary>
public class Hp35FunctionsTests
{
    [Theory]
    [InlineData("√x", "1E-99", "3.162277660E-50")]
    [InlineData("√x", "9.999999999E99", "9.999999999E49")] // Misses a tie by 1.25 in the 20th place.
    [InlineData("ln", "0.9999999999", "-1.000000000E-10")]
    [InlineData("ln", "1.000000001", "9.999999995E-10")]
    [InlineData("ln", "1E-99", "-2.279559242E2")]
    [InlineData("log", "1.000000001", "4.342944817E-10")]
    [InlineData("log", "9.999999999E99", "1.000000000E2")]
    [InlineData("log", "1E-99", "-9.900000000E1")]
    [InlineData("e^x", "1E-99", "1.000000000E0")]
    [InlineData("e^x", "230.2585092", "9.999999006E99")]
    [InlineData("e^x", "-227.9", "1.057517528E-99")]
    [InlineData("sin", "0.53", "9.250113117E-3")]
    [InlineData("sin", "1E-90", "1.745329252E-92")]
    [InlineData("sin", "9.999999999E99", "0")]
    [InlineData("cos", "89.99999999", "1.745329252E-10")]
    [InlineData("tan", "90.00000001", "-5.729577951E9")]
    [InlineData("tan", "-1E-97", "-1.745329252E-99")]
    [InlineData("arcsin", "1E-98", "5.729577951E-97")]
    [InlineData("arcsin", "-0.9999999999", "-8.999918972E1")]
    [InlineData("arccos", "0.9999999999", "8.102846845E-4")]
    [InlineData("arctan", "1E-99", "5.729577951E-98")]
    [InlineData("arctan", "1E9", "8.999999994E1")]
    [InlineData("arctan", "-1E99", "-9.000000000E1")]
    public void SmallAndLargeArgumentsKeepTheirDigits(string function, string x, string expected) =>
        Assert.Equal(expected, Write(Calculate(function, x)));

    [Theory]
    [InlineData("1.000000001", "1E11", "2.688117007E43")]
    [InlineData("0.9999999999", "1E12", "3.720075957E-44")]
    [InlineData("1E-99", "0.5", "3.162277660E-50")]
    [InlineData("1E-99", "-1", "1.000000000E99")]
    [InlineData("1", "1E99", "1.000000000E0")]
    [InlineData("10", "99", "1.000000000E99")]
    [InlineData("10", "-99", "1.000000000E-99")]
    [InlineData("32", "0.2", "2.000000000E0")]
    [InlineData("100005", "2", "1.000100003E10")] // 10001000025 is a tie.
    [InlineData("100015", "2", "1.000300023E10")] // 10003000225 is a tie.
    [InlineData("2", "1E99", "9.999999999E99")]
    [InlineData("2", "-1E99", "0")]
    public void PowerIsExact(string x, string y, string expected) =>
        Assert.Equal(expected, Write(Hp35Functions.Power(Read(x), Read(y))));

    [Theory]
    [InlineData("√x", "9", "3.000000000E0")]
    [InlineData("√x", "0", "0")]
    [InlineData("1/x", "8", "1.250000000E-1")]
    [InlineData("ln", "1", "0")]
    [InlineData("log", "1", "0")]
    [InlineData("log", "0.001", "-3.000000000E0")]
    [InlineData("sin", "-30", "-5.000000000E-1")]
    [InlineData("sin", "210", "-5.000000000E-1")]
    [InlineData("sin", "270", "-1.000000000E0")]
    [InlineData("sin", "-360", "0")]
    [InlineData("cos", "-60", "5.000000000E-1")]
    [InlineData("cos", "120", "-5.000000000E-1")]
    [InlineData("cos", "180", "-1.000000000E0")]
    [InlineData("cos", "270", "0")]
    [InlineData("tan", "45", "1.000000000E0")]
    [InlineData("tan", "135", "-1.000000000E0")]
    [InlineData("tan", "180", "0")]
    [InlineData("arcsin", "1", "9.000000000E1")]
    [InlineData("arcsin", "-0.5", "-3.000000000E1")]
    [InlineData("arccos", "1", "0")]
    [InlineData("arccos", "0", "9.000000000E1")]
    [InlineData("arccos", "-0.5", "1.200000000E2")]
    [InlineData("arccos", "-1", "1.800000000E2")]
    [InlineData("arctan", "-1", "-4.500000000E1")]
    public void ExactResultsStayExact(string function, string x, string expected) =>
        Assert.Equal(expected, Write(Calculate(function, x)));

    /// <summary>Behaviour of the original: M p. 22 lists the improper operations.</summary>
    [Theory]
    [InlineData("√x", "-1E-99")]
    [InlineData("1/x", "0")]
    [InlineData("ln", "0")]
    [InlineData("ln", "-1")]
    [InlineData("log", "0")]
    [InlineData("log", "-1")]
    [InlineData("arcsin", "1.000000001")]
    [InlineData("arcsin", "-1.000000001")]
    [InlineData("arccos", "1.000000001")]
    [InlineData("arccos", "-1E99")]
    public void ImproperArgumentsHaveNoResult(string function, string x) =>
        Assert.Null(Calculate(function, x));

    /// <summary>The limit of the plan is 100 ms for each result.</summary>
    [Fact]
    public void EachFunctionAnswersInLessThan100Milliseconds()
    {
        string[] functions = ["√x", "1/x", "ln", "log", "e^x", "sin", "cos", "tan", "arcsin", "arccos", "arctan"];
        string[] arguments = ["1E-99", "0.7071067811", "0.9999999999", "3.000000001", "227.9559242", "9.999999999E99"];

        foreach (var function in functions)
        {
            foreach (var x in arguments)
            {
                AssertIsFast($"{function} {x}", () => Calculate(function, x));
            }
        }

        foreach (var x in arguments)
        {
            foreach (var y in arguments)
            {
                AssertIsFast($"{x} ^ {y}", () => Hp35Functions.Power(Read(x), Read(y)));
            }
        }
    }

    private static void AssertIsFast(string name, Action calculate)
    {
        // The best of three, because a busy machine can interrupt a single run.
        var best = Enumerable.Range(0, 3).Min(_ =>
        {
            var watch = Stopwatch.StartNew();
            calculate();
            return watch.ElapsedMilliseconds;
        });
        Assert.True(best < 100, $"{name} takes {best} ms");
    }

    private static Hp35Number? Calculate(string function, string argument)
    {
        var x = Read(argument);
        return function switch
        {
            "√x" => Hp35Functions.SquareRoot(x),
            "1/x" => Hp35Functions.Reciprocal(x),
            "ln" => Hp35Functions.NaturalLogarithm(x),
            "log" => Hp35Functions.CommonLogarithm(x),
            "e^x" => Hp35Functions.Exponential(x),
            "sin" => Hp35Functions.Sine(x),
            "cos" => Hp35Functions.Cosine(x),
            "tan" => Hp35Functions.Tangent(x),
            "arcsin" => Hp35Functions.ArcSine(x),
            "arccos" => Hp35Functions.ArcCosine(x),
            "arctan" => Hp35Functions.ArcTangent(x),
            _ => throw new ArgumentOutOfRangeException(nameof(function), function, null),
        };
    }

    private static Hp35Number Read(string text)
    {
        var parts = text.Split('E');
        var power = parts.Length > 1 ? int.Parse(parts[1], CultureInfo.InvariantCulture) : 0;
        var point = parts[0].IndexOf('.');
        var decimals = point < 0 ? 0 : parts[0].Length - point - 1;
        return Hp35Number.Create(
            BigInteger.Parse(parts[0].Replace(".", ""), CultureInfo.InvariantCulture), power - decimals);
    }

    private static string Write(Hp35Number? result)
    {
        if (result is not { } number)
        {
            return "improper";
        }

        var digits = number.Mantissa.ToString(CultureInfo.InvariantCulture);
        return (number.IsNegative ? "-" : "")
            + (number.IsZero ? "0" : $"{digits[0]}.{digits[1..]}E{number.Exponent}");
    }
}
