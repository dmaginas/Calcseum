---
title: 'Users calculate with angles on a TI-30X Plus'
type: feature
ticket: '9'
created: '2026-12-30'
status: built
baseline_revision: 'a0f187ea1e4639f1b1f447a65cb42f997eed777a'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-with-angles-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-03, REQ-08, REQ-09, REQ-10, INV-1, INV-2, INV-3

**Problem:** The angle unit can be set but has no effect, and the keys sin, cos, tan, and math do nothing.

**Approach:** Functions, unit signs, and the comma become symbols of the entry. The evaluator gets the angle unit and a new class for the mathematics of angles, exact where the behaviour document asks for it. The key math gets a menu with four tabs, of which DMS and R◂▸P work.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 9 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, and no static mutable field.
- No `double` in the mathematics: whole numbers with far more than 13 digits, as in `Powers`.
- The cases of the stories 1, 2, and 10 to 12 stay unchanged, except that math, sin, cos, and tan leave the case "keys of later stories do nothing".

**Never:**
- Logarithms (story 13), the functions of MATH and NUM (story 14), complex numbers (story 5), the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-08, 09 | Examples of story 9 | every row | the listed entry, result, line, and status | none |
| REQ-09 | Exact values | sin(60), tan(30), 5*cos(π/4) in RAD | √3 over 2, √3 over 3, 5√2 over 2 | none |
| REQ-09 | Unit signs | 2πʳ in DEG, 30° in RAD, 1°30′ | 360, π over 6, 1.5 | none |
| REQ-09 | Extreme angles | sin(1E20) and cos(π×0.5) in RAD | -0.645251285, 0 | none |
| REQ-10 | Outside the domain | tan(90), sin⁻¹(2), tanh⁻¹(1) | none | Domain |
| REQ-10 | Wrong arguments | sin(30,2) ; sin() | none | Argument ; Syntax |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Ti30xPlus/Items.cs` -- `Symbol`: `IsOpen` knows `(` and `√(`; new symbols and their groups
- `src/Calcseum.Ti30xPlus/Evaluator.cs` -- `Evaluate` (conversions at the end, `hasDivision`), `FindStore`, `Postfix`, `Primary`, `InParentheses`; it does not get the angle unit yet
- `src/Calcseum.Ti30xPlus/Powers.cs` -- `Exp`, `Ln`, `Atanh`, `IntegerRoot`, 45 places; private, to be shared
- `src/Calcseum.Ti30xPlus/Forms.cs` -- `Surd`, `PiMultiple` with π to 50 places
- `src/Calcseum.Ti30xPlus/Ti30xResult.cs` -- `Choose`, `Toggle`, `In`: the DMS form is a further kind of result
- `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs` -- `Press`, `PressAtHome`, `PressSecondAtHome`, `Tap` (cycles of single characters), `PressInRecallMenu` (the pattern for scrolling), `Evaluate`
- `src/Calcseum.Ti30xPlus/Screens.cs` -- `RecallMenu`, `Error`, `OneLine`
- `src/Calcseum.Ti30xPlus/Entry.cs` -- `CountOperand`; `src/Calcseum.Ti30xPlus/ClassicForm.cs` -- `CanStandFree`, `CanPowerStandFree`
- `src/Calcseum.Ti30xPlus/Layout.cs` -- `Row` and `Item`: parentheses have a fixed height, a symbol is as wide as its text
- `src/Calcseum.Ti30xPlus/DotFont.cs` -- missing: `°`, `′`, `″`, `ʳ`, `ᵍ`, and ◂▸ and ⁻¹ in one place
- `src/Calcseum.Ti30xPlus/Ti30xError.cs` -- `Argument` is missing
- `tests/cases/ti-30x-plus.json` -- line 76: the keys that do nothing

## Tasks & Acceptance

**Execution:**
- [x] `Items.cs`, `Ti30xCalculator.cs`, `Evaluator.cs`, `Trigonometry.cs` (new) -- tracer bullet: sin 30 ) enter gives 1 over 2 in DEG, and `sin(π/6)` does in RAD -- REQ-08, REQ-09
- [x] `Trigonometry.cs`, `Powers.cs` -- all twelve functions, the four of R◂▸P, exact values, domains, and extreme angles -- REQ-09, REQ-10
- [x] `Items.cs`, `Evaluator.cs`, `Ti30xResult.cs`, `Ti30xError.cs` -- unit signs, one angle of °, ′, and ″, the comma and the number of arguments, ▸DMS and its toggle -- REQ-09, REQ-10
- [x] `MathMenu.cs` (new), `Ti30xCalculator.cs`, `Screens.cs` -- the menu with its four tabs; multi-taps with symbols of several characters -- REQ-08
- [x] `Entry.cs`, `ClassicForm.cs` -- what templates take; functions, units, and the comma in one line -- REQ-09
- [x] `Layout.cs`, `DotFont.cs` -- growing parentheses, raised r and g, new characters -- REQ-03
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of `Trigonometry` against digits calculated outside of the engine; layout tests of the parentheses; a click test with sin and math -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices; state of the model -- documentation

**Acceptance Criteria:**
- REQ-09: WHEN the user types sin 30 ) enter, the TI-30X Plus shall show 1 over 2 in DEG and `-0.988031624` in RAD.
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except the one change named under Always.

## Implementation Notes

- Part A gives `Trigonometry.cs` with the enum `AngleFunction` in place of the string of the Design Notes; `Symbol` maps each function to it with the number of its arguments.
- `ListChoice` holds the chosen and the first visible item of a long menu; RECALL VAR and math share it and `Screens.Items`.
- `Evaluator.NextPartOfAngle` and `Entry.CountOperand` share `Entry.ContinuesAngle`, so that a template takes exactly what the evaluator reads as one angle.
- An angle of ▸DMS counts as an exact form in `Ti30xResult`: the modes leave it alone, and ◂▸≈ makes it decimal.
- The random entries of `ClassicTests` also hold functions, unit signs, and commas, in all three angle units.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| 200 functions inside each other end the process with a stack overflow | high | patch | A limit of 50, with Expression is too long. The weakness was there before for 298 parentheses. |
| A unit sign loses digits near quarter turns, tan(89.99999999999°) in RAD gives Domain | medium | patch | A function takes the angle before the conversion. |
| ▸DMS from 1E10 seconds on makes an exact `ans` decimal | low | patch | `ans` is kept; shared case. |
| 1E99▸DMS in RAD gives Overflow | low | patch | The result stays decimal; shared case. |
| A mixed number gets parentheses if enter closes its function | low | patch | Shared case. |

## Design Notes

- **Two parts at the same time:** after the tracer bullet, `Trigonometry` (mathematics and its unit tests) and the rest (menu, symbols, evaluator, drawing) touch different files. What connects them: `Value Evaluate(string function, IReadOnlyList<Value> arguments, AngleUnit unit)`, `Value Convert(Value angle, AngleUnit from, AngleUnit to)`, both throwing `Ti30xException`. The number of arguments is the matter of the evaluator.
- **Functions are open parentheses:** `IsOpen` becomes true for them, so `FindStore`, `CountOperand`, and `Balanced` work without a change.
- **Exact angles:** an angle becomes a rational number of turns, from degrees, from grads, or from the factor of a `PiMultiple`. Reduced to one turn, a multiple of 1/12 or 1/8 has its value in a small table of `Surd`; the inverse functions read the same table backwards.
- **Decimal angles:** reduced exactly by turns before the series: a rational in DEG and GRAD, and in RAD with π to at least 160 places, because an angle goes up to 1E100. Below 1E-10 radians, sin, tan, sinh, tanh, and their inverses are the argument itself to 13 digits; so the fixed places of the series lose nothing.
- **▸DMS:** the result keeps its value in the set unit and shows a row of digits and unit signs, so that a paste gives the same angle again. `In` leaves this row alone.
- **Text form for tests:** `sin(30°)`, `2πʳ`, `sinh⁻¹(5)+2`, `P▸Rx(5,30)`, `1°30′0″`; the menu shows its open tab in brackets: `<MATH NUM [DMS] R◂▸P; 1:°; 2:′; 3↓″>`.
- Golden: `"mode ▶ enter clear sin 30 math ▶ ▶ <MATH NUM [DMS] R◂▸P; 1:°; 2:′; 3↓″> 1 ) enter [sin(30°)|{1/2}]"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 9 by mouse
- `git status` and the diff: no picture or page of the guidebook
