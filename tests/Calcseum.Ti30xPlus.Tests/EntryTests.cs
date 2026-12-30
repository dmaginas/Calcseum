namespace Calcseum.Ti30xPlus.Tests;

/// <summary>Cases of the section Entry that are too long for the shared file.</summary>
public class EntryTests
{
    /// <summary>REQ-02, D3: 300 digits fit without the chequered cursor.</summary>
    [Fact]
    public void EntryTakes300Digits()
    {
        var calculator = new Ti30xCalculator();
        var digits = string.Concat(Enumerable.Repeat("1234567890", 30));
        foreach (var digit in digits)
        {
            Keys.Press(calculator, digit.ToString());
            Assert.False(calculator.Screen.CursorFull);
        }

        Assert.Equal(digits, calculator.Screen.Lines[^1]);

        // Own choice: more is refused, and the cursor is chequered until the next key.
        Keys.Press(calculator, "1");
        Assert.True(calculator.Screen.CursorFull);
        Assert.Equal(digits, calculator.Screen.Lines[^1]);
        Keys.Press(calculator, "◀");
        Assert.False(calculator.Screen.CursorFull);
    }

    /// <summary>Own choice, Refused templates: a full entry refuses logBASE and keeps log(, and it refuses e□; e□ still becomes 10□.</summary>
    [Fact]
    public void FullEntryRefusesTheTemplatesOfLogarithms()
    {
        var digits = string.Concat(Enumerable.Repeat("1", 299));
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"{digits} ln ln");
        Assert.False(calculator.Screen.CursorFull);
        Keys.Press(calculator, "ln");
        Assert.True(calculator.Screen.CursorFull);
        Assert.False(calculator.Screen.MultiTap);
        Assert.Equal($"{digits}log(", calculator.Screen.Lines[^1]);
        Keys.Press(calculator, "e□");
        Assert.True(calculator.Screen.CursorFull);
        Assert.False(calculator.Screen.MultiTap);
        Assert.Equal($"{digits}log(", calculator.Screen.Lines[^1]);

        Keys.Press(calculator, "delete e□ e□");
        Assert.False(calculator.Screen.CursorFull);
        Assert.Equal($"{digits}⏨^{{}}", calculator.Screen.Lines[^1]);
    }

    /// <summary>Own choice, Full entry: in CLASSIC, logBASE( is one symbol and still takes the place of log( as the last of 300.</summary>
    [Fact]
    public void FullEntryOfClassicTakesLogarithmToBase()
    {
        var digits = string.Concat(Enumerable.Repeat("1", 299));
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"mode ▼ ▼ ▼ ▼ ▼ ▶ enter clear {digits} ln ln");
        Assert.Equal($"{digits}log(", calculator.Screen.Lines[^1]);
        Keys.Press(calculator, "ln");
        Assert.False(calculator.Screen.CursorFull);
        Assert.True(calculator.Screen.MultiTap);
        Assert.Equal($"{digits}logBASE(", calculator.Screen.Lines[^1]);

        // The entry was full: nothing more fits.
        Keys.Press(calculator, "8");
        Assert.True(calculator.Screen.CursorFull);
    }

    /// <summary>REQ-02, p. 24: while typing, the entry moves so that the cursor stays in view.</summary>
    [Fact]
    public void LongEntryMovesWithTheCursor()
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, "12345678901234567890");
        var cursor = calculator.Screen.Cursor!;
        Assert.Equal(Ti30xScreen.Width - 12, cursor.Left);

        Keys.Press(calculator, "2nd ◀");
        Assert.Equal(0, calculator.Screen.Cursor!.Left);
    }

    /// <summary>REQ-02, p. 24: after enter, a long entry is cut off with ▸, and its result stands in the next line.</summary>
    [Fact]
    public void LongEntryIsCutOffAfterEnter()
    {
        var calculator = Keys.Check("G p. 24", "1 + 2 + 3 + 4 + 5 + 6 + 7 + 8 + 9 enter [1+2+3+4+5+6+7+8+9|45]");

        Assert.Equal(["1+2+3+4+5+6+7+8+9", "|45", ""], calculator.Screen.Lines);
        var arrow = Enumerable.Range(Ti30xScreen.Width - 12, 12)
            .Count(column => Enumerable.Range(0, 16).Any(row => calculator.Screen.Dots[row, column]));
        Assert.InRange(arrow, 1, 8);
    }

    /// <summary>REQ-07, D4: 1 enter, + 1 enter, then enter 150 times; the history holds 37 entries, the top is ans+1 with 116.</summary>
    [Fact]
    public void HistoryHolds37Entries()
    {
        var calculator = Keys.Check("D4", "1 enter + 1 enter [ans+1|2]");
        for (var i = 0; i < 150; i++)
        {
            Keys.Press(calculator, "enter");
        }

        Assert.Equal("ans+1|152", Keys.ReadNewestPair(calculator.Screen));
        for (var i = 0; i < 100; i++)
        {
            Keys.Press(calculator, "▲");
        }

        Assert.Equal("ans+1|116", calculator.Screen.Lines[0]);
        Assert.False(calculator.Screen.MoreAbove);
        Assert.True(calculator.Screen.MoreBelow);

        // 74 steps up reach the top, the entry of the oldest of 37 pairs; 73 its result.
        var counted = new Ti30xCalculator();
        Keys.Press(counted, "1 enter + 1 enter");
        for (var i = 0; i < 150; i++)
        {
            Keys.Press(counted, "enter");
        }

        for (var i = 0; i < 74; i++)
        {
            Keys.Press(counted, "▲");
        }

        Keys.Press(counted, "enter");
        Assert.Equal("ans+1", counted.Screen.Lines[^1]);
        Keys.Press(counted, "clear ▲");
        for (var i = 0; i < 72; i++)
        {
            Keys.Press(counted, "▲");
        }

        Keys.Press(counted, "enter");
        Assert.Equal("116", counted.Screen.Lines[^1]);
    }

    /// <summary>INV-3: the engine has no static state that changes; two calculators do not see each other.</summary>
    [Fact]
    public void CalculatorsAreIndependent()
    {
        var first = Keys.Check("G p. 8; Own choice: ans is 0 at the start", "3 × 3 enter [3*3|9]");
        var second = new Ti30xCalculator();
        Keys.Press(second, "× 3 enter");

        Assert.Equal("ans*3|0", Keys.ReadNewestPair(second.Screen));
        Assert.Equal("3*3|9", Keys.ReadNewestPair(first.Screen));
    }

    /// <summary>INV-3: the engine refers to no user interface and holds no static field that can change.</summary>
    [Fact]
    public void EngineHasNoUserInterfaceAndNoStaticState()
    {
        var assembly = typeof(Ti30xCalculator).Assembly;

        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), name => name.Name!.StartsWith("Avalonia", StringComparison.Ordinal));
        var fields = assembly.GetTypes()
            .SelectMany(type => type.GetFields(
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
            .Where(field => !field.Name.Contains('<', StringComparison.Ordinal))
            .Where(field => (!field.IsLiteral && !field.IsInitOnly) || IsMutableCollection(field.FieldType));
        Assert.Empty(fields);
    }

    /// <summary>An array or a collection of System.Collections.Generic can change although its field is read-only.</summary>
    private static bool IsMutableCollection(Type type) =>
        type.IsArray
        || (type.IsGenericType && type.Namespace == "System.Collections.Generic"
            && type.GetGenericTypeDefinition() != typeof(KeyValuePair<,>));
}
