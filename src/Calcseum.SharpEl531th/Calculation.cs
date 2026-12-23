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
}

/// <summary>How a calculation ends. It stands behind the equation, but is not a part of it.</summary>
/// <param name="Memory">Only for STO.</param>
/// <param name="Unit">Only for DRG▶: the new angular unit.</param>
/// <param name="Base">Only for a conversion of bases: the new one, or null for decimal numbers.</param>
internal readonly record struct Ending(
    EndingKind Kind, Memory Memory = default, AngularUnit Unit = default, NumberBase? Base = null)
{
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
        EndingKind.Equals or EndingKind.ConvertTime or EndingKind.ToPolar or EndingKind.ToRectangular => "=",
        EndingKind.Percent => "%",
        EndingKind.Store => $"⇒{Memory}",
        EndingKind.MemoryAdd => "M+",
        EndingKind.MemorySubtract => "M-",
        EndingKind.ConvertAngle => $"▶{Unit.ToString().ToUpperInvariant()}",
        EndingKind.ConvertBase => $"▶{Base?.Name ?? "DEC"}",
        _ => throw new InvalidOperationException($"Unknown ending {Kind}."),
    };
}

/// <summary>A finished calculation, as the display shows it.</summary>
/// <param name="Value">The value in the lower line, in the form that is shown.</param>
/// <param name="Other">The other one of two coordinates; null after all other calculations.</param>
/// <param name="IsSecondShown">Only with coordinates: the value is θ or y.</param>
/// <param name="Converted">
/// Only after a conversion of bases: the text before ▶. The equation holds the new number then, because the old digits
/// can be invalid in the new base.
/// </param>
internal sealed record Calculation(
    Equation Equation, Ending Ending, El531thValue Value, El531thValue? Other = null, bool IsSecondShown = false,
    string? Converted = null)
{
    /// <summary>The upper line. After a conversion of coordinates it names the value.</summary>
    public string Text => (Ending.Kind, IsSecondShown) switch
    {
        (EndingKind.ToPolar, false) => "r=",
        (EndingKind.ToPolar, true) => "θ=",
        (EndingKind.ToRectangular, false) => "x=",
        (EndingKind.ToRectangular, true) => "y=",
        _ => (Converted ?? Equation.Text) + Ending.Text,
    };

    /// <summary>←,→</summary>
    public Calculation Exchange() => Other is { } other
        ? this with { Value = other, Other = Value, IsSecondShown = !IsSecondShown }
        : this;
}
