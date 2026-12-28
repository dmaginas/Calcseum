using System.Reflection;
using System.Text.RegularExpressions;

namespace Calcseum.CasioCfx400.Tests;

/// <summary>
/// The tests in the code name their source as cfx400-behaviour.md does. For the cases in the file, see
/// <see cref="SharedCase"/>. The requirements are those of the story "Users calculate on a Casio CFX-400".
/// </summary>
public partial class Cfx400CalculatorTests
{
    /// <summary>The cases that the web model is to pass too, see <see cref="SharedCase"/>.</summary>
    [Theory]
    [MemberData(nameof(ReadSharedCases))]
    public void ShowsTheDisplaysOfTheSharedCases(string group, string source, string steps) =>
        Keys.AssertDisplays($"{group}, {source}", steps);

    public static IEnumerable<TheoryDataRow<string, string, string>> ReadSharedCases() =>
        SharedCase.ReadAll().Select(row => new TheoryDataRow<string, string, string>(row.Group, row.Source, row.Steps));

    /// <summary>INV-2. Notices when cases are lost; new ones may be added.</summary>
    [Fact]
    public void SharedCasesAreCompleteAndNameTheirSource()
    {
        var cases = SharedCase.ReadAll();

        Assert.True(cases.Length >= 200, $"Only {cases.Length} cases");
        Assert.All(cases, row => Assert.Matches(Source(), row.Source));
        Assert.DoesNotContain(cases, row => string.IsNullOrWhiteSpace(row.Group));
        Assert.Equal(cases.Length, cases.Select(row => row.Steps).Distinct().Count());
    }

    /// <summary>Invented broken cases: a wrong display, an unknown key, and no display.</summary>
    [Theory]
    [InlineData("4−6=[-3.]", "shows -2.")]
    [InlineData("4X6=[-2.]", "unknown key")]
    [InlineData("4−6=[-2.]X", "unknown key")]
    [InlineData("4−6=", "no display")]
    public void BrokenCaseFailsAndIsNamed(string steps, string problem)
    {
        var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Keys.AssertDisplays("Group, source", steps));

        Assert.Contains($"Group, source: {steps}", failure.Message);
        Assert.Contains(problem, failure.Message);
    }

    /// <summary>REQ-01, manual A p. 7: <c>0.</c>, DEG, the indicator at home, no sign.</summary>
    [Fact]
    public void StartsWithZeroInDeg()
    {
        Assert.Equal(
            new Cfx400Display("0.", "", false, false, false, Cfx400AngleUnit.Deg, Cfx400KeyPosition.Home),
            new Cfx400Calculator().Display);
    }

    /// <summary>REQ-05. Decided 2026-12-28: <c>E</c> at the left and <c>0.</c> at the right.</summary>
    [Fact]
    public void ErrorShowsZeroBesideTheSign()
    {
        var display = Keys.Press("70A8").Display;

        Assert.True(display.IsError);
        Assert.Equal("0.", display.Digits);
        Assert.Equal("", display.Exponent);
    }

    /// <summary>REQ-05. Decided 2026-12-28: every key and button but C does nothing; C keeps the memory.</summary>
    [Fact]
    public void OnlyCEndsAnError()
    {
        var calculator = Keys.Press("5L×A×1÷0=");
        var error = calculator.Display;
        foreach (var key in Enum.GetValues<Cfx400Key>().Where(key => key != Cfx400Key.C))
        {
            foreach (var prefix in new Cfx400Key?[] { null, Cfx400Key.L, Cfx400Key.A })
            {
                if (prefix is { } button)
                {
                    calculator.Press(button);
                }

                calculator.Press(key);
                Assert.Equal(error, calculator.Display);
            }
        }

        calculator.Press(Cfx400Key.C);
        Assert.Equal("0.:M RAD", Keys.Read(calculator.Display));
        calculator.Press(Cfx400Key.L);
        calculator.Press(Cfx400Key.Divide);
        Assert.Equal("5.:M RAD", Keys.Read(calculator.Display));
    }

    /// <summary>REQ-03, manual A p. 8: each key has a function in F1 and in F2, and then the indicator is at home.</summary>
    [Fact]
    public void EachKeyBringsTheIndicatorHome()
    {
        var keys = Enum.GetValues<Cfx400Key>().Where(key => key < Cfx400Key.B);
        foreach (var key in keys)
        {
            foreach (var button in new[] { Cfx400Key.L, Cfx400Key.A })
            {
                var calculator = Keys.Press("2");
                calculator.Press(button);
                calculator.Press(key);
                Assert.Equal(Cfx400KeyPosition.Home, calculator.Display.Position);
            }
        }

        Assert.Equal(16, keys.Count());
    }

    /// <summary>
    /// Source: manual A p. 17, the accuracy of ±1 in the 8th digit. The functions are exact mathematics, so they agree
    /// with binary floating point within the 8 digits shown; the expected values are recomputed with Math.
    /// </summary>
    [Theory]
    [InlineData("L1", -1439.0, 1439.0)]
    [InlineData("L2", -1439.0, 1439.0)]
    [InlineData("L3", -80.0, 80.0)]
    [InlineData("A1", -1.0, 1.0)]
    [InlineData("A2", -1.0, 1.0)]
    [InlineData("A3", -1000.0, 1000.0)]
    [InlineData("L4", 0.001, 1000.0)]
    [InlineData("L5", 0.001, 1000.0)]
    [InlineData("A4", -50.0, 50.0)]
    [InlineData("A5", -100.0, 100.0)]
    [InlineData("L9", 0.0, 1000.0)]
    [InlineData("L8", 0.5, 1000.0)]
    public void FunctionAgreesWithFloatingPoint(string keys, double from, double to)
    {
        Func<double, double> expected = keys switch
        {
            "L1" => x => Math.Sin(x * Math.PI / 180),
            "L2" => x => Math.Cos(x * Math.PI / 180),
            "L3" => x => Math.Tan(x * Math.PI / 180),
            "A1" => x => Math.Asin(x) * 180 / Math.PI,
            "A2" => x => Math.Acos(x) * 180 / Math.PI,
            "A3" => x => Math.Atan(x) * 180 / Math.PI,
            "L4" => Math.Log10,
            "L5" => Math.Log,
            "A4" => x => Math.Pow(10, x),
            "A5" => Math.Exp,
            "L9" => Math.Sqrt,
            _ => x => 1 / x,
        };
        for (var i = 0; i <= 200; i++)
        {
            var x = Math.Round(from + (to - from) * i / 200, 3);
            var text = x.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
            var steps = text.StartsWith('-') ? text[1..] + "L7" : text;
            var display = Keys.Press(steps + keys).Display;
            var shown = double.Parse(
                display.Digits.Replace("°", "").Replace("′", "") + (display.Exponent.Length > 0 ? "E" + display.Exponent : ""),
                System.Globalization.CultureInfo.InvariantCulture);
            var value = expected(x);
            // The display cuts after 8 digits; the zero before the point is one of them.
            var tolerance = 2e-7 * (Math.Abs(value) < 0.01 ? Math.Abs(value) : Math.Max(Math.Abs(value), 1));
            Assert.True(
                Math.Abs(shown - value) <= tolerance || Math.Abs(shown - value) < 1e-12,
                $"{steps}{keys} shows {shown}, expected about {value}");
        }
    }

    /// <summary>INV-3: the engine has no user interface, no clock, no sound, and no static state that changes.</summary>
    [Fact]
    public void EngineHasNoStateOfItsOwnBeyondEachCalculator()
    {
        var engine = typeof(Cfx400Calculator).Assembly;
        Assert.DoesNotContain(
            engine.GetReferencedAssemblies(),
            reference => reference.Name!.StartsWith("Avalonia", StringComparison.Ordinal)
                || reference.Name.StartsWith("Calcseum", StringComparison.Ordinal));
        var staticFields = engine.GetTypes()
            .Where(type => !type.Name.Contains('<')) // Generated code, as of GeneratedRegex.
            .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            .Where(field => !field.IsLiteral && !field.IsInitOnly && !field.Name.Contains('<'));
        Assert.Empty(staticFields);
        Assert.DoesNotContain(
            engine.GetTypes().SelectMany(type => type.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)),
            property => property.SetMethod is not null);
    }

    [GeneratedRegex(@"^(manual [AB] p\. \d+|own choice)$")]
    private static partial Regex Source();
}
