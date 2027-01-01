---
title: 'Users find their values again on a TI-30X Plus'
type: feature
ticket: '6'
created: '2027-01-01'
status: built
baseline_revision: 'e5390ebeca94e01b97cdc068fd687671439ade9d'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-find-their-values-again-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-23, REQ-24, REQ-25, INV-1, INV-2, INV-3, INV-4

**Problem:** 2nd [off] does nothing, the calculator never switches itself off, and everything in it is lost when the app closes or another model is chosen.

**Approach:** The engine gets the state off and writes all that it keeps into one text, from which a new calculator starts. The plugin counts the three minutes and keeps the text in a file.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 6 leaves goes there too, under "The build added".
- INV-3: the engine keeps no clock, no file, no Avalonia reference, and no static mutable field.
- INV-4: no change to `src/Calcseum.App` or `src/Calcseum.Plugins`.
- A damaged text never throws out of the engine and is never used in part.
- No test reads or writes the state file of the user, except the one that starts the real app, which only reads it.

**Never:**
- The contrast, the true look and the computer keyboard (7), the web model (8).
- Calculating a list formula or a statistic again while the state is read: the kept values count.
- Changes to other models or their state files.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-23 | 2nd [off] with the history hidden or shown | 7 enter, 2nd [off], on, ▲ | 7 with 7, marked | none |
| REQ-23 | wait at Operation set! and at MEMORY CLEARED | then on | the same message | none |
| REQ-23 | wait while already off after 2nd [off] | then on | the empty home screen | none |
| REQ-24 | Formula with rand | L2 = rand*L1, reopen | the same values in L2 | none |
| REQ-24 | Page of f(x) open | f(x)=2x typed, reopen, f(3) enter | 6 | none |
| REQ-24 | Error, then i as the last result | as without reopen | same `ans`, same ◂▸≈ | none |
| REQ-25 | Well-formed JSON, wrong content | denominator 0 ; a value of 1E100 ; 14 digits in a decimal ; √4 as an exact root ; a circle of formulas ; rand start 0 ; a regression without its coefficients | none | a reset calculator |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Ti30xCalculator.cs` -- the fields (l.18-145); `Reset` (l.2507) lists nearly all that is kept, add `_isOperationNew` and the random state; `Press` (l.238); `CloseEditor` (l.2449) is what 2nd [quit] does, also for the text of a function; clear on an empty line sets `_shownFrom` (l.465); `BuildScreen` adds the modes at its end; `HistoryPair` (l.2851)
- `Items.cs` -- `Symbol` (constants, `Functions`, `OfStatistics`, `OfConstant`, `OfDigit`, `UnitConversion`), `Row` (`Depth`), and the nine templates. No list of all symbols exists, and `ToText` is no way back
- `Value.cs`, `Forms.cs`, `Rational.cs`, `Ti30xNumber.cs` -- `Value` with `Form`, `Unconverted`, and `Imaginary`; `Value.Of(Surd)` and `OfPi` calculate the digits again; `Surd.Create` does not check its radicands, `Surd.SplitSquare` does
- `Ti30xResult.cs` -- four parameters, and `Parts` and `Base` with a private init
- `DataEditor.cs`, `ListFormula.cs` -- `SetFormula` calculates and so does not fit; `LeadsTo` finds a circle; `LargestLength`
- `Statistics.cs`, `Regression.cs` -- private constructor with the values and the regression; `Regression.All` gives its place
- `Functions.cs`, `TableSetup.cs` (`_start`, `_step`, `_mode`), `RandomSequence.cs` (`_state`), `ModeMenu.cs` (`ModeSettings`)
- `Entry.cs` -- `LargestLevel`; a line of the history can be longer than `LargestSize`, because enter adds parentheses
- `Ti30xScreen.cs` -- `Angle` always gives a sign, so the screen needs to know that it is off
- `src/Calcseum.Ti30xPlus.Plugin/` -- `Ti30xView.cs`, `Ti30xModel.cs`, `DotDisplay.cs` (`PlaceSigns`, l.114)
- Patterns, not to be changed: `Cfx400KeptState.cs`, `StateFile.cs`, `Cfx400View.cs` (clock, timer, attach and detach), and `TestedModel.cs` of its tests
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- steps, checks, and their text form; `SharedCaseTests.cs`
- `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- `WindowDriver.Open` and l.15, 24, and 760 of `Ti30xWindowTests.cs` create the real model; l.33 expects DEG, which the file of the user may change

## Tasks & Acceptance

**Execution:**
- [x] `Ti30xCalculator.cs`, `Ti30xScreen.cs`, `Screens.cs` -- off: 2nd [off] from everywhere, `SwitchOff()` for the three minutes, on -- REQ-23
- [x] `KeptState.cs`, `KeptStateText.cs` (new), `Ti30xCalculator.cs` -- tracer bullet: the kept text with the modes, the variables, `ans`, and the history, and a calculator that starts from it -- REQ-24
- [x] the same files, `Items.cs`, `Ti30xResult.cs`, `DataEditor.cs`, `Statistics.cs`, `TableSetup.cs`, `RandomSequence.cs` -- all other kept parts -- REQ-24
- [x] `KeptStateText.cs` -- every check of the reader -- REQ-25
- [x] `StateFile.cs` (new), `Ti30xView.cs`, `Ti30xModel.cs`, `DotDisplay.cs` of the plugin -- the file, the three minutes, the empty display -- REQ-23, REQ-24, REQ-25
- [x] `tests/Calcseum.Ti30xPlus.Tests/`, `tests/cases/ti-30x-plus.json` -- `wait`, `reopen`, and `<off>`; each row of Verification and of the matrix with its source; the check over all shared cases; the damaged texts -- proof
- [x] `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- a tested model with its own folder and clock; the three minutes; a restart; a damaged file; a folder that cannot be written -- proof
- [x] `ti30x-behaviour.md`, `README.md`, `CLAUDE.md` -- further own choices, the file and how to delete it, state of the model -- documentation

**Acceptance Criteria:**
- REQ-24: WHEN any shared case ends, a calculator started from its kept text shall write the same text again and show the screen that 2nd [off] and on give.
- REQ-25: WHEN any one value of a full kept text is removed or replaced by one of a wrong kind, the TI-30X Plus shall start as after a reset.
- INV-3: The engine shall have no clock, no file access, and no static mutable field.

## Implementation Notes

- `StatisticsKind.cs` (new) has a sample of each calculation of STAT-REG. From it, the reader takes the names and the order of the values, and `Symbol.IsKnown` the names of the statistics.
- `ans`, the last result for ◂▸≈, and the shown `ans` are not written: they always follow from the newest line of the history.
- The text of an open field of TABLE SETUP is kept too, because 2nd [quit] keeps it.
- A row may have up to 3000 symbols in the kept text, and not 300: a stored operation, the parentheses of enter, and the change to CLASSIC make it longer than an entry.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| `Statistics.Restore`: missing numbers are checked one by one, so a 2-Var with a missing and b present, or a negative n, is accepted | low | reject | Real, but only a file changed by hand has it: a write replaces the file in one step, and a cut text is no JSON. The fix needs rules for each calculation. The limit is now in ti30x-behaviour.md |
| `KeptStateText.ReadResult`: `shown`, `isExact`, and `parts` are not compared with the value | low | reject | Real, and the same case: only a change by hand leads to it. The fix would evaluate each shown row again. The limit is now in ti30x-behaviour.md |
| ti30x-behaviour.md, own choices of story 15: each new calculator starts with a random number | low | patch | It contradicted the own choices of story 6; only a calculator without a kept state does. The line is corrected |
| `KeptStateWindowTests`: no test fails if the timer of the view is not started | low | reject | The code is right; the tests call `AdvanceTime` as the timer does. A test of the timer itself would wait for real time, and the CFX-400 has none either |

## Design Notes

- **Interface of the engine:** `SwitchOff()`, `string KeptText`, and a constructor with a start of the random numbers and an optional kept text. The engine alone knows the format; the plugin compares and stores a string.
- **Format:** JSON with `"format": 1`. A row is an array: a symbol is its text, a template an object with its name and its fields, `{"fraction": [["1"], ["3"]]}`. A rational is `"1/3"`. A value has its exact form, `{"surd": [["2", "1/3"]]}` or `{"pi": "5/6"}`, or its number and whether it is decimal; digits that follow from a form are not written.
- **Same as reset:** `KeptState` is one record with all kept parts. `Reset` and the start without a text use its empty value, so that a part added later cannot be forgotten in one of them.
- **Known symbols:** `Symbol.IsKnown` in `Items.cs`. A test goes through the constants by reflection, so that a new symbol cannot be forgotten.
- **Closing counts as 2nd [off]:** `KeptText` reads the text of an open page of a function from the edit line, without closing it. Everything else that is open is left out.
- **Three minutes:** the view asks its clock once a second while it is shown, as the CFX-400 does, and calls `SwitchOff()`. A view that is no longer shown stops its timer.
- **State file:** `ti-30x-plus-state.json` in the folder of the other models. The class repeats that of the CFX-400, about 40 lines: a shared one would change a finished model or the interface for plugins.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: 1/3 in x and 5 in L1(1), close, open again, both are there
- `git status` and the diff: no picture or page of the guidebook
