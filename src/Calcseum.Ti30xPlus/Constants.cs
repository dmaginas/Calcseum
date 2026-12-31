using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A physical constant of 2nd [constants].</summary>
/// <param name="Sign">What stands in the menu and in the entry.</param>
/// <param name="Value">A decimal number with all the digits of the guidebook (own choice Value of a constant).</param>
internal sealed record Constant(string Sign, string Name, string Unit, Value Value);

/// <summary>The 20 constants with their menu (section Constants of ti30x-behaviour.md).</summary>
internal static class Constants
{
    /// <summary>In the order of the menu.</summary>
    public static readonly ImmutableArray<Constant> All =
    [
        Create("c", "Speed Light", "m/s", "299792458"),
        Create("g", "GravityAccel", "m/s²", "9.80665"),
        Create("h", "Planck Const", "J s", "6.626070040E-34"),
        Create("NA", "Avogadro Num", "1/mol", "6.022140857E23"),
        Create("R", "Gas Constant", "J/(mol K)", "8.3144598"),
        Create("me", "ElectronMass", "kg", "9.10938356E-31"),
        Create("mp", "Proton Mass", "kg", "1.672621898E-27"),
        Create("mn", "Neutron Mass", "kg", "1.674927471E-27"),
        Create("mµ", "Muon Mass", "kg", "1.883531594E-28"),
        Create("G", "Gravitation", "m³/(kg s²)", "6.67408E-11"),
        Create("F", "Faraday", "C/mol", "96485.33289"),
        Create("a0", "Bohr Radius", "m", "5.2917721067E-11"),
        Create("re", "Electron Rad", "m", "2.8179403227E-15"),
        Create("k", "Boltzmann", "J/K", "1.38064852E-23"),
        Create("e", "Elem Charge", "C", "1.6021766208E-19"),
        Create("u", "Atomic Mass", "kg", "1.66053904E-27"),
        Create("atm", "Atmosphere", "Pa", "101325"),
        Create("ε0", "Permittivity", "F/m", "8.85418781762E-12"),
        Create("µ0", "Permeability", "N/A²", "1.256637061436E-6"),
        Create("Cc", "Coulomb", "m/F", "8.987551787368E9"),
    ];

    /// <summary>The tabs of the menu: the same constants with their names and with their units (p. 55).</summary>
    public static readonly ImmutableArray<MenuTab> Tabs =
    [
        new("NAMES", [.. All.Select(constant => constant.Name)]),
        new("UNITS", [.. All.Select(constant => constant.Unit)]),
    ];

    /// <summary>The signs, which the menu shows before the labels of both tabs.</summary>
    public static readonly ImmutableArray<string> Signs = [.. All.Select(constant => constant.Sign)];

    private static readonly FrozenDictionary<string, Constant> BySign = All.ToFrozenDictionary(constant => constant.Sign);

    public static Constant Of(string sign) => BySign[sign];

    private static Constant Create(string sign, string name, string unit, string value) =>
        new(sign, name, unit, Value.Decimal(Rational.Parse(value)));
}
