using System.Globalization;
using System.Text.Json;

namespace Calcseum.Saturn.Tests;

/// <summary>The state of a processor under the names of the case file, as text.</summary>
internal static class ProcessorState
{
    private const int ScratchRegisters = 5;
    private const int StackLevels = 8;

    /// <summary>All of the state except the time.</summary>
    public static Dictionary<string, string> Read(SaturnProcessor processor)
    {
        var state = new Dictionary<string, string>
        {
            ["A"] = $"{processor.A:X16}",
            ["B"] = $"{processor.B:X16}",
            ["C"] = $"{processor.C:X16}",
            ["D"] = $"{processor.D:X16}",
            ["D0"] = $"{processor.D0:X5}",
            ["D1"] = $"{processor.D1:X5}",
            ["PC"] = $"{processor.PC:X5}",
            ["P"] = $"{processor.P:X1}",
            ["ST"] = $"{processor.ST:X4}",
            ["HST"] = $"{processor.HST:X1}",
            ["carry"] = processor.Carry ? "1" : "0",
            ["mode"] = processor.IsDecimal ? "DEC" : "HEX",
            ["out"] = $"{processor.Out:X3}",
            ["stack"] = string.Join(' ', Enumerable.Range(0, StackLevels).Select(i => $"{processor.ReturnStack[i]:X5}")),
            ["isAsleep"] = processor.IsAsleep.ToString(),
            ["isInInterrupt"] = processor.IsInInterrupt.ToString(),
            ["areKeyInterruptsOn"] = processor.AreKeyInterruptsOn.ToString(),
            ["keyInterruptState"] = processor.KeyInterruptState.ToString(),
        };
        for (var i = 0; i < ScratchRegisters; i++)
        {
            state[$"R{i}"] = $"{processor.R[i]:X16}";
        }

        return state;
    }

    /// <summary>The value of the case file in the form of <see cref="Read"/>.</summary>
    public static string ToText(JsonElement value) => value.ValueKind == JsonValueKind.Array
        ? string.Join(' ', value.EnumerateArray().Select(level => level.GetString()))
        : value.ToString();

    public static void Write(SaturnProcessor processor, string name, string value)
    {
        switch (name)
        {
            case "A": processor.A = Register(value); break;
            case "B": processor.B = Register(value); break;
            case "C": processor.C = Register(value); break;
            case "D": processor.D = Register(value); break;
            case "R0" or "R1" or "R2" or "R3" or "R4": processor.R[name[1] - '0'] = Register(value); break;
            case "D0": processor.D0 = TestBus.Hex(value); break;
            case "D1": processor.D1 = TestBus.Hex(value); break;
            case "PC": processor.PC = TestBus.Hex(value); break;
            case "P": processor.P = TestBus.Hex(value); break;
            case "ST": processor.ST = TestBus.Hex(value); break;
            case "HST": processor.HST = TestBus.Hex(value); break;
            case "carry": processor.Carry = value == "1"; break;
            case "mode": processor.IsDecimal = value == "DEC"; break;
            case "out": processor.Out = TestBus.Hex(value); break;
            case "stack":
                var levels = value.Split(' ');
                for (var i = 0; i < StackLevels; i++)
                {
                    processor.ReturnStack[i] = TestBus.Hex(levels[i]);
                }

                break;
            case "isAsleep": processor.IsAsleep = bool.Parse(value); break;
            case "isInInterrupt": processor.IsInInterrupt = bool.Parse(value); break;
            case "areKeyInterruptsOn": processor.AreKeyInterruptsOn = bool.Parse(value); break;
            case "keyInterruptState": processor.KeyInterruptState = Enum.Parse<KeyInterruptState>(value); break;
            default: throw new InvalidDataException($"Unknown state {name}");
        }
    }

    private static ulong Register(string value) =>
        ulong.Parse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
}
