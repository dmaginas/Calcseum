namespace Calcseum.Datamath;

/// <summary>A number under entry. It is negative after × or ÷ and −, and then shows <c>-0.</c> before its first digit.</summary>
internal sealed class NumberEntry(bool isNegative)
{
    private DatamathNumber _magnitude;
    private bool _hasPoint;

    public DatamathNumber Value => isNegative ? -_magnitude : _magnitude;

    public string Text => (isNegative ? "-" : "") + _magnitude.Magnitude;

    private bool IsFull => _magnitude.Magnitude.Length > DatamathNumber.Digits; // The point is not a digit.

    public void AppendDigit(int digit)
    {
        if (!IsFull)
        {
            _magnitude = new DatamathNumber(
                _magnitude.Units * 10 + digit, _hasPoint ? _magnitude.Places + 1 : 0);
        }
    }

    public void AppendPoint() => _hasPoint = true;
}
