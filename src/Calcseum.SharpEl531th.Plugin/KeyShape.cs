using Avalonia;
using Avalonia.Media;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>The outlines of the keys at their places in the drawing (el531th-look.md, Keys).</summary>
internal static class KeyShape
{
    /// <summary>Straight at the bottom and flat at the top; the sides curve inwards.</summary>
    private static readonly Geometry Up = Geometry.Parse(
        "M 309,587 Q 305,587 305.5,583 Q 309,566 320,546 Q 324,539 332,539 H 470 Q 478,539 482,546 " +
        "Q 493,566 496.5,583 Q 497,587 493,587 Z");

    /// <summary>The mirror image of <see cref="Up"/>.</summary>
    private static readonly Geometry Down = Geometry.Parse(
        "M 309,657 Q 305,657 305.5,661 Q 309,678 320,698 Q 324,705 332,705 H 470 Q 478,705 482,698 " +
        "Q 493,678 496.5,661 Q 497,657 493,657 Z");

    private static readonly Geometry Left = Geometry.Parse(
        "M 157,600 H 298 Q 302,600 302,604 V 640 Q 302,644 298,644 H 157 Q 149,644 146,636 Q 143,629 143,622 " +
        "Q 143,615 146,608 Q 149,600 157,600 Z");

    /// <summary>The mirror image of <see cref="Left"/>.</summary>
    private static readonly Geometry Right = Geometry.Parse(
        "M 645,600 H 504 Q 500,600 500,604 V 640 Q 500,644 504,644 H 645 Q 653,644 656,636 Q 659,629 659,622 " +
        "Q 659,615 656,608 Q 653,600 645,600 Z");

    public static bool IsArrow(El531thKey key) =>
        key is El531thKey.Up or El531thKey.Down or El531thKey.Left or El531thKey.Right;

    /// <summary>The area that takes a click. That of RESET is larger than its drawing.</summary>
    public static Geometry Find(KeyPlace place) => place.Key switch
    {
        El531thKey.Up => Up,
        El531thKey.Down => Down,
        El531thKey.Left => Left,
        El531thKey.Right => Right,
        _ => new RectangleGeometry(place.Area, place.Radius, place.Radius),
    };
}
