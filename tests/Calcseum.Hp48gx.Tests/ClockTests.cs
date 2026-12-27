namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-11: setting the clock of the program, hp48gx-hardware.md, sections 6.1 and 12.3.</summary>
public class ClockTests
{
    private const long StepsPerDay = 24 * 60 * 60 * 8192L;

    /// <summary>Section 6.1: 1970-01-01 is day 719528.</summary>
    private const long Day1970 = 719_528 * StepsPerDay;

    private const int EventTime = OwnRom.Ram + 0x58, EventChecksum = OwnRom.Ram + 0x65, SwitchOffTime = OwnRom.Ram + 0x69;
    private const int StepsToEvent = 16;

    /// <summary>TIMER2 before a change.</summary>
    private const int StepsToFirstEvent = 0x50000;

    private static readonly DateTime Date1970 = new(1970, 1, 1);

    [Fact]
    public void SetsTheTimeTheTimerAndTheChecksum()
    {
        var machine = CreateSleeping();
        var clock = new ClockSetting(machine);

        clock.Set(Date1970.AddDays(2).AddSeconds(3));
        clock.Update();

        Assert.Equal(StepsToEvent, machine.ReadRegister(0x38, 8));
        Assert.Equal(Day1970 + (2 * StepsPerDay) + (3 * 8192) + StepsToEvent, ReadNumber(machine, EventTime, 13));
        Assert.Equal(CalculateChecksum(machine), ReadNumber(machine, EventChecksum, 4));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(-365)]
    public void AddsTimeToTheClock(int days)
    {
        var machine = CreateSleeping();
        var clock = new ClockSetting(machine);
        var before = ReadTime(machine);

        clock.Add(TimeSpan.FromDays(days));
        clock.Update();

        Assert.Equal(before + (days * StepsPerDay), ReadTime(machine));
        Assert.Equal(StepsToEvent, machine.ReadRegister(0x38, 8));
        Assert.Equal(CalculateChecksum(machine), ReadNumber(machine, EventChecksum, 4));
    }

    /// <summary>Section 6.1: TIMER2 has a sign, so a time that has passed is negative.</summary>
    [Fact]
    public void TimerThatHasPassedCountsWithItsSign()
    {
        var machine = CreateSleeping();
        machine.WriteRegister(0x38, 0xB, 0xF, 0xF, 0xF, 0xF, 0xF, 0xF, 0xF);
        var clock = new ClockSetting(machine);

        clock.Add(TimeSpan.FromSeconds(1));
        clock.Update();

        Assert.Equal(Day1970 + StepsToFirstEvent + 5 + 8192, ReadTime(machine));
    }

    /// <summary>Section 6.1: only asleep and outside of an interrupt. Section 12.3: RUN and a valid time are needed too.</summary>
    [Theory]
    [InlineData("awake")]
    [InlineData("interrupt")]
    [InlineData("stopped")]
    [InlineData("checksum")]
    [InlineData("no time")]
    public void ChangeWaitsUntilTheProgramAllowsIt(string obstacle)
    {
        var machine = CreateSleeping();
        var clock = new ClockSetting(machine);
        switch (obstacle)
        {
            case "awake":
                machine.Processor.IsAsleep = false;
                break;
            case "interrupt":
                machine.Processor.IsInInterrupt = true;
                break;
            case "stopped":
                machine.WriteRegister(0x2F, 0);
                break;
            case "checksum":
                machine.WriteNibbles(EventChecksum, (int)(ReadNumber(machine, EventChecksum, 1) ^ 1));
                break;
            default:
                machine.WriteNibbles(EventTime, new int[17]);
                break;
        }

        var timer = machine.ReadRegister(0x38, 8);
        var memory = machine.Ram.ToArray();
        clock.Set(Date1970.AddDays(1));
        clock.Update();
        Assert.Equal(timer, machine.ReadRegister(0x38, 8));
        Assert.Equal(memory, machine.Ram.ToArray());

        // The time that passes meanwhile counts.
        machine.Run(1);
        PrepareClock(machine);
        clock.Update();
        Assert.Equal(Day1970 + StepsPerDay + 8192, ReadTime(machine));
    }

    /// <summary>Section 12.3: switched off, the program sleeps with OUT = 0 and INTOFF, and then an interrupt in service does not matter.</summary>
    [Theory]
    [InlineData(0, false, true)]
    [InlineData(0x1FF, false, false)]
    [InlineData(0, true, false)]
    public void InterruptInServiceHoldsAChangeBackUnlessSwitchedOff(int output, bool areKeyInterruptsOn, bool isChanged)
    {
        var machine = CreateSleeping();
        machine.Processor.IsInInterrupt = true;
        machine.Processor.Out = output;
        machine.Processor.AreKeyInterruptsOn = areKeyInterruptsOn;
        var before = ReadTime(machine);
        var clock = new ClockSetting(machine);

        clock.Add(TimeSpan.FromSeconds(1));
        clock.Update();

        Assert.Equal(before + (isChanged ? 8192 : 0), ReadTime(machine));
    }

    [Fact]
    public void WaitingChangesAddUpUntilANewTimeReplacesThem()
    {
        var machine = CreateSleeping();
        var before = ReadTime(machine);
        machine.Processor.IsAsleep = false;
        var clock = new ClockSetting(machine);

        clock.Add(TimeSpan.FromHours(1));
        clock.Update();
        clock.Add(TimeSpan.FromHours(2));
        machine.Processor.IsAsleep = true;
        clock.Update();
        Assert.Equal(before + (StepsPerDay / 8), ReadTime(machine));

        clock.Add(TimeSpan.FromDays(5));
        clock.Set(Date1970);
        clock.Add(TimeSpan.FromDays(1));
        clock.Update();
        Assert.Equal(Day1970 + StepsPerDay, ReadTime(machine));

        // Nothing waits any more.
        var memory = machine.Ram.ToArray();
        machine.WriteRegister(0x38, 9);
        clock.Update();
        Assert.Equal(memory, machine.Ram.ToArray());
        Assert.Equal(9, machine.ReadRegister(0x38));
    }

    /// <summary>50 µs are shorter than a step of TIMER2.</summary>
    [Fact]
    public void TimeBelowAStepIsNotLost()
    {
        var machine = CreateSleeping();
        var before = ReadTime(machine);
        var clock = new ClockSetting(machine);

        for (var i = 0; i < 20_000; i++)
        {
            clock.Add(TimeSpan.FromMicroseconds(50));
            clock.Update();
        }

        Assert.Equal(before + 8192, ReadTime(machine));
    }

    /// <summary>Own choice, section 12.3: the time of the automatic switch-off moves too, but 0 means none.</summary>
    [Theory]
    [InlineData(1, 5_000_000, 5_000_000 + StepsPerDay)]
    [InlineData(-1, StepsPerDay + 7, 7)]
    [InlineData(1, 0, 0)]
    public void SwitchOffMovesWithTheClock(int days, long before, long after)
    {
        var machine = CreateSleeping();
        WriteNumber(machine, SwitchOffTime, 13, before);
        var clock = new ClockSetting(machine);

        clock.Add(TimeSpan.FromDays(days));
        clock.Update();

        Assert.Equal(after, ReadNumber(machine, SwitchOffTime, 13));
    }

    /// <summary>
    /// Section 12.3: after the first change, the original program sleeps with an interrupt in service while it is off. A
    /// second change must still reach it, so that it reports its alarm.
    /// </summary>
    [Theory]
    [InlineData(10)]
    [InlineData(-3600)]
    public void SecondChangeReachesTheSwitchedOffProgram(int secondsToAlarm)
    {
        var noon = new DateTime(2026, 12, 28, 12, 0, 0);
        var program = OriginalProgram.StartWithEmptyStack(noon);
        program.Press("14.3 SPC α α S T O A L A R M ENTER RS(ON)");
        var alarm = noon.AddHours(2.5);

        program.Emulator.SetClock(noon.AddHours(1));
        program.Advance(TimeSpan.FromSeconds(5));
        program = program.CloseAndOpen();
        program.Emulator.SetClock(alarm.AddSeconds(-secondsToAlarm));

        program.Advance(TimeSpan.FromSeconds(Math.Max(secondsToAlarm, 0) + 1));
        Assert.True(program.Emulator.ReadPicture().Annunciators.HasFlag(Hp48gxAnnunciators.Alert));

        program.Advance(TimeSpan.FromSeconds(30));
        program.Press("ON");
        Assert.False(program.Look().IsLight);
    }

    /// <summary>A sleeping program whose clock shows the start of 1970.</summary>
    private static Hp48gxMachine CreateSleeping()
    {
        var machine = Machines.Create();
        PrepareClock(machine);
        return machine;
    }

    private static void PrepareClock(Hp48gxMachine machine)
    {
        machine.Processor.IsAsleep = true;
        machine.Processor.IsInInterrupt = false;
        machine.WriteRegister(0x2F, 1);
        machine.WriteRegister(0x38, 0, 0, 0, 0, 5, 0, 0, 0);
        WriteNumber(machine, EventTime, 13, Day1970 + StepsToFirstEvent);
        WriteNumber(machine, EventChecksum, 4, CalculateChecksum(machine));
    }

    private static long ReadTime(Hp48gxMachine machine) =>
        ReadNumber(machine, EventTime, 13) - machine.ReadRegister(0x38, 8);

    /// <summary>The CRC as the program finds it: with the register of the hardware.</summary>
    private static int CalculateChecksum(Hp48gxMachine machine)
    {
        machine.WriteRegister(0x04, 0, 0, 0, 0);
        for (var i = 0; i < 13; i++)
        {
            machine.Read(EventTime + i);
        }

        return machine.ReadRegister(0x04, 4);
    }

    private static long ReadNumber(Hp48gxMachine machine, int address, int nibbles) =>
        Enumerable.Range(0, nibbles).Sum(i => (long)machine.Fetch(address + i) << (4 * i));

    private static void WriteNumber(Hp48gxMachine machine, int address, int nibbles, long value) =>
        machine.WriteNibbles(address, [.. Enumerable.Range(0, nibbles).Select(i => (int)((value >> (4 * i)) & 0xF))]);
}
