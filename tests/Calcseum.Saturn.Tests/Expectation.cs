using System.Text.Json;

namespace Calcseum.Saturn.Tests;

/// <summary>
/// What a case or a step expects in <c>after</c>. Beside the changed state, it can name:
/// <list type="bullet">
/// <item><c>time</c>: by how many units the time grew. It is always there.</item>
/// <item><c>memory</c>: nibbles that were written, from an address on.</item>
/// <item><c>reads</c>, <c>writes</c>: the addresses of the data, one for each nibble, in any order. The reads of the
/// instruction itself are not in the list.</item>
/// <item><c>calls</c>: the other calls to the devices, for example <c>configure 12345</c>.</item>
/// <item><c>undefined</c>: the address that the processor reported as an undefined code.</item>
/// </list>
/// The runner checks the lists always, so a list that is not there has to be empty.
/// </summary>
internal sealed class Expectation
{
    private readonly Dictionary<string, string> state;
    private readonly Dictionary<int, int> memory;
    private readonly List<string> reads = [];
    private readonly List<string> writes = [];
    private readonly List<string> calls = [];
    private readonly List<string> undefined = [];
    private readonly long time;

    /// <param name="stateBefore">The state before the step.</param>
    /// <param name="memoryBefore">The memory before the step.</param>
    public Expectation(
        Dictionary<string, string> stateBefore, Dictionary<int, int> memoryBefore, Dictionary<string, JsonElement> after)
    {
        state = new(stateBefore);
        memory = new(memoryBefore);
        time = after["time"].GetInt64();
        foreach (var (name, value) in after)
        {
            switch (name)
            {
                case "time":
                    break;
                case "memory":
                    var bus = new TestBus();
                    foreach (var block in value.EnumerateObject())
                    {
                        bus.Load(TestBus.Hex(block.Name), block.Value.GetString()!);
                    }

                    foreach (var (address, nibble) in bus.Memory)
                    {
                        memory[address] = nibble;
                    }

                    break;
                case "reads": AddAll(reads, value); break;
                case "writes": AddAll(writes, value); break;
                case "calls": AddAll(calls, value); break;
                case "undefined": undefined.Add(value.GetString()!); break;
                default:
                    if (!state.ContainsKey(name))
                    {
                        throw new InvalidDataException($"Unknown expectation {name}");
                    }

                    state[name] = ProcessorState.ToText(value);
                    break;
            }
        }
    }

    /// <summary>All differences between the expectation and what happened.</summary>
    /// <param name="codeReads">The addresses of the instruction, or null if the reads are not checked.</param>
    /// <param name="passedTime">By how many units the time grew.</param>
    public IEnumerable<string> FindDifferences(
        SaturnProcessor processor, TestBus bus, IReadOnlyList<int>? codeReads, IEnumerable<int> reported, long passedTime)
    {
        foreach (var (name, actual) in ProcessorState.Read(processor))
        {
            if (state[name] != actual)
            {
                yield return $"{name}: expected {state[name]}, was {actual}";
            }
        }

        if (time != passedTime)
        {
            yield return $"time: expected {time}, was {passedTime}";
        }

        foreach (var address in memory.Keys.Union(bus.Memory.Keys).Order())
        {
            var (expected, actual) = (memory.GetValueOrDefault(address), bus.Memory.GetValueOrDefault(address));
            if (expected != actual)
            {
                yield return $"memory {address:X5}: expected {expected:X1}, was {actual:X1}";
            }
        }

        if (codeReads is not null)
        {
            var code = bus.Reads.Take(codeReads.Count).ToArray();
            if (!code.SequenceEqual(codeReads))
            {
                yield return $"nibbles of the instruction: expected {Join(codeReads)}, was {Join(code)}";
            }

            if (Compare("reads", reads.Order(), Texts(bus.Reads.Skip(codeReads.Count)).Order()) is { } difference)
            {
                yield return difference;
            }
        }

        foreach (var difference in new[]
        {
            Compare("writes", writes.Order(), Texts(bus.Writes).Order()),
            Compare("calls", calls, bus.Calls),
            Compare("undefined", undefined, Texts(reported)),
        })
        {
            if (difference is not null)
            {
                yield return difference;
            }
        }
    }

    private static void AddAll(List<string> list, JsonElement value) =>
        list.AddRange(value.EnumerateArray().Select(item => item.GetString()!));

    private static IEnumerable<string> Texts(IEnumerable<int> addresses) => addresses.Select(address => $"{address:X5}");

    private static string Join(IEnumerable<int> addresses) => string.Join(' ', Texts(addresses));

    private static string? Compare(string name, IEnumerable<string> expected, IEnumerable<string> actual)
    {
        var (left, right) = (string.Join(", ", expected), string.Join(", ", actual));
        return left == right ? null : $"{name}: expected [{left}], was [{right}]";
    }
}
