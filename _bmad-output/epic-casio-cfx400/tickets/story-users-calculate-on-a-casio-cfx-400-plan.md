---
title: 'Users calculate on a Casio CFX-400'
type: feature
ticket: '1'
created: '2026-12-28'
status: built
baseline_revision: 'f76cf7a7d468312a34cf00ad736b946db7684673'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, INV-1, INV-2, INV-3, INV-4

**Problem:** Calcseum has no CFX-400. Its scientific calculator, the first part of the watch, is missing.

**Approach:** A new engine `Calcseum.CasioCfx400` with the scientific calculator of the section Calculator of cfx400-behaviour.md, and a plugin `casio-cfx-400` that draws it plainly and passes the mouse to it.

## Boundaries & Constraints

**Always:**
- INV-1: no scan, picture, text of a manual, or logo in the repository.
- INV-2: each test case names its source: "manual A p. N", "manual B p. N", or "own choice".
- INV-3: the engine has no user interface, no clock, no sound, and no static state that changes.
- INV-4: `src/Calcseum.App` and `src/Calcseum.Plugins` stay unchanged.
- Exact decimal digits, never binary floating point for results: 12 significant digits inside, 8 shown and cut (decided 2026-12-28).
- Decision 2026-12-28: each result is rounded to 12 digits (ties away from zero); only the display cuts to 8. `2÷3×3=` shows `2.`.
- Decision 2026-12-28: with + − ÷, the number before the doubled key is the constant and the second operand, as on the MG-880: `12++3=` `15.`, `10=` `22.`; `20−−5=` `-15.`, `30=` `10.`; `4÷÷8=` `2.`.
- Decision 2026-12-28, own choices: xʸ and x^(1/y) come before × ÷, equal operations from left to right; = closes the open brackets, `)` without an open one does nothing; a digit after a result starts a new number, an operation key after another replaces it, the same key twice gives the constant; a third exponent digit pushes out the first; °′″ → takes the number shown as degrees, a second press as minutes, a third as seconds, and shows the decimal value each time (`12 °′″ 30 °′″ 45 °′″` shows `12.5125`); °′″ ← from 10 000° on shows the decimal number unchanged.
- Expected values come from cfx400-behaviour.md or are recomputed with 12 digits; never invented. If an example contradicts a rule, the example counts; report it.

**Never:**
- The base-n mode (story 2); the time, `C1`, the modes, the return to the time, the kept state (story 3); sound and light (story 4); the look true to scale, the computer keyboard, README, and the package script (story 5); the web model (story 6).
- Code shared with another model, and changes to other models, except the lists of model names in their tests.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01 | Start | open the model | `0.`, `DEG`, indicator at home | none |
| REQ-02 | Examples 1 to 8 | the keys of the table, manual A p. 9, p. 10 (8 after manual B) | `5.`; `-53.`; `27.6` K; `-108.` K; `59.` M, `15.`, `74.`; `27°17′17`; `0.4342944`; `5.2871969` | none |
| REQ-02 | Percent (examples 9, 10) | `2500×15` A %, then `+`; `3500×25` A %, then `−` | `375.` then `2875.`; `875.` then `2625.` | none |
| REQ-02 | Constants | `12++3=`, `10=`; `20−−5=`, `30=`; `4÷÷8=`; then `×` or C | `15.` K, `22.`; `-15.`, `10.`; `2.`; K out | none |
| REQ-02 | Memory | `5` Min, C, MR; `0` Min | `5.` with M; M out | none |
| REQ-02 | Angle units | `30` sin in DEG and GRA, `3` and `30` sin in RAD | `0.5`, `0.4539904`; `0.14112`, `E` (beyond 8π, decided 2026-12-28); unit shown | none |
| REQ-02 | Clearing | `2×2.7`B`2.5=`; C with `0.` shown | `5.`; `0.`, memory and unit unchanged | none |
| REQ-03 | Indicator | L, A, L L, A A, L A, A L; a function key after L or A | F1, F2, home, home, F2, F1; home | none |
| REQ-04 | Display | `123456789`; `1÷3=`; `2÷3=` | `12345678.`; `0.3333333`; `0.6666666` | further digits ignored |
| REQ-04 | Exponent | `99999999+1=`; `1÷1000=` | `1.` with `08`; `1.` with `-03` | none |
| REQ-05 | Range errors | `70` x!; `2` sin⁻¹; `0` log; `1÷0=`; `10 EXP 99×10=` | `E` and `0.` | only C works |
| REQ-05 | Brackets | 5 `(` at once; 13 pairs in one calculation | `E` and `0.` at the 5th and at the 13th `(` | only C works |
| REQ-05 | Error held | `E` shown; every key, B, L, A; then C | nothing changes; C shows `0.`, memory kept | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-casio-cfx400/cfx400-behaviour.md` -- sections Buttons and keys (labels of all 16 keys), Calculator (rules, ranges, examples), Own choices, Calculator
- `src/Calcseum.CasioMg880/` (`Mg880Number.cs`, `Mg880Calculator.cs`, `Mg880Key.cs`) -- pattern for an engine with exact cut digits, K and M, and `E`; do not reference
- `src/Calcseum.SharpEl531th/El531thFunctions.cs` -- pattern for exact BigInteger fixed-point sin, ln, exp, roots; copy the method, not the code (other digits, rounding, and ranges)
- `src/Calcseum.CasioMg880.Plugin/` (`Mg880Model.cs`, `Mg880View.cs`, `CalculatorKey.cs`, `LiquidCrystalDisplay.cs`, `KeyPlace.cs`) -- pattern for model, view, keys, display; `Calcseum.CasioMg880.Plugin.csproj` -- `PluginFolder`, Avalonia and Plugins with `ExcludeAssets="runtime"`
- `src/Calcseum.App/Calcseum.App.csproj` -- takes every `src/*.Plugin/*.Plugin.csproj` by itself; no change
- `tests/Calcseum.CasioMg880.Tests/` (`Keys.cs`, `SharedCase.cs`) and `tests/cases/mg-880.json` -- pattern for key sequences as text with expected displays, read from a shared file
- `tests/Calcseum.CasioMg880.Plugin.Tests/` (`WindowDriver.cs`, `TestedModel.cs`, csproj with `TestAppBuilder.cs` of the HP-35) -- pattern for window tests by click
- `tests/Calcseum.App.Tests/StartTests.cs:33` (`BuildPutsEachPluginIntoItsOwnFolder`) and `tests/Calcseum.Datamath.Plugin.Tests/DatamathWindowTests.cs:144` -- lists of plugin files and model names; add the CFX-400
- `Calcseum.slnx` -- add the four projects

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioCfx400/` -- `Cfx400Key` (16 keys, B, C, L, A), number with 12 digits and exponent ±99, functions, calculator with priority, brackets, constants, percent, memory, angle unit, F1/F2, and a display state -- the engine
- [x] `tests/cases/cfx-400.json`, `tests/Calcseum.CasioCfx400.Tests/` -- each row of the matrix and each function of the table at a value and at its range limits, with its source -- proof
- [x] `src/Calcseum.CasioCfx400.Plugin/` -- `Cfx400Model` (`Casio CFX-400`), view, a plain drawing with display (M, K, unit, key indicator, exponent, `E`, small marks) and 4 buttons and 16 keys with all four labels -- the plugin
- [x] `tests/Calcseum.CasioCfx400.Plugin.Tests/` -- start, one example of each kind by click, each key and button reaches the engine, indicator and signs drawn -- proof
- [x] `Calcseum.slnx`, `tests/Calcseum.App.Tests/StartTests.cs`, `tests/Calcseum.Datamath.Plugin.Tests/DatamathWindowTests.cs` -- the new projects and names -- integration
- [x] `cfx400-behaviour.md` -- the decisions of 2026-12-28 in this plan, and own choices that the build shows to be missing -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change.
- REQ-01: WHEN the app lists its models, it shall offer `Casio CFX-400`, which opens with `0.` and `DEG`.
- REQ-02: All earlier tests shall pass; only the two lists in the Code Map change.

## Implementation Notes

- Deviation from the matrix (REQ-02, angle units): `30` sin in RAD shows `E`, because 30 > 8π, the RAD range of manual A p. 17. The manual was followed; the shared cases test `3` sin in RAD (`0.14112`) and `30` sin in RAD (`E`). The user decided on 2026-12-28 that the manual counts.
- Case notation: the signs after the colon also name the unit if it is not DEG and the key position if it is not home, separated by spaces: `[5.:M RAD]`, `[0.:F1]`.
- The plain drawing uses the font of the system for its labels and digits; the look true to the watch (story 5) replaces it. The computer keyboard does nothing yet.

## Plan Change Log

## Review Triage Log

| # | Lens | Finding | Verdict | Route | Evidence |
|---|------|---------|---------|-------|----------|
| 1 | quick | `30` sin in RAD shows `E`, the matrix expects `-0.9880316` | medium | intent_gap (user) | `SplitAngle` applies |x| ≤ 8π of manual A p. 17; the matrix row contradicts the manual. The user said to go on after being asked; The user decided on 2026-12-28 that the manual counts; the matrix row is changed. |
| 2 | quick | bracket count not reset after Min/M+/M− with nothing waiting, nor after = with a constant | medium | patch | `FinishForMemory` else branch and the constant branch of `Finish` return without `_bracketCount = 0`. |
| 3 | quick | DEG, RAD, GRA and B keep the parts of °′″ →, the doc says any other key resets them | low | patch | The unit case returns before the reset, and `ClearEntry` keeps the parts; document the exception. |
| 4 | quick | own choices of the build appended to bullets marked "decided 2026-12-28" | medium | patch | Misattributes approval; the doc defines "decided" as approved by the user. Split into own-choice bullets. |
| 5 | quick | number and accuracy tests in code name no source in the INV-2 form | low | patch | Only comments missing; the rule is manual A p. 17 and own choice. |

## Design Notes

- One `Press(Cfx400Key)` and a `Display` with: the digits text, the exponent (`""`, `"08"`, `"-03"`), `IsError`, `M`, `K`, the unit, and the key position (home, F1, F2). An error shows `E` and `0.`.
- The engine maps a key and the position to a function: `L` then `Digit9` is √. The plugin knows only keys and buttons.
- Functions run with guard digits (at least 20), then are rounded to 12 digits; the display cuts to 8.
- `°′″ ←` changes only the display: `27°17′17` is the text with two marks; the value stays decimal for the next key.
- Case notation, golden example: `.8A1−.9A2=A0[27°17′17]`, `99999999+1=[1.|08]`, `12××2.3=[27.6:K]`, `70A8[E]`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.CasioCfx400.Tests` and `dotnet test tests/Calcseum.CasioCfx400.Plugin.Tests` -- expected: all pass
- `dotnet test Calcseum.slnx` -- expected: all pass; needed because `tests/Calcseum.App.Tests` and the Datamath tests change, and a new plugin needs the tests of the app

**Manual checks (if no CLI):**
- In the app, the examples 1 to 8 by mouse show their printed results.
