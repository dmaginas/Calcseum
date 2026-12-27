namespace Calcseum.Hp48gx;

/// <summary>The six signs above the picture.</summary>
[Flags]
public enum Hp48gxAnnunciators
{
    None = 0,
    LeftShift = 1,
    RightShift = 2,
    Alpha = 4,
    Alert = 8,
    Busy = 16,
    Transmitting = 32,
}
