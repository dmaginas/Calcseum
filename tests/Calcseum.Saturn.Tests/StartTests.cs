namespace Calcseum.Saturn.Tests;

/// <summary>REQ-02: the state after a hardware reset, hp48gx-processor.md, section Start.</summary>
public class StartTests
{
    private static readonly Dictionary<string, string> Expected = new()
    {
        ["A"] = "0000000000000000",
        ["B"] = "0000000000000000",
        ["C"] = "0000000000000000",
        ["D"] = "0000000000000000",
        ["R0"] = "0000000000000000",
        ["R1"] = "0000000000000000",
        ["R2"] = "0000000000000000",
        ["R3"] = "0000000000000000",
        ["R4"] = "0000000000000000",
        ["D0"] = "00000",
        ["D1"] = "00000",
        ["PC"] = "00000",
        ["P"] = "0",
        ["ST"] = "0000",
        ["HST"] = "0",
        ["carry"] = "0",
        ["mode"] = "HEX",
        ["out"] = "000",
        ["stack"] = "00000 00000 00000 00000 00000 00000 00000 00000",
        ["isAsleep"] = "False",
        ["isInInterrupt"] = "False",
        ["areKeyInterruptsOn"] = "True",
        ["keyInterruptState"] = "Waiting",
    };

    [Fact]
    public void NewProcessorHasTheStateOfTheStart()
    {
        Assert.Equal(Expected, ProcessorState.Read(new SaturnProcessor(new TestBus())));
    }

    [Fact]
    public void ResetRestoresTheStartAndResetsTheDevices()
    {
        var bus = new TestBus();
        var processor = new SaturnProcessor(bus);
        foreach (var (name, value) in SaturnCaseFile.Instance.Start)
        {
            ProcessorState.Write(processor, name, ProcessorState.ToText(value));
        }

        processor.Carry = true;
        processor.IsDecimal = true;
        processor.IsAsleep = true;
        processor.IsInInterrupt = true;
        processor.AreKeyInterruptsOn = false;
        processor.KeyInterruptState = KeyInterruptState.Served;
        processor.Time = 1000;
        processor.WasNintActive = true;
        processor.WasOnActive = true;
        bus.ClearLog();

        processor.Reset();

        Assert.Equal(Expected, ProcessorState.Read(processor));
        Assert.Equal(0, processor.Time);
        Assert.False(processor.WasNintActive);
        Assert.False(processor.WasOnActive);
        Assert.Single(bus.Calls, call => call == "reset");
    }
}
