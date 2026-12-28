---
title: 'Users calculate in other number bases on a Casio CFX-400'
type: feature
ticket: '2'
created: '2026-12-28'
status: built
baseline_revision: 'e4e03cf5140eb251ed117d217f9319afbc8e1a98'
route: 'full'
route_source: 'auto'
risk: 'low'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-06, INV-1, INV-2, INV-3, INV-4

**Problem:** The CFX-400 of story 1 has only its scientific mode; the base-n mode with BIN, OCT, DEC, HEX and the logic operations is missing.

**Approach:** A base-n calculator with integer arithmetic in the engine, and a watch object above both calculator modes that switches between them with C on a cleared display, showing `C2` and `C1`; the plugin shows the base, INV, and the mode name.

## Boundaries & Constraints

**Always:**
- INV-1: no scan, picture, text of a manual, or logo in the repository.
- INV-2: each test case names its source: "manual A p. N", "manual B p. N", or "own choice".
- INV-3: the engine has no user interface, no clock, no sound, and no static state that changes; the 1 s of `C1` and `C2` is kept by the plugin.
- INV-4: `src/Calcseum.App` and `src/Calcseum.Plugins` stay unchanged.
- Decisions 2026-12-28: C with a cleared display switches between the scientific and the base-n mode, `C2` on the way in, `C1` on the way out; base-n starts in DEC; memory and angle unit stay. `C1` and `C2` stay until the next key or for 1 s.
- Decisions 2026-12-28: a DEC result beyond ±99999999 is an error; HEX, OCT, BIN keep 32, 24, 8 bits as two's complement; a conversion that does not fit is an error. × ÷ before + −, these before AND, AND before OR and XOR, equal ones left to right; constants only for + − × ÷, as in the scientific mode. Hex digits `A b C d E F`; home lower left, INV lower right; L, the point, and EXP do nothing.
- The scientific mode keeps its behaviour, except that C on a cleared display now switches the mode.

**Never:**
- The time, the alarm, the stopwatch, the mode order, and the return to the time (story 3); the kept state (story 3); sound and light (story 4); the look true to scale and the computer keyboard (story 5); the web model (story 6).
- Changes to other models, the app, or `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-06 | Examples 1 to 6, manual A p. 12, 13 | the keys of the table in base-n | `32767.` DEC; `3771.` HEX; `18.` HEX; `5d.` HEX; `6.` HEX; `FFFFFFE4.` HEX | none |
| REQ-06 | Switching | C at start; then C again | `C2`, then `0.` DEC (next key or 1 s); `C1`, then `0.` with the unit of before | none |
| REQ-06 | Kept on the way | `5` Min, C, C, C, MR | `5.` with `M` | none |
| REQ-06 | Digits | `2` in BIN; `9` in OCT; INV `A` in DEC | nothing changes | ignored |
| REQ-06 | Operations | DEC `7÷2=`; DEC `2+3×4=`; HEX `6 OR 1 AND 3=` | `3.`; `14.`; `7.` | none |
| REQ-06 | Constant | DEC `12++3=`, then `10=` | `15.` K, then `22.` K | none |
| REQ-06 | NEG | `1` NEG in DEC, BIN, OCT, HEX | `-1.`; `11111111.`; `77777777.`; `FFFFFFFF.` | none |
| REQ-06 | Range | DEC `99999999+1=`; BIN `1111111+1=`; HEX `7FFFFFFF` DEC; DEC `200` BIN | `E` and `0.` | only C works |
| REQ-06 | Division by zero | DEC `1÷0=` | `E` and `0.` | only C works |
| REQ-06 | Indicator, no effect | A; A A; L, point, EXP in INV | lower right; lower left; nothing changes | ignored |
| REQ-06 | Error held | `E`; every key and button; then C | nothing; C shows `0.` with the base of before | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.CasioCfx400/Cfx400Calculator.cs` -- scientific engine; reuse its priority stack (`Push`, `Finish`, `PressOperation` with the constant rules) as the pattern for base-n, without brackets, percent, memory; add `internal bool IsCleared` (true after C or at start, until a key other than L or A)
- `src/Calcseum.CasioCfx400/Cfx400Display.cs` -- record of the display; `Cfx400KeyPosition` (add `Inv`)
- `src/Calcseum.CasioCfx400/KeyFunction.cs` -- mapping key × position → function; the base-n INV labels are in cfx400-behaviour.md, Calculator keys (7 DEC, 8 BIN, 9 OCT, ÷ HEX, 4 E, 5 F, 6 XOR, × AND, 1 B, 2 C, 3 D, − NEG, 0 A, . EXP, = =, + OR)
- `src/Calcseum.CasioCfx400.Plugin/Cfx400View.cs`, `LiquidCrystalDisplay.cs`, `Cfx400Model.cs` -- view on the engine, LCD drawing, model that creates the view
- `src/Calcseum.CasioMg880.Plugin/Mg880View.cs` (TimeProvider, timer, `AdvanceTime`) and `tests/Calcseum.CasioMg880.Plugin.Tests/TestedModel.cs` (`ManualClock`, `PassTime`) -- pattern for a view with an injected clock; copy, do not reference
- `tests/Calcseum.CasioCfx400.Tests/Keys.cs`, `SharedCase.cs`, `Cfx400CalculatorTests.cs`, `tests/cases/cfx-400.json` -- case notation and shared cases; cases 67 `C[0.]` and 82 `AC[0.]` press C on a cleared display and change
- `tests/Calcseum.CasioCfx400.Plugin.Tests/Cfx400WindowTests.cs`, `WindowDriver.cs` -- window tests by click

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioCfx400/` -- `Cfx400Base` (Dec, Bin, Oct, Hex); `Cfx400KeyPosition.Inv`; `Cfx400Display` gets `Cfx400Base? Base = null` and `string ModeName = ""`; `Cfx400BaseNCalculator` (integers in `long`, entry up to 8 digits of the base, range check after each entry conversion and result, priority, constants, NEG, bases, B, C, `E`); `Cfx400Watch` (public `Press`, `Display`, `EndModeName()`, holds both calculators and the mode) -- the engine
- [x] `tests/cases/cfx-400.json`, `Keys.cs` (run on `Cfx400Watch`; signs add the base and `Inv`, no unit and no `M` in base-n; `[C2]` for a mode name), `SharedCase.cs` (groups), `Cfx400CalculatorTests.cs` -- every matrix row and each base at its range limits in new groups, with source; cases 67 and 82 changed to the switch -- proof
- [x] `src/Calcseum.CasioCfx400.Plugin/` -- view on `Cfx400Watch` with an injected `TimeProvider` that ends the mode name after 1 s; the LCD in base-n draws the digits and the base below them, `K`, the indicator with INV lower right, no unit, exponent, or `M`; with a mode name only the name and the indicator -- the plugin
- [x] `tests/Calcseum.CasioCfx400.Plugin.Tests/` -- a tested model with a manual clock; C to base-n and back, `C2` gone after 1 s; the six examples by mouse; every key in home and INV in both modes equals the engine; base and INV drawn -- proof
- [x] `_bmad-output/epic-casio-cfx400/cfx400-behaviour.md` -- the own choices of the build below, under Own choices, Base-n -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change.
- REQ-06: All earlier tests of the CFX-400 shall pass, except cases 67 and 82, which change to the switch.

## Implementation Notes

- Besides cases 67 and 82, the window tests changed as a result of the switch: `EachKeyAndButtonReachesTheEngine` runs on `Cfx400Watch`, in both modes, with the prefix `1 C 1` before each key and the sample without a leading C (C on a fresh window now switches the mode); `WindowDriver.Open()` now opens a `TestedModel` with a manual clock, so that `C1` and `C2` stay until a test ends them.
- C C from the start goes to base-n and back, and a third C to base-n again; the Design Notes sentence "C C C from the start goes to base-n and back" is imprecise.
- A key that does nothing leaves the display cleared in both modes: in the scientific mode `)` without an open bracket and % outside a × b or a ÷ b (case `A=C[C2]`).

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 1, low 4, false 1, maybe-false 0.

| # | Lens | Finding | Verdict | Route | Evidence |
|---|------|---------|---------|-------|----------|
| 1 | quick | sources "manual A p. 3", "p. 11", "p. 17" on base-n cases that are own choices | medium | patch | p. 3 goes from base-n on to the alarm; digits of no base and the 8-digit entry are own choices in cfx400-behaviour.md. Eight sources changed to "own choice" (INV-2). |
| 2 | quick | a key that does nothing ends the cleared state in the scientific mode, not in base-n | low | patch | `Cfx400Calculator.Press` set `IsCleared = false` before `DoesNothing`. Moved after it; case `A=C[C2]`; document says both modes. |
| 3 | quick | window tests changed beyond cases 67 and 82, not recorded | low | patch | Fallout of the switch; recorded in Implementation Notes. |
| 4 | quick | Design Notes say C C C goes to base-n and back | low | patch | Code and document are right (C C there and back); recorded in Implementation Notes. |
| 5 | quick | engine arithmetic, priority, constants, NEG, ranges | false | reject | The reviewer traced every matrix row and new case and found them agreeing; no defect claimed. |

## Design Notes

Own choices of the build (the ticket does not settle them):
- A key during `C1` or `C2` ends the name and then acts as usual; so C C C from the start goes to base-n and back.
- The display is cleared after C, at start, and on entering a mode, until a key other than L or A.
- `M` is not shown in base-n; AND, OR, XOR also work in DEC, on the two's complement; division cuts toward zero (`−7÷2` is `-3.`); leading zeros of an entry do not count; NEG is the negative of the number shown.
- A base key converts the number shown (an entry or an operand) and ends the entry; the next digit starts a new number in the new base.

Case notation, golden examples: `C[C2]A÷7A5A5A5A7[32767.:DEC]`, `C[C2]A÷1A2A−[FFFFFFE4.:HEX]`, `C[C2]A[0.:DEC Inv]`, `CC[C1]=[0.]`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.CasioCfx400.Tests` and `dotnet test tests/Calcseum.CasioCfx400.Plugin.Tests` -- expected: all pass; no other tests, as only this model changes

**Manual checks (if no CLI):**
- In the app, C on a cleared display opens the base-n mode, and the six examples by mouse show their printed results.
