namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>The signs of the status line, drawn by us: bold letters of 5 dots, 3 or 4 wide (ti30x-look.md, Display).</summary>
internal static class StatusFont
{
    public const int Height = 5;

    /// <summary>The letters of a word are one dot apart.</summary>
    private const int Distance = 1;

    private static readonly Dictionary<char, string[]> Letters = new()
    {
        ['1'] = [".#.", "##.", ".#.", ".#.", "###"],
        ['2'] = ["##.", "..#", ".#.", "#..", "###"],
        ['3'] = ["##.", "..#", ".#.", "..#", "##."],
        ['A'] = [".##.", "#..#", "####", "#..#", "#..#"],
        ['B'] = ["###.", "#..#", "###.", "#..#", "###."],
        ['C'] = [".##", "#..", "#..", "#..", ".##"],
        ['D'] = ["###.", "#..#", "#..#", "#..#", "###."],
        ['E'] = ["###", "#..", "##.", "#..", "###"],
        ['F'] = ["###", "#..", "##.", "#..", "#.."],
        ['G'] = [".###", "#...", "#.##", "#..#", ".###"],
        ['H'] = ["#..#", "#..#", "####", "#..#", "#..#"],
        ['I'] = ["###", ".#.", ".#.", ".#.", "###"],
        ['L'] = ["#.", "#.", "#.", "#.", "##"],
        ['N'] = ["#..#", "##.#", "#.##", "#..#", "#..#"],
        ['O'] = [".##.", "#..#", "#..#", "#..#", ".##."],
        ['R'] = ["###.", "#..#", "###.", "#.#.", "#..#"],
        ['S'] = [".##", "#..", ".#.", "..#", "##."],
        ['X'] = ["#.#", "#.#", ".#.", "#.#", "#.#"],
        ['▸'] = ["#..", "##.", "###", "##.", "#.."],
        ['▲'] = ["..#..", ".###.", "#####", ".....", "....."],
        ['▼'] = [".....", ".....", "#####", ".###.", "..#.."],
    };

    /// <summary>The D of DEG, whose place is one dot narrower than those of the other signs.</summary>
    private static readonly string[] NarrowD = ["##.", "#.#", "#.#", "#.#", "##."];

    /// <summary>The dots of a sign: rows, then columns.</summary>
    public static bool[,] Draw(string label)
    {
        var letters = label.Select(letter => label == "DEG" && letter == 'D' ? NarrowD : Letters[letter]).ToList();
        var dots = new bool[Height, letters.Sum(letter => letter[0].Length + Distance) - Distance];
        var left = 0;
        foreach (var letter in letters)
        {
            for (var row = 0; row < Height; row++)
            {
                for (var column = 0; column < letter[row].Length; column++)
                {
                    dots[row, left + column] = letter[row][column] == '#';
                }
            }

            left += letter[0].Length + Distance;
        }

        return dots;
    }
}
