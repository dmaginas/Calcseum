using System.Diagnostics;
using System.Globalization;
using System.Numerics;

namespace Calcseum.Hp35.Tests;

public class Hp35FunctionsTests
{
    /// <summary>The cases that the web version passes too, see <see cref="FunctionCase"/>.</summary>
    [Theory]
    [MemberData(nameof(ReadSharedCases))]
    public void FunctionsHaveTheResultsOfTheSharedCases(
        string group, string source, string function, string x, string? y, string expected)
    {
        var actual = Write(Calculate(function, x, y));
        Assert.True(expected == actual, $"{group}, {source}: {function} {x} {y}\nexpected {expected}\nactual   {actual}");
    }

    public static IEnumerable<TheoryDataRow<string, string, string, string, string?, string>> ReadSharedCases() =>
        FunctionCase.ReadAll().Select(row =>
            new TheoryDataRow<string, string, string, string, string?, string>(
                row.Group, row.Source, row.Function, row.X, row.Y, row.Result));

    /// <summary>Notices when cases are lost. New ones may be added.</summary>
    [Fact]
    public void SharedCasesAreCompleteAndNameTheirSource()
    {
        var cases = FunctionCase.ReadAll();

        Assert.True(cases.Length >= 69);
        Assert.DoesNotContain(cases, row => string.IsNullOrWhiteSpace(row.Source));
    }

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
                AssertIsFast($"{x} ^ {y}", () => Calculate("x^y", x, y));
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

    private static Hp35Number? Calculate(string function, string argument, string? power = null)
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
            "x^y" => Hp35Functions.Power(x, Read(power!)),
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
