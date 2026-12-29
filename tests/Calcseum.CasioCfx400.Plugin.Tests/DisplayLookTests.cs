using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using static Calcseum.CasioCfx400.Plugin.Tests.LookTests;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>
/// REQ-20 of the story "Users see a Casio CFX-400 true to the device": the LCD lights its segments only at the places
/// of cfx400-look.md, Display. The letters are the usual names of the segments: a at the top, b and c on the right, d
/// at the bottom, e and f on the left, g in the middle. All places are in the units of cfx400-look.md.
/// </summary>
public sealed class DisplayLookTests
{
    private const double Upper = 70.5;
    private const double UpperHeight = 23;

    /// <summary>The calculator places of M p. 7: centres from x 107 at a distance of 21.4, 15 wide, y 101 to 134.</summary>
    private static readonly double[] CalculatorCenters = [.. Enumerable.Range(0, 8).Select(i => 107 + (21.4 * i))];

    /// <summary>Hours, minutes, and seconds of W: 16 wide, y 106.5 to 144.</summary>
    private static readonly double[] TimeCenters = [84, 115.5, 159.5, 190.5, 236.5, 264];

    /// <summary>Month and date of W in the upper row, 14 wide; the exponent uses the places of the date (own choice).</summary>
    private static readonly double[] DateCenters = [198, 214.5, 240, 258.5];

    private static readonly Rect[] DayFields = [new(80, Upper, 17, UpperHeight), new(110, Upper, 17, UpperHeight)];

    private readonly LiquidCrystalDisplay _display = OpenDisplay();

    [AvaloniaTheory]
    [InlineData('0', "abcdef")]
    [InlineData('1', "bc")]
    [InlineData('2', "abdeg")]
    [InlineData('3', "abcdg")]
    [InlineData('4', "bcfg")]
    [InlineData('5', "acdfg")]
    [InlineData('6', "acdefg")]
    [InlineData('7', "abcf")]
    [InlineData('8', "abcdefg")]
    [InlineData('9', "abcdfg")]
    [InlineData('A', "abcefg")] // The hex digits A b C d E F (cfx400-behaviour.md, Base-n)
    [InlineData('b', "cdefg")]
    [InlineData('C', "adef")]
    [InlineData('d', "bcdeg")]
    [InlineData('E', "adefg")]
    [InlineData('F', "aefg")]
    public void CalculatorDigitLightsItsSegments(char digit, string expected)
    {
        for (var place = 0; place < 8; place++)
        {
            var frame = Show(Calculator(digit + "." + new string(' ', 7 - place)));
            for (var other = 0; other < 8; other++)
            {
                var box = new Rect(CalculatorCenters[other] - 7.5, 101, 15, 33);
                var lit = LitSegments(frame, box, 1.2);
                var point = frame.IsDark(CalculatorCenters[other] + 11, 132.5);
                Assert.Equal(other == place ? expected.Order() : [], lit);
                Assert.Equal(other == place, point);
            }
        }
    }

    /// <summary>M p. 7: the minus at x 72 to 79, y 117; the E of an error at the left of the lower row (own choice).</summary>
    [AvaloniaFact]
    public void MinusAndErrorStandAtTheLeft()
    {
        var frame = Show(Calculator("-5."));
        Assert.True(frame.IsDark(75.5, 117));
        Assert.Equal("acdfg", string.Concat(LitSegments(frame, new Rect(CalculatorCenters[7] - 7.5, 101, 15, 33), 1.2)));

        frame = Show(Calculator("0.") with { IsError = true });
        Assert.Equal("adefg", string.Concat(LitSegments(frame, new Rect(68, 101, 12, 33), 1.2)));
        Assert.Equal("abcdef", string.Concat(LitSegments(frame, new Rect(CalculatorCenters[7] - 7.5, 101, 15, 33), 1.2)));
    }

    /// <summary>
    /// M p. 7: the exponent with its minus, M and K one above the other at the left, the key function indicator with the
    /// word KEY below it, and the angle unit in the indicator row (cfx400-look.md, Display).
    /// </summary>
    [AvaloniaFact]
    public void SignsStandAtTheirPlaces()
    {
        var frame = Show(new Cfx400Display("1.", "-99", false, true, true, Cfx400AngleUnit.Deg, Cfx400KeyPosition.F1));

        Assert.True(frame.IsDark(229.5, 82)); // The minus of the exponent, at the dash of the date
        foreach (var center in DateCenters[2..])
        {
            Assert.Equal("abcdfg", string.Concat(LitSegments(frame, new Rect(center - 7, Upper, 14, UpperHeight), 1)));
        }

        AssertNear(new Rect(75, 69, 5, 7), frame.FindDrawing(new Rect(73, 67, 9, 13.5), 60), "M");
        AssertNear(new Rect(75, 82, 5, 6), frame.FindDrawing(new Rect(73, 80, 9, 10), 60), "K");
        AssertNear(new Rect(154, 68, 29, 15), frame.FindDrawing(new Rect(150, 64, 37, 21), 60), "KEY box");
        var word = frame.FindDrawing(new Rect(150, 85, 37, 8), 60);
        Assert.Equal(168.5, word.Center.X, 1.0);
        Assert.Equal(88.5, word.Center.Y, 1.0);

        // F1 lights the upper left quarter of the indicator (M p. 7, p. 8).
        Assert.True(frame.IsDark(161, 72));
        Assert.False(frame.IsDark(161, 79.5));
        Assert.False(frame.IsDark(176, 72));
        Assert.False(frame.IsDark(176, 79.5));

        AssertWord(frame, 127, "DEG");
    }

    /// <summary>
    /// Decided 2026-12-28: in the base-n mode, the base word stands in the place of the angle unit, in the same size; no
    /// unit, no exponent, no M.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(Cfx400Base.Dec)]
    [InlineData(Cfx400Base.Bin)]
    [InlineData(Cfx400Base.Oct)]
    [InlineData(Cfx400Base.Hex)]
    public void BaseStandsInThePlaceOfTheUnit(Cfx400Base numberBase)
    {
        var unit = new Rect(108, 42, 40, 16);
        var degrees = Show(Calculator("1F.")).FindDrawing(unit, 60);
        var frame = Show(new Cfx400Display("1F.", "", false, true, false, Cfx400AngleUnit.Deg, Cfx400KeyPosition.Inv, numberBase));

        AssertWord(frame, 127, numberBase.ToString().ToUpperInvariant());
        Assert.Equal(degrees.Height, frame.FindDrawing(unit, 60).Height, 0.5);
        Assert.Equal(default, frame.FindDrawing(new Rect(73, 67, 9, 13.5), 60)); // No M
        Assert.True(frame.IsDark(176, 79.5)); // INV: the lower right quarter
    }

    /// <summary>
    /// cfx400-look.md, Display, after W: the day and the date in the upper row, hours, minutes, and seconds in the lower
    /// row with the colon, PM in the indicator row.
    /// </summary>
    [AvaloniaFact]
    public void TimeLightsItsPlaces()
    {
        var frame = Show(Time(new Cfx400Time("SU", "88-88", "88:88", "88", "PM", null)));
        foreach (var center in TimeCenters)
        {
            Assert.Equal("abcdefg", string.Concat(LitSegments(frame, new Rect(center - 8, 106.5, 16, 37.5), 1.5)));
        }

        foreach (var center in DateCenters)
        {
            Assert.Equal("abcdefg", string.Concat(LitSegments(frame, new Rect(center - 7, Upper, 14, UpperHeight), 1)));
        }

        Assert.True(frame.IsDark(229.5, 82)); // Dash
        Assert.True(frame.IsDark(137, 116)); // Colon
        Assert.True(frame.IsDark(137, 133));
        AssertWord(frame, 96, "PM");

        frame = Show(Time(new Cfx400Time("SU", "1-11", "11:11", "11", "", null)));
        Assert.All(TimeCenters, center => Assert.Equal(
            "bc", string.Concat(LitSegments(frame, new Rect(center - 8, 106.5, 16, 37.5), 1.5))));
        Assert.Equal(default, frame.FindDrawing(new Rect(80, 42, 30, 16), 60)); // No PM in 24 hours
    }

    /// <summary>
    /// REQ-11: AL and the alarm time stand at the places of the day and the hours, the current time at those of the date,
    /// with a colon for the dash (cfx400-look.md, Display, after M p. 5).
    /// </summary>
    [AvaloniaFact]
    public void AlarmLightsItsPlaces()
    {
        var frame = Show(Calculator("") with { Alarm = new Cfx400Alarm("88:88", "88:88", "AM", null) });
        Assert.All(DateCenters, center => Assert.Equal(
            "abcdefg", string.Concat(LitSegments(frame, new Rect(center - 7, Upper, 14, UpperHeight), 1))));
        Assert.All(TimeCenters[..4], center => Assert.Equal(
            "abcdefg", string.Concat(LitSegments(frame, new Rect(center - 8, 106.5, 16, 37.5), 1.5))));
        Assert.All(TimeCenters[4..], center => Assert.Empty(LitSegments(frame, new Rect(center - 8, 106.5, 16, 37.5), 1.5)));
        Assert.False(frame.IsDark(229.5, 82)); // No dash
        Assert.True(frame.IsDark(229.5, 77));
        Assert.True(frame.IsDark(229.5, 87));
        Assert.True(frame.IsDark(137, 116));
        Assert.True(frame.IsDark(137, 133));
        Assert.Equal("def", string.Concat(LitSegments(frame, DayFields[1], 1))); // L
        AssertWord(frame, 96, "AM");

        frame = Show(Calculator("") with { Alarm = new Cfx400Alarm("8:11", "8:11", "", null) });
        Assert.Empty(LitSegments(frame, new Rect(DateCenters[0] - 7, Upper, 14, UpperHeight), 1));
        Assert.Empty(LitSegments(frame, new Rect(TimeCenters[0] - 8, 106.5, 16, 37.5), 1.5));
        Assert.Equal(default, frame.FindDrawing(new Rect(80, 42, 30, 16), 60)); // No AM in 24 hours
    }

    /// <summary>
    /// REQ-14: ST at the places of the day, the 1/100 s at those of the day digits of the date, the time at the places of
    /// the time, and SPLIT in the indicator row (cfx400-look.md, Display, after M p. 6).
    /// </summary>
    [AvaloniaFact]
    public void StopwatchLightsItsPlaces()
    {
        var frame = Show(Stopwatch(new Cfx400StopwatchTime("88", "88:88", "88", IsSplit: true)));
        Assert.All(DateCenters[2..], center => Assert.Equal(
            "abcdefg", string.Concat(LitSegments(frame, new Rect(center - 7, Upper, 14, UpperHeight), 1))));
        Assert.All(DateCenters[..2], center => Assert.Empty(
            LitSegments(frame, new Rect(center - 7, Upper, 14, UpperHeight), 1)));
        Assert.All(TimeCenters, center => Assert.Equal(
            "abcdefg", string.Concat(LitSegments(frame, new Rect(center - 8, 106.5, 16, 37.5), 1.5))));
        Assert.False(frame.IsDark(229.5, 82)); // No dash
        Assert.True(frame.IsDark(137, 116));
        Assert.True(frame.IsDark(137, 133));
        Assert.Equal("acdf", string.Concat(LitSegments(frame, DayFields[0], 1))); // S, whose middle has a gap
        AssertWord(frame, 203, "SPLIT");

        frame = Show(Stopwatch(new Cfx400StopwatchTime("01", "0:00", "00", IsSplit: false)));
        Assert.Equal("abcdef", string.Concat(LitSegments(frame, new Rect(DateCenters[2] - 7, Upper, 14, UpperHeight), 1)));
        Assert.Equal("bc", string.Concat(LitSegments(frame, new Rect(DateCenters[3] - 7, Upper, 14, UpperHeight), 1)));
        Assert.Empty(LitSegments(frame, new Rect(TimeCenters[0] - 8, 106.5, 16, 37.5), 1.5));
        Assert.Equal(default, frame.FindDrawing(new Rect(80, 42, 142, 16), 60)); // An empty indicator row
    }

    /// <summary>
    /// REQ-16, own choice: the light turns the pane and the indicator row yellow, and the segments stay as they are.
    /// </summary>
    [AvaloniaFact]
    public void LightTurnsThePaneYellow()
    {
        var time = Time(new Cfx400Time("SU", "6-30", "10:58", "50", "PM", null));
        var area = LiquidCrystalDisplay.Pane.Deflate(1);
        var dark = Show(time);
        var (pane, row, segments) = (dark.At(65, 100), dark.At(65, 50), dark.FindDark(area).ToList());
        Assert.Equal(Color.Parse("#DADBC8"), pane);
        Assert.Equal(Color.Parse("#CFCDB4"), row);

        var lit = Show(time with { IsLit = true });
        Assert.Equal(Color.Parse("#F5DC82"), lit.At(65, 100));
        Assert.Equal(Color.Parse("#EACB68"), lit.At(65, 50));
        Assert.Equal(dark.At(137, 116), lit.At(137, 116)); // The colon
        Assert.NotEmpty(segments);

        // The edges of the segments are mixed with the pane, so only the middle of each is compared.
        foreach (var center in TimeCenters)
        {
            var box = new Rect(center - 8, 106.5, 16, 37.5);
            Assert.Equal(LitSegments(dark, box, 1.5), LitSegments(lit, box, 1.5));
        }

        Assert.Equal(pane, Show(time).At(65, 100));
    }

    /// <summary>
    /// REQ-11, REQ-12: the bell of the signal at the left, then the five bars of the alarm, together x 232 to 260 around
    /// y 50 (cfx400-look.md, Display, after M p. 5, p. 7), in every mode.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("time")]
    [InlineData("alarm")]
    [InlineData("stopwatch")]
    [InlineData("scientific")]
    [InlineData("C1")]
    public void MarksStandAtTheirPlaces(string display)
    {
        var state = display switch
        {
            "time" => Time(new Cfx400Time("SU", "1-1", "1:11", "11", "PM", null)),
            "alarm" => Calculator("") with { Alarm = new Cfx400Alarm("1:11", "1:11", "AM", null) },
            "stopwatch" => Stopwatch(new Cfx400StopwatchTime("11", "1:11", "11", IsSplit: true)),
            "scientific" => Calculator("0."),
            _ => Calculator("") with { ModeName = "C1" },
        };
        var (bell, bars) = (new Rect(222, 41, 19.5, 18), new Rect(241.5, 41, 30, 18));
        var frame = Show(state);
        Assert.Equal(default, frame.FindDrawing(bell, 60));
        Assert.Equal(default, frame.FindDrawing(bars, 60));

        frame = Show(state with { IsSignalOn = true });
        AssertNear(new Rect(232, 45.5, 8, 9), frame.FindDrawing(bell, 60), "Bell");
        Assert.Equal(default, frame.FindDrawing(bars, 60));

        frame = Show(state with { IsAlarmOn = true });
        AssertNear(new Rect(242.5, 45.5, 17.5, 9), frame.FindDrawing(bars, 60), "Bars");
        Assert.Equal(default, frame.FindDrawing(bell, 60));
        var row = Enumerable.Range(0, 60).Select(i => frame.IsDark(241.5 + (i / 3.0), 50)).ToList();
        Assert.Equal(5, row.Zip(row.Skip(1)).Count(pair => !pair.First && pair.Second));
    }

    /// <summary>
    /// Own choice: the two characters of the day and of the mode name have 14 segments, so that each of them reads
    /// differently, and stay in their fields (x 80–97 and 110–127).
    /// </summary>
    [AvaloniaFact]
    public void DayAndModeNameStayInTheirFields()
    {
        var images = new HashSet<string>();
        var area = new Rect(60, 64, 90, 36);
        foreach (var name in new[] { "SU", "MO", "TU", "WE", "TH", "FR", "SA", "C1", "C2", "AL", "ST" })
        {
            var state = name == "AL"
                ? Calculator("") with { Alarm = new Cfx400Alarm("1:11", "1:11", "", null) }
                : name == "ST"
                ? Stopwatch(new Cfx400StopwatchTime("11", "1:11", "11", IsSplit: false))
                : name.StartsWith('C')
                ? Calculator("") with { ModeName = name }
                : Time(new Cfx400Time(name, "1-1", "1:11", "11", "", null)); // The date and the clock lie outside the area.
            var frame = Show(state);
            var dark = frame.FindDark(area).ToList();
            Assert.NotEmpty(dark);
            Assert.All(dark, point => Assert.True(
                DayFields.Any(field => field.Inflate(0.5).Contains(point)), $"{name}: {point} outside the fields"));
            Assert.True(images.Add(string.Join(';', dark)), $"{name} looks like an earlier name");
        }

        var c = Show(Calculator("") with { ModeName = "C1" });
        Assert.Equal("adef", string.Concat(LitSegments(c, DayFields[0], 1)));
    }

    /// <summary>
    /// cfx400-look.md, Display: in the time, the scientific mode with M, K, and an exponent, base-n, an error, and
    /// <c>C1</c>, the display lights segments only at the places of cfx400-look.md, and unlit segments are invisible.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("time")]
    [InlineData("scientific")]
    [InlineData("base-n")]
    [InlineData("error")]
    [InlineData("C1")]
    [InlineData("alarm")]
    [InlineData("stopwatch")]
    public void SegmentsAreLitOnlyAtTheirPlaces(string display)
    {
        var state = display switch
        {
            "time" => Time(new Cfx400Time("WE", "12-28", "18:88", "88", "PM", null)),
            "scientific" => new Cfx400Display("-8.8888888", "-88", false, true, true, Cfx400AngleUnit.Gra, Cfx400KeyPosition.F2),
            "base-n" => new Cfx400Display("88888888.", "", false, true, true, Cfx400AngleUnit.Deg, Cfx400KeyPosition.Inv, Cfx400Base.Hex),
            "error" => Calculator("0.") with { IsError = true },
            "alarm" => Calculator("") with { Alarm = new Cfx400Alarm("18:88", "18:88", "AM", null) },
            "stopwatch" => Stopwatch(new Cfx400StopwatchTime("88", "18:88", "88", IsSplit: true)),
            _ => Calculator("") with { ModeName = "C1" },
        };
        state = state with { IsAlarmOn = true, IsSignalOn = true };
        Rect[] places =
        [
            .. DayFields,
            .. DateCenters.Select(center => new Rect(center - 7, Upper, 14, UpperHeight)),
            new(226, 80, 7, 4), // Dash
            new(228.2, 75.7, 2.6, 2.6), new(228.2, 85.7, 2.6, 2.6), // Colon of the current time in the alarm mode
            new(232, 45.5, 8, 9), new(242.5, 45.5, 17.5, 9), // Bell and bars
            .. TimeCenters.Select(center => new Rect(center - 8, 106.5, 16, 37.5)),
            new(135.25, 114.25, 3.5, 3.5), new(135.25, 131.25, 3.5, 3.5), // Colon
            new(86, 47, 20, 6), // PM, AM
            new(112, 47, 30, 6), // Unit or base
            new(190, 47, 26, 6), // SPLIT
            new(75, 69, 5, 7), new(75, 82, 5, 6), // M, K
            new(154, 68, 29, 15), new(154, 86, 29, 5), // KEY
            new(72, 115, 7, 4), // Minus
            new(68, 101, 12, 33), // E
            .. CalculatorCenters.Select(center => new Rect(center - 7.5, 101, 15, 33)),
            .. CalculatorCenters.Select(center => new Rect(center + 9.5, 131, 3, 3)), // Points
        ];

        var dark = Show(state).FindDark(LiquidCrystalDisplay.Pane.Deflate(1)).ToList(); // Without the round corners

        Assert.NotEmpty(dark);
        Assert.All(dark, point => Assert.True(places.Any(place => place.Inflate(0.6).Contains(point)), $"{point} is lit"));
    }

    private static Cfx400Display Calculator(string digits) =>
        new(digits, "", false, false, false, Cfx400AngleUnit.Deg, Cfx400KeyPosition.Home);

    private static Cfx400Display Time(Cfx400Time time) => Calculator("") with { Time = time };

    private static Cfx400Display Stopwatch(Cfx400StopwatchTime stopwatch) => Calculator("") with { Stopwatch = stopwatch };

    /// <summary>A word of the indicator row around its centre, 6 high.</summary>
    private static void AssertWord(Pixels frame, double centerX, string word)
    {
        var drawing = frame.FindDrawing(new Rect(centerX - 16, 42, 32, 16), 60);
        Assert.True(Math.Abs(drawing.Center.X - centerX) <= 1, $"{word}: {drawing}");
        Assert.True(Math.Abs(drawing.Center.Y - 50) <= 1, $"{word}: {drawing}");
        Assert.True(Math.Abs(drawing.Height - 6) <= 1, $"{word}: {drawing}");
    }

    private static void AssertNear(Rect expected, Rect actual, string name) =>
        Assert.True(IsNear(expected, actual, 1), $"{name}: {actual} instead of {expected}");

    /// <summary>The middle of each segment of a place, a little inside its outer edge.</summary>
    private static IEnumerable<char> LitSegments(Pixels frame, Rect box, double inside)
    {
        var (left, right, top, bottom) = (box.Left + inside, box.Right - inside, box.Top + inside, box.Bottom - inside);
        var (center, middle) = (box.Center.X, box.Center.Y);
        var (upper, lower) = (box.Top + (box.Height / 4), box.Bottom - (box.Height / 4));
        (char Name, double X, double Y)[] segments =
        [
            ('a', center, top), ('b', right, upper), ('c', right, lower), ('d', center, bottom),
            ('e', left, lower), ('f', left, upper), ('g', center, middle),
        ];
        return segments.Where(segment => frame.IsDark(segment.X, segment.Y)).Select(segment => segment.Name).Order();
    }

    /// <summary>The LCD alone, at its place of the drawing and at the scale of the other look tests.</summary>
    private static LiquidCrystalDisplay OpenDisplay()
    {
        var display = new LiquidCrystalDisplay();
        var canvas = new Canvas
        {
            Children = { display },
            RenderTransform = new ScaleTransform(WindowDriver.LookScale, WindowDriver.LookScale),
            RenderTransformOrigin = RelativePoint.TopLeft,
        };
        new Window { Content = canvas, Width = 1200, Height = 500 }.Show();
        return display;
    }

    private Pixels Show(Cfx400Display state)
    {
        _display.State = state;
        Dispatcher.UIThread.RunJobs();
        return Pixels.Of((Window)TopLevel.GetTopLevel(_display)!);
    }
}
