namespace Calcseum.SharpEl531th;

/// <summary>
/// The data of a statistics mode and what follows from them. It knows no keys, equations, or displays. The rules are in
/// el531th-behaviour.md, Statistics and Own choices for story 4.
/// </summary>
public sealed class Statistics(StatisticsMode mode)
{
    public const int MaxItems = 100;

    private readonly List<DataSet> _sets = [];

    /// <summary>The place of the selected item among all items, from 0.</summary>
    private int? _selected;

    public StatisticsMode Mode => mode;

    public int SetCount => _sets.Count;

    public bool HasEarlierItem => _selected > 0;

    public bool HasLaterItem => _selected < ItemCount - 1;

    /// <summary>The item that <see cref="Enter"/> corrects; null if it adds a set.</summary>
    public DataItem? Selected
    {
        get
        {
            if (_selected is not { } place)
            {
                return null;
            }

            var set = place / Kinds.Length;
            var kind = Kinds[place % Kinds.Length];
            return new(kind, set + 1, _sets[set].Get(kind));
        }
    }

    /// <summary>The most values that <see cref="Enter"/> takes.</summary>
    public int MaxValues => Kinds.Length - ((_selected ?? 0) % Kinds.Length);

    /// <summary>The items of a set in their order. A set without a frequency shows the frequency 1.</summary>
    private DataItemKind[] Kinds => mode == StatisticsMode.SingleVariable
        ? [DataItemKind.X, DataItemKind.Frequency]
        : [DataItemKind.X, DataItemKind.Y, DataItemKind.Frequency];

    private int ItemCount => _sets.Count * Kinds.Length;

    /// <summary>True if a mode has this value.</summary>
    public static bool Has(StatisticsMode mode, StatisticsValue value) => value switch
    {
        StatisticsValue.CoefficientC => mode == StatisticsMode.Quadratic,
        StatisticsValue.Correlation => mode is not (StatisticsMode.SingleVariable or StatisticsMode.Quadratic),
        _ => mode != StatisticsMode.SingleVariable || value <= StatisticsValue.SumXSquared,
    };

    public void Clear()
    {
        _sets.Clear();
        _selected = null;
    }

    /// <summary>
    /// Adds a data set, or corrects the selected item and the ones after it in its set. After an error, the data are the
    /// same as before.
    /// </summary>
    /// <param name="values">x, then y except in SD, then the frequency if there is one; or those from the selected item on.</param>
    public DataError? Enter(IReadOnlyList<El531thNumber> values)
    {
        var first = (_selected ?? 0) % Kinds.Length;
        var minValues = _selected is null ? Kinds.Length - 1 : 1; // Only the frequency of a new set can be missing.
        if (values.Count < minValues || values.Count > MaxValues)
        {
            return DataError.WrongCount;
        }

        int? changed = _selected / Kinds.Length;
        var set = changed is { } place ? _sets[place] : default;
        foreach (var (kind, value) in Kinds.Skip(first).Zip(values))
        {
            if (!IsSuitable(kind, value))
            {
                return DataError.Unsuitable;
            }

            set = set.With(kind, value);
        }

        return Store(set, changed);
    }

    /// <summary>Enters the last data set once more.</summary>
    /// <exception cref="InvalidOperationException">There are no data.</exception>
    public DataError? Repeat() => Store(_sets.Count > 0 ? _sets[^1] : throw new InvalidOperationException("There are no data."), null);

    /// <summary>Deletes the whole set of the selected item. The later ones move up, and no item is selected then.</summary>
    /// <exception cref="InvalidOperationException">No item is selected.</exception>
    public void DeleteSelected()
    {
        _sets.RemoveAt((_selected ?? throw new InvalidOperationException("No item is selected.")) / Kinds.Length);
        _selected = null;
    }

    public void EndSelection() => _selected = null;

    /// <summary>Selects the next item, or the first one if none is selected. False if there is none.</summary>
    public bool SelectNext() => Select(_selected + 1 ?? 0);

    /// <summary>Selects the item before, or the last one if none is selected. False if there is none.</summary>
    public bool SelectPrevious() => Select((_selected ?? ItemCount) - 1);

    /// <summary>False without data.</summary>
    public bool SelectFirst() => Select(0);

    /// <summary>A value of the statistics, rounded to 14 digits.</summary>
    /// <exception cref="ArithmeticException">A denominator is 0, or a sum or the value is 10^100 or more.</exception>
    public El531thNumber Calculate(StatisticsValue value) => Has(mode, value)
        ? CreateFormulas().Calculate(value)
        : throw new InvalidOperationException($"{mode} has no {value}.");

    /// <summary>x': the x of a y. In QUAD there can be two.</summary>
    /// <exception cref="ArithmeticException">There is no such x, or a number is 10^100 or more.</exception>
    public (El531thNumber First, El531thNumber? Second) EstimateX(El531thNumber y) => CreateFormulas().EstimateX(y);

    /// <summary>y': the y of an x.</summary>
    /// <exception cref="ArithmeticException">There is no such y, or a number is 10^100 or more.</exception>
    public El531thNumber EstimateY(El531thNumber x) => CreateFormulas().EstimateY(x);

    private StatisticsFormulas CreateFormulas() =>
        new(mode, _sets.Select(set => (set.X, set.Y, set.Frequency ?? DataSet.Once)));

    private bool Select(int place)
    {
        if (place < 0 || place >= ItemCount)
        {
            return false;
        }

        _selected = place;
        return true;
    }

    private bool IsSuitable(DataItemKind kind, El531thNumber value) => (kind, mode) switch
    {
        (DataItemKind.Frequency, _) => NumberBase.FindWhole(value) >= 1,
        (DataItemKind.X, StatisticsMode.Logarithmic or StatisticsMode.Power)
            or (DataItemKind.Y, StatisticsMode.Exponential or StatisticsMode.Power) => !value.IsZero && !value.IsNegative,
        (DataItemKind.X, StatisticsMode.Inverse) => !value.IsZero,
        _ => true,
    };

    /// <param name="place">The set that is replaced; null for a new one.</param>
    private DataError? Store(DataSet set, int? place)
    {
        // A frequency counts as an item only if it was typed.
        var count = _sets.Sum(CountItems) + CountItems(set) - (place is { } replaced ? CountItems(_sets[replaced]) : 0);
        if (count > MaxItems)
        {
            return DataError.TooMany;
        }

        if (place is { } changed)
        {
            _sets[changed] = set;
        }
        else
        {
            _sets.Add(set);
        }

        return null;

        int CountItems(DataSet counted) => Kinds.Length - (counted.Frequency is null ? 1 : 0);
    }

    /// <param name="Y">0 in SD.</param>
    /// <param name="Frequency">Null if none was typed; it is 1 then.</param>
    private readonly record struct DataSet(El531thNumber X, El531thNumber Y, El531thNumber? Frequency)
    {
        public static readonly El531thNumber Once = El531thNumber.Create(1, 0);

        public El531thNumber Get(DataItemKind kind) => kind switch
        {
            DataItemKind.X => X,
            DataItemKind.Y => Y,
            _ => Frequency ?? Once,
        };

        /// <param name="value">A frequency that is almost whole becomes whole.</param>
        public DataSet With(DataItemKind kind, El531thNumber value) => kind switch
        {
            DataItemKind.X => this with { X = value },
            DataItemKind.Y => this with { Y = value },
            _ => this with { Frequency = El531thNumber.Create(NumberBase.Cut(value), 0) },
        };
    }
}
