namespace Calcseum.Hp48gx;

/// <summary>Bit 11 of OUT, the beeper, went up or down (hp48gx-hardware.md, 4.2).</summary>
/// <param name="Time">The time of the machine at the start of the instruction, on the base of <see cref="Hp48gxEmulator.Time"/>.</param>
/// <param name="IsOn">The new level of the bit.</param>
public readonly record struct Hp48gxBeeperChange(TimeSpan Time, bool IsOn);
