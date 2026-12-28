using System.Text.RegularExpressions;

namespace Calcseum.CasioCfx400.Tests;

/// <summary>
/// Presses keys that are written as on the watch: the digits, <c>.</c>, <c>+ − × ÷ =</c> (the minus is U+2212), and the
/// buttons <c>B C L A</c>; so <c>L=</c> is (, and <c>A0</c> is °′″ ←. A display in brackets is expected at this point:
/// the digits, the exponent after <c>|</c>, and after a colon the signs that are lit, separated by spaces: <c>M</c>,
/// <c>K</c>, the unit if it is not DEG, and the key position if it is not home. An error is <c>E</c>:
/// <c>.8A1−.9A2=A0[27°17′17]</c>, <c>99999999+1=[1.|08]</c>, <c>12××2.3=[27.6:K]</c>, <c>70A8[E]</c>. In the base-n
/// mode the signs are <c>K</c>, the base, and <c>Inv</c>, without a unit or <c>M</c>: <c>C[C2]A÷7A5A5A5A7[32767.:DEC]</c>,
/// <c>C[C2]A[0.:DEC Inv]</c>. The name of a mode stands alone: <c>CC[C1]=[0.]</c>. The keys run on a new
/// <see cref="Cfx400Watch"/>. Spaces outside the brackets do not count.
/// </summary>
internal static partial class Keys
{
    private static readonly Dictionary<char, Cfx400Key> Names = new()
    {
        ['.'] = Cfx400Key.Point,
        ['+'] = Cfx400Key.Add,
        ['−'] = Cfx400Key.Subtract,
        ['×'] = Cfx400Key.Multiply,
        ['÷'] = Cfx400Key.Divide,
        ['='] = Cfx400Key.Equals,
        ['B'] = Cfx400Key.B,
        ['C'] = Cfx400Key.C,
        ['L'] = Cfx400Key.L,
        ['A'] = Cfx400Key.A,
    };

    /// <summary>Presses the keys on a new watch and checks each display in brackets.</summary>
    /// <param name="name">Names the case in the message of a failure, together with the steps.</param>
    public static void AssertDisplays(string name, string steps)
    {
        var calculator = new Cfx400Watch();
        var end = 0;
        var checks = 0;
        foreach (Match step in Step().Matches(steps))
        {
            Assert.True(string.IsNullOrWhiteSpace(steps[end..step.Index]), $"{name}: {steps} has an unknown key");
            end = step.Index + step.Length;
            if (step.Groups["display"] is { Success: true } expected)
            {
                var actual = Read(calculator.Display);
                Assert.True(expected.Value == actual, $"{name}: {steps} shows {actual} after {steps[..end]}");
                checks++;
            }
            else
            {
                calculator.Press(Find(step.Value[0]));
            }
        }

        Assert.True(string.IsNullOrWhiteSpace(steps[end..]), $"{name}: {steps} has an unknown key at the end");
        Assert.True(checks > 0, $"{name}: {steps} has no display");
    }

    public static Cfx400Key Find(char key) =>
        Names.TryGetValue(key, out var named) ? named : Cfx400Key.Digit0 + (key - '0');

    /// <summary>Presses the keys, written as in <see cref="AssertDisplays"/> but without displays.</summary>
    public static Cfx400Watch Press(string keys)
    {
        var calculator = new Cfx400Watch();
        foreach (var key in keys.Where(key => !char.IsWhiteSpace(key)))
        {
            calculator.Press(Find(key));
        }

        return calculator;
    }

    /// <summary>The display in the notation of the brackets.</summary>
    public static string Read(Cfx400Display display)
    {
        if (display.ModeName.Length > 0)
        {
            return display.ModeName;
        }

        var signs = new List<string>();
        if (display.HasMemory && display.Base is null)
        {
            signs.Add("M");
        }

        if (display.HasConstant)
        {
            signs.Add("K");
        }

        if (display.Base is { } numberBase)
        {
            signs.Add(numberBase.ToString().ToUpperInvariant());
        }
        else if (display.Unit != Cfx400AngleUnit.Deg)
        {
            signs.Add(display.Unit.ToString().ToUpperInvariant());
        }

        if (display.Position != Cfx400KeyPosition.Home)
        {
            signs.Add(display.Position.ToString());
        }

        var number = display.IsError ? "E" : display.Digits + (display.Exponent.Length > 0 ? "|" + display.Exponent : "");
        return number + (signs.Count > 0 ? ":" + string.Join(' ', signs) : "");
    }

    [GeneratedRegex(@"\[(?<display>[^\]]+)\]|[0-9.+−×÷=BCLA]")]
    private static partial Regex Step();
}
