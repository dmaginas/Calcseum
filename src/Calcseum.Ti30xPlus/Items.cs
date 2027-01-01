using System.Collections.Frozen;

namespace Calcseum.Ti30xPlus;

/// <summary>A part of a row of the entry: a symbol or a template.</summary>
internal abstract class Item
{
    /// <summary>The row that holds the item.</summary>
    public Row? Container { get; set; }

    public abstract Item Clone();

    /// <summary>The text form for tests (Design Notes of the plan of story 1).</summary>
    public abstract string ToText();
}

/// <summary>
/// One character or word of the entry. <see cref="Text"/> is one of the constants: digits, the point, the operators,
/// the parentheses, the postfix signs, nCr and nPr, the constants π, e, and i, rand, the conversions at the end, → of sto→, the eight
/// variables, the names of the lists and of the statistics, the physical constants, the conversions of units, the functions, <c>f(</c> and <c>g(</c> among them, with their open parenthesis, the comma, the unit signs of angles, the digits A to F, the signs and conversions of the number bases, the operators of LOGIC, and the symbols of Classic,
/// which stand for the templates of MathPrint.
/// </summary>
internal sealed class Symbol(string text) : Item
{
    public const string Point = ".";
    public const string Exponent = "E";
    public const string Add = "+";
    public const string Subtract = "−";
    public const string Multiply = "×";
    public const string Divide = "÷";
    public const string Negative = "⁻";
    public const string Open = "(";
    public const string Close = ")";
    public const string Percent = "%";
    public const string Square = "²";
    public const string Answer = "ans";
    public const string Convert = "▸f◂▸d";
    public const string Pi = "π";
    public const string Euler = "e";
    public const string Imaginary = "i";
    public const string Toggle = "◂▸";
    public const string Store = "→";

    /// <summary>The thick slash of n/d in Classic; <see cref="Divide"/> has the thin one (p. 15).</summary>
    public const string FractionSlash = "⁄";

    /// <summary>The low open box between the parts of a mixed number in Classic (p. 5, 17).</summary>
    public const string MixedSpace = "␣";

    /// <summary>xⁿ in Classic (p. 5).</summary>
    public const string Power = "^";

    /// <summary>√ in Classic, with the parenthesis that its key types (p. 6).</summary>
    public const string SquareRoot = "√(";

    /// <summary>ⁿ√ in Classic (p. 6).</summary>
    public const string Root = "ˣ√";

    /// <summary>1/x in Classic, after its argument.</summary>
    public const string Reciprocal = "⁻¹";

    /// <summary>The eight variables in the order of the multi-tap of the x key and of RECALL VAR (p. 6, 12, D27).</summary>
    public const string Variables = "xyztabcd";

    /// <summary>Between two arguments of a function (p. 26).</summary>
    public const string Comma = ",";

    public const string Degree = "°";
    public const string Minute = "′";
    public const string Second = "″";

    /// <summary>The raised r of the menu DMS: the angle before it is in radians (p. 23).</summary>
    public const string Radian = "ʳ";

    /// <summary>The raised g of the menu DMS: the angle before it is in grads (p. 23).</summary>
    public const string Gradian = "ᵍ";

    /// <summary>Shows an angle in degrees, minutes, and seconds, at the end of an entry (p. 10, 23).</summary>
    public const string ConvertToDms = "▸DMS";

    public const string PolarToX = "P▸Rx(";
    public const string PolarToY = "P▸Ry(";
    public const string RectangularToR = "R▸Pr(";
    public const string RectangularToTheta = "R▸Pθ(";

    public const string NaturalLogarithm = "ln(";
    public const string CommonLogarithm = "log(";

    /// <summary>The logarithm to any base in Classic, <c>logBASE(value,base)</c> (p. 29).</summary>
    public const string LogarithmToBase = "logBASE(";

    /// <summary>e□ in Classic (own choice).</summary>
    public const string PowerOfE = "e^(";

    /// <summary>10□ in Classic, with the narrow 10 of p. 29 in one place (own choice).</summary>
    public const string PowerOfTen = "⏨^(";

    /// <summary>Changes a result between improper fraction and mixed number, at the end of an entry (p. 10, 15).</summary>
    public const string ConvertToMixed = "▸n/d◂▸Un/d";

    /// <summary>Shows the prime factors of a result, at the end of an entry (p. 10, 20).</summary>
    public const string ConvertToFactors = "▸Pfactor";

    public const string LeastCommonMultiple = "lcm(";
    public const string GreatestCommonDivisor = "gcd(";

    /// <summary>In Classic, <c>sum(expression,variable,lower,upper)</c> (p. 21).</summary>
    public const string Sum = "sum(";

    /// <summary>In Classic, <c>prod(expression,variable,lower,upper)</c> (p. 21).</summary>
    public const string Product = "prod(";

    /// <summary>The variable that the templates of sum and prod count with (p. 21).</summary>
    public const string RunningVariable = "x";

    /// <summary>The absolute value in Classic (p. 21).</summary>
    public const string Absolute = "abs(";
    public const string Round = "round(";
    public const string WholePart = "iPart(";
    public const string FractionalPart = "fPart(";
    public const string Floor = "int(";
    public const string Minimum = "min(";
    public const string Maximum = "max(";
    public const string Modulo = "mod(";

    /// <summary>∠ between the absolute value and the angle of a complex number (p. 60), with the level of × and ÷ (own choice).</summary>
    public const string Angle = "∠";

    /// <summary>The argument of a complex number (p. 60).</summary>
    public const string AngleOf = "angle(";

    public const string ConjugateOf = "conj(";
    public const string RealOf = "real(";
    public const string ImaginaryOf = "imag(";

    /// <summary>Shows a result in polar form, at the end of an entry (p. 60).</summary>
    public const string ConvertToPolar = "▸r∠θ";

    /// <summary>Shows a result in Cartesian form, at the end of an entry (p. 60).</summary>
    public const string ConvertToRectangular = "▸a+bi";

    /// <summary>
    /// The signs of TYPE behind a number: its base (p. 52). Their texts are raised letters, because b and d are also
    /// variables; the screen shows them as h, b, d, and o.
    /// </summary>
    public const string HexSign = "ʰ";
    public const string BinarySign = "ᵇ";
    public const string DecimalSign = "ᵈ";
    public const string OctalSign = "ᵒ";

    /// <summary>The conversions of CONVR, which show a result in a base, at the end of an entry (p. 10, 52).</summary>
    public const string ConvertToHex = "▸Hex";
    public const string ConvertToBinary = "▸Bin";
    public const string ConvertToDecimal = "▸Dec";
    public const string ConvertToOctal = "▸Oct";

    /// <summary>The operators of LOGIC, with the blanks that p. 53 shows.</summary>
    public const string And = " and ";
    public const string Or = " or ";
    public const string Xor = " xor ";
    public const string Xnor = " xnor ";
    public const string Nand = " nand ";

    public const string Not = "not(";
    public const string TwosComplement = "2's(";

    /// <summary>The factorial of the operand before it (p. 42).</summary>
    public const string Factorial = "!";

    /// <summary>The number of combinations, with the blanks that p. 42 shows.</summary>
    public const string Combinations = " nCr ";

    /// <summary>The number of permutations, with the blanks that p. 43 shows.</summary>
    public const string Permutations = " nPr ";

    /// <summary>The next random number between 0 and 1; behind → the start of the sequence (p. 42, 43).</summary>
    public const string Random = "rand";

    /// <summary><c>randint(A,B)</c>, a random whole number from A to B (p. 42).</summary>
    public const string RandomInteger = "randint(";

    /// <summary><c>f(</c> and <c>g(</c>: the text of the function stands for them, with the argument for x (p. 49, 51).</summary>
    private const string FunctionF = "f(";
    private const string FunctionG = "g(";

    /// <param name="function">f or g, counted from 0.</param>
    public static string OfFunction(int function) => function == 0 ? FunctionF : FunctionG;

    /// <summary>The name of a list in a formula, <c>L1</c> to <c>L3</c>: it stands for its element in the row (p. 46, 47).</summary>
    /// <param name="list">The list, counted from 0.</param>
    public static string OfList(int list) => $"L{list + 1}";

    /// <summary>
    /// Stands before the name of a value of StatVars, so that its a and b are not the variables a and b; no screen shows it.
    /// </summary>
    public const char StatisticsMark = '\uE010';

    /// <summary>
    /// Stands before the sign of a physical constant, so that c, a0, and e are not the variables c and a and not e of the key π e i; no screen shows it.
    /// </summary>
    public const char ConstantMark = '\uE011';

    /// <summary>
    /// The text of the digit A, which those of B to F follow, so that E is not the sign of EE; the font has bold letters
    /// for them.
    /// </summary>
    public const char FirstHexDigit = '\uE020';
    private const int HexDigitCount = 6;

    /// <summary>
    /// The functions with their calculation and the number of their arguments; each is one symbol with its open parenthesis
    /// (own choice).
    /// </summary>
    private static readonly FrozenDictionary<string, (Calculation Calculate, int Arguments)> Functions =
        new Dictionary<string, (Calculation, int)>
        {
            ["sin("] = (Of(AngleFunction.Sin), 1),
            ["sin⁻¹("] = (Of(AngleFunction.ArcSin), 1),
            ["sinh("] = (Of(AngleFunction.Sinh), 1),
            ["sinh⁻¹("] = (Of(AngleFunction.ArSinh), 1),
            ["cos("] = (Of(AngleFunction.Cos), 1),
            ["cos⁻¹("] = (Of(AngleFunction.ArcCos), 1),
            ["cosh("] = (Of(AngleFunction.Cosh), 1),
            ["cosh⁻¹("] = (Of(AngleFunction.ArCosh), 1),
            ["tan("] = (Of(AngleFunction.Tan), 1),
            ["tan⁻¹("] = (Of(AngleFunction.ArcTan), 1),
            ["tanh("] = (Of(AngleFunction.Tanh), 1),
            ["tanh⁻¹("] = (Of(AngleFunction.ArTanh), 1),
            [PolarToX] = (Of(AngleFunction.PolarToX), 2),
            [PolarToY] = (Of(AngleFunction.PolarToY), 2),
            [RectangularToR] = (Of(AngleFunction.RectangularToR), 2),
            [RectangularToTheta] = (Of(AngleFunction.RectangularToTheta), 2),
            [NaturalLogarithm] = ((arguments, _) => Logarithms.Natural(arguments[0]), 1),
            [CommonLogarithm] = ((arguments, _) => Logarithms.Common(arguments[0]), 1),
            [LogarithmToBase] = ((arguments, _) => Logarithms.ToBase(arguments[0], arguments[1]), 2),
            [PowerOfE] = ((arguments, _) => Logarithms.PowerOfE(arguments[0]), 1),
            [PowerOfTen] = ((arguments, _) => Logarithms.PowerOfTen(arguments[0]), 1),
            [LeastCommonMultiple] = ((arguments, _) => NumberFunctions.LeastCommonMultiple(arguments[0], arguments[1]), 2),
            [GreatestCommonDivisor] = ((arguments, _) => NumberFunctions.GreatestCommonDivisor(arguments[0], arguments[1]), 2),
            [Absolute] = ((arguments, _) => NumberFunctions.Abs(arguments[0]), 1),
            [Round] = ((arguments, _) => NumberFunctions.Round(arguments[0], arguments[1]), 2),
            [WholePart] = ((arguments, _) => NumberFunctions.WholePart(arguments[0]), 1),
            [FractionalPart] = ((arguments, _) => NumberFunctions.FractionalPart(arguments[0]), 1),
            [Floor] = ((arguments, _) => NumberFunctions.Floor(arguments[0]), 1),
            [Minimum] = ((arguments, _) => NumberFunctions.Minimum(arguments[0], arguments[1]), 2),
            [Maximum] = ((arguments, _) => NumberFunctions.Maximum(arguments[0], arguments[1]), 2),
            [Modulo] = ((arguments, _) => NumberFunctions.Modulo(arguments[0], arguments[1]), 2),
            [AngleOf] = ((arguments, unit) => ComplexNumbers.Angle(arguments[0], unit), 1),
            [ConjugateOf] = ((arguments, _) => Arithmetic.Conjugate(arguments[0]), 1),
            [RealOf] = ((arguments, _) => arguments[0].Real, 1),
            [ImaginaryOf] = ((arguments, _) => arguments[0].ImaginaryValue, 1),
        }.ToFrozenDictionary();

    /// <summary>
    /// The functions that take a complex argument (Own choices of story 5: Operations with complex numbers); every other one,
    /// also one added later, gives Invalid data type for it.
    /// </summary>
    private static readonly FrozenSet<string> ComplexFunctions = new[] { Absolute, AngleOf, ConjugateOf, RealOf, ImaginaryOf }.ToFrozenSet();

    /// <summary>Calculates a function from its arguments and the set angle unit. The caller checks their number.</summary>
    /// <exception cref="Ti30xException">Domain or Overflow.</exception>
    public delegate Value Calculation(IReadOnlyList<Value> arguments, AngleUnit unit);

    public string Text { get; } = text;

    /// <summary>The text of the symbol for a value of StatVars, or for its function x′( or y′(.</summary>
    public static string OfStatistics(string name) => $"{StatisticsMark}{name}";

    /// <summary>The name of a value of StatVars, or of x′( or y′(; null for any other symbol.</summary>
    public string? StatisticsName => Text[0] == StatisticsMark ? Text[1..] : null;

    /// <summary>The text of the symbol for a physical constant.</summary>
    public static string OfConstant(Constant constant) => $"{ConstantMark}{constant.Sign}";

    /// <summary>The physical constant of 2nd [constants] that the symbol stands for; null for any other symbol.</summary>
    public Constant? PhysicalConstant => Text[0] == ConstantMark ? Constants.Of(Text[1..]) : null;

    /// <summary>The conversion of 2nd [convert]; null for any other symbol.</summary>
    public UnitConversion? UnitConversion => UnitConversions.Find(Text);

    /// <summary>A digit 0 to 9, or the symbol of a hexadecimal digit A to F.</summary>
    public static Symbol OfDigit(char digit) => new(char.IsAsciiDigit(digit) ? $"{digit}" : $"{(char)(FirstHexDigit + digit - 'A')}");

    /// <summary>A to F for a hexadecimal digit; null for any other symbol, also for 0 to 9.</summary>
    public char? HexDigit => Text[0] - FirstHexDigit is >= 0 and < HexDigitCount and var place ? (char)('A' + place) : null;

    /// <summary>The base that a sign of TYPE gives to the digits before it; null for any other symbol.</summary>
    public NumberBase? BaseSign => Text switch
    {
        HexSign => NumberBase.Hexadecimal,
        BinarySign => NumberBase.Binary,
        DecimalSign => NumberBase.Decimal,
        OctalSign => NumberBase.Octal,
        _ => null,
    };

    /// <summary>The sign of TYPE for a base.</summary>
    public static string SignOf(NumberBase @base) => @base switch
    {
        NumberBase.Hexadecimal => HexSign,
        NumberBase.Binary => BinarySign,
        NumberBase.Octal => OctalSign,
        _ => DecimalSign,
    };

    /// <summary>The base of a conversion of CONVR; null for any other symbol.</summary>
    public NumberBase? BaseConversion => Text switch
    {
        ConvertToHex => NumberBase.Hexadecimal,
        ConvertToBinary => NumberBase.Binary,
        ConvertToDecimal => NumberBase.Decimal,
        ConvertToOctal => NumberBase.Octal,
        _ => null,
    };

    /// <summary>and, nand, or, xor, or xnor between two operands, below + and − (p. 10).</summary>
    public bool IsLogic => Text is And or Nand or Or or Xor or Xnor;

    /// <summary>not( or 2's(.</summary>
    public bool IsComplement => Text is Not or TwosComplement;

    /// <summary>x′( or y′( of the statistics.</summary>
    public bool IsEstimate => StatisticsName is Statistics.EstimateX or Statistics.EstimateY;

    /// <summary>The list whose name the symbol is, counted from 0; null for any other symbol.</summary>
    public int? List => Text is ['L', >= '1' and <= '3'] ? Text[1] - '1' : null;

    /// <summary>The function of the table that <c>f(</c> or <c>g(</c> evaluates, counted from 0; null for any other symbol.</summary>
    public int? TableFunction => Text switch { FunctionF => 0, FunctionG => 1, _ => null };

    public bool IsDigit => Text.Length == 1 && char.IsAsciiDigit(Text[0]);

    /// <summary>A digit, also A to F, or the point: a number begins with it.</summary>
    public bool StartsNumber => IsDigit || HexDigit is not null || Text == Point;

    /// <summary>A digit, also A to F, the point, E, or a sign of TYPE: a part of a number.</summary>
    public bool IsNumberPart => StartsNumber || Text == Exponent || BaseSign is not null;

    /// <summary>A symbol that opens a parenthesis: <c>(</c>, <c>√(</c>, or a function.</summary>
    public bool IsOpen => Text is Open or SquareRoot || IsFunction;

    /// <summary>A function such as <c>sin(</c>, <c>sum(</c>, <c>prod(</c>, <c>randint(</c>, <c>x′(</c>, <c>y′(</c>, <c>f(</c>, <c>g(</c>, <c>not(</c>, and <c>2's(</c> among them.</summary>
    public bool IsFunction => IsSeries || Text == RandomInteger || IsEstimate || IsComplement || TableFunction is not null || Functions.ContainsKey(Text);

    /// <summary><c>sum(</c> or <c>prod(</c>, whose expression is evaluated once for each term.</summary>
    public bool IsSeries => Text is Sum or Product;

    /// <summary>
    /// The calculation of the function and the number of its arguments, if the symbol is one that is calculated from the
    /// values of its arguments alone; null for <c>sum(</c>, <c>prod(</c>, <c>randint(</c>, <c>x′(</c>, <c>y′(</c>, <c>f(</c>, <c>g(</c>, <c>not(</c>, and <c>2's(</c>.
    /// </summary>
    public (Calculation Calculate, int Arguments)? Function => Functions.TryGetValue(Text, out var function) ? function : null;

    /// <summary>The function takes a complex argument: abs(, angle(, conj(, real(, imag(, and f( and g(, whose text decides.</summary>
    public bool TakesComplex => ComplexFunctions.Contains(Text) || TableFunction is not null;

    /// <summary>nCr or nPr between two operands, with a level of their own (p. 10).</summary>
    public bool IsChoice => Text is Combinations or Permutations;

    /// <summary>°, ′, ″, ʳ, or ᵍ behind an angle.</summary>
    public bool IsUnit => Text is Degree or Minute or Second or Radian or Gradian;

    /// <summary>▸f◂▸d, ◂▸, ▸DMS, ▸n/d◂▸Un/d, ▸Pfactor, ▸r∠θ, ▸a+bi, a conversion of CONVR, or a conversion of units, which stands only at the end of an entry.</summary>
    public bool IsConversion =>
        Text is Convert or Toggle or ConvertToDms or ConvertToMixed or ConvertToFactors or ConvertToPolar or ConvertToRectangular
        || BaseConversion is not null || UnitConversion is not null;

    /// <summary>One of the eight variables x, y, z, t, a, b, c, d.</summary>
    public bool IsVariable => Text.Length == 1 && Variables.Contains(Text[0], StringComparison.Ordinal);

    /// <summary>π, e, or i of the multi-tap key, ans, rand, a variable, the name of a list, a value of the statistics, or a physical constant: a value of one symbol.</summary>
    public bool IsConstant =>
        Text is Pi or Euler or Imaginary or Answer or Random || IsVariable || List is not null || (StatisticsName is not null && !IsEstimate)
            || Text[0] == ConstantMark;

    /// <summary>One of the symbols that a key, a menu, or a result can give; no for any other text, also an empty one.</summary>
    public bool IsKnown => Text.Length > 0 && Text[0] switch
    {
        ConstantMark => Constants.Signs.Contains(Text[1..]),
        StatisticsMark => Statistics.IsName(Text[1..]),
        >= FirstHexDigit and < (char)(FirstHexDigit + HexDigitCount) => Text.Length == 1,
        _ => IsNumberPart || IsOpen || IsUnit || IsConversion || IsChoice || IsLogic || IsConstant
            || Text is Add or Subtract or Multiply or Divide or Negative or Close or Percent or Square or Store or Comma or Angle or Factorial
                or FractionSlash or MixedSpace or Power or Root or Reciprocal,
    };

    public override Item Clone() => new Symbol(Text);

    /// <summary>× is shown as <c>*</c>, ÷ as <c>/</c>, and − as <c>-</c> (section Display); a name of the statistics and a physical constant have no mark, a conversion of units has its free place, and a hexadecimal digit is its letter.</summary>
    public override string ToText() => Text switch
    {
        Multiply => "*",
        Divide => "/",
        Subtract => "-",
        _ when UnitConversion is not null => $" {Text}",
        _ when HexDigit is { } digit => $"{digit}",
        _ => StatisticsName ?? PhysicalConstant?.Sign ?? Text,
    };

    private static Calculation Of(AngleFunction function) => (arguments, unit) => Trigonometry.Evaluate(function, arguments, unit);
}

/// <summary>A row: a list of items, the whole entry or a field of a template.</summary>
internal sealed class Row
{
    private readonly List<Item> _items = [];

    public Row(params IEnumerable<Item> items)
    {
        foreach (var item in items)
        {
            Add(item);
        }
    }

    /// <summary>The template whose field this row is; null for the entry itself.</summary>
    public Template? Owner { get; set; }

    public IReadOnlyList<Item> Items => _items;

    public int Count => _items.Count;

    public Item this[int index] => _items[index];

    /// <summary>0 for the entry, 1 for a field of a template in it, and so on (section Entry: four levels).</summary>
    public int Level => Owner is null ? 0 : (Owner.Container?.Level ?? 0) + 1;

    /// <summary>The number of symbols and templates in the row and in all its fields.</summary>
    public int Size => _items.Sum(item => item is Template template ? 1 + template.Fields.Sum(part => part.Size) : 1);

    /// <summary>The deepest level below this row: 0 without templates.</summary>
    public int Depth => _items.OfType<Template>().Select(template => 1 + template.Fields.Max(part => part.Depth))
        .DefaultIfEmpty(0).Max();

    public void Add(Item item) => Insert(_items.Count, item);

    public void Insert(int index, Item item)
    {
        item.Container = this;
        _items.Insert(index, item);
    }

    public void RemoveAt(int index)
    {
        _items[index].Container = null;
        _items.RemoveAt(index);
    }

    public void Replace(int index, Item item)
    {
        RemoveAt(index);
        Insert(index, item);
    }

    /// <summary>Takes the items out of the row.</summary>
    public List<Item> Cut(int start, int count)
    {
        var cut = _items.GetRange(start, count);
        for (var i = 0; i < count; i++)
        {
            RemoveAt(start);
        }

        return cut;
    }

    public int IndexOf(Item item) => _items.IndexOf(item);

    public Row Clone() => new(_items.Select(item => item.Clone()));

    public string ToText() => string.Concat(_items.Select(item => item.ToText()));

    /// <summary>All items of the row and its fields.</summary>
    public IEnumerable<Item> Descendants() =>
        _items.SelectMany(item => item is Template template
            ? template.Fields.SelectMany(field => field.Descendants()).Prepend(item)
            : [item]);
}

/// <summary>A template of MathPrint with its fields.</summary>
internal abstract class Template : Item
{
    /// <summary>The fields in the order of ▶.</summary>
    public abstract IReadOnlyList<Row> Fields { get; }

    protected void Own()
    {
        foreach (var field in Fields)
        {
            field.Owner = this;
        }
    }
}

/// <summary>n/d: a fraction, <c>{a/b}</c>.</summary>
internal sealed class FractionTemplate : Template
{
    public FractionTemplate(Row numerator, Row denominator)
    {
        Numerator = numerator;
        Denominator = denominator;
        Own();
    }

    public Row Numerator { get; }

    public Row Denominator { get; }

    public override IReadOnlyList<Row> Fields => [Numerator, Denominator];

    public override Item Clone() => new FractionTemplate(Numerator.Clone(), Denominator.Clone());

    public override string ToText() => $"{{{Numerator.ToText()}/{Denominator.ToText()}}}";
}

/// <summary>U n/d: a mixed number, <c>w{a/b}</c>.</summary>
internal sealed class MixedTemplate : Template
{
    public MixedTemplate(Row whole, Row numerator, Row denominator)
    {
        Whole = whole;
        Numerator = numerator;
        Denominator = denominator;
        Own();
    }

    public Row Whole { get; }

    public Row Numerator { get; }

    public Row Denominator { get; }

    public override IReadOnlyList<Row> Fields => [Whole, Numerator, Denominator];

    public override Item Clone() => new MixedTemplate(Whole.Clone(), Numerator.Clone(), Denominator.Clone());

    public override string ToText() => $"{Whole.ToText()}{{{Numerator.ToText()}/{Denominator.ToText()}}}";
}

/// <summary>√ or ⁿ√: <c>√{x}</c> or <c>{n}√{x}</c>.</summary>
internal sealed class RootTemplate : Template
{
    public RootTemplate(Row? index, Row radicand)
    {
        Index = index;
        Radicand = radicand;
        Own();
    }

    /// <summary>Null for the square root.</summary>
    public Row? Index { get; }

    public Row Radicand { get; }

    public override IReadOnlyList<Row> Fields => Index is null ? [Radicand] : [Index, Radicand];

    public override Item Clone() => new RootTemplate(Index?.Clone(), Radicand.Clone());

    public override string ToText() => Index is null
        ? $"√{{{Radicand.ToText()}}}"
        : $"{{{Index.ToText()}}}√{{{Radicand.ToText()}}}";
}

/// <summary>xⁿ: the raised exponent after its base, <c>^{n}</c>.</summary>
internal sealed class PowerTemplate : Template
{
    public PowerTemplate(Row exponent)
    {
        Exponent = exponent;
        Own();
    }

    public Row Exponent { get; }

    public override IReadOnlyList<Row> Fields => [Exponent];

    public override Item Clone() => new PowerTemplate(Exponent.Clone());

    public override string ToText() => $"^{{{Exponent.ToText()}}}";
}

/// <summary>1/x: shown as a fraction with 1 above, <c>{1/x}</c>.</summary>
internal sealed class ReciprocalTemplate : Template
{
    public ReciprocalTemplate(Row denominator)
    {
        Denominator = denominator;
        Own();
    }

    public Row Denominator { get; }

    public override IReadOnlyList<Row> Fields => [Denominator];

    public override Item Clone() => new ReciprocalTemplate(Denominator.Clone());

    public override string ToText() => $"{{1/{Denominator.ToText()}}}";
}

/// <summary>e□ or 10□: a power of e or 10 with its raised exponent, <c>e^{n}</c> or <c>⏨^{n}</c>.</summary>
internal sealed class ExponentialTemplate : Template
{
    public ExponentialTemplate(bool isTen, Row exponent)
    {
        IsTen = isTen;
        Exponent = exponent;
        Own();
    }

    public bool IsTen { get; }

    public Row Exponent { get; }

    /// <summary>The base in one place of the font: e, or the narrow 10 (p. 29).</summary>
    public string Base => IsTen ? "⏨" : "e";

    public override IReadOnlyList<Row> Fields => [Exponent];

    public override Item Clone() => new ExponentialTemplate(IsTen, Exponent.Clone());

    public override string ToText() => $"{Base}^{{{Exponent.ToText()}}}";
}

/// <summary>logBASE: the low base, then the value in the parentheses of the template, <c>log_{b}(x)</c>.</summary>
internal sealed class LogarithmTemplate : Template
{
    public LogarithmTemplate(Row @base, Row value)
    {
        Base = @base;
        Value = value;
        Own();
    }

    public Row Base { get; }

    public Row Value { get; }

    public override IReadOnlyList<Row> Fields => [Base, Value];

    public override Item Clone() => new LogarithmTemplate(Base.Clone(), Value.Clone());

    public override string ToText() => $"log_{{{Base.ToText()}}}({Value.ToText()})";
}

/// <summary>abs: the value between two bars, <c>|x|</c>.</summary>
internal sealed class AbsoluteTemplate : Template
{
    public AbsoluteTemplate(Row value)
    {
        Value = value;
        Own();
    }

    public Row Value { get; }

    public override IReadOnlyList<Row> Fields => [Value];

    public override Item Clone() => new AbsoluteTemplate(Value.Clone());

    public override string ToText() => $"|{Value.ToText()}|";
}

/// <summary>
/// sum or prod: Σ or Π with x= and the lower bound below it and the upper one above it, then the expression in the
/// parentheses of the template, <c>Σ_{1}^{4}(x*2)</c> or <c>Π_{1}^{5}({1/x})</c>.
/// </summary>
internal sealed class SeriesTemplate : Template
{
    public SeriesTemplate(bool isProduct, Row lower, Row upper, Row expression)
    {
        IsProduct = isProduct;
        Lower = lower;
        Upper = upper;
        Expression = expression;
        Own();
    }

    public bool IsProduct { get; }

    public Row Lower { get; }

    public Row Upper { get; }

    public Row Expression { get; }

    /// <summary>The sign in one place of the font.</summary>
    public string Sign => IsProduct ? "Π" : "Σ";

    public override IReadOnlyList<Row> Fields => [Lower, Upper, Expression];

    public override Item Clone() => new SeriesTemplate(IsProduct, Lower.Clone(), Upper.Clone(), Expression.Clone());

    public override string ToText() => $"{Sign}_{{{Lower.ToText()}}}^{{{Upper.ToText()}}}({Expression.ToText()})";
}
