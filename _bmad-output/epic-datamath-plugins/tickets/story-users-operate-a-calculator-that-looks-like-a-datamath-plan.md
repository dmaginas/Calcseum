---
title: 'Users operate a calculator that looks like a Datamath'
type: feature
ticket: '3'
created: '2026-12-23'
status: built
baseline_revision: '504711ff6be9d7fc9083d16e4ef95d8b197ca41c'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-datamath-plugins/datamath-behaviour.md', '_bmad-output/epic-datamath-plugins/datamath-look.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-04, REQ-09, REQ-18, REQ-19, REQ-20, REQ-21, REQ-22, INV-1, INV-2, INV-4

**Problem:** The Datamath calculates, but its drawing is a plain placeholder. It has no switch and ignores the computer keyboard.

**Approach:** Draw it as vector graphics from the measurements in datamath-look.md, and add the switch and the computer keyboard to its plugin.

## Boundaries & Constraints

**Always:**
- INV-1: no photo, scan, or logo of the original in the repository.
- INV-2: each test of behaviour names its source: M with page, T, or the section with our own choice.
- INV-4: the app contains no code for a specific model. App, contract, HP-35 plugin, and both engines stay unchanged.
- Positions, sizes, and colours come from datamath-look.md.
- Decided: "Calcseum" in place of the logo and "II" in place of "Datamath II"; a small slider at the left edge of the case; ON when the model appears.
- All labels are drawn as lines, so the plugin needs no font.

**Never:**
- The logo or the name of the manufacturer, or the word "Datamath" on the drawing.
- A dark phase after a key press, blinking, or a display timeout; no source gives them to this model.
- Drawing or keyboard code shared with the HP-35; a subfolder per plugin (story 4).
- Keys of the computer keyboard beyond the table in datamath-behaviour.md.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-20 | Arrangement | the model appears | 19 keys and the switch at the places of datamath-look.md, inside the case, without overlap | none |
| REQ-20 | Characters | 0 to 9, `-`, `.`, C, E, blank, at each position | the segments of datamath-look.md at the right place | none |
| REQ-18 | Off | `5`, OFF, then 7 by click and by keyboard | dark display, no lit segment | keys ignored |
| REQ-22 | On | `5+`, OFF, ON, `3=` | `0.` after ON, `3.` at the end | none |
| REQ-18 | Off during an overflow | `1÷0=`, OFF, ON | dark, then `0.` without a sign | none |
| REQ-04 | Change of the model | switched OFF, to the HP-35 and back | each with its own outline, ON, `0.` | none |
| REQ-19 | Each key of the table | also number pad, `,`, `=`, and Enter | the same display as a click on the calculator key | none |
| REQ-19 | No assignment | Q, or Ctrl with 5 | display unchanged | ignored |
| REQ-19 | Key held down | the system repeats 5; focus lost | one 5; the key goes up | repeats ignored |
| REQ-21 | Only the calculator | click beside the outline, drag, scale, minimize, close | as with the HP-35 | none |
| REQ-09 | Package | unpacked zip file, no installed .NET used | both models start with `--model` | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-datamath-plugins/datamath-look.md` -- all measurements, colours, and digit shapes
- `src/Calcseum.Datamath.Plugin/` -- `KeyPlace`, `CaseDrawing` (`Case` is the outline of the window), `CalculatorKey`, `SevenSegmentDisplay` (`C` now has four segments, the manual shows three), `DatamathView` (keyboard methods are empty); the drawing area 830 × 1460 and `StartHeight` 715 stay
- `src/Calcseum.Hp35.Plugin/{Hp35View,ComputerKeyboard,PowerSwitch,CalculatorKey,KeyLabel}.cs` -- pattern for switch, held keys, pressed look, and labels drawn as lines; do not change
- `src/Calcseum.Datamath/DatamathCalculator.cs` -- `Press`, `Display`; a new one for each ON; do not change
- `src/Calcseum.App/` -- moving, scaling, menu, and the outline already work for each model; do not change
- `tests/Calcseum.Datamath.Plugin.Tests/` -- `WindowDriver`, `DatamathWindowTests` (has the place of the old display pane); keep the tests
- `tests/Calcseum.Hp35.Plugin.Tests/{LookTests,OperationTests}.cs` -- pattern for tests of pixels, switch, and keyboard
- `scripts/package.ps1` -- takes all plugins; do not change
- Photos for the comparison: `C:/Users/dimos/AppData/Local/Temp/claude/s/349661384505/scratchpad/model2/research/render/` (`dmfront.png` = S, `front.png` = H, `lit.png` = L); never copy them into the repository. Rendered images go into the folder `look2/` of the scratchpad

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Datamath.Plugin/CaseDrawing.cs`, `KeyPlace.cs`, `CalculatorKey.cs`, labels -- case, faceplate, name strip, and keys as measured; a pressed key looks pressed -- the look
- [x] `src/Calcseum.Datamath.Plugin/SevenSegmentDisplay.cs` -- digits in the red window, three segments for the overflow -- the display
- [x] `src/Calcseum.Datamath.Plugin/` switch, computer keyboard, `DatamathView.cs` -- operation
- [x] `tests/Calcseum.Datamath.Plugin.Tests/` -- the matrix -- proof
- [x] `README.md` -- state, switch, and keyboard table of the Datamath -- documentation

**Acceptance Criteria:**
- REQ-20: The plugin shall contain no bitmap file.
- REQ-20: WHEN the implementer lays a rendered image beside S, each key centre shall be within 1 % of the drawing width of datamath-look.md.
- INV-4: `src/Calcseum.App`, `src/Calcseum.Plugins`, `src/Calcseum.Hp35*`, and `src/Calcseum.Datamath` shall have no change in this story.
- REQ-09: WHEN `scripts/package.ps1` ends, the unpacked app shall start both models.

## Implementation Notes

- After a second comparison with S and H, datamath-look.md was corrected: digits on the keys are 30 to 33 wide instead of 27, × is 31 instead of 38, and the slot of the switch starts at x 66, so that the outline does not cut it. Drawing and tests follow.
- `LineLabel` draws all labels, also "Calcseum" and "II", as lines; the plugin contains no file.
- Checked by the implementer on the real window of the package: keyboard, OFF, points beside the outline, and closing. Scaling, dragging, and minimizing belong to the app, which is unchanged; its tests cover them, and a person checks them at the end.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): medium 0, low 6, false 0, maybe-false 0.

| Finding | Verdict | Route and evidence |
|---|---|---|
| The slider is 54 high, not 60 | low | the document was not exact: slider with a margin of 3 in its slot; text corrected |
| REQ-04: outline of both models and ON of the HP-35 not tested after a change | low | patch: test extended |
| Four tests without a source | low | patch: sources named; the rule for held keys and the focus added to datamath-behaviour.md |
| "Calcseum", "II", C, and % have no test | low | patch: tests of place and size |
| The test does not notice a slot that the outline cuts | low | patch: test of the slot; text about the click area corrected |
| Colours of the single keys not recorded | low | patch: added to datamath-look.md, one test case for each key |

## Design Notes

- The labels of the original look engraved, with an even stroke and round ends. Drawn lines match them better than a font and add no file and no licence.
- The keyboard handling repeats about 40 lines of the HP-35 plugin. It stays repeated: a shared base would change the contract and the finished HP-35 for two users of it.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warnings
- `dotnet test tests/Calcseum.Datamath.Plugin.Tests` -- expected: all pass; the other test projects once at the end
- `powershell -File scripts/package.ps1` -- expected: both plugins in the zip file

**Manual checks:**
- Rendered image beside S and H: same proportions, arrangement, and colours.
- By a person at the end: compare the look, drag and scale the real window, work through manual pages 7 to 18.
