namespace Calcseum.CasioCfx400;

/// <summary>
/// The stopwatch (cfx400-behaviour.md, Stopwatch, and Stopwatch and light): net time, split time, and the times of the
/// first and the second place (p. 6). It knows no clock: <see cref="Advance"/> gets a running time that no setting of the
/// computer's clock changes.
/// </summary>
internal sealed class Cfx400Stopwatch
{
    /// <summary>The end of the range (p. 6), where it stops by itself.</summary>
    private static readonly TimeSpan Range = new(0, 23, 59, 59, 990);

    private TimeSpan _now;
    private TimeSpan _measured;
    private TimeSpan? _split;

    public bool IsRunning { get; private set; }

    /// <summary>A split time is shown, while the stopwatch may run on.</summary>
    public bool IsSplit => _split is not null;

    /// <summary>The split time or the measured time, not yet cut to 1/100 s.</summary>
    public TimeSpan Shown => _split ?? _measured;

    /// <param name="now">The running time, which never goes back.</param>
    public void Advance(TimeSpan now)
    {
        if (IsRunning)
        {
            _measured += now - _now;
            if (_measured >= Range)
            {
                _measured = Range;
                IsRunning = false;
            }
        }

        _now = now;
    }

    /// <summary>A starts from the time reached, or stops; a split time stays shown.</summary>
    /// <returns>False at the end of the range, where A does nothing until the reset (decided 2026-12-29).</returns>
    public bool StartOrStop()
    {
        if (_measured >= Range)
        {
            return false;
        }

        IsRunning = !IsRunning;
        return true;
    }

    /// <summary>L releases a split time, takes one while the stopwatch runs, or else sets it to zero.</summary>
    public void SplitOrReset()
    {
        if (IsSplit)
        {
            _split = null;
        }
        else if (IsRunning)
        {
            _split = _measured;
        }
        else
        {
            _measured = TimeSpan.Zero;
        }
    }
}
