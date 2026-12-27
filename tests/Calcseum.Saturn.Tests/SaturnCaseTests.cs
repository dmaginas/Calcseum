using System.Text.Json;

namespace Calcseum.Saturn.Tests;

/// <summary>REQ-02: runs the cases of <see cref="SaturnCaseFile"/>.</summary>
public class SaturnCaseTests
{
    /// <summary>Not 0, so that a time that is set instead of added shows.</summary>
    private const long TimeBefore = 1000;

    public static TheoryData<string> Groups => [.. SaturnCaseFile.Instance.Cases.Select(item => item.Group).Distinct()];

    [Theory]
    [MemberData(nameof(Groups))]
    public void ProcessorBehavesAsTheDocumentSays(string group)
    {
        var failures = new List<string>();
        foreach (var item in SaturnCaseFile.Instance.Cases.Where(item => item.Group == group))
        {
            // One failed variant for each case is enough to find the cause.
            var failure = (
                from carry in Variants(item, "carry", "0", "1")
                from mode in Variants(item, "mode", "HEX", "DEC")
                let differences = Run(item, carry, mode)
                where differences.Count > 0
                select $"{item.Name} ({item.Code}, carry {carry}, {mode}, before {JsonSerializer.Serialize(item.Before)}; {item.Source}): {string.Join("; ", differences)}")
                .FirstOrDefault();
            if (failure is not null)
            {
                failures.Add(failure);
            }
        }

        Assert.True(failures.Count == 0, $"{failures.Count} cases differ:\n{string.Join('\n', failures.Take(100))}");
    }

    [Fact]
    public void EachCaseHasOneFormAndItsOwnContent()
    {
        var cases = SaturnCaseFile.Instance.Cases;

        Assert.All(cases, item => Assert.True(item.After is null != item.Steps is null, item.Name));
        Assert.All(cases, item => Assert.NotEmpty(item.Source));
        Assert.All(
            cases.SelectMany(item => item.Steps?.Select(step => step.After) ?? [item.After!]),
            after => Assert.True(after.ContainsKey("PC") && after.ContainsKey("time")));
    }

    private static string[] Variants(SaturnCase item, string name, params string[] all) =>
        item.Before?.TryGetValue(name, out var value) == true ? [ProcessorState.ToText(value)] : all;

    private static List<string> Run(SaturnCase item, string carry, string mode)
    {
        var bus = new TestBus();
        var processor = new SaturnProcessor(bus);
        var reported = new List<int>();
        processor.UndefinedCodeFound += reported.Add;
        foreach (var (name, value) in SaturnCaseFile.Instance.Start.Concat(item.Before ?? []))
        {
            ProcessorState.Write(processor, name, ProcessorState.ToText(value));
        }

        ProcessorState.Write(processor, "carry", carry);
        ProcessorState.Write(processor, "mode", mode);
        processor.Time = TimeBefore;
        bus.Set(item.Bus ?? new BusSettings());
        bus.Load(processor.PC, item.Code);

        // With steps, the code is a program, and an interrupt can lead to another place. So only one instruction
        // alone shows which nibbles it reads.
        var start = processor.PC;
        int[]? codeReads = item.Steps is null
            ? [.. Enumerable.Range(0, item.Code.Length).Select(i => (start + i) & TestBus.AddressMask)]
            : null;
        var differences = new List<string>();
        var number = 0;
        foreach (var step in item.Steps ?? [new SaturnCaseStep(item.After!)])
        {
            number++;
            bus.Set(step.Bus ?? new BusSettings());
            bus.ClearLog();
            reported.Clear();
            var expectation = new Expectation(ProcessorState.Read(processor), bus.Memory, step.After);
            var time = processor.Time;
            for (var i = 0; i < step.Count; i++)
            {
                processor.Step();
            }

            differences.AddRange(expectation
                .FindDifferences(processor, bus, codeReads, reported, processor.Time - time)
                .Select(difference => item.Steps is null ? difference : $"step {number}: {difference}"));
            if (differences.Count > 0)
            {
                break;
            }
        }

        return differences;
    }
}
