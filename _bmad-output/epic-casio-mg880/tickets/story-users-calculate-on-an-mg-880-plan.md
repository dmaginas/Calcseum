---
title: 'Users calculate on an MG-880'
type: feature
ticket: '2'
created: '2026-12-23'
status: built
baseline_revision: 'c0e4491b479ee358bafe7e15a49818aa2fccea52'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-mg880/mg880-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-02, REQ-03, REQ-04, INV-1, INV-2, INV-3, INV-4

**Problem:** The MG-880 plays its game but does not calculate. Its number keys, operations, percent, and memory do nothing.

**Approach:** Add a calculator to the engine, built from the section Calculator of mg880-behaviour.md, and join it with the game. The display gets the signs K and M.

## Boundaries & Constraints

**Always:**
- INV-1: no picture or text of a manual in the repository.
- INV-2: each test case names its source: SL-880, H-1 or CQ-1 with page, or "own choice".
- INV-3: the engine runs without a user interface, a clock, and static state.
- INV-4: the app is unchanged.
- Exact decimal digits, never binary floating point. A percent calculation is cut once, at its end.
- Expected values come from mg880-behaviour.md. If an example contradicts a rule there, the example counts; report it.

**Never:**
- Sound, melody, the true look, the switch, and further computer keys (stories 3 and 4).
- A change of the rules of the game, the high score, the other models, or the plugin interface; code shared with the Datamath.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-02 | Manual examples | each row of the table in the section Calculator | the listed displays | none |
| REQ-02 | Constant | `23++`, `12=`, `=`; then another operation key, C, or AC | K from the second + on, `35.`, `58.`; K goes out | none |
| REQ-02 | Operation without a second number | `5×=`; `5+3==` | `5.`; `8.` | none |
| REQ-02 | After percent | `100×5%+` then `7`; `100×5%++`; `120+25%-` then `×2=` | `7.`; `105.` with + pending; `80.` | none |
| REQ-02 | Percent without a meaning | `%`, `5%`, `5×%`, `5××2%` | nothing changes | none |
| REQ-02 | Clearing | `2+3CC4=`; `2+3=C`; `5` M+ C MR AC MR | `4.`; `0.`; `5.` with M, then `0.` without | none |
| REQ-02 | Memory | `5` M+ M−; `5+` MR `=` with 3 in the memory | M goes out; `8.` | none |
| REQ-03 | Entry | `123456789`; `1.2.3`; `007`; `.5`; `1.50`; `.12345678` | `12345678.`; `1.23`; `7.`; `0.5`; `1.50`; `0.1234567` | further keys ignored |
| REQ-03 | Cut | `2÷3=`; `1÷3×3=`; `0-2÷3=` | `0.6666666`; `0.9999999`; `-0.666666` | none |
| REQ-04 | Error | `6÷0=`; `5-0%`; `5+100%` | E and `0.` | only AC works |
| REQ-04 | Overflow | `99999999+1=`; `12345678×100=`; `0-9999999-1=` | E and `1.`; `12.34567`; `-0.1` | only AC works |
| REQ-04 | Overflow on the way or in the memory | `99999999+1×`; `99999999` M+ `1` M+ | E and `1.` | only AC works |
| REQ-02 | Game | `5` M+ `2+` GAME, `.` `+`, AC | the game starts, aims, fires; then `0.` without M | none |
| REQ-04 | GAME with E | E is shown | nothing changes | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-casio-mg880/mg880-behaviour.md` -- section Calculator: examples, rules, own choices
- `src/Calcseum.CasioMg880/Mg880Game.cs` -- `Phase.Calculator` stands for the calculator and shows a fixed `0.`; AC and GAME switch between both
- `src/Calcseum.CasioMg880.Plugin/Mg880View.cs` -- passes keys and time; `LiquidCrystalDisplay.cs` -- segments and `GAME OVER`; it has no `E`
- `src/Calcseum.Datamath/{DatamathNumber,NumberEntry,DatamathCalculator}.cs` -- pattern for exact numbers and an entry; other rules, do not change or reference
- `tests/Calcseum.Datamath.Tests/Keys.cs` -- pattern for key sequences as text
- `tests/Calcseum.CasioMg880.Tests/Mg880GameTests.cs` (`OtherKeysDoNothing`), `tests/Calcseum.CasioMg880.Plugin.Tests/Mg880WindowTests.cs` (`OnlyTheFourKeysOfTheGameReact`) -- expect that calculator keys do nothing before the game; `TestedModel.Wait` presses %

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioMg880/` -- number, calculator, and the join of calculator and game behind one `Press`, `Advance`, and `Display`, with the signs K and M -- the engine
- [x] `tests/Calcseum.CasioMg880.Tests/` -- each example and each row of the matrix with its source -- proof
- [x] `src/Calcseum.CasioMg880.Plugin/` -- `E`, and the signs K and M at the top of the display -- the plugin
- [x] `tests/Calcseum.CasioMg880.Plugin.Tests/` -- one example of each kind by click, the signs, and that each key reaches the engine -- proof
- [x] `README.md`, `mg880-behaviour.md` -- how to calculate, the state of the model; own choices that the build shows to be missing -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- REQ-02: All earlier tests shall pass; only the two tests named in the Code Map change, because calculator keys now work before the game.

## Implementation Notes

- `Mg880Simulator` joins `Mg880Calculator` and `Mg880Game`. The tests of the game run through it.
- No example contradicts a rule.
- The build showed missing own choices; they are in mg880-behaviour.md: = and the operation keys with a constant, the state after C, M+ and M− with a constant, very large results with `E`, and the signs during the game.
- The example `E     1.` in the Design Notes has one space too few: with 8 positions it is `E      1.`.

## Plan Change Log

## Review Triage Log

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | `a × b % −` and `a + b % −` are cut twice | low | patch | The calculation is as approved: mg880-behaviour.md says that + or − adds "it", the shown result, and that the calculation goes on with the cut number. `a op b %` itself is cut once. But neither the file nor a test shows a case with a remainder. Document and test it. |
| 2 | `PointAndPlusOfTheComputerCalculate` names the plan as its source | low | patch | True: INV-2 allows a manual or "own choice", and mg880-behaviour.md does not have this choice. |
| 3 | K stays lit with `E`, but this is not documented | low | patch | True: `Finish` keeps `_constant`, a test expects it, and the file does not mention it. |
| 4 | The memory keeps its value after an overflow; the source H-1 p. 6 does not cover the sign M | low | patch | True: `ChangeMemory` does not assign `_memory` on an error. Only the sign M shows it, because AC clears the memory. |
| 5 | A third earlier test changed, `DisplayDrawsEachCharacterDifferently` | low | rejected | The change only adds `E`, M, and K, which the plan's plugin task demands. No earlier expectation was removed or weakened. |

## Design Notes

- `Display` keeps its 8 positions. With an error, position 1 is `E` and the number stands at the right end: `E     1.`.
- After `100×5%+`, the result is finished, and a second + is a normal operation.
- `.` and `+` of the computer now also calculate before the game, because they press the same keys.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass, at least the 1079 tests of before
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package as before

**Manual checks (if no CLI):**
- Unpacked package: examples with constant, percent, memory, and `E` by mouse; then a game and AC
