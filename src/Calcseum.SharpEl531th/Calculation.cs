namespace Calcseum.SharpEl531th;

/// <summary>The keys that end a calculation.</summary>
internal enum EndingKind
{
    Equals,
    Percent,
    Store,
    MemoryAdd,
    MemorySubtract,

    /// <summary>DRG▶</summary>
    ConvertAngle,

    /// <summary>↔DEG during an entry. It ends the equation like =, and then the result gets its other form.</summary>
    ConvertTime,

    /// <summary>→rθ</summary>
    ToPolar,

    /// <summary>→xy</summary>
    ToRectangular,

    /// <summary>▶BIN, ▶PEN, ▶OCT, ▶HEX, or ▶DEC</summary>
    ConvertBase,

    /// <summary>x', only in a regression mode.</summary>
    EstimateX,

    /// <summary>y'</summary>
    EstimateY,

    /// <summary>DATA, only in the statistics mode.</summary>
    Data,
}

/// <summary>How a calculation ends. It stands behind the equation, but is not a part of it.</summary>
/// <param name="Memory">Only for STO.</param>
/// <param name="Unit">Only for DRG▶: the new angular unit.</param>
/// <param name="Base">Only for a conversion of bases: the new one, or null for decimal numbers.</param>
/// <param name="DataValues">Only for DATA: the most values that it takes.</param>
internal readonly record struct Ending(
    EndingKind Kind, Memory Memory = default, AngularUnit Unit = default, NumberBase? Base = null, int DataValues = 0)
{
    /// <summary>The most values that are separated by a comma.</summary>
    public int MaxValues => Kind switch
    {
        EndingKind.ToPolar or EndingKind.ToRectangular => 2,
        EndingKind.Data => DataValues,
        _ => 1,
    };

    /// <summary>The coordinates that are converted, separated by a comma.</summary>
    public bool TakesPair => Kind is EndingKind.ToPolar or EndingKind.ToRectangular;

    /// <summary>The others convert or store a value, which clears the stored equations.</summary>
    public bool KeepsStoredEquations => Kind is EndingKind.Equals or EndingKind.Percent or EndingKind.ConvertTime;

    /// <summary>With a cleared display, these take 0, the others the last result.</summary>
    public bool TakesZero => Kind is EndingKind.Store or EndingKind.MemoryAdd or EndingKind.MemorySubtract;

    /// <summary>The number of places behind the equation.</summary>
    public int Length => Text.Length;

    public string Text => Kind switch
    {
        EndingKind.Equals or EndingKind.ConvertTime or EndingKind.ToPolar or EndingKind.ToRectangular
            or EndingKind.Data => "=",
        EndingKind.Percent => "%",
        EndingKind.Store => $"⇒{Memory}",
        EndingKind.MemoryAdd => "M+",
        EndingKind.MemorySubtract => "M-",
        EndingKind.ConvertAngle => $"▶{Unit.ToString().ToUpperInvariant()}",
        EndingKind.EstimateX => "x'",
        EndingKind.EstimateY => "y'",
        EndingKind.ConvertBase => $"▶{Base?.Name ?? "DEC"}",
        _ => throw new InvalidOperationException($"Unknown ending {Kind}."),
    };
}

/// <summary>A finished calculation, as the display shows it.</summary>
/// <param name="Value">The value in the lower line, in the form that is shown.</param>
/// <param name="Other">The other one of two coordinates or of two values x'; null after all other calculations.</param>
/// <param name="IsSecondShown">Only with coordinates: the value is θ or y.</param>
/// <param name="Label">
/// The text before the ending if it is not the equation. After a conversion of bases, the equation holds the new number,
/// because the old digits can be invalid in the new base. For the data of the statistics, it is empty.
/// </param>
internal sealed record Calculation(
    Equation Equation, Ending Ending, El531thValue Value, El531thValue? Other = null, bool IsSecondShown = false,
    string? Label = null)
{
    /// <summary>The upper line. After a conversion of coordinates it names the value.</summary>
    public string Text => (Ending.Kind, IsSecondShown) switch
    {
        (EndingKind.ToPolar, false) => "r=",
        (EndingKind.ToPolar, true) => "θ=",
        (EndingKind.ToRectangular, false) => "x=",
        (EndingKind.ToRectangular, true) => "y=",
        _ => (Label ?? Equation.Text) + Ending.Text,
    };

    /// <summary>←,→</summary>
    public Calculation Exchange() => Other is { } other
        ? this with { Value = other, Other = Value, IsSecondShown = !IsSecondShown }
        : this;
}
