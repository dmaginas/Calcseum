using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Calcseum.App;
using static Calcseum.SharpEl531th.Plugin.Tests.WindowDriver;

namespace Calcseum.SharpEl531th.Plugin.Tests;

/// <summary>
/// Clicks the keys in a window without a screen and reads the display. "M [n]" is an example of the manual and "G p." a
/// page of the guide, both in el531th-behaviour.md.
/// </summary>
public class El531thWindowTests
{
    private const DisplaySigns AllSigns = DisplaySigns.MoreLeft | DisplaySigns.MoreRight | DisplaySigns.MoreAbove
        | DisplaySigns.MoreBelow | DisplaySigns.SecondFunction | DisplaySigns.Fix | DisplaySigns.Sci | DisplaySigns.Eng
        | DisplaySigns.Deg | DisplaySigns.Rad | DisplaySigns.Grad | DisplaySigns.Hyperbolic | DisplaySigns.Alpha
        | DisplaySigns.Memory | DisplaySigns.Binary | DisplaySigns.Pental | DisplaySigns.Octal | DisplaySigns.Hexadecimal
        | DisplaySigns.Statistics;

    private static readonly El531thDisplay Dark = new("", null, CursorForm.Insert, "", "", DisplaySigns.None);

    /// <summary>REQ-01: the build puts the model beside the app, and <c>--model</c> finds it (G p. 3: 48 keys and RESET).</summary>
    [AvaloniaFact]
    public void AppFindsAndStartsTheModel()
    {
        Assert.True(File.Exists(Path.Combine(PluginFolder.DefaultPath, "sharp-el-531th", "Calcseum.SharpEl531th.dll")));

        var window = Assert.IsType<MainWindow>(
            StartWindow.Create(["--model", "Sharp EL-531TH"], PluginFolder.DefaultPath, LastModel, Sound));
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.IsType<El531thView>(window.FindControl<Viewbox>("Drawing")!.Child);
        Assert.Equal(("", "0."), Text(window)); // M, Replacement Procedure
        Assert.Equal(DisplaySigns.Deg, Display(window).Content!.Signs);
        Assert.Equal(49, Keys(window).Count);
        Assert.Equal(Enum.GetNames<El531thKey>().Order(), Keys(window).Select(key => key.Name!).Order());
    }

    /// <summary>The rows from top to bottom, each from left to right (G p. 3).</summary>
    [AvaloniaFact]
    public void KeysAreAtTheirPlaces()
    {
        var rows = Keys(Open())
            .GroupBy(key => key.Bounds.Y)
            .OrderBy(row => row.Key)
            .Select(row => string.Join(" | ", row.OrderBy(key => key.Bounds.X).Select(key => key.Content)));

        Assert.Equal(
            [
                "HOME | ON/C | ◀ | ▶ | ▲ | ▼ | 2ndF | MODE", "ALPHA | SET UP | DEL | RESET",
                "hyp | sin | cos | tan | π | DRG", "yˣ | √ | x² | x³ | log | ln",
                "Exp | a b/c | D°M'S | RCL | STO | M+", "7 | 8 | 9 | ( | )", "4 | 5 | 6 | × | ÷", "1 | 2 | 3 | + | −",
                "0 | . | +/− | =",
            ],
            rows);
    }

    /// <summary>The labels for 2ndF, and those for ALPHA and the statistics (G p. 3).</summary>
    [Fact]
    public void KeysHaveTheirSecondLabels()
    {
        var labels = KeyPlace.All.Where(place => place.Second.Length > 0).Select(place => place.Second);

        Assert.Equal(
            "OFF CA STAT VAR INS arc hyp sin⁻¹ cos⁻¹ tan⁻¹ DRG▶ ˣ√ x⁻¹ ³√ 10ˣ eˣ ←,→ d/c ↔DEG , M− RANDOM →rθ →xy x' y' "
            + "n! nCr nPr ▶HEX ▶BIN % ▶PEN ▶OCT MDF M-CLR ▶DEC",
            string.Join(' ', labels));
        Assert.Equal(
            "NOT AND OR XOR XNOR A B C D E F X Y M ȳ sy σy a b x̄ sx σx c r Σxy Σy Σy² n Σx Σx² ANS",
            string.Join(' ', KeyPlace.All.Where(place => place.Alpha.Length > 0).Select(place => place.Alpha)));
    }

    [AvaloniaFact]
    public void KeysAreInsideTheCaseWithoutOverlap()
    {
        var outline = new El531thModel().Outline;
        var window = Open();
        var places = Keys(window).Select(key => key.Bounds).ToList();

        for (var i = 0; i < places.Count; i++)
        {
            Assert.True(outline.FillContains(places[i].TopLeft) && outline.FillContains(places[i].BottomRight));
            Assert.False(places[i].Intersects(Display(window).Bounds));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    /// <summary>REQ-02, REQ-03, REQ-10.</summary>
    [AvaloniaFact]
    public void ClicksShowBothLines()
    {
        var window = Open();
        Click(window, El531thKey.Digit2, El531thKey.Add, El531thKey.Digit3);
        Assert.Equal(("2+", "3."), Text(window)); // Rule of G p. 5
        Click(window, El531thKey.Equals);
        Assert.Equal(("2+3=", "5."), Text(window));

        // G p. 5
        Click(window, El531thKey.OnClear, El531thKey.Digit0, El531thKey.DecimalPoint, El531thKey.Digit3, El531thKey.Digit2);
        Click(window, El531thKey.Divide, El531thKey.Digit1, El531thKey.DecimalPoint, El531thKey.Digit6);
        Click(window, El531thKey.Exponent, El531thKey.Digit1, El531thKey.Digit9);
        Assert.Equal(("0.32÷", "1.6 19"), Text(window));
        Click(window, El531thKey.Equals);
        Assert.Equal(("0.32÷1.6E19=", "2. -20"), Text(window));

        // M, Errors: division by 0
        Click(window, El531thKey.Digit5, El531thKey.Divide, El531thKey.Digit0, El531thKey.Equals);
        Assert.Equal(("Error 2", ""), Text(window));

        // Own choice: place of the error
        Click(window, El531thKey.Left);
        Assert.Equal(("5÷0", "0."), Text(window));
        Assert.Equal(1, Display(window).Content!.CursorPlace);
    }

    /// <summary>REQ-11, REQ-14, REQ-17: a function, a memory, and RANDOM, which gets its numbers from the view.</summary>
    [AvaloniaFact]
    public void ClicksCalculateFunctions()
    {
        var window = Open();
        Click(window, El531thKey.Sine, El531thKey.Digit6, El531thKey.Digit0, El531thKey.Equals);
        Assert.Equal(("sin60=", "0.866025403"), Text(window)); // M [4]
        Click(window, El531thKey.SquareRoot, El531thKey.Digit4, El531thKey.Digit9, El531thKey.Equals);
        Assert.Equal(("√49=", "7."), Text(window)); // From M [4]

        // G p. 20
        Click(window, El531thKey.Digit2, El531thKey.Digit5, El531thKey.Multiply, El531thKey.Digit2, El531thKey.Digit7);
        Click(window, El531thKey.MemoryAdd);
        Assert.Equal(("25×27M+", "675."), Text(window));
        Assert.Equal(DisplaySigns.Deg | DisplaySigns.Memory, Display(window).Content!.Signs);

        // M, Random Function
        Click(window, El531thKey.SecondFunction, El531thKey.Digit7, El531thKey.Digit3, El531thKey.Equals);
        var numbers = new HashSet<string>();
        for (var i = 0; i < 50; i++)
        {
            var (name, number) = Text(window);
            Assert.Equal("INT", name);
            Assert.InRange(int.Parse(number.TrimEnd('.'), System.Globalization.CultureInfo.InvariantCulture), 0, 99);
            numbers.Add(number);
            Click(window, El531thKey.Equals);
        }

        Assert.True(numbers.Count > 1);
    }

    /// <summary>REQ-18, REQ-19: a fraction and a time with their conversions.</summary>
    [AvaloniaFact]
    public void ClicksConvertFractionsAndTimes()
    {
        var window = Open();

        // M [8]
        Click(window, El531thKey.Digit3, El531thKey.Fraction, El531thKey.Digit1, El531thKey.Fraction, El531thKey.Digit2);
        Assert.Equal(("", "3r1r2."), Text(window));
        Click(window, El531thKey.Add, El531thKey.Digit4, El531thKey.Fraction, El531thKey.Digit3, El531thKey.Equals);
        Assert.Equal(("3r1r2+4r3=", "4r5r6."), Text(window));
        CapturePixels(window); // A character without a drawing would end the app.
        Click(window, El531thKey.Fraction);
        Assert.Equal(("3r1r2+4r3=", "4.833333333"), Text(window));
        Click(window, El531thKey.SecondFunction, El531thKey.Fraction);
        Assert.Equal(("3r1r2+4r3=", "29r6."), Text(window));

        // G p. 18
        Click(window, El531thKey.Digit2, El531thKey.Digit4, El531thKey.Sexagesimal, El531thKey.Digit2, El531thKey.Digit8);
        Click(window, El531thKey.Sexagesimal, El531thKey.Digit3, El531thKey.Digit5);
        Assert.Equal(("", "24°28′35\""), Text(window));
        Click(window, El531thKey.SecondFunction, El531thKey.Sexagesimal);
        Assert.Equal(("24°28°35°=", "24.47638889"), Text(window));
        CapturePixels(window);
        Click(window, El531thKey.SecondFunction, El531thKey.Sexagesimal);
        Assert.Equal(("24°28°35°=", "24°28′35\""), Text(window));
        CapturePixels(window);
    }

    /// <summary>REQ-20: the conversions of G p. 26, the letters, and the logical operations.</summary>
    [AvaloniaFact]
    public void ClicksCalculateWithNumberBases()
    {
        const El531thKey second = El531thKey.SecondFunction;
        var window = Open();

        // M [9]
        Click(window, El531thKey.Digit2, El531thKey.Digit5, second, El531thKey.Divide);
        AssertShown("25▶BIN", "11001", DisplaySigns.Binary);

        // G p. 26
        Click(window, El531thKey.OnClear, second, El531thKey.Multiply, El531thKey.Digit1, El531thKey.Power, El531thKey.Square);
        AssertShown("", "1AC", DisplaySigns.Hexadecimal);
        Click(window, second, El531thKey.Divide);
        AssertShown("1AC▶BIN", "110101100", DisplaySigns.Binary);
        Click(window, second, El531thKey.Add);
        AssertShown("110101100▶PE", "3203", DisplaySigns.Pental | DisplaySigns.MoreRight);
        Click(window, second, El531thKey.Subtract);
        AssertShown("3203▶OCT", "654", DisplaySigns.Octal);
        Click(window, second, El531thKey.Equals);
        AssertShown("654▶DEC", "428.", DisplaySigns.None);

        // G p. 26
        Click(window, El531thKey.OnClear, second, El531thKey.Divide);
        Click(window, El531thKey.Digit1, El531thKey.Digit0, El531thKey.Digit1, El531thKey.Digit1, El531thKey.Sine);
        AssertShown("1011AND", "0", DisplaySigns.Binary);
        Click(window, El531thKey.Digit1, El531thKey.Digit0, El531thKey.Digit1, El531thKey.Equals);
        AssertShown("1011AND101=", "1", DisplaySigns.Binary);

        // M [9]: 5A OR C3
        Click(window, El531thKey.OnClear, second, El531thKey.Multiply, El531thKey.Digit5, El531thKey.Power, El531thKey.Cosine);
        Click(window, El531thKey.Square, El531thKey.Digit3, El531thKey.Equals);
        AssertShown("5AORC3=", "db", DisplaySigns.Hexadecimal);

        // Own choice: form of the other operations
        foreach (var (key, text) in new[]
            { (El531thKey.Hyperbolic, "NOT"), (El531thKey.Tangent, "ANSXOR"), (El531thKey.Pi, "ANSXNOR"), (El531thKey.ChangeSign, "NEG") })
        {
            Click(window, El531thKey.OnClear, key);
            Assert.Equal((text, "0"), Text(window));
            CapturePixels(window);
        }

        void AssertShown(string equation, string number, DisplaySigns signs)
        {
            Assert.Equal((equation, number), Text(window));
            Assert.Equal(DisplaySigns.Deg | signs, Display(window).Content!.Signs);
            CapturePixels(window); // A character without a drawing would end the app.
        }
    }

    /// <summary>REQ-21, REQ-22: the example M [14] with STAT, the values of the manual in the upper line, and x' and y'.</summary>
    [AvaloniaFact]
    public void ClicksEvaluateData()
    {
        var window = Open();

        // M [14]; lines and signs: G p. 29 and 30
        Click(window, El531thKey.Mode, El531thKey.Digit1, El531thKey.Digit0);
        AssertShown("Stat 0", "0.");
        Click(window, El531thKey.Digit3, El531thKey.Digit0, El531thKey.MemoryAdd);
        AssertShown("DATA SET=", "1.");
        Click(window, El531thKey.Digit4, El531thKey.Digit0, El531thKey.Store, El531thKey.Digit2);
        AssertShown("40,", "2."); // Own choice: upper line
        Click(window, El531thKey.MemoryAdd);
        AssertShown("DATA SET=", "2.");
        Click(window, El531thKey.Digit5, El531thKey.Digit0, El531thKey.MemoryAdd);
        AssertShown("DATA SET=", "3.");
        Click(window, El531thKey.Down, El531thKey.Down, El531thKey.Down);
        AssertShown("X2=", "40.", DisplaySigns.MoreAbove | DisplaySigns.MoreBelow);
        Click(window, El531thKey.Digit4, El531thKey.Digit5, El531thKey.Store, El531thKey.Digit3, El531thKey.MemoryAdd);
        AssertShown("X2=", "45.", DisplaySigns.MoreAbove | DisplaySigns.MoreBelow);
        Click(window, El531thKey.Down);
        AssertShown("N2=", "3.", DisplaySigns.MoreAbove | DisplaySigns.MoreBelow);
        Click(window, El531thKey.Down, El531thKey.Digit6, El531thKey.Digit0, El531thKey.MemoryAdd);
        AssertShown("X3=", "60.", DisplaySigns.MoreAbove | DisplaySigns.MoreBelow);

        // Mathematics, from these data
        Click(window, El531thKey.OnClear, El531thKey.Recall, El531thKey.DecimalPoint);
        AssertShown("Σx=", "225.");
        Click(window, El531thKey.Recall, El531thKey.Digit0);
        AssertShown("n=", "5.");
        Click(window, El531thKey.Recall, El531thKey.Digit4);
        AssertShown("ẋ=", "45.");

        // Own choice: forms. LINE has all values but c, QUAD has c.
        Click(window, El531thKey.Mode, El531thKey.Digit1, El531thKey.Digit1);
        foreach (var (key, form) in new[]
            {
                (El531thKey.Digit0, "n"), (El531thKey.Digit1, "Σxy"), (El531thKey.Digit2, "Σy"), (El531thKey.Digit3, "Σy²"),
                (El531thKey.Digit4, "ẋ"), (El531thKey.Digit5, "sx"), (El531thKey.Digit6, "σx"), (El531thKey.Digit7, "ȳ"),
                (El531thKey.Digit8, "sy"), (El531thKey.Digit9, "σy"), (El531thKey.DecimalPoint, "Σx"),
                (El531thKey.ChangeSign, "Σx²"), (El531thKey.OpenParenthesis, "a"), (El531thKey.CloseParenthesis, "b"),
                (El531thKey.Divide, "r"),
            })
        {
            Click(window, El531thKey.OnClear, El531thKey.Alpha, key);
            AssertShown(form, "0.");
        }

        Click(window, El531thKey.Mode, El531thKey.Digit1, El531thKey.Digit2, El531thKey.Alpha, El531thKey.Multiply);
        AssertShown("c", "0.");

        // Mathematics: y = x²; own choice: upper line
        Click(window, El531thKey.OnClear);
        foreach (var (x, y) in new[]
            { (El531thKey.Digit0, El531thKey.Digit0), (El531thKey.Digit1, El531thKey.Digit1), (El531thKey.Digit2, El531thKey.Digit4) })
        {
            Click(window, x, El531thKey.Store, y, El531thKey.MemoryAdd);
        }

        Click(window, El531thKey.Digit3, El531thKey.SecondFunction, El531thKey.CloseParenthesis);
        AssertShown("3y'", "9.");
        Click(window, El531thKey.Digit4, El531thKey.SecondFunction, El531thKey.OpenParenthesis);
        AssertShown("4x'", "2.");
        Click(window, El531thKey.SecondFunction, El531thKey.Exponent);
        AssertShown("4x'", "-2.");

        void AssertShown(string equation, string number, DisplaySigns signs = DisplaySigns.None)
        {
            Assert.Equal((equation, number), Text(window));
            Assert.Equal(DisplaySigns.Deg | DisplaySigns.Statistics | signs, Display(window).Content!.Signs);
            CapturePixels(window); // A character without a drawing would end the app.
        }
    }

    /// <summary>A character without a drawing would end the app, so each form of the upper line is drawn once.</summary>
    [AvaloniaFact]
    public void FunctionsAndEndingsCanBeDrawn()
    {
        const El531thKey second = El531thKey.SecondFunction;
        const El531thKey one = El531thKey.Digit1;
        El531thKey[] trigonometric = [El531thKey.Sine, El531thKey.Cosine, El531thKey.Tangent];
        El531thKey[] memories =
        [
            El531thKey.Power, El531thKey.SquareRoot, El531thKey.Square, El531thKey.Cube, El531thKey.Logarithm,
            El531thKey.NaturalLogarithm, El531thKey.Recall, El531thKey.Store, El531thKey.MemoryAdd,
        ];
        El531thKey[] withTwoFunctions =
            [El531thKey.Power, El531thKey.Square, El531thKey.Cube, El531thKey.Logarithm, El531thKey.NaturalLogarithm];
        El531thKey[][] sequences =
        [
            [El531thKey.Pi], [El531thKey.SquareRoot],
            .. trigonometric.SelectMany(key => new El531thKey[][]
            {
                [key], [second, key], [El531thKey.Hyperbolic, key], [second, El531thKey.Hyperbolic, key],
            }),
            .. withTwoFunctions.SelectMany(key => new El531thKey[][] { [one, key], [one, second, key] }),
            [one, second, El531thKey.Digit4], [one, second, El531thKey.Digit5], [one, second, El531thKey.Digit6],
            .. memories.SelectMany(key => new El531thKey[][] { [El531thKey.Alpha, key], [one, El531thKey.Store, key] }),
            [El531thKey.Alpha, El531thKey.Equals], [one, second, one], [one, El531thKey.MemoryAdd],
            [one, second, El531thKey.MemoryAdd], [one, second, El531thKey.Pi],
            [one, El531thKey.AngularUnit, second, El531thKey.Pi],
            [one, El531thKey.AngularUnit, El531thKey.AngularUnit, second, El531thKey.Pi],
            .. new[] { El531thKey.Digit8, El531thKey.Digit9 }.SelectMany(key => new El531thKey[][]
            {
                [one, second, El531thKey.Store, one, second, key],
                [one, second, El531thKey.Store, one, second, key, second, El531thKey.Exponent],
            }),
            .. new[] { El531thKey.Digit0, one, El531thKey.Digit2, El531thKey.Digit3 }.SelectMany(key => new El531thKey[][]
            {
                [second, El531thKey.Digit7, key], [second, El531thKey.Digit7, key, El531thKey.Equals],
            }),
        ];
        var window = Open();
        foreach (var keys in sequences)
        {
            Click(window, El531thKey.Reset);
            Click(window, keys);
            Assert.NotEqual("", Text(window).Equation);
            CapturePixels(window);
        }
    }

    /// <summary>The window shows the same as an engine that gets the same keys.</summary>
    [AvaloniaFact]
    public void EachButtonSendsItsKey()
    {
        foreach (var key in Enum.GetValues<El531thKey>())
        {
            var window = Open();
            var engine = new El531thCalculator(_ => 0); // No key alone leads to RANDOM.

            // The first line stores an equation, the key works on the entry 8 − 2, and the keys after it show what it did.
            El531thKey[] keys =
            [
                El531thKey.Digit1, El531thKey.Add, El531thKey.Digit1, El531thKey.Equals,
                El531thKey.Digit8, El531thKey.Subtract, El531thKey.Digit2, key, key, El531thKey.Digit3, El531thKey.Equals,
            ];
            foreach (var next in keys)
            {
                Click(window, next);
                engine.Press(next);
                Assert.Equal(engine.Display, Display(window).Content);
            }

            window.Close();
        }
    }

    /// <summary>All characters that the engine writes into the upper line; they look different from each other.</summary>
    [AvaloniaFact]
    public void UpperLineDrawsEachCharacterDifferently()
    {
        const string characters = " 0123456789.E-−+×÷()=ANSKFTBIXCGORMLro?!%,^√⇒▶πθ²³⁻DPYHaceghilnstxy°QUVWbσΣẋȳ'";
        AssertAllDifferent(characters.Select(character => Dark with { Equation = character.ToString() }));
        AssertAllDifferent([Dark, Dark with { Equation = "1" }, Dark with { Equation = " 1" }, Dark with { Equation = "           1" }]);
    }

    [AvaloniaFact]
    public void LowerLineDrawsEachCharacterDifferently()
    {
        string[] numbers = ["", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "-", "0.", "1'000", "1000", "1000.", "-1'234'567'890.",
            "A", "b", "C", "d", "E", "F", "A4d", "FFFFFFFF61", "r", "1r2.", "112.", "4r5r6.", "-16807r3125.", "1°", "1′", "1\"", "1°0′0\"", "1000′", "1′000", "1.5\"", "1.5′", "-1234°56′47\""];
        AssertAllDifferent(numbers.Select(number => Dark with { Number = number }));
        string[] exponents = ["", "00", "01", "10", "-01", "99", "-99"];
        AssertAllDifferent(exponents.Select(exponent => Dark with { Number = "1.", Exponent = exponent }));
    }

    [AvaloniaFact]
    public void SignsAndCursorsAreDrawnDifferently()
    {
        AssertAllDifferent(
            Enum.GetValues<DisplaySigns>().Select(sign => Dark with { Signs = sign }).Append(Dark with { Signs = AllSigns }));
        AssertAllDifferent(
        [
            Dark, Dark with { CursorPlace = 0 }, Dark with { CursorPlace = 11 },
            Dark with { CursorPlace = 0, CursorForm = CursorForm.Overwrite },
            Dark with { CursorPlace = 11, CursorForm = CursorForm.Overwrite },
        ]);
    }

    /// <summary>Own choice: each sign has its own place, with a gap to the others. The four signs of the bases share one.</summary>
    [AvaloniaFact]
    public void SignsDoNotOverlap()
    {
        var window = Open();
        var areas = Enum.GetValues<DisplaySigns>()
            .Where(sign => sign is not (DisplaySigns.None or DisplaySigns.Pental or DisplaySigns.Octal or DisplaySigns.Hexadecimal))
            .Select(sign => (Sign: sign, Area: FindDrawnArea(window, Dark with { Signs = sign }))).ToList();
        for (var i = 0; i < areas.Count; i++)
        {
            Assert.All(areas.Skip(i + 1), other => Assert.False(
                areas[i].Area.Inflate(2).Intersects(other.Area), $"{areas[i]} is too near to {other}"));
        }

        // The longest equation of dots and the largest number do not touch them either.
        var lines = Dark with { Equation = new string('W', 12), Number = "-8'888'888'888.", Exponent = "-88" };
        var text = FindDrawnArea(window, lines);
        Assert.All(areas.Where(sign => sign.Sign != DisplaySigns.Binary), sign => Assert.False(sign.Area.Intersects(text), $"{sign}"));
    }

    /// <summary>A character without a drawing would end the app, so each text of the menus and errors is drawn once.</summary>
    [AvaloniaFact]
    public void MenusAndErrorsCanBeDrawn()
    {
        El531thKey[][] sequences =
        [
            [El531thKey.SetUp], [El531thKey.SetUp, El531thKey.Digit0], [El531thKey.SetUp, El531thKey.Digit0, El531thKey.Down],
            [El531thKey.SetUp, El531thKey.Digit1], [El531thKey.Mode], [El531thKey.SecondFunction, El531thKey.ChangeSign],
            [El531thKey.SecondFunction, El531thKey.ChangeSign, El531thKey.Digit0],
            [El531thKey.SecondFunction, El531thKey.ChangeSign, El531thKey.Digit1],
            [El531thKey.CloseParenthesis, El531thKey.Equals], [El531thKey.SecondFunction, El531thKey.OnClear],
            [El531thKey.Add, El531thKey.Digit5, El531thKey.Equals],
            [El531thKey.Mode, El531thKey.Digit1], [El531thKey.Mode, El531thKey.Digit1, El531thKey.Down],
            [El531thKey.Mode, El531thKey.Digit1, El531thKey.Down, El531thKey.Down],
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
        Assert.Equal("Simulator", new El531thView().EngineLine);
        Assert.False(Open().FindControl<MenuItem>("SoundItem")!.IsVisible);
    }

    private static void AssertAllDifferent(IEnumerable<El531thDisplay> contents)
    {
        var window = Open();
        var images = new HashSet<string>();
        foreach (var content in contents)
        {
            Display(window).Content = content;
            Assert.True(images.Add(CapturePixels(window)), $"{content} looks like another one.");
        }

        window.Close();
    }
}
