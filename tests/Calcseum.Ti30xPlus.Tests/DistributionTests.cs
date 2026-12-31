using System.Diagnostics;
using System.Numerics;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-17: the seven distributions as mathematics. The values are those of the table Values of an own calculation of
/// ti30x-behaviour.md and, for all further inputs, those of the table Further values under "The build added" of the Own
/// choices of story 19, which names how they were calculated.
/// </summary>
public class DistributionTests
{
    /// <summary>The table Values; then a very small deviation, whose power of e alone is far below 1E-99, and a small density.</summary>
    [Theory]
    [InlineData("1", "0", "1", "0.2419707245191")]
    [InlineData("0", "0", "1", "0.3989422804014")]
    [InlineData("105", "100", "15", "0.0251588818462")]
    [InlineData("25E-99", "0", "1E-99", "7.653929736419E-38")]
    [InlineData("1E-98", "0", "2E-99", "7.433597573671E92")]
    [InlineData("4E-98", "0", "1E-99", "0")]
    [InlineData("1E50", "0", "1E51", "3.96952547477E-52")]
    [InlineData("21", "0", "1", "6.902029420127E-97")]
    [InlineData("-9E99", "9E99", "1E-99", "0")]
    public void NormalDensityHasAllDigits(string x, string mean, string deviation, string expected) =>
        AssertDigits(expected, Distributions.NormalDensity(Number(x), Number(mean), Number(deviation)));

    /// <summary>
    /// The table Values; then tails on both sides, bounds on both sides of the limit of the series, and bounds very near each
    /// other, where the difference of two tails would lose all digits.
    /// </summary>
    [Theory]
    [InlineData("-1", "1", "0", "1", "0.6826894921371")]
    [InlineData("90", "120", "100", "15", "0.6562962427272")]
    [InlineData("-1E99", "1E99", "0", "1", "1")]
    [InlineData("10", "1E99", "0", "1", "7.619853024161E-24")]
    [InlineData("-1E99", "-10", "0", "1", "7.619853024161E-24")]
    [InlineData("9", "10", "0", "1", "1.128512207424E-19")]
    [InlineData("-10", "-9", "0", "1", "1.128512207424E-19")]
    [InlineData("0", "1", "0", "1", "0.3413447460685")]
    [InlineData("-4", "0.5", "0", "1", "0.6914307900322")]
    [InlineData("2.9", "8", "0", "1", "0.001865813300383")]
    [InlineData("2.999", "3.001", "0", "1", "8.863708642141E-6")]
    [InlineData("0.001", "0.004", "0", "1", "0.001196822652321")]
    [InlineData("-0.0005", "0.0005", "0", "1", "3.989422637788E-4")]
    [InlineData("3", "3.0000000001", "0", "1", "4.431848411273E-13")]
    [InlineData("7", "7.0001", "0", "1", "9.131523986877E-16")]
    [InlineData("1", "2", "0", "1E50", "3.989422804014E-51")]
    [InlineData("-1", "2", "0", "1E50", "1.196826841204E-50")]
    [InlineData("1", "2", "5E50", "1E50", "1.486719514734E-56")]
    [InlineData("20", "1E99", "0", "1", "2.753624118606E-89")]
    [InlineData("-1E99", "-21", "0", "1", "3.279278018979E-98")]
    [InlineData("1", "1", "0", "1", "0")]
    [InlineData("50", "60", "0", "1", "0")]
    [InlineData("0", "9E98", "0", "1", "0.5")]
    public void NormalProbabilityHasAllDigits(string lower, string upper, string mean, string deviation, string expected) =>
        AssertDigits(expected, Distributions.NormalProbability(Number(lower), Number(upper), Number(mean), Number(deviation)));

    /// <summary>Own choice Ends of the normal distribution: 1E99 and more is infinity, whatever mu and sigma are.</summary>
    [Theory]
    [InlineData("-1E99", "1E99", "1")]
    [InlineData("-9E99", "9E99", "1")]
    [InlineData("1E99", "9E99", "0")]
    [InlineData("-9E99", "-1E99", "0")]
    [InlineData("-1E99", "5E98", "0.5")]
    public void LargestBoundsAreInfinite(string lower, string upper, string expected) =>
        AssertDigits(expected, Distributions.NormalProbability(Number(lower), Number(upper), Number("5E98"), Number("9E99")));

    /// <summary>The table Values; then the ends, areas next to 0, 1/2, and 1, and an x next to 0.</summary>
    [Theory]
    [InlineData("0.975", "0", "1", "1.95996398454")]
    [InlineData("0.5", "0", "1", "0")]
    [InlineData("0.5", "7", "3", "7")]
    [InlineData("0.9", "100", "15", "119.2232734832")]
    [InlineData("1E-20", "0", "1", "-9.262340089798")]
    [InlineData("1E-99", "0", "1", "-21.16517934394")]
    [InlineData("0.001", "0", "1", "-3.090232306168")]
    [InlineData("0.4999999999999", "0", "1", "-2.506628274631E-13")]
    [InlineData("0.5000000000001", "0", "1", "2.506628274631E-13")]
    [InlineData("0.9999999999999", "0", "1", "7.348796102801")]
    [InlineData("0.025", "1.95996398454", "1", "-5.423552459443E-14")]
    [InlineData("0", "100", "15", "-1E99")]
    [InlineData("1", "100", "15", "1E99")]
    public void NormalInverseHasAllDigits(string area, string mean, string deviation, string expected) =>
        AssertDigits(expected, Distributions.NormalInverse(Number(area), Number(mean), Number(deviation)));

    /// <summary>
    /// The table Values; then many trials, where a power alone is far below 1E-99, tails, and the ends (own choice Ends of the
    /// discrete distributions).
    /// </summary>
    [Theory]
    [InlineData(false, 20, "0.6", "3 6 9", "4.230370987868E-5 0.004854350708579 0.07099487911296")]
    [InlineData(true, 20, "0.6", "3 6 9", "4.734497069203E-5 0.006465875352035 0.1275212461472")]
    [InlineData(true, 20, "0.6", "9 3 6 3", "0.1275212461472 4.734497069203E-5 0.006465875352035 4.734497069203E-5")]
    [InlineData(false, 4, "0.5", "0 1 2 3 4", "0.0625 0.25 0.375 0.25 0.0625")]
    [InlineData(true, 4, "0.5", "0 1 2 3 4", "0.0625 0.3125 0.6875 0.9375 1")]
    [InlineData(false, 1000, "0.5", "500 200", "0.02522501817836 6.17555054274E-86")]
    [InlineData(true, 1000, "0.5", "200", "8.224993677887E-86")]
    [InlineData(false, 10000, "0.5", "5000 4000 3500 10000", "0.007978646139382 2.906489316175E-90 0 0")]
    [InlineData(true, 10000, "0.5", "5000 4000 3500 10000", "0.5039893230697 8.702158206134E-90 0 1")]
    [InlineData(false, 10000, "0.0001", "0 1 20", "0.3678610464329 0.3678978362166 1.48652033145E-19")]
    [InlineData(true, 10000, "0.9999", "9970", "1.375940778208E-33")]
    [InlineData(false, 4, "0.5", "5 9E99", "0 0")]
    [InlineData(true, 4, "0.5", "5 9E99", "1 1")]
    [InlineData(false, 4, "0", "0 1 4 5", "1 0 0 0")]
    [InlineData(true, 4, "0", "0 1 4 5", "1 1 1 1")]
    [InlineData(false, 4, "1", "0 3 4 5", "0 0 1 0")]
    [InlineData(true, 4, "1", "0 3 4 5", "0 0 1 1")]
    [InlineData(false, 0, "0", "0 1", "1 0")]
    [InlineData(false, 0, "1", "0 1", "1 0")]
    [InlineData(true, 0, "0.5", "0 1", "1 1")]
    public void BinomialHasAllDigits(bool isCumulative, int trials, string success, string successes, string expected) =>
        AssertAllDigits(expected, Distributions.Binomial(isCumulative, trials, Number(success), WholeNumbers(successes)));

    /// <summary>The table Values; then large and small means and tails.</summary>
    [Theory]
    [InlineData(false, "1", "0", "0.3678794411714")]
    [InlineData(false, "2.5", "3", "0.2137630172497")]
    [InlineData(false, "300", "300 100", "0.02302654614919 2.843002530679E-41")]
    [InlineData(true, "2.5", "3", "0.7575761331331")]
    [InlineData(true, "3", "0 1 2", "0.04978706836786 0.1991482734715 0.4231900811268")]
    [InlineData(true, "300", "100 300", "4.254024040891E-41 0.5153487572629")]
    [InlineData(false, "10000", "10000 8000", "0.003989389558963 2.190285894855E-96")]
    [InlineData(true, "10000", "10000 8000", "0.502659581219 1.092967817875E-95")]
    [InlineData(true, "5000", "4000", "6.96136428511E-49")]
    [InlineData(false, "1E-99", "0 1 2", "1 1E-99 0")]
    [InlineData(false, "225", "0", "1.921947727824E-98")]
    [InlineData(false, "231", "0", "0")]
    [InlineData(true, "1000000", "10000", "0")]
    [InlineData(true, "9E99", "10000", "0")]
    public void PoissonHasAllDigits(bool isCumulative, string mean, string events, string expected) =>
        AssertAllDigits(expected, Distributions.Poisson(isCumulative, Number(mean), WholeNumbers(events)));

    /// <summary>
    /// Own choice Large numbers: 10000 trials take no noticeable time. The limit is far above what a computer needs, so that
    /// a busy one does not fail.
    /// </summary>
    [Fact]
    public void ManyTrialsTakeNoNoticeableTime()
    {
        var watch = Stopwatch.StartNew();
        AssertAllDigits("1", Distributions.Binomial(isCumulative: true, 10_000, Number("0.5"), [10_000]));
        AssertAllDigits("0.502659581219", Distributions.Poisson(isCumulative: true, Number("10000"), [10_000]));
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(2), $"{watch.Elapsed}");
    }

    private static void AssertAllDigits(string expected, IReadOnlyList<Rational> actual)
    {
        var values = expected.Split(' ');
        Assert.Equal(values.Length, actual.Count);
        for (var i = 0; i < values.Length; i++)
        {
            AssertDigits(values[i], actual[i]);
        }
    }

    /// <summary>All 13 digits; the message shows them.</summary>
    private static void AssertDigits(string expected, Rational actual) =>
        Assert.Equal(StatFormat.WithExponent(Number(expected)), StatFormat.WithExponent(Ti30xNumber.FromRational(actual).ToRational()));

    private static Rational Number(string text) => Values.ParseDecimal(text);

    private static BigInteger[] WholeNumbers(string text) => [.. text.Split(' ').Select(number => Number(number).Numerator)];
}
