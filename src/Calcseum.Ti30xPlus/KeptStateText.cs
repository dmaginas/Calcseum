using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The kept state as JSON. A row is an array: a symbol is its text, a template an object with its name and its fields,
/// <c>{"fraction": [["1"], ["3"]]}</c>. A rational is <c>"1/3"</c>. A value has its exact form, <c>{"surd": [["2", "1/3"]]}</c> or
/// <c>{"pi": "5/6"}</c>, or its number and whether it is decimal; a complex one has both parts.
/// <para>
/// The reader takes only what the writer can write: each object has exactly its own fields, and each part must fit the
/// calculator. Else the whole text is damaged (Own choices of story 6: Damaged state).
/// </para>
/// </summary>
internal static class KeptStateText
{
    /// <summary>A later format gets another number, which this reader refuses.</summary>
    private const int Format = 1;

    /// <summary>
    /// The symbols of a row: an entry has at most <see cref="Entry.LargestSize"/>, but a stored operation can follow it, and the
    /// parentheses that enter and CLASSIC add make up to 10 of a template.
    /// </summary>
    private const int LargestLine = 10 * Entry.LargestSize;

    /// <summary>More than the numerator and the denominator of any value have; a longer text would only take time.</summary>
    private const int LongestNumber = 1000;

    /// <summary>The signs of the display stay readable in the file.</summary>
    private static readonly JsonSerializerOptions Readable = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>The templates by their names: the number of their fields, and how they are made from them.</summary>
    private static readonly FrozenDictionary<string, (int Fields, Func<Row[], Template> Create)> Templates =
        new Dictionary<string, (int, Func<Row[], Template>)>
        {
            ["fraction"] = (2, fields => new FractionTemplate(fields[0], fields[1])),
            ["mixed"] = (3, fields => new MixedTemplate(fields[0], fields[1], fields[2])),
            ["squareRoot"] = (1, fields => new RootTemplate(null, fields[0])),
            ["root"] = (2, fields => new RootTemplate(fields[0], fields[1])),
            ["power"] = (1, fields => new PowerTemplate(fields[0])),
            ["reciprocal"] = (1, fields => new ReciprocalTemplate(fields[0])),
            ["powerOfE"] = (1, fields => new ExponentialTemplate(isTen: false, fields[0])),
            ["powerOfTen"] = (1, fields => new ExponentialTemplate(isTen: true, fields[0])),
            ["logarithm"] = (2, fields => new LogarithmTemplate(fields[0], fields[1])),
            ["absolute"] = (1, fields => new AbsoluteTemplate(fields[0])),
            ["sum"] = (3, fields => new SeriesTemplate(isProduct: false, fields[0], fields[1], fields[2])),
            ["product"] = (3, fields => new SeriesTemplate(isProduct: true, fields[0], fields[1], fields[2])),
        }.ToFrozenDictionary();

    public static string Write(KeptState state) => new JsonObject
    {
        ["format"] = Format,
        ["settings"] = new JsonObject
        {
            ["angle"] = $"{state.Settings.Angle}",
            ["notation"] = $"{state.Settings.Format.Notation}",
            ["decimals"] = state.Settings.Format.Decimals,
            ["isClassic"] = state.Settings.IsClassic,
            ["complex"] = $"{state.Settings.Complex}",
            ["base"] = $"{state.Settings.Base}",
        },
        ["variables"] = Array(state.Variables, Write),
        ["history"] = Array(state.History, pair => new JsonObject
        {
            ["entry"] = Write(pair.Entry),
            ["result"] = Write(pair.Result),
            ["isClassic"] = pair.IsClassic,
            ["count"] = pair.Count,
        }),
        ["lists"] = Array(state.Lists, list => new JsonObject
        {
            ["elements"] = Array(list.Elements, Write),
            ["formula"] = list.Formula is { } formula ? Write(formula.Entry) : null,
        }),
        ["statistics"] = state.Statistics is var (title, values)
            ? new JsonObject
            {
                ["title"] = title,
                ["values"] = Array(values.Numbers, number => number is { } shown ? Write(shown) : null),
            }
            : null,
        ["functions"] = Array(state.Functions, Write),
        ["table"] = new JsonObject
        {
            ["start"] = Write(state.Table.Start),
            ["step"] = Write(state.Table.Step),
            ["isAsked"] = state.Table.IsAsked,
        },
        ["operation"] = Write(state.Operation),
        ["isOperationNew"] = state.IsOperationNew,
        ["expression"] = Write(state.Expression),
        ["random"] = state.Random,
    }.ToJsonString(Readable);

    /// <returns>Null without a text, and for a damaged one.</returns>
    public static KeptState? Read(string? text)
    {
        if (text is null)
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(text);
            return ReadState(document.RootElement);
        }
        catch (Exception exception) when (exception is JsonException or FormatException or Ti30xException
            or InvalidOperationException or ArgumentException)
        {
            // The last two come from a value of another kind, and from a text that is no Unicode.
            return null;
        }
    }

    private static JsonArray Array<T>(IEnumerable<T> items, Func<T, JsonNode?> write) => new([.. items.Select(write)]);

    private static JsonArray Write(Row row) => Array(row.Items, item => item switch
    {
        Symbol symbol => symbol.Text,
        Template template => new JsonObject { [NameOf(template)] = Array(template.Fields, Write) },
        _ => throw new ArgumentOutOfRangeException(nameof(row)),
    });

    private static string NameOf(Template template) => template switch
    {
        FractionTemplate => "fraction",
        MixedTemplate => "mixed",
        RootTemplate { Index: null } => "squareRoot",
        RootTemplate => "root",
        PowerTemplate => "power",
        ReciprocalTemplate => "reciprocal",
        ExponentialTemplate { IsTen: false } => "powerOfE",
        ExponentialTemplate => "powerOfTen",
        LogarithmTemplate => "logarithm",
        AbsoluteTemplate => "absolute",
        SeriesTemplate { IsProduct: false } => "sum",
        SeriesTemplate => "product",
        _ => throw new ArgumentOutOfRangeException(nameof(template)),
    };

    private static JsonObject Write(Ti30xResult result) => new()
    {
        ["value"] = Write(result.Value),
        ["answer"] = Write(result.Answer),
        ["shown"] = Write(result.Shown),
        ["isExact"] = result.IsExact,
        ["parts"] = result.Parts is { } parts
            ? new JsonObject
            {
                ["first"] = Write(parts.First),
                ["second"] = Write(parts.Second),
                ["isNegative"] = parts.IsNegative,
                ["isPolar"] = parts.IsPolar,
            }
            : null,
        ["base"] = result.Base is { } @base ? $"{@base}" : null,
    };

    /// <summary>The angle before a unit sign is left out: only a function in the same entry uses it.</summary>
    private static JsonObject Write(Value value) => value switch
    {
        { IsComplex: true } => new() { ["real"] = Write(value.Real), ["imaginary"] = Write(value.ImaginaryValue) },
        { Form: Surd surd } => new()
        {
            ["surd"] = Array(surd.Terms, term => new JsonArray(Write(Rational.FromInteger(term.Radicand)), Write(term.Coefficient))),
        },
        { Form: PiMultiple pi } => new() { ["pi"] = Write(pi.Factor) },
        _ => new() { ["number"] = Write(value.Number), ["isDecimal"] = value.IsDecimal },
    };

    private static string Write(Rational number) => number.IsWhole
        ? number.Numerator.ToString(CultureInfo.InvariantCulture)
        : string.Create(CultureInfo.InvariantCulture, $"{number.Numerator}/{number.Denominator}");

    private static KeptState ReadState(JsonElement state)
    {
        Require(HasFields(
            state, "format", "settings", "variables", "history", "lists", "statistics", "functions", "table", "operation",
            "isOperationNew", "expression", "random"));
        Require(ReadWhole(state.GetProperty("format"), Format, Format) == Format);
        var lists = ReadArray(state.GetProperty("lists"), ReadList, DataEditor.ListCount);
        DataEditor.CheckFormulas([.. lists.Select(list => list.Formula)]);
        return new KeptState(
            ReadSettings(state.GetProperty("settings")),
            ReadArray(state.GetProperty("variables"), ReadVariable, Symbol.Variables.Length),
            ReadArray(state.GetProperty("history"), ReadPair, 0, Ti30xCalculator.HistoryLength),
            lists,
            ReadOptional(state.GetProperty("statistics"), ReadStatistics),
            ReadArray(state.GetProperty("functions"), text => ReadRow(text), Functions.Count),
            ReadTable(state.GetProperty("table")),
            ReadRow(state.GetProperty("operation")),
            state.GetProperty("isOperationNew").GetBoolean(),
            ReadRow(state.GetProperty("expression")),
            ReadWhole(state.GetProperty("random"), 1, RandomSequence.Modulus - 1));
    }

    private static ModeSettings ReadSettings(JsonElement settings)
    {
        Require(HasFields(settings, "angle", "notation", "decimals", "isClassic", "complex", "base"));
        return new ModeSettings(
            ReadName<AngleUnit>(settings.GetProperty("angle")),
            new NumberFormat(
                ReadName<Notation>(settings.GetProperty("notation")),
                ReadOptional(settings.GetProperty("decimals"), decimals => (int)ReadWhole(decimals, 0, 9))),
            settings.GetProperty("isClassic").GetBoolean(),
            ReadName<ComplexFormat>(settings.GetProperty("complex")),
            ReadName<NumberBase>(settings.GetProperty("base")));
    }

    /// <summary>A variable does not keep the base of its line.</summary>
    private static Ti30xResult ReadVariable(JsonElement element)
    {
        var result = ReadResult(element);
        Require(result.Base is null);
        return result;
    }

    private static HistoryPair ReadPair(JsonElement pair)
    {
        Require(HasFields(pair, "entry", "result", "isClassic", "count"));
        var entry = ReadRow(pair.GetProperty("entry"));
        Require(entry.Count > 0);
        return new HistoryPair(
            entry,
            ReadResult(pair.GetProperty("result")),
            pair.GetProperty("isClassic").GetBoolean(),
            ReadOptional(pair.GetProperty("count"), count => (int)ReadWhole(count, 1, int.MaxValue)));
    }

    private static KeptList ReadList(JsonElement list)
    {
        Require(HasFields(list, "elements", "formula"));
        var elements = ReadArray(list.GetProperty("elements"), ReadResult, 0, DataEditor.LargestLength);
        Require(elements.All(element => !element.Value.IsComplex));
        var formula = list.GetProperty("formula");
        return new KeptList(
            elements, formula.ValueKind == JsonValueKind.Null ? null : new ListFormula(ReadRow(formula, mayNameLists: true)));
    }

    private static (string Title, Statistics Values) ReadStatistics(JsonElement statistics)
    {
        Require(HasFields(statistics, "title", "values"));
        var title = ReadText(statistics.GetProperty("title"));
        var numbers = ReadArray(statistics.GetProperty("values"), number => ReadOptional(number, ReadDecimal), 0, int.MaxValue);
        return (title, Statistics.Restore(title, numbers) ?? throw new FormatException());
    }

    private static KeptTable ReadTable(JsonElement table)
    {
        Require(HasFields(table, "start", "step", "isAsked"));
        return new KeptTable(
            ReadRow(table.GetProperty("start")), ReadRow(table.GetProperty("step")), table.GetProperty("isAsked").GetBoolean());
    }

    /// <param name="mayNameLists">Only a formula has the names of the lists.</param>
    private static Row ReadRow(JsonElement element, bool mayNameLists = false)
    {
        var row = ReadItems(element);
        Require(row.Size <= LargestLine && row.Depth <= Entry.LargestLevel
            && (mayNameLists || !row.Descendants().Any(item => item is Symbol { List: not null })));
        return row;
    }

    private static Row ReadItems(JsonElement row) => new(ReadArray(row, ReadItem, 0, LargestLine));

    private static Item ReadItem(JsonElement item)
    {
        if (item.ValueKind == JsonValueKind.String)
        {
            var symbol = new Symbol(ReadText(item));
            Require(symbol.IsKnown);
            return symbol;
        }

        var (name, fields) = item.EnumerateObject().Select(property => (property.Name, property.Value)).Single();
        Require(Templates.TryGetValue(name, out var template));
        return template.Create([.. ReadArray(fields, ReadItems, template.Fields)]);
    }

    private static Ti30xResult ReadResult(JsonElement result)
    {
        Require(HasFields(result, "value", "answer", "shown", "isExact", "parts", "base"));
        var value = ReadValue(result.GetProperty("value"));
        var answer = ReadValue(result.GetProperty("answer"));
        var shown = ReadRow(result.GetProperty("shown"));
        var isExact = result.GetProperty("isExact").GetBoolean();
        var partsOfResult = result.GetProperty("parts");
        var parts = partsOfResult.ValueKind == JsonValueKind.Null ? null : ReadParts(partsOfResult);
        var @base = ReadOptional(result.GetProperty("base"), ReadName<NumberBase>);

        // ans has the value of the result, with 13 digits or all of them.
        Require(shown.Count > 0
            && HaveSameDigits(value.Real, answer.Real) && HaveSameDigits(value.ImaginaryValue, answer.ImaginaryValue)
            && (!value.IsComplex || parts is not null)
            && (@base is null || (isExact && parts is null)));
        return Ti30xResult.Restore(value, answer, shown, isExact, parts, @base);
    }

    private static bool HaveSameDigits(Value left, Value right) =>
        Ti30xNumber.FromRational(left.Number) == Ti30xNumber.FromRational(right.Number);

    private static ComplexParts ReadParts(JsonElement parts)
    {
        Require(HasFields(parts, "first", "second", "isNegative", "isPolar"));
        return new ComplexParts(
            ReadPart(parts.GetProperty("first")), ReadPart(parts.GetProperty("second")),
            parts.GetProperty("isNegative").GetBoolean(), parts.GetProperty("isPolar").GetBoolean());

        static Ti30xResult ReadPart(JsonElement element)
        {
            var part = ReadResult(element);
            Require(part is { Parts: null, Base: null });
            return part;
        }
    }

    private static Value ReadValue(JsonElement value)
    {
        if (!value.TryGetProperty("real", out var realPart))
        {
            return ReadReal(value);
        }

        Require(HasFields(value, "real", "imaginary"));
        var real = ReadReal(realPart);
        var imaginary = ReadReal(value.GetProperty("imaginary"));
        var complex = Value.Complex(real, imaginary);
        Require(complex.IsComplex && real.IsDecimal == imaginary.IsDecimal);
        return complex;
    }

    /// <summary>The digits of a root and of a multiple of π are calculated again.</summary>
    private static Value ReadReal(JsonElement value)
    {
        if (value.TryGetProperty("surd", out var terms))
        {
            Require(HasFields(value, "surd"));
            var surd = Surd.Restore([.. ReadArray(terms, ReadTerm, 1, Surd.MostRoots + 1)]) ?? throw new FormatException();
            return Value.Of(surd);
        }

        if (value.TryGetProperty("pi", out var factor))
        {
            Require(HasFields(value, "pi"));
            var multiple = Value.OfPi(ReadRational(factor));
            Require(multiple.Form is not null);
            return multiple;
        }

        Require(HasFields(value, "number", "isDecimal"));
        var number = ReadRational(value.GetProperty("number"));
        var isDecimal = value.GetProperty("isDecimal").GetBoolean();
        var read = Value.Of(number, isDecimal);
        Require(read.Number == number && read.IsDecimal == isDecimal);
        return read;

        static (BigInteger Radicand, Rational Coefficient) ReadTerm(JsonElement term)
        {
            var parts = ReadArray(term, ReadRational, 2);
            Require(parts[0].IsWhole);
            return (parts[0].Numerator, parts[1]);
        }
    }

    /// <summary>A number of at most 13 digits.</summary>
    private static Rational ReadDecimal(JsonElement element)
    {
        var number = ReadRational(element);
        Require(Value.Decimal(number).Number == number);
        return number;
    }

    /// <summary>Only in lowest terms, as the writer gives it.</summary>
    private static Rational ReadRational(JsonElement element)
    {
        var text = ReadText(element);
        Require(text.Length <= LongestNumber);
        var parts = text.Split('/');
        Require(parts.Length <= 2);
        var number = Rational.Create(ReadDigits(parts[0]), parts.Length == 2 ? ReadDigits(parts[1]) : BigInteger.One);
        Require(Write(number) == text);
        return number;

        static BigInteger ReadDigits(string digits) => BigInteger.Parse(digits, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    }

    /// <summary>The name of a value of an enumeration, in the same spelling; its number is no name.</summary>
    private static T ReadName<T>(JsonElement element)
        where T : struct, Enum
    {
        var name = ReadText(element);
        return Enum.GetValues<T>().Single(value => $"{value}" == name);
    }

    private static long ReadWhole(JsonElement element, long smallest, long largest)
    {
        var number = element.GetInt64();
        Require(number >= smallest && number <= largest);
        return number;
    }

    /// <summary>A text; null, which <see cref="JsonElement.GetString"/> gives for a null, is none.</summary>
    private static string ReadText(JsonElement element) => element.GetString() ?? throw new FormatException();

    private static T? ReadOptional<T>(JsonElement element, Func<JsonElement, T> read)
        where T : struct => element.ValueKind == JsonValueKind.Null ? null : read(element);

    private static ImmutableArray<T> ReadArray<T>(JsonElement array, Func<JsonElement, T> read, int count) => ReadArray(array, read, count, count);

    private static ImmutableArray<T> ReadArray<T>(JsonElement array, Func<JsonElement, T> read, int fewest, int most)
    {
        Require(array.GetArrayLength() >= fewest && array.GetArrayLength() <= most);
        return [.. array.EnumerateArray().Select(read)];
    }

    /// <summary>Exactly these fields, each once.</summary>
    private static bool HasFields(JsonElement element, params string[] names) =>
        element.EnumerateObject().Count() == names.Length && names.All(name => element.TryGetProperty(name, out _));

    /// <exception cref="FormatException">The text is damaged.</exception>
    private static void Require(bool isSound)
    {
        if (!isSound)
        {
            throw new FormatException();
        }
    }
}
