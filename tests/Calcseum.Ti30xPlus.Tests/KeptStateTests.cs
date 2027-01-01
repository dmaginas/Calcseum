using System.Reflection;
using System.Text.Json.Nodes;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-23 to REQ-25: off and on, the state that is kept, and damaged states (sections Power and kept memory and Own choices of
/// story 6 of ti30x-behaviour.md). The shared cases hold the screens; here the calculator that was opened again is compared with
/// one that was only switched off and on.
/// </summary>
public class KeptStateTests
{
    private const string SetClassic = "mode ▼ ▼ ▼ ▼ ▼ ▶ enter clear";

    /// <summary>L1 and L2 with points that determine every regression.</summary>
    private const string TwoLists = "data 1 ▼ 2 ▼ 3 ▼ 4 ▼ 5 enter ▶ 2nd ▲ 2 ▼ 3 ▼ 7 ▼ 5 ▼ 11 enter 2nd quit";

    /// <summary>Each part of the state has a value of its own, and each kind of value and of row occurs.</summary>
    private static readonly string Full = string.Join(
        ' ',
        Variables,
        "data 1 ▼ 2 ▼ 3 enter ▶ 2nd ▲ 2 ▼ 3 ▼ 7 enter ▶ 2nd ▲ sto→ data 1 × 2 enter 2nd quit",
        "2nd data 4 ▼ ▼ ▼ ▼ enter 2nd quit",
        "table 1 2 x enter x + 1 enter clear 3 ▼ 2 ▼ ▶ enter 2nd quit",
        "4 n/d 6 enter 4 2nd U 5 ▼ 9 enter 2nd √ 2 ▶ enter ln ln ln 2 ▶ 8 ▶ enter e□ 2 ▶ enter math ▶ 1 (−) 3 ▶ enter",
        "127 2nd base n 1 enter 1.5 math ▶ ▶ 6 enter 3 + 4 π π π enter",
        "2nd set op × 2 enter 4 2nd op",
        "2nd expr-eval x + 1 enter 2nd quit",
        "mode ▶ enter ▼ ▶ enter ▼ ▶ ▶ enter ▼ ▶ enter clear");

    /// <summary>A whole number, 1/3, √2, 5π/6, 2÷3, 1E−99, 1+2i, and −7 in x, y, z, t, a, b, c, and d.</summary>
    private static string Variables => string.Join(
        ' ',
        new[] { "5", "1 n/d 3 ▶", "2nd √ 2 ▶", "n/d 5 π ▼ 6 ▶", "2 ÷ 3", "1 EE (−) 99", "1 + 2 π π π", "(−) 7" }
            .Select((value, i) => $"{value} sto→ {Repeat("x", i + 1)} enter"));

    /// <summary>REQ-24: when a case ends, the state read gives the same state again, and the screen of 2nd [off] and on.</summary>
    [Theory]
    [MemberData(nameof(SharedCaseTests.ReadCases), MemberType = typeof(SharedCaseTests))]
    public void EachSharedCaseCanBeOpenedAgain(string group, string source, string steps)
    {
        var calculator = Keys.Check($"{group}, {source}", steps);
        var text = calculator.KeptText;
        var reopened = new Ti30xCalculator(randomStart: 99, text);
        Assert.Equal(text, reopened.KeptText);

        if (calculator.Screen.IsOff)
        {
            calculator.Press(Ti30xKey.On);
        }

        if (calculator.Screen.Lines[0] == "MEMORY CLEARED")
        {
            calculator.Press(Ti30xKey.Clear); // 2nd does not work on this screen.
        }

        Keys.Press(calculator, calculator.Screen.Second ? "off on" : "2nd off on");
        Assert.Equal(text, calculator.KeptText);
        Assert.True(calculator.Screen.Shows(reopened.Screen), $"{group}: {steps} shows {string.Join("; ", reopened.Screen.Lines)}");
    }

    /// <summary>
    /// REQ-23, own choices 2nd [off] and on after the three minutes: 2nd [off] leaves the empty home screen from everywhere, and
    /// after the three minutes, on brings back the same screen.
    /// </summary>
    [Theory]
    [InlineData("12 +")]
    [InlineData("1 n/d")]
    [InlineData("1 enter ▲")]
    [InlineData("1 ÷ 0 enter")]
    [InlineData("mode ▼ ▶")]
    [InlineData("math ▶")]
    [InlineData("2nd random")]
    [InlineData("2nd recall")]
    [InlineData("2nd clrvar")]
    [InlineData("2nd reset")]
    [InlineData("2nd complex")]
    [InlineData("2nd base n")]
    [InlineData("2nd constants")]
    [InlineData("2nd convert")]
    [InlineData("2nd convert 1 ▼")]
    [InlineData("data")]
    [InlineData("data 5")]
    [InlineData("data sto→ data 2")]
    [InlineData("data sto→ data")]
    [InlineData("data data")]
    [InlineData("data data ◀ 1")]
    [InlineData("data data ◀ 3 enter enter x ▶")]
    [InlineData("data 1 ÷ 0 enter")]
    [InlineData("2nd data")]
    [InlineData("2nd data 2")]
    [InlineData("2nd data ▶ 1")]
    [InlineData("2nd data ▶ 1 7")]
    [InlineData("data 1 enter 2nd data 2 ▼ ▼ enter")]
    [InlineData("table")]
    [InlineData("table 1")]
    [InlineData("table 1 2 x ▶")]
    [InlineData("table 1 2 x enter enter 7")]
    [InlineData("table 1 2 x enter enter ▼ ▼ ▼ enter")]
    [InlineData("2nd set op × 2")]
    [InlineData("2nd set op × 2 enter")]
    [InlineData("2nd expr-eval x ▶")]
    [InlineData("2nd expr-eval x enter")]
    public void OffWorksFromEverywhere(string opening)
    {
        var calculator = Keys.Press(new Ti30xCalculator(), opening);
        var open = calculator.Screen;
        Assert.NotEqual([""], open.Lines);

        Keys.Check(calculator, opening, "wait <off> {} 3 enter 2nd clear <off> {} on");
        Assert.True(open.Shows(calculator.Screen), $"{opening}: on shows {string.Join("; ", calculator.Screen.Lines)}");

        var text = calculator.KeptText;
        Keys.Check(calculator, opening, "2nd off <off> {} 5 <off> wait <off> on <>");
        Assert.Equal(text, calculator.KeptText);
        Assert.False(calculator.Screen.Second || calculator.Screen.MultiTap || calculator.Screen.ListMarks);
        Assert.DoesNotContain(true, calculator.SwitchedOffDots());
        Assert.Equal("7|7", Keys.ReadNewestPair(Keys.Press(calculator, "on 7 enter").Screen));
    }

    /// <summary>REQ-24: the calculator that was opened again shows the same with each of these keys.</summary>
    [Fact]
    public void VariablesComeBack()
    {
        var text = AssertReopens(
            Variables,
            $"2nd recall {Repeat("▼", 7)} 2nd quit x + x x enter x x x x² enter x x x x × 6 enter 5 ◂▸≈ enter "
            + $"{Repeat("x", 5)} × 3 enter {Repeat("x", 6)} enter {Repeat("x", 7)} x² enter {Repeat("x", 8)} enter").KeptText;
        Assert.All(["\"surd\"", "\"pi\"", "\"imaginary\"", "\"1/3\"", "\"-7\"", "\"isDecimal\":true"], part => Assert.Contains(part, text));
    }

    [Fact]
    public void ListsComeBack()
    {
        var many = string.Join(" ▼ ", Enumerable.Range(1, DataEditor.LargestLength).Select(number => $"{number}"));
        var reopened = AssertReopens(
            $"data {many} enter ▶ 2nd ▲ sto→ data 1 × 2 enter ▶ 1 n/d 3 ▼ 2nd √ 2 ) ▼ 2 ÷ 3 enter",
            $"data {Repeat("▼", 49)} ▶ ◂▸≈ 2nd ▲ ▶ ▼ enter clear ▼ ▼ ◂▸≈ ◀ ◀ 2nd ▲ 9 enter ▶ sto→ clear clear ▶ 2nd quit");

        // The formula is not calculated again when it is read, but it follows the next change.
        Keys.Check(reopened, "lists", "data 9 enter ▶ ▲ <9|›18|1⁄3; 2|4|√2; 3|6|0.666667; 4|8|-------; [L2(1)=]18>");
    }

    /// <summary>REQ-24: the values, x′(, and y′( after 1-VAR STATS, 2-VAR STATS, and the nine regressions.</summary>
    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    [InlineData(3, 4)]
    [InlineData(4, 4)]
    [InlineData(5, 4)]
    [InlineData(6, 4)]
    [InlineData(7, 4)]
    [InlineData(8, 4)]
    [InlineData(9, 4)]
    [InlineData(10, 4)]
    [InlineData(11, 4)]
    public void StatisticsComeBack(int item, int rows)
    {
        // Each value goes into an entry; behind a function, 5 is its argument.
        var use = string.Join(' ', Enumerable.Range(0, 20).Select(place => $"2nd data 1 {Repeat("▼", place)} enter 5 ) enter clear clear"));
        var reopened = AssertReopens($"{TwoLists} 2nd data {Repeat("▼", item)} enter {Repeat("▼", rows)} enter", use);
        Assert.DoesNotContain("\"statistics\":null", reopened.KeptText);
    }

    /// <summary>Sx of a single value and the line of equal x are Error, and stay so.</summary>
    [Fact]
    public void StatisticsWithoutSomeValuesComeBack() => AssertReopens(
        "data 3 enter ▶ 4 enter 2nd quit 2nd data 3 ▼ ▼ ▼ enter", $"2nd data 1 {Repeat("▼", 18)} 2nd quit");

    [Theory]
    [InlineData("mode ▶ enter ▼ ▶ enter ▼ ▶ ▶ enter ▼ ▶ enter ▼ ▼ ▶ enter clear")]
    [InlineData("mode ▶ ▶ enter ▼ ▶ ▶ enter ▼ ▶ enter ▼ ▶ ▶ enter ▼ ▶ enter clear")]
    [InlineData("mode ▼ ▼ ▼ ▼ ▶ ▶ enter clear")]
    [InlineData("mode ▼ ▼ ▼ ▼ ▶ ▶ ▶ enter clear")]
    public void ModesComeBack(string modes)
    {
        var reopened = AssertReopens(modes, "1 n/d 4 enter ◂▸≈ 5 π enter 2nd √ (−) 4 enter clear clear 7 enter mode ▼ ▼ ▼ ▼");
        Assert.NotEqual(
            JsonNode.Parse(new Ti30xCalculator().KeptText)!["settings"]!.ToJsonString(),
            JsonNode.Parse(reopened.KeptText)!["settings"]!.ToJsonString());
    }

    /// <summary>REQ-24: 37 lines with each template and a result of each form; each line can be pasted, those of MATHPRINT also in CLASSIC.</summary>
    [Theory]
    [InlineData(
        "",
        "4 n/d 6 enter|4 2nd U 5 ▼ 9 enter|2nd √ 8 enter|3 2nd ⁿ√ 64 enter|2 xⁿ 5 enter|3 2nd 1/x enter|e□ 2 enter|e□ e□ 3 enter|"
        + "ln ln ln 2 ▶ 8 enter|math ▶ 1 (−) 3 enter|math 5 1 ▶ 4 ▶ x × 2 enter|math 6 1 ▶ 5 ▶ x enter|2 xⁿ 3 xⁿ 2 enter|"
        + "9 n/d 2 ▶ math 1 enter|253 math 4 enter|1 + 2nd √ 2 enter|5 π n/d 6 enter|(−) 2 π enter|2 ÷ 3 enter|1 EE 50 enter")]
    [InlineData(
        SetClassic,
        "4 n/d 6 enter|4 2nd U 5 n/d 9 enter|2nd √ 8 ) enter|3 2nd ⁿ√ 64 enter|2 xⁿ 5 enter|3 2nd 1/x enter|e□ 2 ) enter|e□ e□ 3 ) enter|"
        + "ln ln ln 8 2nd , 2 ) enter|math ▶ 1 (−) 3 ) enter|math 5 x × 2 2nd , x 2nd , 1 2nd , 4 ) enter|math 6 x 2nd , x 2nd , 1 2nd , 5 ) enter|"
        + "2 xⁿ 3 xⁿ 2 enter|9 n/d 2 math 1 enter|253 math 4 enter|1 + 2nd √ 2 ) enter|5 π n/d 6 enter|(−) 2 π enter|2 ÷ 3 enter|1 EE 50 enter")]
    public void HistoryComesBack(string setup, string entries)
    {
        string[] both =
        [
            .. entries.Split('|'), "1.5 math ▶ ▶ 6 enter", "127 2nd base n 1 enter", "5 2nd base n 2 enter", "9 2nd base n 4 enter",
            "3 + 4 π π π enter", "( 3 + 4 π π π ) 2nd complex 4 enter", "5 2nd complex 4 enter", "2nd constants 1 enter",
            "2nd set op × 2 enter 4 2nd op", "2nd op", "( 2 ) 2nd convert 1 enter enter", "2nd random 1 enter", "2nd answer enter",
            "4 prb prb 2 enter", "8 enter", "1 ÷ 3 enter", "◂▸≈",
        ];
        Assert.Equal(Ti30xCalculator.HistoryLength, both.Length);
        var before = $"{setup} {string.Join(' ', both)}";
        var history = JsonNode.Parse(Keys.Press(new Ti30xCalculator(), before).KeptText)!["history"]!.AsArray();
        Assert.Equal(Ti30xCalculator.HistoryLength, history.Count);

        var paste = string.Join(' ', Enumerable.Range(1, 2 * both.Length).Select(line => $"{Repeat("▲", line)} enter clear"));
        AssertReopens(before, $"◂▸≈ clear {paste} {(setup.Length == 0 ? $"{SetClassic} {paste}" : "")}");
    }

    [Theory]
    [InlineData(
        "table 1 clear 2 x + 1 enter x x² enter 3 ▼ 2 ▼ ▼ enter",
        "table 1 enter enter enter enter enter enter ▼ ▼ ▼ ▶ clear 2nd quit table 2 4 ) enter table 3 4 ) enter")]
    [InlineData("table 1 clear n/d x ▼ 2 enter enter 3 ▼ 2 ▼ ▶ enter ▼ enter 5 enter", "table 1 enter enter ▼ ▼ ▼ enter 5 enter")]
    [InlineData("2nd set op × n/d 2 ▼ 3 enter", "2nd set op 2nd quit 4 2nd op 2nd op")]
    [InlineData("2nd expr-eval 2 x + x x x enter 3 enter 4 enter", "2nd expr-eval enter enter enter")]
    [InlineData("table 1 clear 2 x", "table 2 3 ) enter")]
    [InlineData("table 1 clear 2 x enter enter 7", "table 2 3 ) enter table 1 enter enter")]
    [InlineData("1 ÷ 0 enter clear clear π π π enter", "2nd answer enter ◂▸≈ 2nd answer × 2 enter")]
    [InlineData("2 ÷ 3 enter", "2nd answer × 3 enter ◂▸≈")]
    [InlineData("2nd set op × 2 enter 3 2nd op 2nd set op + 1 enter", "2nd op 2nd op")]
    public void TextsAndResultsComeBack(string before, string after) => AssertReopens(before, after);

    /// <summary>REQ-24, own choice Damaged state: kept values count, also those of a formula with rand.</summary>
    [Fact]
    public void RandomListIsNotCalculatedAgain() =>
        AssertReopens("data 1 ▼ 2 ▼ 3 enter ▶ 2nd ▲ sto→ 2nd random 1 × data 1 enter", "data ▶ ▼ enter clear 2nd quit 2nd random 1 enter");

    /// <summary>Own choice Random numbers: only a calculator without a kept state uses the random start.</summary>
    [Fact]
    public void RandomStartCountsOnlyWithoutAKeptState()
    {
        const string rand = "2nd random 1 enter";
        var kept = new Ti30xCalculator(5).KeptText;
        Assert.Contains("0.000093165", Keys.ReadNewestPair(Keys.Press(new Ti30xCalculator(7, kept), rand).Screen));
        Assert.Contains("0.000093165", Keys.ReadNewestPair(Keys.Press(new Ti30xCalculator(5, "{}"), rand).Screen));
    }

    /// <summary>REQ-25: each part removed, or replaced by one of another kind, gives a reset calculator.</summary>
    [Fact]
    public void EachDamagedPartGivesAResetCalculator()
    {
        string[] others = ["null", "true", "1.5", "\"?\"", "[]", "{}"];
        string[] optional = ["decimals", "count", "formula", "statistics", "parts", "base"];
        string[] fixedLengths = ["variables", "lists", "functions", "values"];
        var full = Keys.Press(new Ti30xCalculator(), Full).KeptText;
        Assert.Equal(full, new Ti30xCalculator(1, full).KeptText);

        var root = JsonNode.Parse(full)!;
        var damaged = 0;
        Visit(root);
        Assert.Equal(full, root.ToJsonString(new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        Assert.True(damaged > 2000, $"only {damaged} damaged texts");

        void Visit(JsonNode node)
        {
            if (node is JsonObject fields)
            {
                foreach (var (name, value) in fields.ToList())
                {
                    Replace(value, other => fields[name] = other, canBeNull: optional.Contains(name));
                    var place = fields.IndexOf(name);
                    fields.Remove(name);
                    AssertDamaged(root, $"without {node.GetPath()}.{name}");
                    fields.Insert(place, name, value);
                    fields.Add("more", 1);
                    AssertDamaged(root, $"with more in {node.GetPath()}");
                    fields.Remove("more");
                    if (value is not null)
                    {
                        Visit(value);
                    }
                }
            }
            else if (node is JsonArray items)
            {
                for (var i = 0; i < items.Count; i++)
                {
                    var place = i;
                    var value = items[i];
                    var isStatistic = node.GetPropertyNameOrEmpty() == "values";
                    Replace(value, other => items[place] = other, canBeNull: isStatistic);
                    if (fixedLengths.Contains(node.GetPropertyNameOrEmpty()))
                    {
                        items.RemoveAt(i);
                        AssertDamaged(root, $"without {node.GetPath()}[{i}]");
                        items.Insert(i, value);
                    }

                    if (value is not null)
                    {
                        Visit(value);
                    }
                }
            }
        }

        void Replace(JsonNode? value, Action<JsonNode?> put, bool canBeNull)
        {
            var path = value?.GetPath() ?? "null";
            foreach (var other in others.Select(text => JsonNode.Parse(text)))
            {
                if (value?.GetValueKind() != other?.GetValueKind() && !(other is null && canBeNull)
                    && !(value is JsonValue && value.GetValueKind() is System.Text.Json.JsonValueKind.False && other?.GetValueKind() is System.Text.Json.JsonValueKind.True))
                {
                    put(other);
                    AssertDamaged(root, $"{other?.ToJsonString() ?? "null"} for {path}");
                }
            }

            put(value);
        }

        void AssertDamaged(JsonNode text, string what)
        {
            damaged++;
            AssertIsReset(text.ToJsonString(), what);
        }
    }

    /// <summary>REQ-25: texts that are no state at all.</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not JSON")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("1")]
    public void OtherTextGivesAResetCalculator(string? text) => AssertIsReset(text, text ?? "null");

    /// <summary>REQ-25: well-formed JSON with a content that no calculator can have.</summary>
    [Theory]
    [InlineData("later format", "$.format", "2")]
    [InlineData("38 entries", "$.history", "", 38)]
    [InlineData("51 elements", "$.lists[0].elements", "", 51)]
    [InlineData("unknown symbol", "$.functions[0]", """["?"]""")]
    [InlineData("empty symbol", "$.functions[0]", """[""]""")]
    [InlineData("two digits as one symbol", "$.functions[0]", """["12"]""")]
    [InlineData("constant that does not exist", "$.functions[0]", """["\uE011?"]""")]
    [InlineData("name of a list outside of a formula", "$.functions[0]", """["L1"]""")]
    [InlineData("unknown template", "$.functions[0]", """[{"fractions": [["1"], ["3"]]}]""")]
    [InlineData("fraction without its denominator", "$.functions[0]", """[{"fraction": [["1"]]}]""")]
    [InlineData("two templates in one", "$.functions[0]", """[{"power": [["1"]], "absolute": [["1"]]}]""")]
    [InlineData("five levels", "$.functions[0]", """[{"power": [[{"power": [[{"power": [[{"power": [[{"power": [["2"]]}]]}]]}]]}]]}]""")]
    [InlineData("denominator 0", "$.variables[1].value.number", "\"1/0\"")]
    [InlineData("fraction not in lowest terms", "$.variables[1].value.number", "\"2/6\"")]
    [InlineData("another value than ans", "$.variables[1].value.number", "\"1/4\"")]
    [InlineData("1E100", "$.variables[0].value.number", "\"1E100\"")]
    [InlineData("1E100 with all digits", "$.variables[0]", "", 100)]
    [InlineData("14 digits in a decimal number", "$.variables[4]", "", 14)]
    [InlineData("√4 as an exact root", "$.variables[2].value", """{"surd": [["4", "1"]]}""")]
    [InlineData("√0 as an exact root", "$.variables[2].value", """{"surd": [["0", "1"]]}""")]
    [InlineData("no root", "$.variables[2].value", """{"surd": [["1", "1"]]}""")]
    [InlineData("roots in another order", "$.variables[2].value", """{"surd": [["2", "1"], ["3", "1"]]}""")]
    [InlineData("0π", "$.variables[3].value", """{"pi": "0"}""")]
    [InlineData("imaginary part 0", "$.variables[6].value.imaginary.number", "\"0\"")]
    [InlineData("complex list element", "$.lists[0].elements", "", 1)]
    [InlineData("circle of formulas", "$.lists[0].formula", """["L3"]""")]
    [InlineData("formula of its own list", "$.lists[1].formula", """["L2"]""")]
    [InlineData("formula without a list", "$.lists[1].formula", """["1"]""")]
    [InlineData("formula with a syntax error", "$.lists[1].formula", """["L1", "+"]""")]
    [InlineData("start 0 of rand", "$.random", "0")]
    [InlineData("start of rand that is too large", "$.random", "2147483563")]
    [InlineData("10 decimals", "$.settings.decimals", "10")]
    [InlineData("number of an angle unit", "$.settings.angle", "\"1\"")]
    [InlineData("regression without its coefficients", "$.statistics.values[0]", "null")]
    [InlineData("regression without its count", "$.statistics.values[4]", "null")]
    [InlineData("unknown statistics", "$.statistics.title", "\"ax+c:L1,L2,1\"")]
    [InlineData("statistics of L4", "$.statistics.title", "\"ax+b:L1,L4,1\"")]
    [InlineData("values of another regression", "$.statistics.title", "\"Cubic:L1,L2,1\"")]
    [InlineData("counter 0", "$.history[0].count", "0")]
    [InlineData("empty entry", "$.history[0].entry", "[]")]
    public void WrongContentGivesAResetCalculator(string what, string path, string content, int count = 0)
    {
        var root = JsonNode.Parse(Keys.Press(new Ti30xCalculator(), Full).KeptText)!;
        switch (what)
        {
            case "38 entries":
            case "51 elements":
                // One fewer is sound.
                AssertIsSound(Put(Copies(Find(path)[0]!, count - 1)));
                Put(Copies(Find(path)[0]!, count));
                break;
            case "complex list element":
                Put(Copies(root["variables"]![6]!, count));
                break;
            case "1E100 with all digits":
            case "14 digits in a decimal number":
                var digits = what[0] == '1' && count == 100 ? $"1{new string('0', count)}" : new string('3', count);
                var variable = Find(path);
                (variable["value"]!["number"], variable["answer"]!["number"]) = (digits, digits);
                break;
            case "five levels":
                AssertIsSound(Put(JsonNode.Parse("""[{"power": [[{"power": [[{"power": [[{"power": [["2"]]}]]}]]}]]}]""")));
                Put(JsonNode.Parse(content));
                break;
            default:
                Put(JsonNode.Parse(content));
                break;
        }

        AssertIsReset(root.ToJsonString(), what);

        JsonNode Find(string place) => place[2..].Replace("[", ".[", StringComparison.Ordinal).Split('.')
            .Aggregate(root, (node, part) => part[0] == '[' ? node[int.Parse(part[1..^1])]! : node[part]!);

        JsonNode Put(JsonNode? value)
        {
            var isItem = path[^1] == ']';
            var cut = path.LastIndexOf(isItem ? '[' : '.');
            var parent = cut == 1 ? root : Find(path[..cut]);
            if (isItem)
            {
                parent[int.Parse(path[(cut + 1)..^1])] = value;
            }
            else
            {
                parent[path[(cut + 1)..]] = value;
            }

            return root;
        }

        static JsonArray Copies(JsonNode node, int count) => new([.. Enumerable.Range(0, count).Select(_ => node.DeepClone())]);

        static void AssertIsSound(JsonNode text) =>
            Assert.Equal(text["history"]!.AsArray().Count, JsonNode.Parse(new Ti30xCalculator(0, text.ToJsonString()).KeptText)!["history"]!.AsArray().Count);
    }

    /// <summary>Every symbol that a key or a menu types is known to the reader, also one of a later story.</summary>
    [Fact]
    public void EachSymbolIsKnown()
    {
        var texts = typeof(Symbol).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(field => field is { IsLiteral: true, Name: not nameof(Symbol.Variables) } && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!).ToList();
        Assert.True(texts.Count > 80);
        texts.AddRange("0123456789xyztabcd".Select(character => $"{character}"));
        texts.AddRange("ABCDEF".Select(digit => Symbol.OfDigit(digit).Text));
        texts.AddRange(Constants.All.Select(Symbol.OfConstant));
        texts.AddRange(Enumerable.Range(0, DataEditor.ListCount).Select(Symbol.OfList));
        texts.AddRange(new[] { Statistics.Count, Statistics.MeanX, Statistics.EstimateX, Statistics.EstimateY, "a", "R²", "r", "Med" }.Select(Symbol.OfStatistics));
        texts.AddRange(["sin(", "sin⁻¹(", "sinh(", "sinh⁻¹(", "cos(", "cos⁻¹(", "cosh(", "cosh⁻¹(", "tan(", "tan⁻¹(", "tanh(", "tanh⁻¹("]);
        Assert.All(texts, text => Assert.True(new Symbol(text).IsKnown, text));

        Assert.All(
            ["", " ", "?", "12", "L4", "L", "xy", "sin", $"{Symbol.ConstantMark}", $"{Symbol.StatisticsMark}?", $"{Symbol.FirstHexDigit}1", "\uE026", "\uE02F"],
            text => Assert.False(new Symbol(text).IsKnown, text));
    }

    /// <summary>INV-3: nothing is shared between two calculators, so the engine has no static field that can change.</summary>
    [Fact]
    public void EngineHasNoStaticFieldThatCanChange() => Assert.Empty(
        typeof(Ti30xCalculator).Assembly.GetTypes().Where(type => type.Namespace == typeof(Ti30xCalculator).Namespace && !type.Name.Contains('<'))
            .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            .Where(field => field is { IsInitOnly: false, IsLiteral: false }).Select(field => $"{field.DeclaringType}.{field.Name}"));

    private static string Repeat(string key, int count) => string.Join(' ', Enumerable.Repeat(key, count));

    /// <summary>
    /// After <paramref name="before"/>, the calculator that is closed and opened again and the one that is switched off and on show the
    /// same with each of the keys in <paramref name="after"/>.
    /// </summary>
    private static Ti30xCalculator AssertReopens(string before, string after)
    {
        var switched = Keys.Press(new Ti30xCalculator(), $"{before} 2nd off on");
        var reopened = Keys.Press(new Ti30xCalculator(), $"{before} reopen");
        Assert.NotEqual(new Ti30xCalculator().KeptText, reopened.KeptText);
        AssertSame("");
        foreach (var key in Keys.Split(after))
        {
            Keys.Press(switched, key);
            Keys.Press(reopened, key);

            // The way up to a line of the history is long; what enter pastes from there tells a difference too.
            if (key != "▲")
            {
                AssertSame(key);
            }
        }

        Assert.Equal(switched.KeptText, reopened.KeptText);
        return reopened;

        void AssertSame(string key) => Assert.True(
            switched.Screen.Shows(reopened.Screen),
            $"{before} reopen … {key} shows {string.Join("; ", reopened.Screen.Lines)}, not {string.Join("; ", switched.Screen.Lines)}");
    }

    private static void AssertIsReset(string? text, string what)
    {
        var calculator = new Ti30xCalculator(0, text);
        Assert.True(new Ti30xCalculator().KeptText == calculator.KeptText, $"{what} is not noticed");
        Assert.Equal([""], calculator.Screen.Lines);
    }
}

file static class KeptStateTestExtensions
{
    /// <summary>The dots of the display after 2nd [off].</summary>
    public static IEnumerable<bool> SwitchedOffDots(this Ti30xCalculator calculator) => Keys.Press(calculator, "2nd off").Screen.Dots.Cast<bool>();

    /// <summary>The name of the field that holds the array; empty for an array in an array.</summary>
    public static string GetPropertyNameOrEmpty(this JsonNode node) => node.Parent is JsonObject ? node.GetPropertyName() : "";
}
