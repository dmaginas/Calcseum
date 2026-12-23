---
title: 'Users calculate on a Datamath'
type: feature
ticket: '2'
created: '2026-12-23'
status: built
baseline_revision: 'd78e6f80776236e6039110b3c4c21ed480644186'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-datamath-plugins/datamath-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-10, REQ-11, REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-17, INV-1, INV-2, INV-3, INV-4

**Problem:** The app can switch models but has only one. The Datamath II calculates in its own way, with 8 digits that are cut, constants, percent, and overflow.

**Approach:** Build an engine without a user interface from datamath-behaviour.md, and a plugin "TI-Datamath" around it with 19 plain keys and a display.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no scan of a manual, no photo of an original, no code of an emulator in the repository.
- INV-2: each test case for Datamath behaviour names its source: M with page, T, E, or "own choice".
- INV-3: the engine runs without a user interface and without global state.
- INV-4: the app contains no code for a specific model; it is unchanged by this story.
- The engine works with exact decimal digits, never with binary floating point.
- Expected values come from datamath-behaviour.md. If an example contradicts a rule there, the example of the higher source counts; report it.

**Never:**
- The true look, the power switch, or the computer keyboard (story 3); a subfolder per plugin (story 4).
- A blinking or dark display, or the display timeout; no source gives them to the TI-2500 II.
- A shared base for both engines, or drawing parts shared with the HP-35.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-10 | Entry | `123456789`; `1.2.3`; `007`; `.12345678` | `12345678.`; `1.23`; `7.`; `0.1234567` | further digits ignored |
| REQ-11 | Chain | `12×13÷14+15-16=` | `12.` `156.` `11.142857` `26.142857` `10.142857` | none |
| REQ-11 | Negative factor | `C-125÷5+3×-4=` | `-125.` `-25.` `-0.` `88.` | none |
| REQ-12 | Cut | `20÷3=`; `5.0990195×=` | `6.6666666`; `25.999999` | none |
| REQ-13 | Constant | `4×5=6=7=`; `12÷2=20=44=`; `2+3++=` | `20.` `24.` `28.`; `6.` `10.` `22.`; `2.` `5.` `8.` `11.` | none |
| REQ-14 | Percent | `125-10%=+4%=`; `20×5%=`; `5÷20%=` | `-12.5` `112.5` `4.5` `117.0`; `1.` `21.`; `25.` `1.25` | none |
| REQ-15 | Clearing | `5+4` CE `3=`; `1+2C3=` | `4.` `0.` `8.`; `3.` | none |
| REQ-16 | Overflow | `85000000+25150000×`, 7, CE, `12.5=` | sign and `1.1015000`; unchanged; `1.1015000`; `13.76875` | only C and CE work |
| REQ-16 | Division by zero | `1÷0=`; `-1÷0=` | sign and `0.` | only C and CE work |
| REQ-16 | Negative overflow | `-99999999-1=` | E and `1.0000000` | only C and CE work |
| REQ-17 | Alignment | `1.273-.203=`; `68.25` as a sum, then `85-6.8=` | `1.070`; `78.20` | none |
| REQ-17 | Quirk | `1÷10000=`, `=`, `+1=` | `0.0001`, `0.`, `1.0000` | none |
| INV-2 | Every example | datamath-behaviour.md | one test case each, with its source | none |
| REQ-11 | Plugin | choose TI-Datamath in the menu, click the keys of M p. 7 | the printed displays | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-datamath-plugins/datamath-behaviour.md` -- all rules and examples; the section Our own choices closes the gaps of the sources
- `src/Calcseum.Hp35/Hp35Calculator.cs`, `Hp35Key.cs` -- pattern for the engine: `Press(key)`, `Display` with a fixed width; do not change
- `src/Calcseum.Hp35.Plugin/{Hp35Model,Hp35View}.cs`, `Calcseum.Hp35.Plugin.csproj` -- pattern for the plugin and its references
- `src/Calcseum.Plugins/{ICalculatorModel,CalculatorView}.cs` -- the contract; needs no change
- `src/Calcseum.App/Calcseum.App.csproj` -- takes each `src/*.Plugin` by itself; do not change
- `tests/Calcseum.Hp35.Tests/Keys.cs` -- pattern for key sequences as text
- `tests/Calcseum.Hp35.Plugin.Tests/` -- pattern for window tests
- `scripts/package.ps1` -- takes all plugins; do not change

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Datamath/` -- key names, an exact 8-digit number with its decimal places, the calculator -- the engine
- [x] `tests/Calcseum.Datamath.Tests/` -- every example of datamath-behaviour.md with its source, and the matrix -- proof
- [x] `src/Calcseum.Datamath.Plugin/` -- model "TI-Datamath"; a plain drawing with a simple case, the display, and 19 keys in the rows of the section Keys -- the plugin
- [x] `tests/Calcseum.Datamath.Plugin.Tests/` -- each key once and at its place, clicks reach the engine, fresh start after a switch from the HP-35 and back -- proof
- [x] `Calcseum.slnx`, `README.md` -- the new projects, the second model and its state -- documentation

**Acceptance Criteria:**
- REQ-11: WHEN the user starts the packaged app with `--model TI-Datamath`, the app shall show the Datamath with `0.`.
- INV-4: The folder `src/Calcseum.App` shall have no change in this story.
- REQ-08: All tests of the HP-35 and of the app shall pass unchanged.

## Implementation Notes

- No example of datamath-behaviour.md contradicted a rule there. The document got rules for cases that the build showed to be open: × or ÷ pressed twice, a further = after a total with %, CE after a negative overflow, and the cut of long sums.
- `tests/Calcseum.App.Tests/TemporaryFolder.cs`, `WithHp35()`, now copies only the libraries of the HP-35, because `plugins` also holds the Datamath. No expected value changed.
- Package, run unpacked by the implementer: `--model TI-Datamath` shows `0.`; clicks on the real window gave `-6.6666666` and the sign for the division by zero.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): medium 3, low 3, false 0, maybe-false 0.

| Finding | Verdict | Route and evidence |
|---|---|---|
| × or ÷ pressed twice calculates | medium | patch: `StartOperation` repeats all four operations; E shows `12.` for `4××3=` |
| Two tests lock in this behaviour | medium | patch, same cause |
| A second = after × with % multiplies | medium | patch: `TakePercent` keeps × and the first number as the constant |
| Documented examples without a test | low | patch: rows for `4××3=`, `65+5%==`, `20×5%==` |
| The rule for the cut of long sums does not match the code | low | the text was wrong: M p. 18 (`10.198039÷2` = `5.0990195`) shows that the number itself is cut; text corrected, test added |
| A test helper of the app was changed | low | accepted: needed for two plugins, no expected value changed; recorded in Implementation Notes |

## Design Notes

- A number is a whole count of units and its decimal places (0 to 7), with at most 8 digits, so `1.070` and `1.07` differ. Products and quotients are exact (`BigInteger`) before the cut.
- State: the number before the operation, the pending operation, the open entry, the last number entered, the constant with its operation, and the places in force. An entry `×-` is open with the value −0.
- `Display` has 9 positions, right-justified; the point belongs to the digit before it, as in `C1.1015000`. The overflow sign stands in the first position: `C`, or `E` for a negative number. The view draws C as the manual prints it only in story 3.
- The drawing uses 10 units per millimetre of the original (139 × 76 mm) with a margin. Its start height gives it the same scale as the HP-35 on the screen.
- The view ignores the computer keyboard until story 3.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass, at least the 471 tests of before
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: `plugins` with the libraries of both models

**Manual checks (if no CLI):**
- Unpacked package: `--model TI-Datamath`, switch to the HP-35 and back, manual p. 7 to 18 by click
