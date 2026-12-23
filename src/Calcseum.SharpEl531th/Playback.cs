namespace Calcseum.SharpEl531th;

/// <summary>The stored equations with their answers. If they get too long, the oldest ones go.</summary>
internal sealed class Playback
{
    private readonly List<(Equation Equation, El531thNumber Answer)> _stored = [];

    /// <summary>The place of the equation in the display; behind the last one while the user enters a new one.</summary>
    private int _place;

    public bool HasEarlier => _place > 0;

    public bool HasLater => _place < _stored.Count - 1;

    public void Clear()
    {
        _stored.Clear();
        _place = 0;
    }

    public void Store(Equation equation, El531thNumber answer)
    {
        _stored.Add((equation, answer));
        while (_stored.Sum(stored => stored.Equation.Length + 1) > Equation.MaxLength) // Each with its =.
        {
            _stored.RemoveAt(0);
        }

        _place = _stored.Count - 1;
    }

    /// <summary>The user enters an equation, so the display shows none of the stored ones.</summary>
    public void Leave() => _place = _stored.Count;

    public (Equation Equation, El531thNumber Answer)? ShowOldest() => Show(0);

    public (Equation Equation, El531thNumber Answer)? ShowEarlier() => Show(_place - 1);

    /// <summary>During an entry there is no later one; then it is the newest.</summary>
    public (Equation Equation, El531thNumber Answer)? ShowLater() =>
        Show(_place == _stored.Count ? _place - 1 : _place + 1);

    private (Equation Equation, El531thNumber Answer)? Show(int place)
    {
        if (place < 0 || place >= _stored.Count)
        {
            return null;
        }

        _place = place;
        return _stored[place];
    }
}
