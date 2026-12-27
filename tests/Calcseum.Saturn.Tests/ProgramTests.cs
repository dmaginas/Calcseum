namespace Calcseum.Saturn.Tests;

/// <summary>REQ-02: an own program that runs as a whole.</summary>
public class ProgramTests
{
    [Fact]
    public void ProgramAddsTheNumbersFrom1To100()
    {
        string[] program =
        [
            "05",      // 00000 SETDEC
            "D0",      // 00002 A=0 A        the sum
            "3400100", // 00004 LC(5) 00100
            "D5",      // 0000B B=C A        the last number
            "D2",      // 0000D C=0 A        the number
            "E6",      // 0000F C=C+1 A
            "CA",      // 00011 A=A+C A
            "8A59F",   // 00013 ?B#C A, GOYES 0000F: 00016 - 7
        ];
        const int end = 0x18;
        const int maxSteps = 1000;

        // By the column GX: 97 before the loop, then 100 times 19 + 19 + 37 (the test starts at an odd address), and
        // 19 for each of the 99 jumps.
        const long expectedTime = 97 + (100 * (19 + 19 + 37)) + (99 * 19);
        var bus = new TestBus();
        bus.Load(0, string.Concat(program));
        var processor = new SaturnProcessor(bus);
        var timeBefore = processor.Time;

        for (var i = 0; i < maxSteps && processor.PC != end; i++)
        {
            processor.Step();
        }

        Assert.Equal(end, processor.PC);
        Assert.Equal("0000000000005050", $"{processor.A:X16}");
        Assert.Equal("0000000000000100", $"{processor.C:X16}");
        Assert.Equal(expectedTime, processor.Time - timeBefore);
    }
}
