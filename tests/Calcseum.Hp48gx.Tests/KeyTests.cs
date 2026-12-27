namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-05: matrix and key queue, hp48gx-hardware.md, sections 4.1, 4.2, and 12.1, with programs of our own.</summary>
public class KeyTests
{
    /// <summary>Section 4.1: for each bit of OUT the keys at the bits 5 to 0 of IN.</summary>
    private const string Matrix = """
        - Tick Digit0 Point Space Add
        RightShift A Digit1 Digit2 Digit3 Subtract
        LeftShift Mth Digit4 Digit5 Digit6 Multiply
        Alpha Sin Digit7 Digit8 Digit9 Divide
        - Enter ChangeSign EnterExponent Delete Backspace
        - Cos Tan SquareRoot Power Reciprocal
        - Sto Eval Left Down Right
        - Prg Cst Var Up Nxt
        - B C D E F
        """;

    /// <summary>The first pixel behind the keys in a row of the recorder. It marks the row as used.</summary>
    private const int UsedPixel = 72;

    private static readonly (int X, int Y) RunningPixel = (130, 63);

    /// <summary>The place of each key: bit of IN, bit of OUT. ON has the place that the key viewer gives it.</summary>
    private static readonly Dictionary<Hp48gxKey, (int X, int Y)> Places = CreatePlaces();

    private static readonly Hp48gxRom Viewer = Hp48gxRomFile.Parse(OwnRom.Create()).Rom!;

    [Fact]
    public void MatrixHasAll49Keys() => Assert.Equal(Enum.GetValues<Hp48gxKey>(), Places.Keys.Order());

    [Fact]
    public void EachKeyAloneHasItsPlace()
    {
        foreach (var key in Enum.GetValues<Hp48gxKey>())
        {
            var emulator = new Hp48gxEmulator(Viewer);
            emulator.Press(key);
            Advance(emulator, 20);
            Assert.Equal([Places[key], RunningPixel], Pictures.FindDarkPixels(emulator.ReadPicture()));

            emulator.Release(key);
            Advance(emulator, 100);
            Assert.Equal([RunningPixel], Pictures.FindDarkPixels(emulator.ReadPicture()));
        }
    }

    [Theory]
    [InlineData(Hp48gxKey.Digit5, Hp48gxKey.Digit6)]
    [InlineData(Hp48gxKey.Digit5, Hp48gxKey.F)]
    [InlineData(Hp48gxKey.On, Hp48gxKey.D)]
    public void TwoKeysCombine(Hp48gxKey first, Hp48gxKey second)
    {
        var emulator = new Hp48gxEmulator(Viewer);
        emulator.Press(first);
        emulator.Press(second);

        Advance(emulator, 100);

        Assert.Equal(
            new[] { Places[first], Places[second], RunningPixel }.OrderBy(pixel => (pixel.Y, pixel.X)),
            Pictures.FindDarkPixels(emulator.ReadPicture()));
    }

    /// <summary>Section 4.2: the rows combine by OR, and ON needs none.</summary>
    [Fact]
    public void InputCombinesTheSelectedRows()
    {
        var keys = new KeyMatrix();
        keys.Set(Hp48gxKey.Digit5, true);
        keys.Set(Hp48gxKey.F, true);
        keys.Set(Hp48gxKey.A, true);

        Assert.Equal([0, 0x04, 0x01, 0x10, 0x15], new[] { 0x801, 0x004, 0x100, 0x002, 0x1FF }.Select(keys.Read));
        keys.Set(Hp48gxKey.On, true);
        Assert.Equal([0x8000, 0x8004], new[] { 0x000, 0x004 }.Select(keys.Read));
    }

    [Fact]
    public void ShortPressCountsOnce()
    {
        var emulator = CreateRecorder();
        emulator.Press(Hp48gxKey.Digit7);
        Advance(emulator, 1);
        emulator.Release(Hp48gxKey.Digit7);

        Advance(emulator, 1000);

        Assert.Equal([Hp48gxKey.Digit7], ReadRecord(emulator));
    }

    [Fact]
    public void QuickKeysCountInTheirOrder()
    {
        var emulator = CreateRecorder();
        Hp48gxKey[] keys =
        [
            Hp48gxKey.Digit3, Hp48gxKey.Digit1, Hp48gxKey.Digit4, Hp48gxKey.Digit1, Hp48gxKey.Digit5,
            Hp48gxKey.Digit9, Hp48gxKey.Digit2, Hp48gxKey.Digit6, Hp48gxKey.Digit5, Hp48gxKey.Digit5,
        ];

        Array.ForEach(keys, key => Click(emulator, key));
        Advance(emulator, 1200);

        Assert.Equal(keys, ReadRecord(emulator));
    }

    [Fact]
    public void NextKeyWaits30MillisecondsAfterAPressAnd70AfterARelease()
    {
        var emulator = CreateRecorder();
        Click(emulator, Hp48gxKey.Digit1);
        Click(emulator, Hp48gxKey.Digit2);

        Advance(emulator, 99);
        Assert.Equal([Hp48gxKey.Digit1], ReadRecord(emulator));
        Advance(emulator, 4);
        Assert.Equal([Hp48gxKey.Digit1, Hp48gxKey.Digit2], ReadRecord(emulator));
    }

    /// <summary>The program blocks the interrupts of the keys for about 0.3 s.</summary>
    [Fact]
    public void KeysWaitUntilTheProgramAllowsTheirInterrupt()
    {
        var emulator = CreateRecorder(busyLoops: 43_000);
        Click(emulator, Hp48gxKey.Digit1);
        Click(emulator, Hp48gxKey.Digit2);

        Advance(emulator, 250);
        Assert.Empty(ReadRecord(emulator));
        Advance(emulator, 250);
        Assert.Equal([Hp48gxKey.Digit1, Hp48gxKey.Digit2], ReadRecord(emulator));
    }

    /// <summary>A program that is switched off sleeps with OUT = 0. Then only ON counts, here by an empty row.</summary>
    [Fact]
    public void KeyThatNobodyLooksAtIsDroppedAndDoesNotBlockOn()
    {
        var emulator = CreateRecorder(sleepingOutput: 0);
        Advance(emulator, 10);
        Click(emulator, Hp48gxKey.Digit1);
        emulator.Press(Hp48gxKey.Digit2);
        Click(emulator, Hp48gxKey.On);
        Advance(emulator, 200);
        Assert.Equal([Hp48gxKey.On], ReadRecord(emulator));

        // From now on, the program looks at all keys. The one that is still held stays dropped.
        emulator.Release(Hp48gxKey.Digit2);
        Click(emulator, Hp48gxKey.Digit3);
        Advance(emulator, 200);
        Assert.Equal([Hp48gxKey.On, Hp48gxKey.Digit3], ReadRecord(emulator));
    }

    [Fact]
    public void KeyThatWaitsWhenTheProgramSwitchesOffDoesNotBlockOn()
    {
        var emulator = CreateRecorder(sleepingOutput: 0, busyLoops: 1000);
        Click(emulator, Hp48gxKey.Digit1);
        Click(emulator, Hp48gxKey.On);

        Advance(emulator, 300);

        Assert.Equal([Hp48gxKey.On], ReadRecord(emulator));
    }

    /// <summary>A program that sleeps with an interrupt in service gets no other one, so ON must not wait for it.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnWakesAndIsReleasedAlthoughNoInterruptCanCome(bool startsAsleep)
    {
        var machine = Machines.Create();
        machine.Processor.IsInInterrupt = true;
        machine.Processor.AreKeyInterruptsOn = false;
        machine.Processor.IsAsleep = startsAsleep;
        var queue = new KeyQueue(machine);
        queue.Press(Hp48gxKey.On);
        queue.Release(Hp48gxKey.On);
        if (!startsAsleep)
        {
            // ON goes down too early, and then the program goes to sleep.
            RunQueue(0.4);
            Assert.Equal(0x8000, machine.ReadInput(0));
            machine.Processor.IsAsleep = true;
        }

        RunQueue(0.025);
        Assert.Equal(0x8000, machine.ReadInput(0));
        Assert.False(machine.Processor.IsAsleep);
        RunQueue(0.010);
        Assert.Equal(0, machine.ReadInput(0));

        void RunQueue(double seconds) => Run(machine, queue, seconds);
    }

    /// <summary>ON goes up for one step, and a timer wakes the program in this step. ON still goes down again, and no later key is lost.</summary>
    [Fact]
    public void OnGoesDownAgainAlthoughATimerWakesTheProgram()
    {
        const int allRows = 0x1FF;
        var machine = Machines.Create();
        machine.Processor.IsInInterrupt = true;
        machine.Processor.AreKeyInterruptsOn = false;
        var queue = new KeyQueue(machine);
        queue.Press(Hp48gxKey.On);
        queue.Release(Hp48gxKey.On);
        queue.Press(Hp48gxKey.Digit5);
        Run(machine, queue, 0.1);

        // TIMER1 has expired, and WKE is set.
        machine.WriteRegister(0x37, 8);
        machine.WriteRegister(0x2E, 4);
        machine.Processor.IsAsleep = true;
        queue.Update();
        Assert.Equal(0, machine.ReadInput(0));
        machine.Step();
        Assert.False(machine.Processor.IsAsleep);
        queue.Update();
        Assert.Equal(0x8000, machine.ReadInput(0));

        // The program leaves its interrupt. ON gets its own one and goes up, and the next key follows.
        machine.Processor.IsInInterrupt = false;
        machine.Processor.Out = allRows;
        Run(machine, queue, 0.05);
        Assert.Equal(0, machine.ReadInput(allRows));
        Run(machine, queue, 0.07);
        Assert.NotEqual(0, machine.ReadInput(allRows));
    }

    /// <summary>
    /// A program with an interrupt in service waits for the release of a key. ON goes up after 500 ms, but another key
    /// waits for its interrupt, because a calculation can take longer.
    /// </summary>
    [Theory]
    [InlineData(Hp48gxKey.On, false)]
    [InlineData(Hp48gxKey.Digit5, true)]
    public void OnlyOnGoesUpWithoutItsInterrupt(Hp48gxKey key, bool staysDown)
    {
        const int allRows = 0x1FF;
        var machine = Machines.Create();
        machine.Processor.IsInInterrupt = true;
        var queue = new KeyQueue(machine);
        queue.Press(key);
        queue.Release(key);

        Run(machine, queue, 0.49);
        Assert.NotEqual(0, machine.ReadInput(allRows));
        Run(machine, queue, 0.02);
        Assert.Equal(staysDown, machine.ReadInput(allRows) != 0);
    }

    [Fact]
    public void RepeatedPressAndUnknownReleaseAreIgnored()
    {
        var emulator = CreateRecorder();
        emulator.Release(Hp48gxKey.Digit1);
        emulator.Press(Hp48gxKey.Digit2);
        emulator.Press(Hp48gxKey.Digit2);
        emulator.Release(Hp48gxKey.Digit2);
        Click(emulator, Hp48gxKey.Digit3);

        Advance(emulator, 500);

        Assert.Equal([Hp48gxKey.Digit2, Hp48gxKey.Digit3], ReadRecord(emulator));
    }

    /// <summary>Many short times are as long as one long time.</summary>
    [Fact]
    public void PartsOfTheTimeAreNotLost()
    {
        var emulator = CreateRecorder();
        Click(emulator, Hp48gxKey.Digit1);
        Click(emulator, Hp48gxKey.Digit2);

        for (var i = 0; i < 1_030_000; i++)
        {
            emulator.Advance(TimeSpan.FromTicks(1));
        }

        Assert.Equal([Hp48gxKey.Digit1, Hp48gxKey.Digit2], ReadRecord(emulator));
    }

    private static void Run(Hp48gxMachine machine, KeyQueue queue, double seconds)
    {
        var end = machine.Time + (long)(seconds * Hp48gxMachine.UnitsPerSecond);
        while (machine.Time < end)
        {
            queue.Update();
            machine.Step();
        }
    }

    /// <summary>
    /// A program that sleeps and writes the matrix into the next row of the picture at each interrupt: the pixel
    /// x + 8y is the key at IN bit x and OUT bit y.
    /// </summary>
    private static Hp48gxEmulator CreateRecorder(int sleepingOutput = 0x1FF, int busyLoops = 0)
    {
        const int record = 0x00300;
        var rom = OwnRom.CreateWithDisplay().Add("1F", "00008").Add(OwnRom.MaskKeys).LoadC(busyLoops, 5);

        // C=C-1 A until it falls below 0. Then OUT, INTON, and sleep.
        var busy = rom.Here;
        rom.Add("CE").GotoIf("5", busy).LoadC(sleepingOutput, 3).Add(OwnRom.SetOutput, "8080");
        var sleep = rom.Here;
        rom.Add(OwnRom.Sleep).Goto(sleep);

        rom.At(OwnRom.Interrupt).Goto(record).At(record).LoadC(1, 5);
        var nextRow = rom.Here;
        // B keeps OUT. DAT1=C with the byte of the keys, D1=D1+ 2, then the next bit of OUT.
        rom.Add("D5", OwnRom.SetOutput, OwnRom.ReadInputToC, "14D", "171", "C5", "D9").GotoIf("808A9", nextRow);
        // The mark of the row, and D1=D1+ 16 to the next one.
        rom.LoadC(1, 1).Add("15D0", "17F").LoadC(0x1FF, 3).Add(OwnRom.SetOutput);
        // ON would interrupt again, so wait until it is up.
        var waitForOn = rom.Here;
        rom.Add(OwnRom.ReadInputToC).GotoIf("808BF", waitForOn).Add(OwnRom.ReturnFromInterrupt);
        return new Hp48gxEmulator(rom.ToRom());
    }

    /// <summary>The first key of each row that the program has written. A row without a key is ON.</summary>
    private static List<Hp48gxKey> ReadRecord(Hp48gxEmulator emulator)
    {
        var picture = emulator.ReadPicture();
        var keys = new List<Hp48gxKey>();
        for (var y = 0; y < Hp48gxPicture.Height && picture[UsedPixel, y]; y++)
        {
            var down = Places.Where(place => place.Key != Hp48gxKey.On && picture[place.Value.X + (8 * place.Value.Y), y]).ToList();
            keys.Add(down.Count == 0 ? Hp48gxKey.On : Assert.Single(down).Key);
        }

        return keys;
    }

    private static void Click(Hp48gxEmulator emulator, Hp48gxKey key)
    {
        emulator.Press(key);
        emulator.Release(key);
    }

    private static void Advance(Hp48gxEmulator emulator, int milliseconds) =>
        emulator.Advance(TimeSpan.FromMilliseconds(milliseconds));

    private static Dictionary<Hp48gxKey, (int X, int Y)> CreatePlaces()
    {
        var places = new Dictionary<Hp48gxKey, (int X, int Y)> { [Hp48gxKey.On] = (15, 9) };
        foreach (var (y, row) in Matrix.Split('\n').Index())
        {
            foreach (var (column, name) in row.Trim().Split(' ').Index())
            {
                if (name != "-")
                {
                    places.Add(Enum.Parse<Hp48gxKey>(name), (5 - column, y));
                }
            }
        }

        return places;
    }
}
