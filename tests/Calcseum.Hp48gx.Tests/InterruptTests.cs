namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-03: keys, ON, and NINT, hp48gx-hardware.md, sections 2.4 and 5. The timers are in <see cref="TimerTests"/>.</summary>
public class InterruptTests
{
    private const int AllRows = 0x1FF;
    private const int ModulePulled = 8;

    /// <summary>Sections 5.1 and 5.3: which key interrupts and wakes, for OUT and for INTOFF.</summary>
    [Theory]
    [InlineData(Hp48gxKey.Digit5, AllRows, true, true, true)]
    [InlineData(Hp48gxKey.Digit5, AllRows, false, false, true)]
    [InlineData(Hp48gxKey.Digit5, 0x001, true, false, false)]
    [InlineData(Hp48gxKey.On, AllRows, true, true, true)]
    [InlineData(Hp48gxKey.On, 0x000, false, true, true)]
    public void KeyInterruptsAndWakes(Hp48gxKey key, int output, bool areInterruptsOn, bool interrupts, bool wakes)
    {
        foreach (var startsAsleep in new[] { false, true })
        {
            var machine = Machines.Create();
            machine.Processor.Out = output;
            machine.Processor.AreKeyInterruptsOn = areInterruptsOn;
            machine.Processor.IsAsleep = startsAsleep;
            machine.Keys.Set(key, true);

            machine.Step();

            Assert.Equal(interrupts, machine.Processor.IsInInterrupt);
            Assert.Equal(interrupts ? OwnRom.Interrupt : 0, machine.Processor.PC);
            Assert.Equal(startsAsleep && !wakes, machine.Processor.IsAsleep);
        }
    }

    /// <summary>Section 5.2: a key that is held interrupts once, ON again and again.</summary>
    [Theory]
    [InlineData(Hp48gxKey.Digit5, false)]
    [InlineData(Hp48gxKey.On, true)]
    public void HeldKeyInterruptsOnceAndOnRepeats(Hp48gxKey key, bool repeats)
    {
        var machine = Machines.Create();
        machine.Processor.Out = AllRows;
        machine.Keys.Set(key, true);
        machine.Step();

        machine.Processor.IsInInterrupt = false;
        machine.Step();

        Assert.Equal(repeats, machine.Processor.IsInInterrupt);
    }

    /// <summary>Sections 2.4, 5.1, and 5.3: SMP and SWINT pull NINT. It sets MP and does not wake.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void NintInterruptsAndSetsModulePulled(int bit)
    {
        var machine = Machines.Create();
        machine.WriteRegister(0x0E, bit);

        machine.Step();
        Assert.True(machine.Processor.IsInInterrupt);
        Assert.Equal(ModulePulled, machine.Processor.HST);

        machine.Processor.IsInInterrupt = false;
        machine.Processor.IsAsleep = true;
        machine.Step();
        Assert.True(machine.Processor.IsAsleep);
    }

    [Fact]
    public void SleepingProcessorDoesNothingUntilTheEndOfTheTime()
    {
        var machine = Machines.Create();
        machine.Processor.IsAsleep = true;

        machine.Run(1);

        Assert.True(machine.Processor.IsAsleep);
        Assert.Equal(0, machine.Processor.Time);
        Assert.Equal(Hp48gxMachine.UnitsPerSecond, machine.Time);
    }
}
