using System.Text.RegularExpressions;

namespace Calcseum.Datamath.Tests;

/// <summary>
/// Presses keys that are written as in datamath-behaviour.md. A display in brackets is expected at this point:
/// <c>20÷3=[6.6666666]</c>. Spaces do not count, except between the sign of an overflow and its number.
/// </summary>
internal static partial class Keys
{
    private static readonly Dictionary<string, DatamathKey> Names = new()
    {
        ["."] = DatamathKey.DecimalPoint,
        ["+"] = DatamathKey.Add,
        ["-"] = DatamathKey.Subtract,
        ["×"] = DatamathKey.Multiply,
        ["÷"] = DatamathKey.Divide,
        ["%"] = DatamathKey.Percent,
        ["="] = DatamathKey.Equals,
        ["CE"] = DatamathKey.ClearEntry,
        ["C"] = DatamathKey.Clear,
    };

    /// <summary>
    /// Presses the keys on a new calculator and checks each display in brackets, and at the end the whole text of the
    /// display if it is given.
    /// </summary>
    public static void AssertDisplays(string source, string steps, string? display)
    {
        var calculator = new DatamathCalculator();
        var end = 0;
        var checks = 0;
        foreach (Match step in Step().Matches(steps))
        {
            Assert.True(string.IsNullOrWhiteSpace(steps[end..step.Index]), $"Unknown key in {steps}");
            end = step.Index + step.Length;
            if (step.Groups["display"] is { Success: true } expected)
            {
                var actual = ReadDisplay(calculator);
                Assert.True(expected.Value == actual, $"{source}: {steps[..end]} shows {actual}");
                checks++;
            }
            else
            {
                calculator.Press(Names.TryGetValue(step.Value, out var key) ? key : DatamathKey.Digit0 + (step.Value[0] - '0'));
            }
        }

        if (display is not null)
        {
            Assert.True(display == calculator.Display, $"{source}: {steps} shows '{calculator.Display}'");
            checks++;
        }

        Assert.True(end == steps.Length && checks > 0, $"Unknown key or no display in {steps}");
    }

    /// <summary>The display without dark positions; one space stays after the sign of an overflow.</summary>
    private static string ReadDisplay(DatamathCalculator calculator)
    {
        var display = calculator.Display;
        Assert.Equal(9, display.Count(character => character != '.'));
        return display[0] is 'C' or 'E' ? $"{display[0]} {display[1..].Trim()}" : display.Trim();
    }

    [GeneratedRegex(@"\[(?<display>[^\]]+)\]|CE|[C0-9.+\-×÷%=]")]
    private static partial Regex Step();
}
