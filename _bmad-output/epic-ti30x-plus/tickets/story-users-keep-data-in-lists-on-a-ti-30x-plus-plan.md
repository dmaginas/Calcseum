---
title: 'Users keep data in lists on a TI-30X Plus'
type: feature
ticket: '3'
created: '2026-12-30'
status: built
baseline_revision: '6c3d8fae1ff58508e57751b3e671f8ee69cad906'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-keep-data-in-lists-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-08, REQ-10, REQ-16, INV-1, INV-2, INV-3

**Problem:** The key data does nothing. Statistics, regressions, list formulas, and distributions all need lists.

**Approach:** A data editor beside the home screen: three lists of results, a highlighted cell, and an edit line that uses the entry of the calculator in the symbols of Classic. Menus and errors learn to go back to the screen they came from. The evaluator, the menus, and the multi-tap are used as they are.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 3 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- No `double` in the mathematics.
- An entry of a cell changes neither `ans` nor the history nor the last result of the home screen.
- The cases of the stories 1, 2, and 9 to 15 pass unchanged, except that "keys of later stories do nothing" loses `data`.

**Never:**
- Statistics (story 16), regressions (17), list formulas and OPS (18), distributions (19), the kept state (6), the true look (7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-16 | Examples of story 3 | every row | the listed screen | none |
| REQ-16 | Two lists | data 45 ▼ 55 ▼ ▶ 30 ▼ 25 ▼ | `45\|30\|-------; 55\|25\|; -------\|›-------\|; \|\|; L2(3)=` | none |
| REQ-16 | Narrow cell | 0.0000423037 ; 2 ÷ 3 | `4.230E-5` ; `0.666667` | none |
| REQ-16 | Full list | enter on L1(50) | stays there, no element 51 | none |
| REQ-08 | Menu | data data 4 | all lists empty, L1(1) highlighted | none |
| REQ-10 | Error in a cell | 1 ÷ 0 enter, clear | the edit line `L1(1)=1/0`, the list as before | Division by 0 |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Ti30xCalculator.cs` -- `Mode.Home` is set in 25 places as the way back; `PressAtHome` and `PressSecondAtHome` type into `_entry` and also hold what only the home screen does (enter, clear, ▲ ▼, history, `ToggleLast`, `_shownFrom`); `_settings.IsClassic` decides between template and symbol there, in `Cycle`, `TypeItem`, and `ForPaste`; `Evaluate` stores into variables and rand; `Reset`; `BuildScreen`; the multi-tap in `Press` works only in `Mode.Home`
- `Evaluator.cs:100-130` -- the conversion at the end; ▸DMS and ▸Pfactor are to be ignored in a cell
- `Ti30xResult.cs` -- `Toggle`, `In(NumberFormat)`, `Imaginary` (`CanToggle` is false: Syntax in a cell), `FormatFixed`
- `NumberFormat.cs` -- the full form of a mode; the seven characters of a cell are a new step after it
- `ClassicForm.cs` -- `Of` writes a result in one line, for cells, for the edit line, and for enter on an element
- `Screens.cs` -- `MathMenu` draws tabs and items, from `MathMenu.Tabs`: let it take the tabs, for CLR, FORMULA, OPS; `EntryLine` and `CreateCursor` for the edit line; `Mode` draws the small glyphs in places of 8 × 12
- `DotFont.cs:26` -- `Large` and `Small`; a third size of 8 × 12 with the glyphs of `Small` fits the editor
- `Layout.cs` -- `Row(row, font)` with `isClassic` lays out the edit line; `raise` and the root signs ask for `Large`
- `Ti30xScreen.cs` -- a new sign for the marks L1 to L3; `Shows` compares records
- `src/Calcseum.Ti30xPlus.Plugin/DotDisplay.cs` -- `signs` with their places: the marks go to the columns 0, 63, and 128, GRAD moves to the right of L3; 2ND stays free of L1
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- `data` is there; `[...]` checks the last line, so the edit line; the text form goes into its comment
- `tests/cases/ti-30x-plus.json:76` -- the case with `data`; `SharedCaseTests.cs` counts the examples of each story

## Tasks & Acceptance

**Execution:**
- [x] `DataEditor.cs` (new), `Ti30xCalculator.cs`, `Screens.cs`, `DotFont.cs` -- tracer bullet: data 45 ▼ 55 enter shows both elements and `L1(3)=`, 2nd [quit] goes home -- REQ-16
- [x] `Ti30xCalculator.cs` -- the way back of menus and errors to the editor; typing, multi-tap, recall, and paste into the edit line in the symbols of Classic -- REQ-16, REQ-10
- [x] `DataEditor.cs`, `Ti30xCalculator.cs`, `Evaluator.cs` -- moving, 50 elements, delete, clear, enter on an element, →x, ◂▸≈, ignored conversions, reset -- REQ-16
- [x] `CellFormat.cs` (new) -- the seven characters of a cell in each mode -- REQ-16
- [x] `DataMenu.cs` (new), `Screens.cs`, `Ti30xCalculator.cs` -- the menu CLR, FORMULA, OPS -- REQ-08
- [x] `Ti30xScreen.cs`, `src/Calcseum.Ti30xPlus.Plugin/DotDisplay.cs` -- the marks L1 to L3 and the place of GRAD -- REQ-16
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of `DataEditor` and `CellFormat`; layout tests with the measures; a click test; the signs of the status line do not overlap -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-16: WHEN the user types data 45 ▼ 55 ▼ ▶ 30 ▼ 25 ▼, the TI-30X Plus shall show both lists and the edit line `L2(3)=`.
- REQ-16: WHEN the user presses 2nd [quit] and data, the TI-30X Plus shall show the same lists.
- REQ-10: IF the user enters 1 ÷ 0 in a cell, THEN the TI-30X Plus shall show Division by 0.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the change named under Always.

## Implementation Notes

- `Entry` in `Ti30xCalculator` is the entry of the open screen; `PressForEntry` and `PressSecondForEntry` hold the shared keys, `PressAtHome`, `PressOnCell`, and `PressInEditLine` what differs.
- 2nd [quit] leaves the editor in one place in `Press`, also from its menus and errors.
- The place of 2ND would lie under the mark L1, so it moves to the right while the marks are shown; the other screens keep it.
- `ClassicTests.EntriesOfTheSharedCasesKeepTheirValueInOneLine` leaves out entries of the data editor, because they have no MathPrint form.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| Adding only →v to an opened decimal value cuts the cell and the variable to 10 digits | medium | patch | `TakeOver` evaluated the shown digits. Now the variable gets the stored value and the cell keeps it; a new case checks it. |
| A conversion typed behind an opened decimal value works on its 10 digits, and no document says so | low | patch | It is so with RECALL VAR too, and ◂▸≈ on the cell uses all digits. Written down under "The build added", with a case. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **DataEditor:** a plain class with the three lists of `Ti30xResult`, the highlighted cell, and the first row shown; it knows moving, taking over, deleting, and clearing, but no keys. Stories 16 to 19 read its lists.
- **Way back:** one field says whether the home screen or the editor is open; `Mode.Home` stays the name for "no menu, no error". Then the menus and errors need no change, and `Press` asks the field before `PressAtHome`. mode clears the field, because its menu goes to the home screen.
- **Two entries:** the home screen keeps its unfinished entry while the editor is open: the edit line is a second `Entry`, and the code that types uses the one of the open screen. The own choice for this belongs into the behaviour document.
- **Classic in the edit line:** one property, true if CLASSIC is set or the editor is open, takes the place of `_settings.IsClassic` where keys type or paste. The history keeps the setting itself.
- **Shared typing:** split the keys that only type out of `PressAtHome` and `PressSecondAtHome`, and let the editor handle enter, clear, delete, the arrows, ◂▸≈, sto→, and data before them. No second list of keys.
- **Unchanged value:** the editor remembers whether a key changed the opened value; comparing the text of the entry with the opened one is enough.
- **CellFormat:** takes the text of `NumberFormat` if it fits; otherwise it rounds the value again to fewer digits. Rounding twice would be wrong: always start from the 13 digits.
- Golden: `"data 45 ▼ 55 ▼ ▶ 30 ▼ 25 ▼ <45|30|-------; 55|25|; -------|›-------|; ||; L2(3)=>"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 3 by mouse
- `git status` and the diff: no picture or page of the guidebook
