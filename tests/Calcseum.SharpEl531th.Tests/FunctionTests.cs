namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// Function keys, conversions, chain, MDF, and RANDOM. "M [n]" is an example of the manual, "G p." a page of the guide,
/// and "own choice" a case of the section Own choices for story 2 in el531th-behaviour.md. The upper line follows from
/// the forms there.
/// </summary>
public class FunctionTests
{
    /// <summary>REQ-11: the key π and each step are rounded, so these angles are only almost a multiple.</summary>
    [Fact]
    public void CalculatedMultiplesOfPiAreExactAngles()
    {
        const string source = "Own choice: exact angles";
        Keys.Check(source, "DRG sin(17π)=[0.] cos(7π÷2)=[0.] tan(7π÷2)=[Error 2|]");
        for (var k = 1; k <= 99; k++)
        {
            Keys.Check(source, $"DRG sin({k}π)=[0.]");
            if (k % 2 == 1)
            {
                Keys.Check(source, $"DRG tan({k}π÷2)=[Error 2|]");
            }
        }
    }

    /// <summary>REQ-17.</summary>
    [Theory]
    [InlineData("0", "RAN", 1000, "0.", "0.999")]
    [InlineData("1", "DICE", 6, "1.", "6.")]
    [InlineData("2", "COIN", 2, "0.", "1.")]
    [InlineData("3", "INT", 100, "0.", "99.")]
    public void RandomNumbers(string item, string name, int count, string smallest, string largest)
    {
        const string source = "M Random Function; upper line: decision";
        var requests = new List<int>();
        var isLargest = false;
        var calculator = new El531thCalculator(limit =>
        {
            requests.Add(limit);
            return isLargest ? limit - 1 : 0;
        });

        Keys.Check(calculator, source, $"RANDOM {item} ENT[{name}|{smallest}]");
        isLargest = true;
        Keys.Check(calculator, source, $"ENT[{name}|{largest}] ON/C[|0.] RCL Y[Y=|{largest}]");
        Assert.Equal([count, count], requests);
    }

    [Fact]
    public void SourceOfRandomNumbersIsRequired() =>
        Assert.Throws<ArgumentNullException>(() => new El531thCalculator(null!));

    /// <summary>REQ-09. A function waits only if something above it follows.</summary>
    [Fact]
    public void PendingFunctionsCount()
    {
        const string source = "M Error 3; count and place: own choice";
        static string Repeat(string keys, int count) => string.Concat(Enumerable.Repeat(keys, count));
        Keys.Check(source, Repeat("√", 25) + "1=[1.]");
        Keys.Check(source, Repeat("√", 26) + "1=[Error 3|] ◀[←√√√√√√√√√√√_√→|0.]");
        Keys.Check(source, Repeat("√", 25) + "1x²=[Error 3|]");
        Keys.Check(source, Repeat("1+(", 9) + "1+2x²=[14.]");
        Keys.Check(source, Repeat("1+(", 10) + "1+2x²=[Error 3|]");
    }

    /// <summary>REQ-09. Each sign of a form is a character.</summary>
    [Fact]
    public void FunctionsCountForError4()
    {
        var calculator = Keys.Create();
        for (var i = 0; i < 28; i++)
        {
            calculator.Press(El531thKey.Hyperbolic);
            calculator.Press(El531thKey.Sine);
        }

        // 28 × 4 characters and 10 × 3; hyp is not needed.
        for (var i = 0; i < 10; i++)
        {
            calculator.Press(El531thKey.Tangent);
        }

        Keys.Check(calculator, "Own choice: a form counts its characters", "[←antantantan_|0.] √[Error 4|]");
    }
}
