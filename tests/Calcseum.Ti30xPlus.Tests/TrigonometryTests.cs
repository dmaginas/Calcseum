using System.Globalization;
using System.Numerics;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// The mathematics of story 9 (sections Angles and trigonometry and Own choices of story 9). "Own calculation" are
/// digits of mpmath with 420 digits, calculated outside of the engine and rounded to 13.
/// </summary>
/// <remarks>
/// Values are written as <c>1/2</c>, <c>-√3/2</c>, <c>5π/6</c>; one with a point or an E is a decimal number.
/// </remarks>
public class TrigonometryTests
{
    /// <summary>Own calculation; each row holds arguments and their digits.</summary>
    [Theory]
    [InlineData("Sin", AngleUnit.Degree, "15 = 2.588190451025E-1; 1 = 1.745240643728E-2; -200 = 3.420201433257E-1; 89.99999999999 = 1.0; 180.0000000001 = -1.745329251994E-12; 1E20 = -9.848077530122E-1; 9.87654321E99 = 0; 1E-50 = 1.745329251994E-52")]
    [InlineData("Sin", AngleUnit.Radian, "1 = 8.414709848079E-1; -2 = -9.092974268257E-1; 3.14 = 1.592652916487E-3; 355 = -3.014435335949E-5; 1000 = 8.26879540532E-1; 1E20 = -6.452512852658E-1; -9.87654321E99 = -9.984006952645E-1; 1E-50 = 1E-50; 1E-99 = 1E-99")]
    [InlineData("Sin", AngleUnit.Gradian, "15 = 2.334453638559E-1; 199.9999999999 = 1.570796326795E-12; 1E20 = 0; 1E-50 = 1.570796326795E-52")]
    [InlineData("Cos", AngleUnit.Degree, "15 = 9.659258262891E-1; -100 = -1.736481776669E-1; 89.99999999999 = 1.745329251994E-13; 270.0000000001 = 1.745329251994E-12; 1E20 = 1.736481776669E-1; 1E-50 = 1.0")]
    [InlineData("Cos", AngleUnit.Radian, "1 = 5.403023058681E-1; 1.57 = 7.963267107333E-4; 1.570796326794 = 8.966192313217E-13; 11 = 4.425697988051E-3; 1E20 = 7.639704044417E-1; 9.87654321E99 = 5.653363331121E-2")]
    [InlineData("Cos", AngleUnit.Gradian, "15 = 9.723699203977E-1; 99.99999999999 = 1.570796326795E-13; 1E20 = 1.0")]
    [InlineData("Tan", AngleUnit.Degree, "15 = 2.679491924311E-1; 89.99999999999 = 5.729577951308E+12; -100 = 5.671281819618; 1E20 = -5.671281819618; 1E-50 = 1.745329251994E-52")]
    [InlineData("Tan", AngleUnit.Radian, "1 = 1.557407724655; 1.57 = 1.255765591501E+3; 1.570796326794 = 1.115300637179E+12; 1E20 = -8.446024630199E-1; 1E-99 = 1E-99")]
    [InlineData("Tan", AngleUnit.Gradian, "15 = 2.400787590801E-1; 99.99999999999 = 6.366197723676E+12; 1E20 = 0")]
    [InlineData("ArcSin", AngleUnit.Degree, "0.1 = 5.739170477267; 0.9999999999999 = 8.999997437655E+1; -0.7 = -4.442700400081E+1; 1E-50 = 5.729577951308E-49")]
    [InlineData("ArcSin", AngleUnit.Radian, "0.5 = 5.235987755983E-1; 0.1 = 1.001674211616E-1; 1 = 1.570796326795; -0.9999999999999 = -1.570795879581; 1E-99 = 1E-99")]
    [InlineData("ArcSin", AngleUnit.Gradian, "0.1 = 6.376856085852; -0.7 = -4.936333777867E+1")]
    [InlineData("ArcCos", AngleUnit.Degree, "0.1 = 8.426082952273E+1; 0.9999999999999 = 2.562345156302E-5; -0.7 = 1.344270040008E+2; -0.9999999999999 = 1.799999743765E+2; 1E-50 = 9E+1")]
    [InlineData("ArcCos", AngleUnit.Radian, "0.5 = 1.047197551197; 0.1 = 1.470628905633; 0.9999999999999 = 4.472135955E-7; -1 = 3.14159265359")]
    [InlineData("ArcCos", AngleUnit.Gradian, "0.1 = 9.362314391415E+1; -0.7 = 1.493633377787E+2")]
    [InlineData("ArcTan", AngleUnit.Degree, "2 = 6.343494882292E+1; -0.3 = -1.669924423399E+1; 1E15 = 9E+1; 1E-50 = 5.729577951308E-49")]
    [InlineData("ArcTan", AngleUnit.Radian, "1 = 7.853981633974E-1; 2 = 1.107148717794; -0.3 = -2.914567944779E-1; 9.999E99 = 1.570796326795; 1E-99 = 1E-99")]
    [InlineData("ArcTan", AngleUnit.Gradian, "2 = 7.048327646991E+1; -0.3 = -1.855471581555E+1")]
    [InlineData("Sinh", AngleUnit.Degree, "1 = 1.175201193644; -0.5 = -5.210953054937E-1; 1E-10 = 1E-10; 1E-99 = 1E-99; 20 = 2.425825977049E+8; 230 = 3.861009249992E+99; -230.9 = -9.496550363486E+99")]
    [InlineData("Cosh", AngleUnit.Radian, "0 = 1.0; 1 = 1.543080634815; -0.5 = 1.127625965206; 1E-99 = 1.0; 20 = 2.425825977049E+8; -230.9 = 9.496550363486E+99")]
    [InlineData("Tanh", AngleUnit.Gradian, "1 = 7.615941559558E-1; -0.5 = -4.6211715726E-1; 1E-10 = 1E-10; 1E-99 = 1E-99; 15 = 9.999999999998E-1; 1000 = 1.0; -1E99 = -1.0")]
    [InlineData("ArSinh", AngleUnit.Degree, "1 = 8.813735870195E-1; -0.2 = -1.986901103492E-1; 0.3 = 2.956730475634E-1; -5 = -2.312438341273; 1E-10 = 1E-10; 1E-99 = 1E-99; 1E99 = 2.28649071387E+2")]
    [InlineData("ArCosh", AngleUnit.Radian, "1 = 0; 1.000000000001 = 1.414213562373E-6; 1.5 = 9.624236501192E-1; 2 = 1.316957896925; 1E99 = 2.28649071387E+2")]
    [InlineData("ArTanh", AngleUnit.Gradian, "0.5 = 5.493061443341E-1; -0.2 = -2.027325540541E-1; 0.9999999999999 = 1.531337669474E+1; 1E-10 = 1E-10; 1E-99 = 1E-99")]
    [InlineData("PolarToX", AngleUnit.Degree, "5 20 = 4.69846310393; -5 20 = -4.69846310393; 9E99 89.99999999999 = 1.570796326795E+87; 1E-50 20 = 9.396926207859E-51")]
    [InlineData("PolarToY", AngleUnit.Radian, "5 2 = 4.546487134128; -5 2 = -4.546487134128; 1E99 1E-99 = 1.0")]
    [InlineData("RectangularToR", AngleUnit.Degree, "1 2 = 2.2360679775; -3 -4 = 5.0; 3E60 4E60 = 5E+60; 3E-60 4E-60 = 5E-60; 1E-99 1E99 = 1E+99; 7E99 7E99 = 9.899494936612E+99")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "1 2 = 6.343494882292E+1; -1 2 = 1.165650511771E+2; -1 -2 = -1.165650511771E+2; 1 -2 = -6.343494882292E+1; -1 1E-9 = 1.799999999427E+2; 1E99 1E-1 = 5.729577951308E-99; 0 -3 = -9E+1")]
    [InlineData("RectangularToTheta", AngleUnit.Radian, "-1 2 = 2.034443935796; -3 0 = 3.14159265359; 1E-9 -1 = -1.570796325795; 1E50 1E-40 = 1E-90")]
    [InlineData("RectangularToTheta", AngleUnit.Gradian, "-1 2 = 1.295167235301E+2; -1 -2 = -1.295167235301E+2; 0 3 = 1E+2")]
    public void DecimalResultIsRightToThirteenDigits(string function, AngleUnit unit, string table)
    {
        foreach (var row in table.Split("; "))
        {
            var sides = row.Split(" = ");
            var arguments = sides[0].Split(' ').Select(argument => Parse(argument).ToDecimal()).ToArray();

            if (sides[1] == "Overflow")
            {
                AssertError(Ti30xError.Overflow, () => Evaluate(function, unit, arguments));
                continue;
            }

            var result = Evaluate(function, unit, arguments);
            Assert.True(result.IsDecimal, row);
            Assert.True(ParseDecimal(sides[1]) == result.Number, $"{row}, but was {result.Number}");
        }
    }

    /// <summary>p. 23 to 27 and own choice: exact values of the multiples of 30° and 45°.</summary>
    [Theory]
    [InlineData("Sin", "0", "0")]
    [InlineData("Sin", "30", "1/2")]
    [InlineData("Sin", "45", "√2/2")]
    [InlineData("Sin", "60", "√3/2")]
    [InlineData("Sin", "90", "1")]
    [InlineData("Sin", "135", "√2/2")]
    [InlineData("Sin", "180", "0")]
    [InlineData("Sin", "210", "-1/2")]
    [InlineData("Sin", "270", "-1")]
    [InlineData("Sin", "-60", "-√3/2")]
    [InlineData("Sin", "3630", "1/2")]
    [InlineData("Cos", "0", "1")]
    [InlineData("Cos", "30", "√3/2")]
    [InlineData("Cos", "45", "√2/2")]
    [InlineData("Cos", "90", "0")]
    [InlineData("Cos", "120", "-1/2")]
    [InlineData("Cos", "225", "-√2/2")]
    [InlineData("Cos", "300", "1/2")]
    [InlineData("Cos", "-150", "-√3/2")]
    [InlineData("Tan", "0", "0")]
    [InlineData("Tan", "30", "√3/3")]
    [InlineData("Tan", "45", "1")]
    [InlineData("Tan", "60", "√3")]
    [InlineData("Tan", "120", "-√3")]
    [InlineData("Tan", "150", "-√3/3")]
    [InlineData("Tan", "180", "0")]
    [InlineData("Tan", "-45", "-1")]
    [InlineData("Tan", "225", "1")]
    public void TableAngleHasAnExactValueInEachUnit(string function, string degrees, string expected)
    {
        foreach (var unit in Enum.GetValues<AngleUnit>())
        {
            var angle = Trigonometry.Convert(Parse(degrees), AngleUnit.Degree, unit);

            AssertSame(Parse(expected), Evaluate(function, unit, angle));
        }
    }

    /// <summary>Own choice: the inverse functions give the same angles exactly, within their ranges.</summary>
    [Theory]
    [InlineData("ArcSin", "0", "0")]
    [InlineData("ArcSin", "1/2", "30")]
    [InlineData("ArcSin", "√2/2", "45")]
    [InlineData("ArcSin", "√3/2", "60")]
    [InlineData("ArcSin", "1", "90")]
    [InlineData("ArcSin", "-√3/2", "-60")]
    [InlineData("ArcSin", "-1", "-90")]
    [InlineData("ArcCos", "1", "0")]
    [InlineData("ArcCos", "√3/2", "30")]
    [InlineData("ArcCos", "0", "90")]
    [InlineData("ArcCos", "-1/2", "120")]
    [InlineData("ArcCos", "-√2/2", "135")]
    [InlineData("ArcCos", "-1", "180")]
    [InlineData("ArcTan", "0", "0")]
    [InlineData("ArcTan", "√3/3", "30")]
    [InlineData("ArcTan", "1", "45")]
    [InlineData("ArcTan", "√3", "60")]
    [InlineData("ArcTan", "-√3", "-60")]
    public void InverseGivesTheTableAngleInEachUnit(string function, string argument, string degrees)
    {
        foreach (var unit in Enum.GetValues<AngleUnit>())
        {
            var expected = Trigonometry.Convert(Parse(degrees), AngleUnit.Degree, unit);

            AssertSame(expected, Evaluate(function, unit, Parse(argument)));
        }
    }

    /// <summary>Own choice: a point makes the result decimal, but it is still right.</summary>
    [Theory]
    [InlineData("Sin", AngleUnit.Degree, "30.", "0.5")]
    [InlineData("Sin", AngleUnit.Degree, "180.", "0.")]
    [InlineData("Cos", AngleUnit.Degree, "90.", "0.")]
    [InlineData("Tan", AngleUnit.Gradian, "50.", "1.")]
    [InlineData("ArcSin", AngleUnit.Degree, "0.5", "30.")]
    [InlineData("ArcCos", AngleUnit.Gradian, "0.", "100.")]
    [InlineData("ArcTan", AngleUnit.Degree, "-1.", "-45.")]
    public void DecimalArgumentGivesADecimalResult(string function, AngleUnit unit, string argument, string expected) =>
        AssertSame(Parse(expected), Evaluate(function, unit, Parse(argument)));

    /// <summary>Own calculation: an exact argument that is not in the table gives a decimal result.</summary>
    [Theory]
    [InlineData("Sin", AngleUnit.Degree, "15", "0.2588190451025")]
    [InlineData("Sin", AngleUnit.Radian, "30", "-0.9880316240929")]
    [InlineData("Sin", AngleUnit.Radian, "π/12", "0.2588190451025")]
    [InlineData("Sin", AngleUnit.Degree, "π", "0.05480366514879")]
    [InlineData("Cos", AngleUnit.Radian, "√2", "0.1559436947654")]
    [InlineData("ArcSin", AngleUnit.Degree, "1/3", "19.47122063449")]
    [InlineData("ArcTan", AngleUnit.Radian, "π", "1.262627255679")]
    [InlineData("Sinh", AngleUnit.Degree, "0", "0.")]
    public void OtherExactArgumentsGiveADecimalResult(string function, AngleUnit unit, string argument, string expected) =>
        AssertSame(Parse(expected), Evaluate(function, unit, Parse(argument)));

    /// <summary>Own choice: a decimal angle in RAD below 1000 with the digits of a multiple of π/2 counts as this one.</summary>
    [Theory]
    [InlineData("1.570796326795", "1.", "0.")]
    [InlineData("-1.570796326795", "-1.", "0.")]
    [InlineData("3.14159265359", "0.", "-1.")]
    [InlineData("4.712388980385", "-1.", "0.")]
    [InlineData("999.0264638416", "0.", "1.")] // 318π
    public void DecimalQuarterTurnCountsInRadians(string angle, string sine, string cosine)
    {
        AssertSame(Parse(sine), Evaluate("Sin", AngleUnit.Radian, Parse(angle)));
        AssertSame(Parse(cosine), Evaluate("Cos", AngleUnit.Radian, Parse(angle)));
    }

    /// <summary>p. 63: Domain; the bounds of the hyperbolic functions are an own choice.</summary>
    [Theory]
    [InlineData("Tan", AngleUnit.Degree, "90 -90 270 -270 90. 450.")]
    [InlineData("Tan", AngleUnit.Gradian, "100 -300 100.")]
    [InlineData("Tan", AngleUnit.Radian, "π/2 -3π/2 1.570796326795")]
    [InlineData("ArcSin", AngleUnit.Degree, "2 -1.1 1.000000000001 √2")]
    [InlineData("ArcCos", AngleUnit.Radian, "2 -1.1 π")]
    [InlineData("ArCosh", AngleUnit.Degree, "0 0.9999999999999 -2")]
    [InlineData("ArTanh", AngleUnit.Degree, "1 -1 1. 5")]
    public void ArgumentOutsideOfTheDomainIsAnError(string function, AngleUnit unit, string arguments)
    {
        foreach (var argument in arguments.Split(' '))
        {
            AssertError(Ti30xError.Domain, () => Evaluate(function, unit, Parse(argument)));
        }
    }

    /// <summary>Own choice: sinh and cosh above the range give Overflow.</summary>
    [Theory]
    [InlineData("Sinh", "1000")]
    [InlineData("Sinh", "-231")]
    [InlineData("Cosh", "231")]
    [InlineData("Cosh", "-1E99")]
    public void LargeHyperbolicValueOverflows(string function, string argument) =>
        AssertError(Ti30xError.Overflow, () => Evaluate(function, AngleUnit.Degree, Parse(argument)));

    /// <summary>p. 26, 27 and own choice: coordinates are exact where a fraction, a root, or π gives them.</summary>
    [Theory]
    [InlineData("PolarToX", AngleUnit.Degree, "5", "30", "5√3/2")]
    [InlineData("PolarToY", AngleUnit.Degree, "5", "30", "5/2")]
    [InlineData("PolarToX", AngleUnit.Radian, "-5", "π/4", "-5√2/2")]
    [InlineData("PolarToX", AngleUnit.Degree, "√2", "45", "1")]
    [InlineData("PolarToY", AngleUnit.Degree, "π", "30", "π/2")]
    [InlineData("PolarToY", AngleUnit.Degree, "π", "60", "2.720699046351")] // own calculation
    [InlineData("PolarToX", AngleUnit.Degree, "5.", "60", "2.5")]
    [InlineData("RectangularToR", AngleUnit.Degree, "1", "1", "√2")]
    [InlineData("RectangularToR", AngleUnit.Degree, "3/5", "-4/5", "1")]
    [InlineData("RectangularToR", AngleUnit.Degree, "1", "√3", "2")]
    [InlineData("RectangularToR", AngleUnit.Degree, "3π", "4π", "5π")]
    [InlineData("RectangularToR", AngleUnit.Degree, "0", "-√2", "√2")]
    [InlineData("RectangularToR", AngleUnit.Degree, "0", "0", "0")]
    [InlineData("RectangularToR", AngleUnit.Degree, "0.", "0", "0.")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "0", "0", "0")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "5", "0", "0")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "-5", "0", "180")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "0", "-5", "-90")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "-1", "-1", "-135")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "-7", "7", "135")]
    [InlineData("RectangularToTheta", AngleUnit.Radian, "1", "√3", "π/3")]
    [InlineData("RectangularToTheta", AngleUnit.Radian, "-√3", "1", "5π/6")]
    [InlineData("RectangularToTheta", AngleUnit.Gradian, "√2", "-√2", "-50")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "π", "π", "45")]
    [InlineData("RectangularToTheta", AngleUnit.Degree, "1.", "1", "45.")]
    public void CoordinatesAreExactWherePossible(string function, AngleUnit unit, string first, string second, string expected) =>
        AssertSame(Parse(expected), Evaluate(function, unit, Parse(first), Parse(second)));

    /// <summary>Own choice: the squares of R▸Pr neither overflow nor vanish, also with exact values.</summary>
    [Theory]
    [InlineData(60)]
    [InlineData(-60)]
    [InlineData(98)]
    public void ExactRadiusHasNoLimitOnTheWay(int exponent)
    {
        var unit = Rational.PowerOfTen(exponent);
        var radius = Evaluate("RectangularToR", AngleUnit.Degree, Value.Exact(Rational.FromInteger(3) * unit), Value.Exact(Rational.FromInteger(4) * unit));

        AssertSame(Value.Exact(Rational.FromInteger(5) * unit), radius);
    }

    /// <summary>An equal sum of roots on both axes has the angle 45°, although no step divides by it.</summary>
    [Fact]
    public void AngleOfEqualSumsOfRootsIsExact()
    {
        var sum = Arithmetic.Add(Parse("1"), Parse("√2"));

        AssertSame(Parse("45"), Evaluate("RectangularToTheta", AngleUnit.Degree, sum, sum));
    }

    /// <summary>Section Own choices of story 9, Units; decimal digits are an own calculation.</summary>
    [Theory]
    [InlineData("30", AngleUnit.Degree, AngleUnit.Radian, "π/6")]
    [InlineData("0", AngleUnit.Degree, AngleUnit.Radian, "0")]
    [InlineData("90", AngleUnit.Degree, AngleUnit.Gradian, "100")]
    [InlineData("√2", AngleUnit.Degree, AngleUnit.Gradian, "10√2/9")]
    [InlineData("50", AngleUnit.Gradian, AngleUnit.Degree, "45")]
    [InlineData("50", AngleUnit.Gradian, AngleUnit.Radian, "π/4")]
    [InlineData("2π", AngleUnit.Radian, AngleUnit.Degree, "360")]
    [InlineData("π/6", AngleUnit.Radian, AngleUnit.Gradian, "100/3")]
    [InlineData("1", AngleUnit.Radian, AngleUnit.Degree, "57.29577951308")]
    [InlineData("30.", AngleUnit.Degree, AngleUnit.Radian, "0.5235987755983")]
    [InlineData("1.5", AngleUnit.Degree, AngleUnit.Gradian, "1.666666666667")]
    [InlineData("1.570796326795", AngleUnit.Radian, AngleUnit.Degree, "90.")]
    [InlineData("√2", AngleUnit.Radian, AngleUnit.Radian, "√2")]
    [InlineData("1E-50", AngleUnit.Degree, AngleUnit.Radian, "1.745329251994E-52")]
    public void AngleIsConverted(string angle, AngleUnit from, AngleUnit to, string expected) =>
        AssertSame(Parse(expected), Trigonometry.Convert(Parse(angle), from, to));

    [Fact]
    public void ConversionCanOverflow() =>
        AssertError(Ti30xError.Overflow, () => Trigonometry.Convert(Parse("1E99"), AngleUnit.Radian, AngleUnit.Degree));

    /// <summary>All 250 places of π, against the formula of Machin: π = 16·atan(1/5) − 4·atan(1/239).</summary>
    [Fact]
    public void PiHasAllItsPlaces()
    {
        var scale = BigInteger.Pow(10, 270);
        var pi = (16 * ArcTangentOfInverse(5, scale)) - (4 * ArcTangentOfInverse(239, scale));

        Assert.Equal(pi / BigInteger.Pow(10, 20), (Trigonometry.Pi * Rational.PowerOfTen(250)).Numerator);
    }

    private static BigInteger ArcTangentOfInverse(int value, BigInteger scale)
    {
        var sum = BigInteger.Zero;
        var power = scale / value;
        for (var i = 1; !power.IsZero; i += 2)
        {
            sum += i % 4 == 1 ? power / i : -(power / i);
            power /= value * value;
        }

        return sum;
    }

    private static Value Evaluate(string function, AngleUnit unit, params Value[] arguments) =>
        Trigonometry.Evaluate(Enum.Parse<AngleFunction>(function), arguments, unit);

    private static void AssertError(Ti30xError expected, Action action) =>
        Assert.Equal(expected, Assert.Throws<Ti30xException>(action).Error);

    /// <summary>The kind of the value and its 13 digits, or its fraction.</summary>
    private static void AssertSame(Value expected, Value actual)
    {
        Assert.Equal(expected.Number, actual.Number);
        Assert.Equal(expected.IsDecimal, actual.IsDecimal);
        Assert.Equal(expected.Form?.GetType(), actual.Form?.GetType());
    }

    private static Value Parse(string text)
    {
        if (text.Contains('.') || text.Contains('E'))
        {
            return Value.Decimal(ParseDecimal(text));
        }

        var parts = text.Split('/');
        var denominator = parts.Length > 1 ? ParseWhole(parts[1]) : BigInteger.One;
        var sign = parts[0].IndexOfAny(['√', 'π']);
        if (sign < 0)
        {
            return Value.Exact(Rational.Create(ParseWhole(parts[0]), denominator));
        }

        var factor = Rational.Create(ParseWhole(parts[0][..sign] is "" or "-" ? $"{parts[0][..sign]}1" : parts[0][..sign]), denominator);
        return parts[0][sign] == 'π'
            ? Value.OfPi(factor)
            : Value.Of(Surd.Create([(ParseWhole(parts[0][(sign + 1)..]), factor)]));
    }

    private static Rational ParseDecimal(string text)
    {
        var parts = text.Split('E');
        var digits = parts[0].Split('.');
        var places = digits.Length > 1 ? digits[1].Length : 0;
        var exponent = parts.Length > 1 ? int.Parse(parts[1], CultureInfo.InvariantCulture) : 0;
        return Rational.FromInteger(ParseWhole(string.Concat(digits))) * Rational.PowerOfTen(exponent - places);
    }

    private static BigInteger ParseWhole(string text) => BigInteger.Parse(text, CultureInfo.InvariantCulture);

    /// <summary>Own choice, Nesting: 50 functions inside each other work, one more is an error and no stack overflow.</summary>
    [Theory]
    [InlineData(50, false)]
    [InlineData(51, true)]
    [InlineData(298, true)]
    public void NestingHasALimit(int count, bool isTooLong)
    {
        var calculator = new Ti30xCalculator();
        for (var i = 0; i < count; i++)
        {
            calculator.Press(i % 2 == 0 ? Ti30xKey.Cosine : Ti30xKey.Sine);
        }

        calculator.Press(Ti30xKey.Digit1);
        calculator.Press(Ti30xKey.Enter);

        Assert.Equal(isTooLong, calculator.Screen.Lines[0] == "Error");
    }
}
