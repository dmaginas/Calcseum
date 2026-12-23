namespace Calcseum.CasioMg880;

/// <summary>A number that the user is typing. It is never negative and keeps the zeros at its end.</summary>
internal sealed class NumberEntry
{
    private bool _hasPoint;

    public Mg880Number Value { get; private set; }

    private bool IsFull => Value.Text.Length > Mg880Number.Positions; // The point takes no position.

    public void AppendDigit(int digit)
    {
        if (!IsFull)
        {
            Value = new Mg880Number(Value.Units * 10 + digit, _hasPoint ? Value.Places + 1 : 0);
        }
    }

    public void AppendPoint() => _hasPoint = true;
}
