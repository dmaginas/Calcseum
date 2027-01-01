using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The random numbers of the calculator (section Random numbers of ti30x-behaviour.md): each one is 40014 times the one
/// before it modulo 2147483563, the first generator of L'Ecuyer (1988). After the start 5 it gives the two numbers that
/// p. 43 prints. It has no random source of its own (INV-3): whoever creates it gives the start.
/// </summary>
internal sealed class RandomSequence
{
    /// <summary>Every number is above 0 and below this one.</summary>
    public const long Modulus = 2_147_483_563;

    /// <summary>The start in place of 0, from which only 0 would follow (own choice).</summary>
    public const long DefaultStart = 12_345;

    private const long Multiplier = 40_014;

    /// <summary>The last number, or the start; a sequence that starts here goes on in the same way.</summary>
    public long State { get; private set; }

    /// <param name="start">A whole number of 0 or more.</param>
    public RandomSequence(BigInteger start) => Restart(start);

    /// <summary>Starts again at a whole number of 0 or more, which counts modulo <see cref="Modulus"/> (p. 42, own choice).</summary>
    public void Restart(BigInteger start)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        var state = (long)(start % Modulus);
        State = state == 0 ? DefaultStart : state;
    }

    /// <summary>The next number, from 1 to <see cref="Modulus"/> − 1.</summary>
    public long Next() => State = Multiplier * State % Modulus;
}
