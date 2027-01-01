namespace Calcseum.Ti30xPlus;

/// <summary>
/// Puts the text of the stored operation behind an entry or behind the last result (section Stored operation). It knows no
/// keys and no screen, and it evaluates nothing.
/// </summary>
internal static class StoredOperation
{
    /// <summary>
    /// How firmly a result holds together, in the order of the levels of <see cref="Evaluator"/>. An operation needs one of
    /// these levels before it.
    /// </summary>
    private enum Binding
    {
        /// <summary><c>1+√{2}</c>.</summary>
        Sum,

        /// <summary><c>2√{2}</c>, <c>5π</c>, <c>5i</c>, <c>5∠{π/2}</c>, or prime factors.</summary>
        Product,

        /// <summary>A mixed number of Classic, <c>4␣1⁄2</c>, which takes no further <c>⁄</c>.</summary>
        MixedNumber,

        /// <summary>A fraction of Classic, <c>1⁄2</c>.</summary>
        Fraction,

        /// <summary><c>⁻5</c>.</summary>
        Negative,

        /// <summary>A power of Classic, <c>2^3</c>.</summary>
        Power,

        /// <summary>A number, one template, or an angle of ▸DMS.</summary>
        Single,
    }

    /// <summary>A copy of the entry with the operation behind its end.</summary>
    public static Row Append(Row entry, Row operation) => new([.. entry.Clone().Items, .. operation.Clone().Items]);

    /// <summary>
    /// The last result as it stands before the operation: in parentheses only if the operation would otherwise change its
    /// value, as in <c>(⁻5)²</c>, <c>(1+√{2})*2</c>, and <c>(11)2</c> (own choice).
    /// </summary>
    public static Row Enclose(Row result, Item first)
    {
        var joins = first is Symbol { IsNumberPart: true } && result[^1] is Symbol { IsNumberPart: true };
        var binding = BindingOf(result);
        return joins || (binding < BindingBefore(first) && !CanWorkInside(binding, first))
            ? new Row([new Symbol(Symbol.Open), .. result.Clone().Items, new Symbol(Symbol.Close)])
            : result.Clone();
    }

    /// <summary>
    /// % and a unit sign give the same behind the last factor or behind a negative sign, <c>⁄</c> behind the last factor,
    /// and <c>⁻¹</c> and <c>␣</c> behind a negative sign.
    /// </summary>
    private static bool CanWorkInside(Binding binding, Item first) => (binding, first) switch
    {
        (Binding.Product or Binding.Negative, Symbol { Text: Symbol.Percent } or Symbol { IsUnit: true }) => true,
        (Binding.Product, Symbol { Text: Symbol.FractionSlash }) => true,
        (Binding.Negative, Symbol { Text: Symbol.Reciprocal or Symbol.MixedSpace }) => true,
        _ => false,
    };

    private static Binding BindingOf(Row result)
    {
        var binding = result[0] is Symbol { Text: Symbol.Negative } ? Binding.Negative : Binding.Single;
        var depth = 0;
        for (var i = 0; i < result.Count; i++)
        {
            if (depth == 0)
            {
                var found = result[i] switch
                {
                    Symbol { Text: Symbol.Add or Symbol.Subtract } => Binding.Sum,
                    Symbol { Text: Symbol.Multiply } => Binding.Product,

                    // A root, π, or i behind its factor, and r∠θ (own choice of story 5).
                    RootTemplate or Symbol { Text: Symbol.SquareRoot or Symbol.Pi } when i > 0 && result[i - 1] is Symbol { IsNumberPart: true } => Binding.Product,
                    Symbol { Text: Symbol.Imaginary } when i > 0 && result[i - 1] is not Symbol { Text: Symbol.Negative } => Binding.Product,
                    Symbol { Text: Symbol.Angle } => Binding.Product,
                    Symbol { Text: Symbol.MixedSpace } => Binding.MixedNumber,
                    Symbol { Text: Symbol.FractionSlash } => Binding.Fraction,
                    Symbol { Text: Symbol.Power } => Binding.Power,
                    _ => Binding.Single,
                };
                binding = found < binding ? found : binding;
            }

            depth += result[i] is Symbol { IsOpen: true } ? 1 : result[i] is Symbol { Text: Symbol.Close } ? -1 : 0;
        }

        return binding;
    }

    /// <summary>The weakest binding that keeps its value before this item.</summary>
    private static Binding BindingBefore(Item first) => first switch
    {
        Symbol { Text: Symbol.Add or Symbol.Subtract or Symbol.Store or Symbol.Close or Symbol.Comma }
            or Symbol { IsConversion: true } or Symbol { IsLogic: true } => Binding.Sum,
        Symbol { IsChoice: true } => Binding.MixedNumber,
        Symbol { Text: Symbol.FractionSlash } => Binding.Fraction,
        Symbol { Text: Symbol.Power or Symbol.Root or Symbol.MixedSpace } => Binding.Power,
        PowerTemplate or Symbol { IsUnit: true }
            or Symbol { Text: Symbol.Square or Symbol.Percent or Symbol.Reciprocal or Symbol.Factorial } => Binding.Single,

        // × and ÷, or an operand, which is multiplied.
        _ => Binding.Product,
    };
}
