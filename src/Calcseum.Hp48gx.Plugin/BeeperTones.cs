using Calcseum.Sound;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// Turns the changes of the beeper into tones, once for each step of the view. Each time between two changes is a half
/// period of a square wave; half periods that differ by at most 1 % form one part. The changes count in the time of the
/// machine, so its speed sets the pitch. A tone that still runs at the end of a step has an open last part, which the
/// next step replaces.
/// </summary>
internal sealed class BeeperTones
{
    /// <summary>Own choice: half periods that differ by at most this share have the same pitch.</summary>
    private const double SameShare = 0.01;

    /// <summary>Own choice: a level that stays longer, below 10 Hz, is silence, also when the bit is up.</summary>
    private static readonly TimeSpan LongestHalfPeriod = TimeSpan.FromMilliseconds(50);

    private TimeSpan? _lastChange;

    /// <summary>The mean half period in seconds of the part that sounds at the last change, or null after silence.</summary>
    private double? _halfPeriod;

    /// <summary>The seconds and the number of the half periods of this part.</summary>
    private double _runLength;
    private int _runCount;

    /// <summary>The time of the machine at the last step.</summary>
    private TimeSpan _lastNow;

    /// <summary>The last tone has an open part that is still heard.</summary>
    private bool _isOpen;

    /// <summary>
    /// The tone that is to be heard from now on, or null if the one before goes on, or there is nothing to hear.
    /// </summary>
    /// <param name="changes">The changes since the last step, oldest first.</param>
    /// <param name="now">The time of the machine now, on the base of the changes.</param>
    public Tone? Next(IReadOnlyList<Hp48gxBeeperChange> changes, TimeSpan now)
    {
        var pieces = new List<Piece>();
        foreach (var change in changes)
        {
            if (_lastChange is { } last)
            {
                AddInterval(pieces, last, change.Time);
            }

            _lastChange = change.Time;
        }

        var isRunning = _halfPeriod is { } half && _lastChange is { } lastChange && (now - lastChange).TotalSeconds < 2 * half;
        var wasOpen = _isOpen;
        var start = _lastNow;
        _lastNow = now;
        if (!wasOpen)
        {
            // The silence before the tone is over; gaps are merged, so there is at most one.
            if (pieces.Count > 0 && pieces[0].HalfPeriod is null)
            {
                pieces.RemoveAt(0);
            }

            start = pieces.Count > 0 ? pieces[0].From : now;
        }

        var parts = new List<TonePart>();
        for (var i = 0; i < pieces.Count; i++)
        {
            var piece = pieces[i];
            var isOpen = isRunning && i == pieces.Count - 1;
            var from = piece.From > start ? piece.From : start;
            if (!isOpen && piece.To <= from)
            {
                continue;
            }

            TimeSpan? length = isOpen ? null : piece.To - from;
            parts.Add(piece.HalfPeriod is { } halfPeriod
                ? new TonePart(1 / (2 * halfPeriod), 1 / (2 * halfPeriod), 1, length)
                : new TonePart(0, 0, 0, length));
        }

        if (parts.Exists(part => part.Volume > 0))
        {
            _isOpen = parts[^1].Length is null;
            return new Tone(parts);
        }

        if (wasOpen && !isRunning)
        {
            _isOpen = false;
            return Tone.Silence;
        }

        return null;
    }

    private void AddInterval(List<Piece> pieces, TimeSpan from, TimeSpan to)
    {
        var interval = (to - from).TotalSeconds;
        if (interval > LongestHalfPeriod.TotalSeconds || (_halfPeriod is { } before && interval > 2 * before))
        {
            _halfPeriod = null;
            if (pieces.Count > 0 && pieces[^1].HalfPeriod is null)
            {
                pieces[^1] = pieces[^1] with { To = to };
            }
            else
            {
                pieces.Add(new Piece(from, to, null));
            }

            return;
        }

        var isSame = _halfPeriod is { } mean && Math.Abs(interval - mean) <= mean * SameShare;
        (_runLength, _runCount) = isSame ? (_runLength + interval, _runCount + 1) : (interval, 1);
        _halfPeriod = _runLength / _runCount;
        if (isSame && pieces.Count > 0 && pieces[^1].HalfPeriod is not null)
        {
            pieces[^1] = pieces[^1] with { To = to, HalfPeriod = _halfPeriod };
        }
        else
        {
            pieces.Add(new Piece(from, to, _halfPeriod));
        }
    }

    /// <summary>A time with one pitch, or silence without a half period (in seconds).</summary>
    private readonly record struct Piece(TimeSpan From, TimeSpan To, double? HalfPeriod);
}
