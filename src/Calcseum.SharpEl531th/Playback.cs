namespace Calcseum.SharpEl531th;

/// <summary>The stored equations with their = or % and their answers. If they get too long, the oldest ones go.</summary>
internal sealed class Playback
{
    private readonly List<Calculation> _stored = [];

    /// <summary>The place of the equation in the display; behind the last one while the user enters a new one.</summary>
    private int _place;

    public bool HasEarlier => _place > 0;

    public bool HasLater => _place < _stored.Count - 1;

    public void Clear()
    {
        _stored.Clear();
        _place = 0;
    }

    public void Store(Calculation calculation)
    {
        _stored.Add(calculation);
        while (_stored.Sum(stored => stored.Equation.Length + stored.Ending.Length) > Equation.MaxLength)
        {
            _stored.RemoveAt(0);
        }

        _place = _stored.Count - 1;
    }

    /// <summary>The user enters an equation, so the display shows none of the stored ones.</summary>
    public void Leave() => _place = _stored.Count;

    public Calculation? ShowOldest() => Show(0);

    public Calculation? ShowEarlier() => Show(_place - 1);

    /// <summary>During an entry there is no later one; then it is the newest.</summary>
    public Calculation? ShowLater() =>
        Show(_place == _stored.Count ? _place - 1 : _place + 1);

    private Calculation? Show(int place)
    {
        if (place < 0 || place >= _stored.Count)
        {
            return null;
        }

        _place = place;
        return _stored[place];
    }
}
