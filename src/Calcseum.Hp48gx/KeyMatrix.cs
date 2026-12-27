namespace Calcseum.Hp48gx;

/// <summary>The keys that are down, and how the processor sees them (hp48gx-hardware.md, section 4).</summary>
internal sealed class KeyMatrix
{
    /// <summary>The bits of IN without ON.</summary>
    public const int KeyLines = 0x01FF;

    private const int OnLine = 0x8000;

    /// <summary>The key at each bit of OUT, for the bits 0 to 5 of IN.</summary>
    private static readonly Hp48gxKey[][] Rows =
    [
        [Hp48gxKey.Add, Hp48gxKey.Space, Hp48gxKey.Point, Hp48gxKey.Digit0, Hp48gxKey.Tick],
        [Hp48gxKey.Subtract, Hp48gxKey.Digit3, Hp48gxKey.Digit2, Hp48gxKey.Digit1, Hp48gxKey.A, Hp48gxKey.RightShift],
        [Hp48gxKey.Multiply, Hp48gxKey.Digit6, Hp48gxKey.Digit5, Hp48gxKey.Digit4, Hp48gxKey.Mth, Hp48gxKey.LeftShift],
        [Hp48gxKey.Divide, Hp48gxKey.Digit9, Hp48gxKey.Digit8, Hp48gxKey.Digit7, Hp48gxKey.Sin, Hp48gxKey.Alpha],
        [Hp48gxKey.Backspace, Hp48gxKey.Delete, Hp48gxKey.EnterExponent, Hp48gxKey.ChangeSign, Hp48gxKey.Enter],
        [Hp48gxKey.Reciprocal, Hp48gxKey.Power, Hp48gxKey.SquareRoot, Hp48gxKey.Tan, Hp48gxKey.Cos],
        [Hp48gxKey.Right, Hp48gxKey.Down, Hp48gxKey.Left, Hp48gxKey.Eval, Hp48gxKey.Sto],
        [Hp48gxKey.Nxt, Hp48gxKey.Up, Hp48gxKey.Var, Hp48gxKey.Cst, Hp48gxKey.Prg],
        [Hp48gxKey.F, Hp48gxKey.E, Hp48gxKey.D, Hp48gxKey.C, Hp48gxKey.B],
    ];

    /// <summary>The columns that are down in each row.</summary>
    private readonly int[] _columns = new int[Rows.Length];

    private bool _isOnDown;

    public void Set(Hp48gxKey key, bool isDown)
    {
        if (key == Hp48gxKey.On)
        {
            _isOnDown = isDown;
            return;
        }

        var (row, column) = Find(key);
        _columns[row] = isDown ? _columns[row] | column : _columns[row] & ~column;
    }

    /// <summary>IN for this OUT.</summary>
    public int Read(int output)
    {
        var input = _isOnDown ? OnLine : 0;
        for (var row = 0; row < _columns.Length; row++)
        {
            if ((output & (1 << row)) != 0)
            {
                input |= _columns[row];
            }
        }

        return input;
    }

    /// <summary>Whether the program looks at the key with this OUT. ON does not need it.</summary>
    public static bool IsSelected(Hp48gxKey key, int output) =>
        key == Hp48gxKey.On || (output & (1 << Find(key).Row)) != 0;

    private static (int Row, int Column) Find(Hp48gxKey key)
    {
        for (var row = 0; row < Rows.Length; row++)
        {
            var bit = Array.IndexOf(Rows[row], key);
            if (bit >= 0)
            {
                return (row, 1 << bit);
            }
        }

        throw new ArgumentOutOfRangeException(nameof(key), key, "The HP 48GX has no such key.");
    }
}
