using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;

namespace Calcseum.CasioCfx400.Tests;

/// <summary>
/// The tests in the code name their source as cfx400-behaviour.md does. For the cases in the file, see
/// <see cref="SharedCase"/>. The requirements are those of the story "Users calculate on a Casio CFX-400", and REQ-06
/// that of the story "Users calculate in other number bases on a Casio CFX-400".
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

        Assert.True(cases.Length >= 500, $"Only {cases.Length} cases");
        Assert.All(cases, row => Assert.Matches(Source(), row.Source));
        Assert.DoesNotContain(cases, row => string.IsNullOrWhiteSpace(row.Group));
        Assert.Equal(cases.Length, cases.Select(row => row.Steps).Distinct().Count());
    }

    /// <summary>Invented broken cases: a wrong display, an unknown key, no display, and a wrong tone.</summary>
    [Theory]
    [InlineData("4−6=[-3.]", "shows -2.")]
    [InlineData("4X6=[-2.]", "unknown key")]
    [InlineData("4−6=[-2.]X", "unknown key")]
    [InlineData("4−6=", "no display")]
    [InlineData("{2026-06-30 10:00:00}CCCA<Signal>", "sounds <Alarm>")]
    [InlineData("{2026-06-30 10:00:00}CCCA<>", "sounds <Alarm>")]
    [InlineData("{2026-06-30 10:00:00}CCCCA(1.5)[ST 00 0:00 01]", "shows ST 50 0:00 01")]
    [InlineData("{2026-06-30 10:00:00}L[TU 6-30 10:00 00:AM]", "shows TU 6-30 10:00 00:AM Light")]
    [InlineData("{2026-06-30 10:00:00}CCCCA(1[ST 00 0:00 01]", "unknown key")]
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
    /// REQ-07, manual A p. 3: from the time, C shows <c>C1</c> and then the display of a new calculator. REQ-17, decided
    /// 2026-12-28: a new watch opens in the time mode.
    /// </summary>
    [Fact]
    public void WatchStartsInTheTimeModeAndCOpensTheScientificMode()
    {
        var watch = new Cfx400Watch(new DateTime(2026, 6, 30, 22, 58, 50), null);
        Assert.Equal(
            new Cfx400Display(
                "", "", false, false, false, Cfx400AngleUnit.Deg, Cfx400KeyPosition.Home,
                Time: new Cfx400Time("TU", "6-30", "10:58", "50", "PM", null)),
            watch.Display);

        watch.Press(Cfx400Key.C);
        Assert.Equal(new Cfx400Calculator().Display with { ModeName = "C1" }, watch.Display);
        watch.EndModeName();
        Assert.Equal(new Cfx400Calculator().Display, watch.Display);
    }

    /// <summary>
    /// REQ-06, decided 2026-12-28: <c>C2</c> and <c>C1</c> stay until the plugin ends them after 1 s. REQ-07: C on a
    /// cleared base-n display goes to the alarm mode, there to the stopwatch, and there to the time.
    /// </summary>
    [Fact]
    public void ModeNameEndsWhenThePluginSays()
    {
        var watch = Keys.Press("5L×CCCC"); // After an operation, C goes to the time first.
        Assert.Equal(
            new Cfx400Display("0.", "", false, false, false, Cfx400AngleUnit.Deg, Cfx400KeyPosition.Home, Cfx400Base.Dec, "C2"),
            watch.Display);

        watch.EndModeName();
        Assert.Equal("0.:DEC", Keys.Read(watch.Display));
        watch.EndModeName();
        Assert.Equal("0.:DEC", Keys.Read(watch.Display));

        watch.Press(Cfx400Key.C);
        Assert.Equal("AL 12:00 12:00:AM", Keys.Read(watch.Display));
        watch.Press(Cfx400Key.C);
        Assert.Equal("ST 00 0:00 00", Keys.Read(watch.Display));
        watch.Press(Cfx400Key.C);
        Assert.Equal("TU 6-30 12:00 00:PM", Keys.Read(watch.Display));
        watch.Press(Cfx400Key.C);
        Assert.Equal("C1", Keys.Read(watch.Display));
        watch.EndModeName();
        Assert.Equal("0.:M", Keys.Read(watch.Display));
    }

    /// <summary>REQ-06, decided 2026-12-28: in base-n, every key and button but C does nothing in an error; C keeps the base.</summary>
    [Fact]
    public void OnlyCEndsAnErrorInBaseN()
    {
        var calculator = Keys.Press("CA÷5÷0=");
        var error = calculator.Display;
        Assert.Equal("E:HEX", Keys.Read(error));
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
        Assert.Equal("0.:HEX", Keys.Read(calculator.Display));
    }

    /// <summary>
    /// REQ-06, manual A p. 11 to p. 13: each key in INV brings the indicator home, except those that do nothing, which
    /// leave it in INV (own choice). L does nothing (decided 2026-12-28).
    /// </summary>
    [Fact]
    public void EachKeyInInvBringsTheIndicatorHomeOrDoesNothing()
    {
        var keys = Enum.GetValues<Cfx400Key>().Where(key => key < Cfx400Key.B);
        foreach (var key in keys)
        {
            var calculator = Keys.Press("CA÷2A");
            var before = calculator.Display;
            calculator.Press(key);
            var expected = key == Cfx400Key.Point ? Cfx400KeyPosition.Inv : Cfx400KeyPosition.Home;
            Assert.True(expected == calculator.Display.Position, $"{key} in INV");
            if (expected == Cfx400KeyPosition.Inv)
            {
                Assert.Equal(before, calculator.Display);
            }
        }

        var watch = Keys.Press("CA");
        watch.Press(Cfx400Key.L);
        Assert.Equal("0.:DEC Inv", Keys.Read(watch.Display));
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

    /// <summary>INV-3: the engine has no user interface, no clock, no sound device, and no static state that changes.</summary>
    [Fact]
    public void EngineHasNoStateOfItsOwnBeyondEachCalculator()
    {
        var engine = typeof(Cfx400Calculator).Assembly;
        Assert.DoesNotContain(
            engine.GetReferencedAssemblies(),
            reference => reference.Name!.StartsWith("Avalonia", StringComparison.Ordinal)
                || (reference.Name.StartsWith("Calcseum", StringComparison.Ordinal) && reference.Name != "Calcseum.Sound"));

        // Of the sound library, only the description of a tone.
        using var file = new PEReader(File.OpenRead(engine.Location));
        var metadata = file.GetMetadataReader();
        Assert.Equal(["Tone", "TonePart"], metadata.TypeReferences.Select(metadata.GetTypeReference)
            .Where(type => metadata.GetString(type.Namespace) == "Calcseum.Sound")
            .Select(type => metadata.GetString(type.Name)).Order());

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
