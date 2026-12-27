namespace Calcseum.Hp48gx.Tests;

internal static class Pictures
{
    /// <summary>The dark pixels, row by row.</summary>
    public static IEnumerable<(int X, int Y)> FindDarkPixels(Hp48gxPicture picture) =>
        from y in Enumerable.Range(0, Hp48gxPicture.Height)
        from x in Enumerable.Range(0, Hp48gxPicture.Width)
        where picture[x, y]
        select (x, y);
}
