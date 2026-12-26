using System.Text.RegularExpressions;

namespace Calcseum.CasioMg880.Tests;

/// <summary>
/// Presses keys that are written as in mg880-behaviour.md. A display in brackets is expected at this point, with the
/// signs that are lit after a colon: <c>23++[23.:K]12=[35.:K]</c>. Spaces do not count, except between <c>E</c> and its
/// number.
/// </summary>
internal static partial class Keys
{
    private static readonly Dictionary<string, Mg880Key> Names = new()
    {
        ["."] = Mg880Key.DecimalPoint,
        ["+"] = Mg880Key.Add,
        ["-"] = Mg880Key.Subtract,
        ["×"] = Mg880Key.Multiply,
        ["÷"] = Mg880Key.Divide,
        ["%"] = Mg880Key.Percent,
        ["="] = Mg880Key.Equals,
        ["MR"] = Mg880Key.MemoryRecall,
        ["M+"] = Mg880Key.MemoryAdd,
        ["M-"] = Mg880Key.MemorySubtract,
        ["C"] = Mg880Key.Clear,
        ["AC"] = Mg880Key.AllClear,
        ["GAME"] = Mg880Key.Game,
    };

    /// <summary>Presses the keys on a new calculator and checks each display in brackets.</summary>
    /// <param name="name">Names the case in the message of a failure, together with the steps.</param>
    public static void AssertDisplays(string name, string steps)
    {
        var simulator = new Mg880Simulator(() => 0);
        var end = 0;
        var checks = 0;
        foreach (Match step in Step().Matches(steps))
        {
            Assert.True(string.IsNullOrWhiteSpace(steps[end..step.Index]), $"{name}: {steps} has an unknown key");
            end = step.Index + step.Length;
            if (step.Groups["display"] is { Success: true } expected)
            {
                Assert.True(
                    simulator.Display.Count(character => character != '.') == 8,
                    $"{name}: {steps} does not show 8 positions after {steps[..end]}");
                var actual = ReadDisplay(simulator);
                Assert.True(expected.Value == actual, $"{name}: {steps} shows {actual} after {steps[..end]}");
                checks++;
            }
            else
            {
                simulator.Press(Names.TryGetValue(step.Value, out var key) ? key : Mg880Key.Digit0 + (step.Value[0] - '0'));
            }
        }

        Assert.True(end == steps.Length, $"{name}: {steps} has an unknown key at the end");
        Assert.True(checks > 0, $"{name}: {steps} has no display");
    }

    /// <summary>The display without dark positions; one space stays after <c>E</c>.</summary>
    private static string ReadDisplay(Mg880Simulator simulator)
    {
        var display = simulator.Display;
        var signs = (simulator.HasMemory ? "M" : "") + (simulator.HasConstant ? "K" : "");
        return (display[0] == 'E' ? $"E {display[1..].Trim()}" : display.Trim()) + (signs.Length > 0 ? ":" + signs : "");
    }

    [GeneratedRegex(@"\[(?<display>[^\]]+)\]|GAME|MR|M\+|M-|AC|[C0-9.+\-×÷%=]")]
    private static partial Regex Step();
}
