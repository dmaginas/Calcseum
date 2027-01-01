using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Calcseum.App;
using static Calcseum.Ti30xPlus.Plugin.Tests.WindowDriver;

namespace Calcseum.Ti30xPlus.Plugin.Tests;

/// <summary>Clicks the keys in a window without a screen and reads the display. "G p." is a page of the guidebook and "Dn" a reading, both in ti30x-behaviour.md.</summary>
public class Ti30xWindowTests
{
    /// <summary>This view offers no entries of its own, so the menu stays as before.</summary>
    [AvaloniaFact]
    public void ViewOffersNoMenuEntries() =>
        Assert.IsNotAssignableFrom<Calcseum.Plugins.IMenuEntrySource>(new Ti30xModel().CreateView());

    /// <summary>REQ-01: the build puts the model beside the app, and <c>--model</c> finds it with 45 keys (D1).</summary>
    [AvaloniaFact]
    public void AppFindsAndStartsTheModel()
    {
        Assert.True(File.Exists(Path.Combine(PluginFolder.DefaultPath, "ti-30x-plus", "Calcseum.Ti30xPlus.dll")));

        var window = Assert.IsType<MainWindow>(
            StartWindow.Create(["--model", "TI-30X Plus MathPrint"], PluginFolder.DefaultPath, LastModel, Sound));
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.IsType<Ti30xView>(window.FindControl<Viewbox>("Drawing")!.Child);
        var screen = Screen(window);
        Assert.Equal([""], screen.Lines); // An empty line with the cursor, and DEG.
        Assert.NotNull(screen.Cursor);
        Assert.Equal(AngleUnit.Degree, screen.Angle);
        Assert.Equal(45, Keys(window).Count);
        Assert.Equal(Enum.GetNames<Ti30xKey>().Order(), Keys(window).Select(key => key.Name!).Order());
    }

    /// <summary>The second functions printed above the keys (D1).</summary>
    [Fact]
    public void KeysHaveTheirSecondLabels()
    {
        var labels = KeyPlace.All.Where(place => place.Second.Length > 0).Select(place => place.Second);

        Assert.Equal(
            "quit insert stat-reg/distr random expr-eval complex % ⁿ√ 1/□ constants op set op √ U □/□ convert base n ◂◐ "
            + "clear var D E F ◑▸ recall A B C f◂▸d off reset , answer",
            string.Join(' ', labels));
        Assert.Equal(45, KeyPlace.All.Select(place => place.Key).Distinct().Count());
    }

    /// <summary>REQ-02: from a click to the dots; the examples of G p. 5 and p. 17.</summary>
    [AvaloniaFact]
    public void ClicksCalculate()
    {
        var window = Open();
        var empty = CapturePixels(window);
        Click(window, Ti30xKey.Digit2, Ti30xKey.Add, Ti30xKey.Digit3);
        Assert.Equal("2+3", Screen(window).Lines[^1]);
        Assert.NotEqual(empty, CapturePixels(window));
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["2+3|5", ""], Screen(window).Lines);

        Click(window, Ti30xKey.Digit4, Ti30xKey.Second, Ti30xKey.Digit7, Ti30xKey.Digit5, Ti30xKey.Down, Ti30xKey.Digit9);
        Click(window, Ti30xKey.Enter);
        Assert.Equal("4{5/9}|{41/9}", Screen(window).Lines[^2]);

        Click(window, Ti30xKey.Second);
        Assert.True(Screen(window).Second);
        Click(window, Ti30xKey.Second);
        Assert.False(Screen(window).Second);
    }

    /// <summary>The window shows the same as an engine that gets the same keys.</summary>
    [AvaloniaFact]
    public void EachButtonSendsItsKey()
    {
        foreach (var key in Enum.GetValues<Ti30xKey>())
        {
            var window = Open();
            var engine = new Ti30xCalculator();

            // The first entry gives a history, the key works on 8 − 2 with and without 2nd, and the keys after it show what it did.
            Ti30xKey[] keys =
            [
                Ti30xKey.Digit1, Ti30xKey.Add, Ti30xKey.Digit1, Ti30xKey.Enter,
                Ti30xKey.Digit8, Ti30xKey.Subtract, Ti30xKey.Digit2, key, Ti30xKey.Second, key, Ti30xKey.Digit3, Ti30xKey.Enter,
            ];
            foreach (var next in keys)
            {
                Click(window, next);
                engine.Press(next);
                Assert.True(engine.Screen.Shows(Screen(window)), $"{key}: the window differs after {next}");
            }

            window.Close();
        }
    }

    /// <summary>D14: a fifth level makes the cursor chequered; the view keeps it for about two seconds, or until the next key.</summary>
    [AvaloniaFact]
    public void RefusedKeyMakesTheCursorChequered()
    {
        var window = Open();
        for (var i = 0; i < 4; i++)
        {
            Click(window, Ti30xKey.Digit2, Ti30xKey.Power);
        }

        Click(window, Ti30xKey.Digit2);
        var normal = CapturePixels(window);
        Click(window, Ti30xKey.Power);
        Assert.True(Display(window).IsChequered);
        var chequered = CapturePixels(window);
        Assert.NotEqual(normal, chequered);
        Assert.Equal(TimeSpan.FromSeconds(2), DotDisplay.ChequeredTime);

        Display(window).EndChequered();
        Assert.False(Display(window).IsChequered);
        Assert.Equal(normal, CapturePixels(window));

        Click(window, Ti30xKey.Power);
        Assert.True(Display(window).IsChequered);
        Click(window, Ti30xKey.Left);
        Assert.False(Display(window).IsChequered);
    }

    /// <summary>REQ-08, p. 2, 6: while the multi-tap of π e i lasts, ▸ stands in the status line; ▶ ends it.</summary>
    [AvaloniaFact]
    public void MultiTapShowsItsSign()
    {
        var window = Open();
        Click(window, Ti30xKey.Pi);
        Assert.True(Screen(window).MultiTap);
        var tapping = CapturePixels(window);

        Click(window, Ti30xKey.Right);
        Assert.False(Screen(window).MultiTap);
        Assert.Equal("π", Screen(window).Lines[^1]);
        Assert.NotEqual(tapping, CapturePixels(window));
    }

    /// <summary>REQ-14, p. 12: 15 sto→ x enter, then 2nd [recall] enter x² enter, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksStoreAndRecall()
    {
        var window = Open();
        Click(window, Ti30xKey.Digit1, Ti30xKey.Digit5, Ti30xKey.Store, Ti30xKey.Variable);
        Assert.Equal("15→x", Screen(window).Lines[^1]);
        Assert.True(Screen(window).MultiTap);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["15→x|15", ""], Screen(window).Lines);

        Click(window, Ti30xKey.Second, Ti30xKey.Store);
        Assert.Equal(["RECALL VAR", "1:x=15", "2:y=0", "3↓z=0"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Square, Ti30xKey.Enter);
        Assert.Equal("15²|225", Screen(window).Lines[^2]);
    }

    /// <summary>REQ-11, p. 13: mode ▼ ▶ ▶ enter clear, then 350 × 560 enter, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksChooseAMode()
    {
        var window = Open();
        Click(window, Ti30xKey.Mode);
        Assert.StartsWith("›[DEGREE]", Screen(window).Lines[0]);
        Click(window, Ti30xKey.Down, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Enter);
        Assert.Equal("NORMAL SCI ›[ENG]", Screen(window).Lines[1]);
        Click(window, Ti30xKey.Clear);
        Click(window, Ti30xKey.Digit3, Ti30xKey.Digit5, Ti30xKey.Digit0, Ti30xKey.Multiply);
        Click(window, Ti30xKey.Digit5, Ti30xKey.Digit6, Ti30xKey.Digit0, Ti30xKey.Enter);

        Assert.Equal(["350*560|196E3", ""], Screen(window).Lines);
        Assert.Equal(Notation.Engineering, Screen(window).Notation);
    }

    /// <summary>REQ-04, REQ-11, p. 17: CLASSIC is set, then 3 n/d 4 + 1 2nd [U n/d] 7 n/d 12 enter, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksCalculateInClassic()
    {
        var window = Open();
        Click(window, [Ti30xKey.Mode, .. Enumerable.Repeat(Ti30xKey.Down, 5), Ti30xKey.Right, Ti30xKey.Enter]);
        Assert.Equal("MATHPRINT ›[CLASSIC]", Screen(window).Lines[1]);
        Click(window, Ti30xKey.Clear);
        Click(window, Ti30xKey.Digit3, Ti30xKey.Fraction, Ti30xKey.Digit4, Ti30xKey.Add, Ti30xKey.Digit1, Ti30xKey.Second, Ti30xKey.Digit7);
        Click(window, Ti30xKey.Digit7, Ti30xKey.Fraction, Ti30xKey.Digit1, Ti30xKey.Digit2, Ti30xKey.Enter);

        Assert.Equal(["3⁄4+1␣7⁄12|7⁄3", ""], Screen(window).Lines);
    }

    /// <summary>REQ-08, REQ-09, p. 23, 24: sin 30 ) enter, then 1.5 math ▶ ▶ 6 enter, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksCalculateWithAngles()
    {
        var window = Open();
        Click(window, Ti30xKey.Sine);
        Assert.True(Screen(window).MultiTap);
        Click(window, Ti30xKey.Digit3, Ti30xKey.Digit0, Ti30xKey.CloseParenthesis, Ti30xKey.Enter);
        Assert.Equal(["sin(30)|{1/2}", ""], Screen(window).Lines);

        Click(window, Ti30xKey.Digit1, Ti30xKey.DecimalPoint, Ti30xKey.Digit5, Ti30xKey.Math, Ti30xKey.Right, Ti30xKey.Right);
        Assert.Equal(["MATH NUM [DMS] R◂▸P", "1:°", "2:′", "3↓″"], Screen(window).Lines);
        Click(window, Ti30xKey.Digit6, Ti30xKey.Enter);
        Assert.Equal("1.5▸DMS|1°30′0″", Screen(window).Lines[^2]);
    }

    /// <summary>REQ-08, REQ-09, p. 29: ln 5 ) × 2 enter, then e□ e□ ln ln 2 ) enter, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksCalculateLogarithms()
    {
        var window = Open();
        Click(window, Ti30xKey.Logarithm);
        Assert.True(Screen(window).MultiTap);
        Click(window, Ti30xKey.Digit5, Ti30xKey.CloseParenthesis, Ti30xKey.Multiply, Ti30xKey.Digit2, Ti30xKey.Enter);
        Assert.Equal(["ln(5)*2", "|3.218875825", ""], Screen(window).Lines);

        Click(window, Ti30xKey.PowerOfE, Ti30xKey.PowerOfE, Ti30xKey.Logarithm, Ti30xKey.Logarithm);
        Click(window, Ti30xKey.Digit2, Ti30xKey.CloseParenthesis, Ti30xKey.Enter);
        Assert.Equal("⏨^{log(2)}|2", Screen(window).Lines[^2]);
    }

    /// <summary>REQ-08, REQ-09, p. 21: math 5 1 ▶ 4 ▶ x × 2 enter, then 253 math 4 enter, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksCalculateWithTheMathMenus()
    {
        var window = Open();
        Click(window, Ti30xKey.Math);
        Assert.Equal(["[MATH] NUM DMS R◂▸P", "1:▸n/d◂▸Un/d", "2:lcm(", "3↓gcd("], Screen(window).Lines);
        Click(window, Ti30xKey.Digit5, Ti30xKey.Digit1, Ti30xKey.Right, Ti30xKey.Digit4, Ti30xKey.Right);
        Click(window, Ti30xKey.Variable, Ti30xKey.Multiply, Ti30xKey.Digit2, Ti30xKey.Enter);
        Assert.Equal(["Σ_{1}^{4}(x*2)|20", ""], Screen(window).Lines);

        Click(window, Ti30xKey.Digit2, Ti30xKey.Digit5, Ti30xKey.Digit3, Ti30xKey.Math, Ti30xKey.Digit4, Ti30xKey.Enter);
        Assert.Equal(["253▸Pfactor", "|11*23", ""], Screen(window).Lines.TakeLast(3));
    }

    /// <summary>REQ-08, REQ-09, p. 42, 43: 52 ! ! 5 enter, then 5 sto→ 2nd [random] 1 enter, 2nd [random] 1 enter, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksCalculateProbabilities()
    {
        var window = Open();
        Click(window, Ti30xKey.Digit5, Ti30xKey.Digit2, Ti30xKey.Probability, Ti30xKey.Probability);
        Assert.True(Screen(window).MultiTap);
        Click(window, Ti30xKey.Digit5, Ti30xKey.Enter);
        Assert.Equal(["52 nCr 5", "|2598960", ""], Screen(window).Lines);

        Click(window, Ti30xKey.Digit5, Ti30xKey.Store, Ti30xKey.Second, Ti30xKey.Probability);
        Assert.Equal(["RANDOM", "1:rand", "2:randint(", ""], Screen(window).Lines);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Enter, Ti30xKey.Second, Ti30xKey.Probability, Ti30xKey.Digit1, Ti30xKey.Enter);
        Assert.Equal(["5→rand|5", "rand", "|0.000093165", ""], Screen(window).Lines);
    }

    /// <summary>REQ-16, p. 36: data 45 ▼ 55 ▼ ▶ 30 ▼ 25 ▼, then 2nd [quit] and data, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksFillTheLists()
    {
        var window = Open();
        var home = CapturePixels(window);
        Click(window, Ti30xKey.Data, Ti30xKey.Digit4, Ti30xKey.Digit5, Ti30xKey.Down, Ti30xKey.Digit5, Ti30xKey.Digit5, Ti30xKey.Down);
        Click(window, Ti30xKey.Right, Ti30xKey.Digit3, Ti30xKey.Digit0, Ti30xKey.Down, Ti30xKey.Digit2, Ti30xKey.Digit5, Ti30xKey.Down);
        Assert.Equal(["45|30|-------", "55|25|", "-------|›-------|", "||", "L2(3)="], Screen(window).Lines);
        Assert.NotEqual(home, CapturePixels(window));

        Click(window, Ti30xKey.Second, Ti30xKey.Mode);
        Assert.True(new Ti30xCalculator().Screen.Shows(Screen(window)));
        Click(window, Ti30xKey.Data);
        Assert.Equal(["›45|30|-------", "55|25|", "-------|-------|", "||", "L1(1)=45"], Screen(window).Lines);
    }

    /// <summary>
    /// REQ-15, p. 38, 39: the speeds and braking distances, 2-VAR STATS, y′( from its values, and 55 ) enter, by clicks.
    /// </summary>
    [AvaloniaFact]
    public void ClicksCalculateStatistics()
    {
        var window = Open();
        Click(window, Ti30xKey.Data, Ti30xKey.Digit3, Ti30xKey.Digit3, Ti30xKey.Down, Ti30xKey.Digit4, Ti30xKey.Digit9, Ti30xKey.Down);
        Click(window, Ti30xKey.Digit6, Ti30xKey.Digit5, Ti30xKey.Down, Ti30xKey.Digit7, Ti30xKey.Digit9, Ti30xKey.Down, Ti30xKey.Right);
        Click(window, Ti30xKey.Digit5, Ti30xKey.DecimalPoint, Ti30xKey.Digit3, Ti30xKey.Down);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Digit4, Ti30xKey.DecimalPoint, Ti30xKey.Digit4, Ti30xKey.Digit5, Ti30xKey.Down);
        Click(window, Ti30xKey.Digit2, Ti30xKey.Digit0, Ti30xKey.DecimalPoint, Ti30xKey.Digit2, Ti30xKey.Digit1, Ti30xKey.Down);
        Click(window, Ti30xKey.Digit3, Ti30xKey.Digit8, Ti30xKey.DecimalPoint, Ti30xKey.Digit4, Ti30xKey.Digit5, Ti30xKey.Enter);

        Click(window, Ti30xKey.Second, Ti30xKey.Data);
        Assert.Equal(["[STAT-REG] DISTR", "›1:StatVars", "2:1-VAR STATS", "3↓2-VAR STATS"], Screen(window).Lines);
        Click(window, Ti30xKey.Digit3, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down);
        Assert.Equal(
            ["2-VAR STATS ↑", "xDATA: [L1] L2 L3", "yDATA: L1 [L2] L3", "FREQ: [ONE] L1 L2 L3", "›CALC"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["2-Var:L1,L2,1", "›1:n=4", "2:x\u0304=56.5", "3↓Sx=19.89137166"], Screen(window).Lines);

        Click(window, [.. Enumerable.Repeat(Ti30xKey.Up, 5), Ti30xKey.Enter, Ti30xKey.Digit5, Ti30xKey.Digit5]);
        Click(window, Ti30xKey.CloseParenthesis, Ti30xKey.Enter);
        Assert.Equal(["y′(55)", "|18.58651222", ""], Screen(window).Lines);
    }

    /// <summary>REQ-15, p. 40: the lists, ExpReg with f(x) for RegEQ→, and y′(5) from its values, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksCalculateARegression()
    {
        var window = Open();
        Click(window, Ti30xKey.Data, Ti30xKey.Digit0, Ti30xKey.Down, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Digit2, Ti30xKey.Down);
        Click(window, Ti30xKey.Digit3, Ti30xKey.Down, Ti30xKey.Digit4, Ti30xKey.Down, Ti30xKey.Right);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Digit0, Ti30xKey.Down, Ti30xKey.Digit1, Ti30xKey.Digit4, Ti30xKey.Down);
        Click(window, Ti30xKey.Digit2, Ti30xKey.Digit3, Ti30xKey.Down, Ti30xKey.Digit3, Ti30xKey.Digit5, Ti30xKey.Down);
        Click(window, Ti30xKey.Digit4, Ti30xKey.Digit8, Ti30xKey.Enter);

        Click(window, Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Up, Ti30xKey.Up, Ti30xKey.Enter);
        Click(window, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Right, Ti30xKey.Enter);
        Assert.Equal(
            ["xDATA: [L1] L2 L3 ↑", "yDATA: L1 [L2] L3", "FREQ: [ONE] L1 L2 L3", "RegEQ→: NO [f(x)] g(x)", "y=ab^x ›CALC"],
            Screen(window).Lines);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["ab^x:L1,L2,1", "›1:a=9.8752598923", "2:b=1.4998307325", "3↓r²=0.994802811"], Screen(window).Lines);

        Click(window, [.. Enumerable.Repeat(Ti30xKey.Up, 5), Ti30xKey.Enter, Ti30xKey.Digit5, Ti30xKey.CloseParenthesis, Ti30xKey.Enter]);
        Assert.Contains("74.94795299", string.Concat(Screen(window).Lines));
    }

    /// <summary>
    /// REQ-16, Measures of the data editor: the marks stand at the columns 0, 63, and 128, and no sign of the status line
    /// covers another one, whatever is set; without the marks, 2ND keeps its place.
    /// </summary>
    [AvaloniaFact]
    public void SignsDoNotCoverEachOther()
    {
        const double dot = 600.0 / Ti30xScreen.Width;
        var empty = new Ti30xCalculator().Screen;
        foreach (var angle in Enum.GetValues<AngleUnit>())
        {
            foreach (var (notation, @base) in Enum.GetValues<Notation>().SelectMany(notation => Enum.GetValues<NumberBase>().Select(@base => (notation, @base))))
            {
                // The marks stand only in the data editor, which works only in DEC.
                foreach (var hasMarks in @base == NumberBase.Decimal ? new[] { false, true } : [false])
                {
                    var signs = DotDisplay.PlaceSigns(empty with
                    {
                        Angle = angle, Notation = notation, Base = @base, ListMarks = hasMarks, Second = true, Fix = true, MultiTap = true, MoreAbove = true, MoreBelow = true,
                    }).OrderBy(sign => sign.Area.Left).ToList();
                    Assert.True(signs[0].Area.Left >= 0 && signs[^1].Area.Right <= 600);
                    Assert.All(signs.Zip(signs.Skip(1)), pair => Assert.True(
                        pair.First.Area.Right < pair.Second.Area.Left, $"{pair.First} covers {pair.Second}"));
                    Assert.Equal(hasMarks ? [0, 63 * dot, 128 * dot] : [], signs.Where(sign => sign.IsInverted).Select(sign => sign.Area.Left));
                    if (!hasMarks)
                    {
                        Assert.Equal(30, signs.Single(sign => sign.Label == "2ND").Area.Center.X, 6);
                    }
                }
            }
        }
    }

    /// <summary>REQ-09, own choice Start: each new calculator of the app starts with a random number.</summary>
    [AvaloniaFact]
    public void CalculatorsHaveDifferentRandomNumbers()
    {
        var numbers = new HashSet<string>();
        for (var i = 0; i < 2; i++)
        {
            var window = Open();
            Click(window, Ti30xKey.Second, Ti30xKey.Probability, Ti30xKey.Digit1, Ti30xKey.Enter);
            numbers.Add(Screen(window).Lines[^2]);
            window.Close();
        }

        Assert.Equal(2, numbers.Count);
    }

    /// <summary>REQ-11, p. 2: each sign of the modes changes the status line above the same empty home screen.</summary>
    [AvaloniaFact]
    public void StatusLineShowsTheModes()
    {
        Ti30xKey[][] modes =
        [
            [],
            [Ti30xKey.Right],
            [Ti30xKey.Right, Ti30xKey.Right],
            [Ti30xKey.Down, Ti30xKey.Right],
            [Ti30xKey.Down, Ti30xKey.Right, Ti30xKey.Right],
            [Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Right],
            .. Enumerable.Range(1, 3).Select(item => (Ti30xKey[])[.. Enumerable.Repeat(Ti30xKey.Down, 4), .. Enumerable.Repeat(Ti30xKey.Right, item)]),
        ];
        var images = new HashSet<string>();
        foreach (var keys in modes)
        {
            var window = Open();
            Click(window, [Ti30xKey.Mode, .. keys, Ti30xKey.Enter, Ti30xKey.Clear]);
            Assert.Equal([""], Screen(window).Lines);
            images.Add(CapturePixels(window));
            window.Close();
        }

        Assert.Equal(modes.Length, images.Count);
    }

    /// <summary>REQ-16 (G p. 48, 49): clicks fill L2 by a formula, and a further element of L1 changes it.</summary>
    [AvaloniaFact]
    public void ClicksFillAListByAFormula()
    {
        var window = Open();
        Click(
            window, Ti30xKey.Data, Ti30xKey.Digit8, Ti30xKey.Down, Ti30xKey.Negative, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Digit4,
            Ti30xKey.Down, Ti30xKey.Right, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Digit1);
        Assert.Equal(["8|›-------|-------", "-1|›|", "4|›|", "-------|›|", "🔒L2="], Screen(window).Lines);

        Click(
            window, Ti30xKey.Digit9, Ti30xKey.Divide, Ti30xKey.Digit5, Ti30xKey.Multiply, Ti30xKey.Data, Ti30xKey.Digit1, Ti30xKey.Add,
            Ti30xKey.Digit3, Ti30xKey.Digit2);
        Assert.Equal("🔒L2=9/5*L1+32", Screen(window).Lines[^1]);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["8|›46.4|-------", "-1|30.2|", "4|39.2|", "-------|-------|", "[L2(1)=]46.4"], Screen(window).Lines);

        Click(
            window, Ti30xKey.Left, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Digit2, Ti30xKey.Digit1, Ti30xKey.Enter);
        Assert.Equal(["-1|30.2|", "4|39.2|", "21|69.8|", "›-------|-------|", "L1(5)="], Screen(window).Lines);
    }

    /// <summary>REQ-16 (G p. 47, 48): clicks fill L3 with πx, sum L1, and store the sum into z.</summary>
    [AvaloniaFact]
    public void ClicksFillAndSumLists()
    {
        var window = Open();
        Click(window, Ti30xKey.Data);
        for (var key = Ti30xKey.Digit1; key <= Ti30xKey.Digit3; key++)
        {
            Click(window, key, Ti30xKey.Fraction, Ti30xKey.Digit4, Ti30xKey.Down);
        }

        Click(window, Ti30xKey.Digit4, Ti30xKey.Fraction, Ti30xKey.Digit4, Ti30xKey.Enter);
        Click(window, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit3, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Enter);
        Assert.Equal(["SEQUENCE FILL ↑", "FILL LIST: L1 L2 [L3]", "›1≤dim(list)≤50 ↓"], Screen(window).Lines);

        Click(
            window, Ti30xKey.Enter, Ti30xKey.Pi, Ti30xKey.Variable, Ti30xKey.Enter, Ti30xKey.Digit1, Ti30xKey.Enter, Ti30xKey.Digit4,
            Ti30xKey.Enter, Ti30xKey.Digit1, Ti30xKey.Enter);
        Assert.Equal(["EXPR IN x:πx ↑", "START x:1", "END x:4", "STEP SIZE:1", "›SEQUENCE FILL"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["1⁄4|-------|›π", "1⁄2||2π", "3⁄4||3π", "1||4π", "L3(1)=π"], Screen(window).Lines);

        Click(window, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit4, Ti30xKey.Enter, Ti30xKey.Enter);
        Click(window, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Enter);
        Assert.Equal(["SUM LIST ↑", "SUM OF LIST=5⁄2", "STORE: No x y [z] t a b c d", "›DONE"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Second, Ti30xKey.Store);
        Assert.Contains("z=5/2", Screen(window).Lines[^1]);
    }

    /// <summary>REQ-17 (G p. 41): clicks fill L2 with Binomialpdf of L1 and store the sum of L2 into t.</summary>
    [AvaloniaFact]
    public void ClicksCalculateADistribution()
    {
        var window = Open();
        Click(
            window, Ti30xKey.Data, Ti30xKey.Digit3, Ti30xKey.Down, Ti30xKey.Digit6, Ti30xKey.Down, Ti30xKey.Digit9, Ti30xKey.Enter,
            Ti30xKey.Second, Ti30xKey.Mode);
        Click(window, Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down);
        Assert.Equal(["STAT-REG [DISTR]", "2↑Normalcdf", "3:invNormal", "›4↓Binomialpdf"], Screen(window).Lines);

        Click(window, Ti30xKey.Enter, Ti30xKey.Right);
        Assert.Equal(["Binomialpdf ↑", "x: SINGLE ›[LIST] ALL ↓"], Screen(window).Lines);
        Click(
            window, Ti30xKey.Enter, Ti30xKey.Digit2, Ti30xKey.Digit0, Ti30xKey.Down, Ti30xKey.Digit0, Ti30xKey.DecimalPoint, Ti30xKey.Digit6);
        Assert.Equal(["Binomialpdf LIST ↑", "TRIALS=n=20", "›p(SUCCESS)=0.6 ↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Down, Ti30xKey.Down);
        Assert.Equal(["Binomialpdf LIST ↑", "xLIST: [L1] L2 L3", "SAVE TO: L1 [L2] L3", "›CALC"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["›3|4.230E-5|-------", "6|0.004854|", "9|0.070995|", "-------|-------|", "L1(1)=3"], Screen(window).Lines);

        Click(window, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit4, Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Enter);
        Click(window, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Enter);
        Assert.Equal(["SUM LIST ↑", "SUM OF LIST=0.0758915335…", "STORE: No x y z [t] a b c d", "›DONE"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Second, Ti30xKey.Store, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down);
        Assert.Contains("t=0.075891534", Screen(window).Lines[^1]);
    }

    /// <summary>REQ-18 (G p. 50): clicks type x(36−x) as f(x), set Start 15 and Step 3, and show the table.</summary>
    [AvaloniaFact]
    public void ClicksMakeAFunctionTable()
    {
        var window = Open();
        Click(window, Ti30xKey.Table);
        Assert.Equal(["FUNCTION TABLE", "1:Add/Edit Func", "2:f(", "3:g("], Screen(window).Lines);

        Click(
            window, Ti30xKey.Digit1, Ti30xKey.Clear, Ti30xKey.Variable, Ti30xKey.OpenParenthesis, Ti30xKey.Digit3, Ti30xKey.Digit6,
            Ti30xKey.Subtract, Ti30xKey.Variable, Ti30xKey.CloseParenthesis);
        Assert.Equal(["f(x)=x(36-x) ↑↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Clear, Ti30xKey.Enter);
        Assert.Equal(["TABLE SETUP ↑", "›Start=0", "Step=1", "[Auto] x = ?", "CALC"], Screen(window).Lines);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Digit5, Ti30xKey.Down, Ti30xKey.Digit3, Ti30xKey.Down, Ti30xKey.Down);
        Assert.Equal(["TABLE SETUP ↑", "Start=15", "Step=3", "[Auto] x = ?", "›CALC"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["x|f(x)|", "›15|315|", "18|324|", "21|315|", "x=15"], Screen(window).Lines);

        Click(window, Ti30xKey.Second, Ti30xKey.Mode, Ti30xKey.Table, Ti30xKey.Digit2, Ti30xKey.Digit2, Ti30xKey.CloseParenthesis, Ti30xKey.Enter);
        Assert.Contains("f(2)|68", Screen(window).Lines);
    }

    /// <summary>REQ-19 (G p. 45): clicks store +35 and apply it eight times from 0 on; the last line shows 245+35, n=8, and 280.</summary>
    [AvaloniaFact]
    public void ClicksRepeatAStoredOperation()
    {
        var window = Open();
        Click(window, Ti30xKey.Second, Ti30xKey.Multiply);
        Assert.Equal(["op=", "", "Enter operation.", "Set op:[enter] ↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Clear, Ti30xKey.Add, Ti30xKey.Digit3, Ti30xKey.Digit5);
        Assert.Equal(["op=+35 ↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter);
        Assert.Equal(["Operation set!", "[2nd][op] pastes", "to Home Screen."], Screen(window).Lines);

        Click(window, Ti30xKey.Digit0);
        for (var i = 0; i < 8; i++)
        {
            Click(window, Ti30xKey.Second, Ti30xKey.CloseParenthesis);
        }

        Assert.Equal(["140+35|n=5 175", "175+35|n=6 210", "210+35|n=7 245", "245+35|n=8 280"], Screen(window).Lines);
        Assert.Null(Screen(window).Cursor);
    }

    /// <summary>REQ-22: the last example of p. 59 by mouse, and a constant (p. 55).</summary>
    [AvaloniaFact]
    public void ClicksConvertAUnitAndTakeAConstant()
    {
        var window = Open();
        Click(window, Ti30xKey.OpenParenthesis, Ti30xKey.Digit2, Ti30xKey.Digit0, Ti30xKey.Digit0, Ti30xKey.CloseParenthesis, Ti30xKey.Second, Ti30xKey.Digit8);
        Assert.Equal(["CONVERSIONS", "›1:English-Metric", "2:Temperature", "3↓Speed, Length"], Screen(window).Lines);
        Click(window, [.. Enumerable.Repeat(Ti30xKey.Down, 4), Ti30xKey.Enter, Ti30xKey.Right]);
        Assert.Equal(["Power, Energy ↑", "J▸kWh, ›kWh▸J", "J▸cal, cal▸J", "hp▸kW, kW▸hp"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Enter);
        Assert.Equal(["(200) kWh▸J", "|720000000", ""], Screen(window).Lines);

        Click(window, Ti30xKey.Digit2, Ti30xKey.Second, Ti30xKey.OpenParenthesis);
        Assert.Equal(["[NAMES] UNITS", "›1:c Speed Light", "2:g GravityAccel", "3↓h Planck Const"], Screen(window).Lines);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Enter);
        Assert.Equal("2c|599584916", Screen(window).Lines[^2]);
    }

    /// <summary>REQ-33 (G p. 54, 55): the first half of the example by mouse; the result is 1+6√3 over 2.</summary>
    [AvaloniaFact]
    public void ClicksEvaluateAnExpression()
    {
        var window = Open();
        Click(window, Ti30xKey.Second, Ti30xKey.Table, Ti30xKey.Clear);
        Assert.Equal(["Expr=", "", "Enter Expression ↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Digit2, Ti30xKey.Variable, Ti30xKey.Add, Ti30xKey.Variable, Ti30xKey.Variable, Ti30xKey.Variable);
        Assert.Equal(["Expr=2x+z ↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Clear, Ti30xKey.Fraction, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Digit4);
        Assert.Equal(["x={1/4} ↑ ↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Clear, Ti30xKey.Second, Ti30xKey.Square, Ti30xKey.Digit2, Ti30xKey.Digit7);
        Assert.Equal(["z=√{27} ↑ ↓"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter);
        Assert.Equal("2x+z|{1+6√{3}/2}", Screen(window).Lines[0]);
    }

    /// <summary>REQ-21 (G p. 61): in RADIAN, 5∠3π/2 converted to a+bi by mouse is -5i.</summary>
    [AvaloniaFact]
    public void ClicksConvertAComplexNumber()
    {
        var window = Open();
        Click(window, Ti30xKey.Mode, Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Clear);
        Click(window, Ti30xKey.Digit5, Ti30xKey.Second, Ti30xKey.Pi);
        Assert.Equal(["COMPLEX", "›1:∠", "2:polar angle", "3↓magnitude"], Screen(window).Lines);
        Click(window, Ti30xKey.Enter, Ti30xKey.Digit3, Ti30xKey.Pi, Ti30xKey.Fraction, Ti30xKey.Digit2, Ti30xKey.Right);
        Click(window, Ti30xKey.Second, Ti30xKey.Pi, Ti30xKey.Digit5);
        Assert.Equal("5∠3{π/2}▸a+bi", Screen(window).Lines[^1]);
        Click(window, Ti30xKey.Enter);
        Assert.Equal("5∠3{π/2}▸a+bi|-5i", Screen(window).Lines[^2]);
    }

    /// <summary>REQ-20, Measures of the number bases: H, B, and O stand above their columns.</summary>
    [AvaloniaTheory]
    [InlineData(NumberBase.Hexadecimal, "H", 41, 45)]
    [InlineData(NumberBase.Binary, "B", 46, 49)]
    [InlineData(NumberBase.Octal, "O", 50, 53)]
    public void SignOfTheBaseHasItsPlace(NumberBase @base, string label, int left, int right)
    {
        const double dot = 600.0 / Ti30xScreen.Width;
        var signs = DotDisplay.PlaceSigns(new Ti30xCalculator().Screen with { Base = @base });

        Assert.Equal((left + right) / 2.0 * dot, signs.Single(sign => sign.Label == label).Area.Center.X, 6);
        Assert.Equal(2, signs.Count);
    }

    /// <summary>REQ-20 (G p. 54): HEX, then 2's(FF) from the menu of the number bases, by clicks.</summary>
    [AvaloniaFact]
    public void ClicksCalculateInHex()
    {
        var window = Open();
        Click(window, [Ti30xKey.Mode, .. Enumerable.Repeat(Ti30xKey.Down, 4), Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Clear]);
        Click(window, Ti30xKey.Second, Ti30xKey.Digit9, Ti30xKey.Left);
        Assert.Equal(["CONVR TYPE [LOGIC]", "›1:and", "2:or", "3↓xor"], Screen(window).Lines);
        Click(window, Ti30xKey.Digit6, Ti30xKey.Second, Ti30xKey.Digit6, Ti30xKey.Second, Ti30xKey.Digit6, Ti30xKey.CloseParenthesis, Ti30xKey.Enter);
        Assert.Equal(["2's(FF)", "|FFFFFFFF01ʰ", ""], Screen(window).Lines);
        Assert.Contains(DotDisplay.PlaceSigns(Screen(window)), sign => sign.Label == "H");
    }

    /// <summary>Each kind of screen is drawn; a character without a drawing would end the app.</summary>
    [AvaloniaFact]
    public void EachScreenCanBeDrawn()
    {
        // 2-VAR STATS of two points.
        Ti30xKey[] statistics =
        [
            Ti30xKey.Data, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Digit2, Ti30xKey.Down, Ti30xKey.Right, Ti30xKey.Digit3, Ti30xKey.Down,
            Ti30xKey.Digit5, Ti30xKey.Enter, Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit3, .. Enumerable.Repeat(Ti30xKey.Down, 3), Ti30xKey.Enter,
        ];
        Ti30xKey[] binomial = [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Digit4];

        // f(x) = 1÷x, which is Error at 0, up to CALC.
        Ti30xKey[] table =
        [
            Ti30xKey.Table, Ti30xKey.Digit1, Ti30xKey.Digit1, Ti30xKey.Divide, Ti30xKey.Variable, .. Enumerable.Repeat(Ti30xKey.Down, 5),
        ];
        Ti30xKey[][] sequences =
        [
            [],
            [Ti30xKey.Digit1, Ti30xKey.Divide, Ti30xKey.Digit0, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Digit0],
            [Ti30xKey.Second, Ti30xKey.Digit0, Ti30xKey.Digit2],

            // All constants with their names and units, and the pages of the conversions.
            .. Enumerable.Range(0, 7).Select(i => (Ti30xKey[])[Ti30xKey.Second, Ti30xKey.OpenParenthesis, .. Enumerable.Repeat(Ti30xKey.Down, 2 + (3 * i))]),
            .. Enumerable.Range(0, 7).Select(i => (Ti30xKey[])[Ti30xKey.Second, Ti30xKey.OpenParenthesis, Ti30xKey.Right, .. Enumerable.Repeat(Ti30xKey.Down, 2 + (3 * i))]),
            [Ti30xKey.Second, Ti30xKey.Digit8],
            [Ti30xKey.Second, Ti30xKey.Digit8, Ti30xKey.Digit1],
            [Ti30xKey.Second, Ti30xKey.Digit8, Ti30xKey.Digit1, .. Enumerable.Repeat(Ti30xKey.Down, 8)],
            [Ti30xKey.Second, Ti30xKey.Digit8, Ti30xKey.Digit2],
            [Ti30xKey.Second, Ti30xKey.Digit8, Ti30xKey.Digit3],
            [Ti30xKey.Second, Ti30xKey.Digit8, Ti30xKey.Digit4],
            [Ti30xKey.Second, Ti30xKey.Digit8, Ti30xKey.Digit5],
            [Ti30xKey.Digit1, Ti30xKey.Enter, Ti30xKey.Up],
            [Ti30xKey.Second],
            [Ti30xKey.Fraction, Ti30xKey.Second, Ti30xKey.Square, Ti30xKey.Second, Ti30xKey.Power],
            [Ti30xKey.Digit7, Ti30xKey.Exponent, Ti30xKey.Negative, Ti30xKey.Digit2, Ti30xKey.Second, Ti30xKey.Toggle, Ti30xKey.Enter],
            [Ti30xKey.Pi, Ti30xKey.Fraction, Ti30xKey.Digit6, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Square, Ti30xKey.Digit8, Ti30xKey.Enter, Ti30xKey.Toggle],
            [Ti30xKey.Digit5, Ti30xKey.Store, Ti30xKey.Variable, Ti30xKey.Variable],
            [Ti30xKey.Second, Ti30xKey.Store],
            [Ti30xKey.Second, Ti30xKey.Variable],
            [Ti30xKey.Math],
            [Ti30xKey.Math, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down],
            [Ti30xKey.Math, Ti30xKey.Right],
            [Ti30xKey.Math, Ti30xKey.Right, .. Enumerable.Repeat(Ti30xKey.Down, 7)],
            [Ti30xKey.Math, Ti30xKey.Right, Ti30xKey.Right, .. Enumerable.Repeat(Ti30xKey.Down, 5)],
            [Ti30xKey.Math, Ti30xKey.Left, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down],
            [Ti30xKey.Sine, Ti30xKey.Digit1, Ti30xKey.Second, Ti30xKey.DecimalPoint, Ti30xKey.Digit2, Ti30xKey.Enter],
            [
                Ti30xKey.Tangent, Ti30xKey.Tangent, Ti30xKey.Pi, Ti30xKey.Fraction, Ti30xKey.Math, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Digit4,
                Ti30xKey.Math, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Digit5, Ti30xKey.Math, Ti30xKey.Left, Ti30xKey.Digit4,
            ],
            [Ti30xKey.Logarithm, Ti30xKey.Logarithm, Ti30xKey.Logarithm, Ti30xKey.PowerOfE, Ti30xKey.PowerOfE],
            [Ti30xKey.Math, Ti30xKey.Digit5, Ti30xKey.Math, Ti30xKey.Digit6],
            [Ti30xKey.Digit9, Ti30xKey.Fraction, Ti30xKey.Digit2, Ti30xKey.Right, Ti30xKey.Math, Ti30xKey.Digit1, Ti30xKey.Enter],
            [Ti30xKey.Digit7, Ti30xKey.Digit2, Ti30xKey.Math, Ti30xKey.Digit4, Ti30xKey.Enter],
            [Ti30xKey.Math, Ti30xKey.Right, Ti30xKey.Digit1, Ti30xKey.Math, Ti30xKey.Right, Ti30xKey.Digit2],
            [
                Ti30xKey.Mode, .. Enumerable.Repeat(Ti30xKey.Down, 5), Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Clear,
                Ti30xKey.Logarithm, Ti30xKey.Logarithm, Ti30xKey.Logarithm, Ti30xKey.PowerOfE, Ti30xKey.PowerOfE,
            ],
            [Ti30xKey.Digit5, Ti30xKey.Probability, Ti30xKey.Right, Ti30xKey.Probability, Ti30xKey.Probability, Ti30xKey.Digit2],
            [Ti30xKey.Second, Ti30xKey.Probability],
            [Ti30xKey.Data],
            [Ti30xKey.Data, Ti30xKey.Second],
            [Ti30xKey.Data, Ti30xKey.Second, Ti30xKey.Square, Ti30xKey.Digit2, Ti30xKey.Enter, Ti30xKey.Digit1, Ti30xKey.Fraction, Ti30xKey.Digit3],
            [Ti30xKey.Data, Ti30xKey.Data],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Right, .. Enumerable.Repeat(Ti30xKey.Down, 4)],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down],
            [Ti30xKey.Data, Ti30xKey.Store],
            [Ti30xKey.Data, Ti30xKey.Store, Ti30xKey.Data],
            [Ti30xKey.Data, Ti30xKey.Store, Ti30xKey.Digit5, Ti30xKey.Enter],
            [Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Store, Ti30xKey.Data, Ti30xKey.Digit1, Ti30xKey.Enter],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit1],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit2],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit3],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit3, Ti30xKey.Enter, Ti30xKey.Enter],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit3, Ti30xKey.Enter, Ti30xKey.Digit1, .. Enumerable.Repeat(Ti30xKey.Down, 3), Ti30xKey.Digit0,
                Ti30xKey.Enter, Ti30xKey.Enter],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit4],
            [Ti30xKey.Data, Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit4, Ti30xKey.Enter, Ti30xKey.Enter],
            [
                Ti30xKey.Data, Ti30xKey.Digit1, Ti30xKey.Divide, Ti30xKey.Digit3, Ti30xKey.Enter,
                Ti30xKey.Data, Ti30xKey.Left, Ti30xKey.Digit4, Ti30xKey.Enter, Ti30xKey.Enter,
            ],
            [Ti30xKey.Second, Ti30xKey.Multiply],
            [Ti30xKey.Second, Ti30xKey.Multiply, Ti30xKey.Add, Ti30xKey.Digit3],
            [Ti30xKey.Second, Ti30xKey.Multiply, Ti30xKey.Add, Ti30xKey.Digit3, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Multiply, Ti30xKey.Add, Ti30xKey.Digit3, Ti30xKey.Enter, Ti30xKey.Second, Ti30xKey.CloseParenthesis],
            [Ti30xKey.Second, Ti30xKey.CloseParenthesis],
            [Ti30xKey.Second, Ti30xKey.Table],
            [Ti30xKey.Second, Ti30xKey.Table, Ti30xKey.Digit2, Ti30xKey.Variable],
            [Ti30xKey.Second, Ti30xKey.Table, Ti30xKey.Digit2, Ti30xKey.Variable, Ti30xKey.Enter],
            [Ti30xKey.Table],
            [Ti30xKey.Table, Ti30xKey.Digit1],
            [Ti30xKey.Table, Ti30xKey.Digit1, Ti30xKey.Digit1, Ti30xKey.Fraction, Ti30xKey.Variable, Ti30xKey.Enter, Ti30xKey.Enter],
            [.. table, Ti30xKey.Enter],
            [.. table, Ti30xKey.Enter, Ti30xKey.Right],
            [.. table, Ti30xKey.Up, Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Enter],
            [.. table, Ti30xKey.Up, Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Enter, Ti30xKey.Digit5],
            [Ti30xKey.Table, Ti30xKey.Digit2, Ti30xKey.Digit1, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Data],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Up],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Up],
            .. new[] { Ti30xKey.Digit1, Ti30xKey.Digit2, Ti30xKey.Digit3, Ti30xKey.Digit4, Ti30xKey.Digit5, Ti30xKey.Digit6, Ti30xKey.Digit7 }
                .Select(item => (Ti30xKey[])[Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, item]),
            [.. binomial, Ti30xKey.Down],
            [.. binomial, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down],
            [.. binomial, Ti30xKey.Right, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down],
            [.. binomial, Ti30xKey.Right, Ti30xKey.Right, Ti30xKey.Down, Ti30xKey.Digit5, Ti30xKey.Digit0, Ti30xKey.Down, Ti30xKey.Digit1,
                .. Enumerable.Repeat(Ti30xKey.Down, 2), Ti30xKey.Enter],
            [.. binomial, Ti30xKey.Down, Ti30xKey.Digit4, Ti30xKey.Down, Ti30xKey.Digit2, Ti30xKey.Down, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Enter],
            [.. binomial, Ti30xKey.Down, Ti30xKey.Negative, Ti30xKey.Digit4, Ti30xKey.Down, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Digit1, Ti30xKey.Digit1, .. Enumerable.Repeat(Ti30xKey.Down, 3), Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Digit1, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Digit0, Ti30xKey.Down, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Digit2, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Digit2, Ti30xKey.Down, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Digit3, Ti30xKey.Digit2, .. Enumerable.Repeat(Ti30xKey.Down, 3), Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Right, Ti30xKey.Digit6, Ti30xKey.Down, Ti30xKey.Digit0, Ti30xKey.Down, Ti30xKey.Digit1, Ti30xKey.Down, Ti30xKey.Enter],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit1],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit2],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit3],
            [Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit2, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Enter],
            [Ti30xKey.Data, Ti30xKey.Digit1, Ti30xKey.Enter, Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit3, .. Enumerable.Repeat(Ti30xKey.Down, 3), Ti30xKey.Enter],
            [Ti30xKey.Data, Ti30xKey.Negative, Ti30xKey.Digit1, Ti30xKey.Enter, Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit2,
                Ti30xKey.Down, Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Enter],
            .. Enumerable.Range(0, 8).Select(i => (Ti30xKey[])[.. statistics, .. Enumerable.Repeat(Ti30xKey.Down, 3 * i)]),
            [.. statistics, Ti30xKey.Digit5, Ti30xKey.Second, Ti30xKey.Data, Ti30xKey.Digit1, Ti30xKey.Digit7],
            [Ti30xKey.Mode],
            [Ti30xKey.Mode, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down, Ti30xKey.Down],
            [Ti30xKey.Second, Ti30xKey.Pi],
            .. Enumerable.Range(0, 3).Select(tab => (Ti30xKey[])[Ti30xKey.Second, Ti30xKey.Digit9, .. Enumerable.Repeat(Ti30xKey.Right, tab)]),
            [Ti30xKey.Second, Ti30xKey.Digit9, Ti30xKey.Left, .. Enumerable.Repeat(Ti30xKey.Down, 6)],
            [Ti30xKey.Mode, .. Enumerable.Repeat(Ti30xKey.Down, 4), Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Clear, Ti30xKey.Data],
            [Ti30xKey.Second, Ti30xKey.Pi, .. Enumerable.Repeat(Ti30xKey.Down, 7)],
            [
                Ti30xKey.Digit1, Ti30xKey.DecimalPoint, Ti30xKey.Digit2, Ti30xKey.Digit3, Ti30xKey.Digit4, Ti30xKey.Add, Ti30xKey.Digit9, Ti30xKey.DecimalPoint, Ti30xKey.Digit8,
                Ti30xKey.Digit7, Ti30xKey.Digit6, Ti30xKey.Digit5, Ti30xKey.Digit4, Ti30xKey.Digit3, Ti30xKey.Digit2, Ti30xKey.Digit1, Ti30xKey.Digit9,
                Ti30xKey.Pi, Ti30xKey.Pi, Ti30xKey.Pi, Ti30xKey.Enter,
            ],
            [Ti30xKey.Digit3, Ti30xKey.Add, Ti30xKey.Digit4, Ti30xKey.Pi, Ti30xKey.Pi, Ti30xKey.Pi, Ti30xKey.Second, Ti30xKey.Pi, Ti30xKey.Digit4, Ti30xKey.Enter],
            [
                Ti30xKey.Mode, .. Enumerable.Repeat(Ti30xKey.Down, 5), Ti30xKey.Right, Ti30xKey.Enter, Ti30xKey.Clear,
                Ti30xKey.Second, Ti30xKey.Square, Ti30xKey.Digit4, Ti30xKey.Second, Ti30xKey.Digit7, Ti30xKey.Digit1, Ti30xKey.Fraction,
                Ti30xKey.Digit2, Ti30xKey.Square, Ti30xKey.Second, Ti30xKey.Power, Ti30xKey.Digit3, Ti30xKey.Second, Ti30xKey.Fraction, Ti30xKey.Power,
            ],
        ];
        var images = new HashSet<string>();
        foreach (var keys in sequences)
        {
            var window = Open();
            Click(window, keys);
            images.Add(CapturePixels(window));
            window.Close();
        }

        Assert.Equal(sequences.Length, images.Count);
    }

    /// <summary>One line in the menu names the engine, and the model has no sound.</summary>
    [AvaloniaFact]
    public void MenuNamesTheSimulatorAndHasNoSound()
    {
        Assert.Equal("Simulator", new Ti30xView().EngineLine);
        Assert.False(Open().FindControl<MenuItem>("SoundItem")!.IsVisible);
    }
}
