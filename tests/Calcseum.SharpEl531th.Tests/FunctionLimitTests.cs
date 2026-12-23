using System.Globalization;
using System.Numerics;
using static Calcseum.SharpEl531th.El531thFunctions;

namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// REQ-12 and REQ-13: each function at and just outside each limit of the table [16] of the manual. A limit that is not
/// a number of 14 digits lies between two neighbours. In RAD, tan has the tolerance of the own choice "Exact angles".
/// </summary>
public class FunctionLimitTests
{
    private const string Largest = "9.9999999999999E99";

    private static readonly Dictionary<string, Func<El531thNumber, El531thNumber>> OfOne = new()
    {
        ["sin DEG"] = x => Sine(x, AngularUnit.Deg),
        ["cos DEG"] = x => Cosine(x, AngularUnit.Deg),
        ["tan DEG"] = x => Tangent(x, AngularUnit.Deg),
        ["sin RAD"] = x => Sine(x, AngularUnit.Rad),
        ["cos RAD"] = x => Cosine(x, AngularUnit.Rad),
        ["tan RAD"] = x => Tangent(x, AngularUnit.Rad),
        ["sin GRAD"] = x => Sine(x, AngularUnit.Grad),
        ["cos GRAD"] = x => Cosine(x, AngularUnit.Grad),
        ["tan GRAD"] = x => Tangent(x, AngularUnit.Grad),
        ["sin⁻¹"] = x => ArcSine(x, AngularUnit.Deg),
        ["cos⁻¹"] = x => ArcCosine(x, AngularUnit.Deg),
        ["tan⁻¹"] = x => ArcTangent(x, AngularUnit.Deg),
        ["³√"] = CubeRoot,
        ["ln"] = NaturalLogarithm,
        ["log"] = CommonLogarithm,
        ["eˣ"] = Exponential,
        ["10ˣ"] = PowerOfTen,
        ["sinh"] = HyperbolicSine,
        ["cosh"] = HyperbolicCosine,
        ["tanh"] = HyperbolicTangent,
        ["sinh⁻¹"] = ArcHyperbolicSine,
        ["cosh⁻¹"] = ArcHyperbolicCosine,
        ["tanh⁻¹"] = ArcHyperbolicTangent,
        ["x²"] = Square,
        ["x³"] = Cube,
        ["√"] = SquareRoot,
        ["x⁻¹"] = Reciprocal,
        ["n!"] = Factorial,
        ["DEG→RAD"] = x => ConvertToNextUnit(x, AngularUnit.Deg),
        ["RAD→GRAD"] = x => ConvertToNextUnit(x, AngularUnit.Rad),
        ["GRAD→DEG"] = x => ConvertToNextUnit(x, AngularUnit.Grad),
    };

    private static readonly Dictionary<string, Func<El531thNumber, El531thNumber, object>> OfTwo = new()
    {
        ["yˣ"] = (y, x) => Power(y, x),
        ["ˣ√y"] = (x, y) => Root(x, y),
        ["nPr"] = (n, r) => Permutations(n, r),
        ["nCr"] = (n, r) => Combinations(n, r),
        ["→rθ"] = (x, y) => ToPolar(x, y, AngularUnit.Deg),
        ["→xy DEG"] = (r, theta) => ToRectangular(r, theta, AngularUnit.Deg),
        ["→xy RAD"] = (r, theta) => ToRectangular(r, theta, AngularUnit.Rad),
        ["→xy GRAD"] = (r, theta) => ToRectangular(r, theta, AngularUnit.Grad),
    };

    /// <param name="inside">Arguments with a result.</param>
    /// <param name="outside">Arguments with Error 2.</param>
    [Theory]
    [InlineData("sin DEG", "9999999999.9999 -9999999999.9999 0", "1E10 -1E10")]
    [InlineData("cos DEG", "9999999999.9999 -9999999999.9999 0", "1E10 -1E10")]
    [InlineData("tan DEG", "9999999999.9999 -9999999999.9999 89.999999999999 90.000000000001 180", "1E10 -1E10 90 -90 270 9999999990")]
    [InlineData("sin RAD", "174532925.19943 -174532925.19943", "174532925.19944 -174532925.19944")]
    [InlineData("cos RAD", "174532925.19943 -174532925.19943", "174532925.19944 -174532925.19944")]
    [InlineData("tan RAD", "174532925.19943 -174532925.19943 1.5707963267946 1.5707963267952 4.7123889803844 4.7123889803850", "174532925.19944 -174532925.19944 1.5707963267947 1.5707963267949 1.5707963267951 4.7123889803845 4.7123889803847 4.7123889803849")]
    [InlineData("sin GRAD", "11111111111.111 -11111111111.111", "11111111111.112 -11111111111.112")]
    [InlineData("cos GRAD", "11111111111.111 -11111111111.111", "11111111111.112 -11111111111.112")]
    [InlineData("tan GRAD", "11111111111.111 -11111111111.111 99.999999999999", "11111111111.112 -11111111111.112 100 -100 300")]
    [InlineData("sin⁻¹", "1 -1 0", "1.0000000000001 -1.0000000000001")]
    [InlineData("cos⁻¹", "1 -1 0", "1.0000000000001 -1.0000000000001")]
    [InlineData("tan⁻¹", Largest + " -" + Largest, "")]
    [InlineData("³√", Largest + " -" + Largest + " 1E-99", "")]
    [InlineData("ln", "1E-99 " + Largest, "0 -1E-99 -1")]
    [InlineData("log", "1E-99 " + Largest, "0 -1E-99 -1")]
    [InlineData("eˣ", "230.2585092 -" + Largest, "230.25850920001 " + Largest)]
    [InlineData("10ˣ", "99.999999999999 -" + Largest, "100 " + Largest)]
    [InlineData("sinh", "230.2585092 -230.2585092", "230.25850920001 -230.25850920001")]
    [InlineData("cosh", "230.2585092 -230.2585092", "230.25850920001 -230.25850920001")]
    [InlineData("tanh", "230.2585092 -230.2585092", "230.25850920001 -230.25850920001")]
    [InlineData("sinh⁻¹", "9.9999999999999E49 -9.9999999999999E49", "1E50 -1E50")]
    [InlineData("cosh⁻¹", "1 9.9999999999999E49", "0.99999999999999 1E50 -1")]
    [InlineData("tanh⁻¹", "0.99999999999999 -0.99999999999999", "1 -1")]
    [InlineData("x²", "9.9999999999999E49 -9.9999999999999E49", "1E50 -1E50")]
    [InlineData("x³", "2.1544346899999E33 -2.1544346899999E33", "2.15443469E33 -2.15443469E33")]
    [InlineData("√", "0 1E-99 " + Largest, "-1E-99")]
    [InlineData("x⁻¹", "1E-99 -1E-99 " + Largest, "0")]
    [InlineData("n!", "0 1 69", "70 -1 0.5 68.999999999999 1E99")]
    [InlineData("DEG→RAD", Largest + " -" + Largest, "")]
    [InlineData("GRAD→DEG", Largest + " -" + Largest, "")]
    [InlineData("RAD→GRAD", "1.5707963267948E98 -1.5707963267948E98", "1.5707963267950E98 -1.5707963267950E98")]
    public void OneArgument(string function, string inside, string outside)
    {
        foreach (var x in Read(inside))
        {
            OfOne[function](x);
        }

        foreach (var x in Read(outside))
        {
            Assert.ThrowsAny<ArithmeticException>(() => OfOne[function](x));
        }
    }

    /// <summary>Two arguments in the order of the keys, separated by a semicolon.</summary>
    [Theory]
    [InlineData("yˣ", "10;99.999999999999 0.1;-99.999999999999 10;-" + Largest + " 2;-" + Largest + " 1;" + Largest, "10;100 0.1;-100 100;50 1E99;-" + Largest)]
    [InlineData("yˣ", "0;1E-99 0;" + Largest, "0;0 0;-1")]
    [InlineData("yˣ", "-2;3 -2;-4 -2;0 -8;0.33333333333333 -8;-0.2 -10;99", "-2;0.5 -2;0.4 -2;1.5 -2;0.25 -10;100 -10;101")]
    [InlineData("ˣ√y", "0.010000000000001;10 -0.010000000000001;0.1 1E-99;0.5 5;1", "0;10 0.01;10 0.0099999999999999;10 -0.01;0.1 1E-99;1E-99")]
    [InlineData("ˣ√y", "1E-99;0 " + Largest + ";0", "0;0 -1;0")]
    [InlineData("ˣ√y", "3;-8 -3;-8 0.5;-3 0.33333333333333;-2 1;-5", "2;-4 -4;-4 0.4;-2 1.5;-2 0;-2 0.01;-10")]
    [InlineData("nPr", "0;0 5;0 5;5 69;69 9999999999;10 9999999999;0", "5;6 5;-1 -1;0 5.5;2 5;1.5 10000000000;1 9999999999;11 70;70 9999999999;9999999999")]
    [InlineData("nCr", "0;0 5;0 5;5 69;69 9999999999;10 100;50 70;68", "5;6 5;-1 -1;0 5.5;2 5;1.5 10000000000;1 9999999999;11 70;69 70;70")]
    [InlineData("→rθ", "7.0710678118654E99;7.0710678118654E99 " + Largest + ";0 0;-" + Largest, "7.0710678118656E99;7.0710678118656E99 -" + Largest + ";5E99")]
    [InlineData("→xy DEG", Largest + ";0 0;5 1;9999999999.9999 1;-9999999999.9999", "-1E-99;0 1;1E10 1;-1E10")]
    [InlineData("→xy RAD", "1;174532925.19943", "1;174532925.19944")]
    [InlineData("→xy GRAD", "1;11111111111.111", "1;11111111111.112")]
    public void TwoArguments(string function, string inside, string outside)
    {
        foreach (var pair in inside.Split(' '))
        {
            Calculate(pair);
        }

        foreach (var pair in outside.Split(' '))
        {
            Assert.ThrowsAny<ArithmeticException>(() => Calculate(pair));
        }

        void Calculate(string pair)
        {
            var numbers = pair.Split(';');
            OfTwo[function](Number(numbers[0]), Number(numbers[1]));
        }
    }

    /// <summary>Results with all 14 digits. Source: Mathematics (mpmath), rank 4 in el531th-behaviour.md.</summary>
    [Theory]
    [InlineData("sin DEG", "60", "8.6602540378444E-1")]
    [InlineData("sin DEG", "9999999999.9999", "-9.8480805608395E-1")]
    [InlineData("sin DEG", "1E-97", "1.7453292519943E-99")]
    [InlineData("cos DEG", "89.999999999999", "1.7453292519943E-14")]
    [InlineData("cos DEG", "123.456", "-5.5129644428558E-1")]
    [InlineData("tan DEG", "89.999999999999", "5.7295779513082E13")]
    [InlineData("tan DEG", "-12.3", "-2.1803526043103E-1")]
    [InlineData("sin RAD", "174532925.19943", "-9.8480826660579E-1")]
    [InlineData("sin RAD", "1E-99", "1E-99")]
    [InlineData("sin RAD", "3.1415926535895", "2.9323846264338E-13")]
    [InlineData("sin RAD", "3.1415926535901", "-3.0676153735662E-13")]
    [InlineData("cos RAD", "1.5707963267946", "2.9661923132169E-13")]
    [InlineData("cos RAD", "4.7123889803844", "-2.8985769396507E-13")]
    [InlineData("cos RAD", "2", "-4.1614683654714E-1")]
    [InlineData("tan RAD", "1.5707963267946", "3.3713255730053E12")]
    [InlineData("tan RAD", "1.5707963267952", "-3.2961878379982E12")]
    [InlineData("sin GRAD", "11111111111.111", "-9.8480805608395E-1")]
    [InlineData("sin⁻¹", "0.99999999999999", "8.9999991897153E1")]
    [InlineData("sin⁻¹", "1E-97", "5.7295779513082E-96")]
    [InlineData("cos⁻¹", "0.99999999999999", "8.102846845414E-6")]
    [InlineData("cos⁻¹", "-0.3", "1.0745760312372E2")]
    [InlineData("tan⁻¹", "9.9999999999999E99", "9E1")]
    [InlineData("tan⁻¹", "-0.5", "-2.6565051177078E1")]
    [InlineData("³√", "2", "1.2599210498949")]
    [InlineData("³√", "-1E-99", "-1E-33")]
    [InlineData("ln", "1.0000000000001", "9.9999999999995E-14")]
    [InlineData("ln", "0.99999999999999", "-1E-14")]
    [InlineData("ln", "1E-99", "-2.2795592420641E2")]
    [InlineData("ln", "9.9999999999999E99", "2.302585092994E2")]
    [InlineData("log", "2", "3.0102999566398E-1")]
    [InlineData("log", "0.99999999999999", "-4.3429448190325E-15")]
    [InlineData("log", "5E-50", "-4.9301029995664E1")]
    [InlineData("eˣ", "230.2585092", "9.9999990059544E99")]
    [InlineData("eˣ", "-227", "2.60107340111E-99")]
    [InlineData("eˣ", "1E-13", "1.0000000000001")]
    [InlineData("10ˣ", "99.999999999999", "9.999999999977E99")]
    [InlineData("10ˣ", "-98.5", "3.1622776601684E-99")]
    [InlineData("sinh", "230.2585092", "4.9999995029772E99")]
    [InlineData("sinh", "1E-99", "1E-99")]
    [InlineData("sinh", "-0.001", "-1.0000001666667E-3")]
    [InlineData("cosh", "-3", "1.0067661995778E1")]
    [InlineData("tanh", "0.5", "4.6211715726001E-1")]
    [InlineData("tanh", "1E-50", "1E-50")]
    [InlineData("sinh⁻¹", "9.9999999999999E49", "1.1582240183026E2")]
    [InlineData("sinh⁻¹", "-1E-99", "-1E-99")]
    [InlineData("cosh⁻¹", "1.0000000000001", "4.4721359549995E-7")]
    [InlineData("cosh⁻¹", "9.9999999999999E49", "1.1582240183026E2")]
    [InlineData("tanh⁻¹", "0.99999999999999", "1.6464669241238E1")]
    [InlineData("tanh⁻¹", "1E-60", "1E-60")]
    [InlineData("x³", "2.1544346899999E33", "9.9999999995546E99")]
    [InlineData("x³", "-1.2345678901234", "-1.8816763723534")]
    [InlineData("√", "2", "1.4142135623731")]
    [InlineData("√", "1E-99", "3.1622776601684E-50")]
    [InlineData("n!", "69", "1.7112245242814E98")]
    [InlineData("n!", "25", "1.5511210043331E25")]
    [InlineData("DEG→RAD", "9.9999999999999E99", "1.7453292519943E98")]
    [InlineData("DEG→RAD", "1E-97", "1.7453292519943E-99")]
    [InlineData("RAD→GRAD", "1.5707963267948E98", "9.9999999999994E99")]
    public void ResultsAreRoundedTo14Digits(string function, string x, string expected) =>
        Assert.Equal(Number(expected), OfOne[function](Number(x)));

    internal static IEnumerable<El531thNumber> Read(string numbers) =>
        numbers.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Number);

    internal static El531thNumber Number(string text)
    {
        var parts = text.Split('E');
        var digits = parts[0].Split('.');
        var places = digits.Length > 1 ? digits[1] : "";
        var exponent = parts.Length > 1 ? int.Parse(parts[1], CultureInfo.InvariantCulture) : 0;
        return El531thNumber.Create(
            BigInteger.Parse(digits[0] + places, CultureInfo.InvariantCulture), exponent - places.Length);
    }
}
