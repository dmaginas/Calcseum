namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-03: the timers, hp48gx-hardware.md, sections 2.6 and 12.2.</summary>
public class TimerTests
{
    private const int Run = 1, Interrupt = 2, Wake = 4, Request = 8;

    [Fact]
    public void TimersCount16And8192StepsInASecond()
    {
        var machine = CreateSleeping();
        machine.WriteRegister(0x37, 0xF);
        machine.WriteRegister(0x38, 0xF, 0xF, 0xF, 0xF, 0xF, 0xF, 0xF, 0xF);
        machine.WriteRegister(0x2F, Run);

        machine.Run(0.5);
        Assert.Equal((0x7, 0xEFFF), (machine.ReadRegister(0x37), machine.ReadRegister(0x38, 4)));
        machine.Run(0.5);
        Assert.Equal((0xF, 0xDFFF), (machine.ReadRegister(0x37), machine.ReadRegister(0x38, 4)));
        Assert.Equal(0xFFFF, machine.ReadRegister(0x3C, 4));
    }

    /// <summary>The same speed as asleep, apart from the last instruction.</summary>
    [Fact]
    public void TimersRunWhileTheProcessorWorks()
    {
        var machine = Machines.Create();
        machine.WriteRegister(0x38, 0, 0, 0, 4);
        machine.WriteRegister(0x2F, Run);

        machine.Run(1);

        Assert.Equal(0x4000 - 8192, machine.ReadRegister(0x38, 4));
    }

    [Fact]
    public void TimersStandStillWithoutRun()
    {
        var machine = CreateSleeping();
        machine.WriteRegister(0x37, 5);
        machine.WriteRegister(0x38, 5);
        machine.WriteRegister(0x2E, Run);

        machine.Run(1);

        Assert.Equal((5, 5), (machine.ReadRegister(0x37), machine.ReadRegister(0x38, 8)));
    }

    /// <summary>The event is the highest bit: 7 in TIMER1 comes after 8 steps, and 7 in TIMER2 too.</summary>
    [Theory]
    [InlineData(0x2E, 0x37, 16)]
    [InlineData(0x2F, 0x38, 8192)]
    public void EventComesAtTheHighestBit(int control, int value, int stepsPerSecond)
    {
        var machine = CreateSleeping();
        machine.WriteRegister(0x38, 0xF, 0xF, 1);
        machine.WriteRegister(value, value == 0x37 ? [7] : [7, 0, 0]);
        machine.WriteRegister(0x2F, Run);
        machine.WriteRegister(control, Run | Wake);

        machine.Run(7.0 / stepsPerSecond);
        Assert.True(machine.Processor.IsAsleep);
        Assert.Equal(0, machine.ReadRegister(control) & Request);

        machine.Run(1.5 / stepsPerSecond);
        Assert.False(machine.Processor.IsAsleep);
        Assert.Equal(Request, machine.ReadRegister(control) & Request);
    }

    /// <summary>SRQ needs INT or WKE, and it cannot be written.</summary>
    [Theory]
    [InlineData(Interrupt, Interrupt | Request)]
    [InlineData(Wake, Wake | Request)]
    [InlineData(Request | Run, Run)]
    public void RequestNeedsASwitch(int written, int read)
    {
        var machine = Machines.Create();
        machine.WriteRegister(0x37, 8);
        machine.WriteRegister(0x2E, written);

        Assert.Equal(read, machine.ReadRegister(0x2E));
    }

    /// <summary>INT: awake it interrupts. Asleep only WKE wakes, and then INT comes first.</summary>
    [Theory]
    [InlineData(false, Interrupt, false, true)]
    [InlineData(false, Wake, false, false)]
    [InlineData(true, Interrupt, true, false)]
    [InlineData(true, Wake, false, false)]
    [InlineData(true, Interrupt | Wake, false, true)]
    public void TimerInterruptsAndWakes(bool startsAsleep, int control, bool isAsleep, bool isInInterrupt)
    {
        foreach (var (controlOffset, highestNibble) in new[] { (0x2E, 0x37), (0x2F, 0x3F) })
        {
            var machine = Machines.Create();
            machine.Processor.IsAsleep = startsAsleep;
            machine.WriteRegister(highestNibble, 8);
            machine.WriteRegister(controlOffset, control);

            machine.Step();

            Assert.Equal((isAsleep, isInInterrupt), (machine.Processor.IsAsleep, machine.Processor.IsInInterrupt));
        }
    }

    [Fact]
    public void FirstDataTransferAfterTheWakeUpClearsWake()
    {
        var machine = CreateSleeping();
        machine.WriteRegister(0x37, 8);
        machine.WriteRegister(0x2E, Wake);
        // A jump to the next code, then C=DAT0 B.
        machine.WriteNibbles(0x80000, 6, 3, 0, 0, 1, 4, 0xE);
        machine.Processor.PC = 0x80000;

        machine.Step();
        Assert.Equal(Wake | Request, machine.ReadRegister(0x2E));
        machine.Step();
        Assert.Equal(0, machine.ReadRegister(0x2E));
    }

    /// <summary>The first transfer sets WKE again: it stays.</summary>
    [Fact]
    public void NewWakeSwitchStays()
    {
        var machine = CreateSleeping();
        machine.WriteRegister(0x37, 8);
        machine.WriteRegister(0x2E, Wake);
        // DAT0=C with one nibble.
        machine.WriteNibbles(0x80000, 1, 5, 0xC, 0);
        machine.Processor.PC = 0x80000;
        machine.Processor.D0 = 0x0012E;
        machine.Processor.C = Wake;

        machine.Step();

        Assert.Equal(Wake | Request, machine.ReadRegister(0x2E));
    }

    private static Hp48gxMachine CreateSleeping()
    {
        var machine = Machines.Create();
        machine.Processor.IsAsleep = true;
        return machine;
    }
}
