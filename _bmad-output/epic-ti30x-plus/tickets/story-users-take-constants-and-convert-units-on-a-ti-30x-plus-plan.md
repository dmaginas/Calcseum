---
title: 'Users take constants and convert units on a TI-30X Plus'
type: feature
ticket: '22'
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: ['quick']
baseline_revision: 'ebbfcb1ed56b7c97d2969512c2e94ddc2825b0b8'
route: 'full'
route_source: 'auto'
risk: 'low'
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-take-constants-and-convert-units-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-22, INV-1, INV-2, INV-3

**Problem:** 2nd [constants] and 2nd [convert] do nothing.

**Approach:** 2nd [constants] opens a menu with two tabs that types one of 20 constants as a symbol. 2nd [convert] opens CONVERSIONS and its five pages, which type a conversion that turns the value of the whole entry into another unit.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 22 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- A conversion works on all digits of the value and rounds once, to 13 digits.
- The cases of the earlier stories pass unchanged.

**Never:**
- 2nd [expr-eval] (23), number bases and complex numbers (5), the kept state (6), the true look (7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-22 | Examples of p. 55, 58, 59 | every row | the listed screen | none |
| REQ-22 | Same letters | variables a, c and e of π e i beside the constants a0, c, e | each its own value | none |
| REQ-22 | All digits | 1/3 as a fraction, then yd▸m | 0.3048 | none |
| REQ-22 | Negative sign | ⁻22 °F▸°C | -30 | none |
| REQ-22 | Out of range | 1E99 LitYr▸m | the entry after clear | Overflow |
| REQ-22 | Two conversions | 5 in▸cm ft▸m | the entry after clear | Syntax |
| REQ-22 | Again | enter on the empty line after 5 in▸cm | 12.7 again, not converted twice | none |
| REQ-22 | Stored operation | `op=` with in▸cm, twice after 1 | 2.54 with n=1, 6.4516 with n=2 | none |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Ti30xCalculator.cs` -- `Mode`; `Press` and its switch of the menus; `PressSecondForEntry` (2nd ( and 2nd 8 are free), which all places that take an entry use; `PressInMathMenu`, `ChooseInTabs`, `TypeItem` for the constants; `PressInRecallMenu` and `PressInTableMenu` for CONVERSIONS; `ItemNumber`; `PutAnswerFirst`, which leaves `op=` alone; `BuildScreen`
- `MathMenu.cs` -- `MathItem`, `MathTab`, and `Titles` as the pattern for the data of a menu
- `ListChoice.cs` -- the chosen item and the first one shown, for three visible items
- `Items.cs` -- `Symbol`: `StatisticsMark` with `OfStatistics` and `StatisticsName` as the pattern for a name that is not a variable; `IsConstant` makes a value of one symbol; `IsConversion`; `ToText`
- `Evaluator.cs` -- the place of a conversion, the switch over it, and `Choose` with `mayBeFraction`; the values of one symbol beside `Symbol.Euler`
- `Trigonometry.cs` -- `Approximate` gives a value with all its digits
- `Functions.cs`, `StoredOperation.cs`, `ClassicForm.cs` -- ask `IsConversion` and need no change
- `Screens.cs` -- `TabMenu`, `TitledMenu`, `Items` (three items, `LargestItemNumber`); `ScreensOfTable.cs` -- arrows ↑ and ↓ at the right edge
- `Layout.cs` -- `Shown` and the drawing of a symbol; `DotFont.cs` -- `Large`, `Editor`; µ and ε may be missing
- `tests/Calcseum.Ti30xPlus.Tests/` -- `Keys.cs`, `SharedCaseTests.cs` (counts the examples), `ClassicTests.cs` (skips screens without an entry), `StoredOperationTests.cs` and `PageDots.cs` as the pattern for the measures

## Tasks & Acceptance

**Execution:**
- [x] `Constants.cs` (new), `Items.cs`, `Evaluator.cs`, `Ti30xCalculator.cs`, `Screens.cs`, `Layout.cs`, `DotFont.cs` -- tracer bullet: the menu with both tabs, and `2c` with its result -- REQ-22
- [x] `UnitConversions.cs` (new), the same files -- CONVERSIONS, its pages, and `(⁻22) °F▸°C` with -30 -- REQ-22
- [x] the same files -- the menus from the data editor, the fields, f(x), and `op=`; CLASSIC; errors -- REQ-22
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples, Constants, Values, Verification, and the matrix with its source; layout tests with the measures; a click test of the last example of p. 59 -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-22: WHEN the user follows the last example of p. 59, the TI-30X Plus shall show 720000000 below (200) kWh▸J.
- REQ-22: The menus shall offer 20 constants and 40 conversions.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass unchanged.

## Implementation Notes

- `ScreensOfConversions.cs` is new and holds the menu of the constants, CONVERSIONS, and its pages, as `ScreensOfTable.cs` does for the table. The row, the column, and the first row shown are `ConversionChoice` in `UnitConversions.cs`.
- `Layout.SmallText` draws the small characters of a constant in a line of the entry; the counter of 2nd [op] uses it too.
- The conversion happens before the form of the result is chosen, so that the choice sees a decimal value.
- Two cases of the stories 1 and 3 pressed 2nd 8 as a key of a later story; they press 2nd 9 now. All other earlier cases are unchanged.
- The cases for Constants and Values were written from the tables of `ti30x-behaviour.md`, not from the engine.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `tests/cases/ti-30x-plus.json`: two earlier cases press 2nd 9 instead of 2nd 8 | low | rejected, told to the owner | They need a key without a function, and 2nd 8 is [convert] now. What they check is unchanged. |
| `Layout.cs`: in small fields, a constant looks like the variable of the same letter | low | patch, fixed in `README.md` | The font of these fields is the small one already, so there is no smaller one to tell them apart; the values stay right. The behaviour document names it, and now the README does too. |

## Design Notes

- **Two tables:** each constant is one row with sign, name, unit, and value; each conversion one row with its units, a factor as an exact fraction, and an offset for the temperatures. The way back comes from the same row. Menus, evaluator, and drawing read these tables; no factor stands elsewhere.
- **Symbols:** a constant has a mark of its own before its sign, as the names of the statistics, because c, a, and e exist already. A conversion is found by its text, `in▸cm`; its free place belongs to the drawing and the text form.
- **Evaluator:** `IsConversion` covers the new ones, so place, → behind it, f(x), and `op=` follow the rules that exist. Only the switch needs the new case: take the value with all its digits, convert it, and give a decimal result. pc needs π with enough digits.
- **In lists:** ▸DMS and ▸Pfactor are ignored in a cell because they only change the form; a unit changes the value and works there.
- **Pages:** 18 conversions in two columns and four rows do not fit `ListChoice`; keep the row, the column, and the first row shown in a small type of their own.
- **Tests of the values:** the expected results come from the tables of ti30x-behaviour.md, never from the engine.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the last example of p. 59 by mouse
- `git status` and the diff: no picture or page of the guidebook
