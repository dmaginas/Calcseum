---
title: 'Users see a TI-30X Plus true to the device'
type: feature
ticket: '7'
created: '2027-01-01'
status: built
baseline_revision: '5baca09181b91e33a8e4b79f707ada03bd830ec6'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-look.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-see-a-ti-30x-plus-true-to-the-device.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-26, REQ-27, REQ-28, REQ-29, REQ-30, INV-1, INV-4

**Problem:** The TI-30X Plus has only a plain drawing, the computer keyboard does nothing, and the README calls the model in work.

**Approach:** The plugin draws the front after ti30x-look.md, with the dots of the engine in the measured grid, and passes the computer keyboard to the engine, as the EL-531TH does. README and CLAUDE.md follow.

## Boundaries & Constraints

**Always:**
- INV-1: no photo, scan, or logo in the repository, and no letter shapes copied from the display of the device.
- INV-4: no change to `src/Calcseum.App` or `src/Calcseum.Plugins`.
- The engine `src/Calcseum.Ti30xPlus` and its cases stay as they are, and so do the clock, the state file, and the three minutes of the view.
- Each font comes with its OFL text in the same folder.
- No test reads or writes the state file of the user, except the one that starts the real app.

**Never:**
- The web model and calcseum-models (8), a new release, the contrast.
- Changes to another model, also not to share code with it.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-26 | Click exactly in a corner region of the pad | (492, 702) in the drawing | no key; the case can be dragged there | none |
| REQ-26 | Chequered cursor, inverted cell, table, and menus | each screen of the existing drawing tests | drawn in the new grid, inside the display | none |
| REQ-27 | Comma of the German number pad | `,` | the decimal point | none |
| REQ-27 | Shift or Caps Lock with a letter | `s`, `S` | sin | none |
| REQ-27 | The same key held on two computer keys | `=` and Enter, one released | drawn as pressed until both are released | none |
| REQ-27 | The window loses the focus | X held | no key is drawn as pressed | none |
| REQ-27 | The calculator is off | X ; Home | still off ; on | none |
| REQ-27 | A key after three minutes | as a click of story 6 | the same | none |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus.Plugin/`.

- `CaseDrawing.cs` -- size, `Case` (also the outline of the window), `DisplayWindow`, and the labels above the keys: all measures change
- `KeyPlace.cs` -- `All` gives each key its place, label, second label, and colour; `Label` and `Second` also name the keys for tests and screen readers, so their texts stay
- `CalculatorKey.cs` -- draws one key; has no held state and takes clicks in its whole rectangle
- `DotDisplay.cs` -- `Dot` is one number for both directions; `PlaceSigns` (l.113) gives areas in units; the marks L1 to L3 are inverted; the chequered cursor and its timer stay
- `Paint.cs` -- labels in a font of the system
- `Ti30xView.cs` -- `PressComputerKey` and the two release methods are empty; `PressKey` already has the time and the file
- `Ti30xModel.cs` -- takes its size from `CaseDrawing`
- Patterns, not to be changed, in `src/Calcseum.SharpEl531th.Plugin/`: `ComputerKeyboard.cs`; `El531thView.cs` (held keys); `CalculatorKey.cs` (`IsHeld`, `ICustomHitTest`, `UseLayoutRounding`); `LabelPart.cs` (letters stretched to a box, `Root`, `Arrow`, `Bar`); `KeyLabels.cs`; `FrontLabels.cs`; the csproj (`AvaloniaResource`)
- `src/Calcseum.SharpEl531th.Plugin/Assets/Fonts/` -- Source Sans 3 Regular and Semibold, Source Serif 4 Semibold Italic, and both OFL texts; Bold and Light are missing
- `tests/Calcseum.Ti30xPlus.Plugin.Tests/Ti30xWindowTests.cs` -- l.322 and l.569 hold the old places of the signs (600 / 192, centre 30); `WindowDriver.Click` clicks the centre of the bounds of a key
- `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- `LookTests.cs`, `Pixels.cs`, `KeyboardTests.cs`: patterns for the tests
- `scripts/package.ps1` -- takes every plugin and every `Assets/Fonts/*.txt`; needs no change
- `README.md` l.9, 11, 31, 395, the section TI-30X Plus, and l.521 (fonts); `CLAUDE.md`, Scope

## Tasks & Acceptance

**Execution:**
- [x] `Assets/Fonts/`, csproj -- the three fonts of the EL-531TH, and Source Sans 3 Bold and Light from the release of Adobe on GitHub, with the OFL texts -- REQ-26, REQ-30
- [x] `CaseDrawing.cs`, `KeyPlace.cs`, `CalculatorKey.cs`, `Paint.cs` -- case, solar cell, display frame, guard, keys, and arrow pad with four quarters -- REQ-26, REQ-28
- [x] `LabelPart.cs`, `KeyLabels.cs`, `FrontLabels.cs` (new) -- all labels on the front, on the keys, and above them -- REQ-26
- [x] `DotDisplay.cs`, `StatusFont.cs` (new) -- the dot grid, the shadow, and the signs as dots -- REQ-26
- [x] `ComputerKeyboard.cs` (new), `Ti30xView.cs`, `CalculatorKey.cs` -- the table of the story, held keys -- REQ-27
- [x] `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- `LookTests.cs`, `KeyboardTests.cs`, `Pixels.cs` (new), the two old tests of the signs with their new places -- proof
- [x] `ti30x-behaviour.md` (computer keyboard, own choice), `README.md`, `CLAUDE.md` -- complete on the desktop, the keyboard table, the fonts -- REQ-29

**Acceptance Criteria:**
- REQ-26: The drawing shall keep each label of ti30x-look.md within 2 units of its place, or 3 units where only photo F gives it.
- REQ-26: WHEN `√45 + 1/2 √80` is entered in DEG, the display shall show the dots that the engine gives, at (108 + 3.04 column, 380 + 3 row).
- REQ-28: The window shall be cut to the outer edge of the case, and its shape shall take the mouse nowhere else.
- REQ-29: No document shall still say that the TI-30X Plus has a plain drawing or that its computer keyboard follows.

## Implementation Notes

- `ArrowPad.cs` is a further new file: the cap, its four quarters, and the arrow key at a point.
- The cap of the pad is drawn once by `CaseDrawing`, and each arrow key draws only its triangle and the shade when pressed. Four caps, each cut to its triangle, would let the dark ground show along the diagonals.
- All dots are one shape, because rows drawn one by one would show light lines at other sizes of the window.
- DEG has its own D of 3 dots, because its place is one dot narrower than D, E, and G need with the D of the other signs.
- The widths of the labels above the keys were measured in photo F, because ti30x-look.md gives only their centre and height.
- `RefusedKeyMakesTheCursorChequered` now compares only the display: a key that was pressed before keeps traces of a few colour levels at its smooth edge.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| The contrast signs are closed circles with the right half filled on both keys, not open half circles | low | patch (document) | Photo F shows exactly what is drawn. The sentence in ti30x-look.md was wrong and is corrected. |
| The boxes of e□ 10□ are 14 × 14, not 11 × 11 | low | patch (document) | Photo B shows about 14 to 15 outside; 11 is the middle of the line. ti30x-look.md now gives both. |
| Row 3 is tested with a tolerance of 3 units, although photo B shows it | low | patch | The criterion allows 3 units only where photo F alone gives the place. Both tests now use 2 for row 3. |
| ti30x-behaviour.md and the source of `SignOfTheBaseHasItsPlace` give the old columns of B and O | low | patch | The places moved with this story. Both now point to ti30x-look.md. |

## Design Notes

- **Repeated code:** `LabelPart.cs` and `Paint.cs` are copied from the EL-531TH and cut to what is needed. Each plugin stays complete on its own, as the six before it; a shared library would change finished models.
- **Arrow pad:** four buttons, one for each triangle between the centre and a side. Each draws the whole cap cut to its triangle, so no seam shows, and only takes clicks inside it. Its bounds are the bounding box of the triangle, whose centre lies inside it. It does not move when pressed.
- **Signs:** `StatusFont` holds the rows of our own letters of 5 dots as text, and `PlaceSigns` gives each sign its columns as a whole number, so that the tests compare columns and not units.
- **Dots:** drawn without gaps. Neighbouring dots of a row are drawn as one rectangle, so that no light line shows between them at any size of the window.
- **Keyboard:** the character counts, not the place of the key, as in the EL-531TH. On a German keyboard `^` waits for the next key and may not arrive; Y does the same.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass
- `powershell -File scripts/package.ps1` -- expected: no error; the zip file has `plugins/ti-30x-plus` and the OFL texts

**Manual checks (if no CLI):**
- A picture of the headless window beside photo F: same proportions, arrangement, and colours
- The owner compares the real window with photo F and uses the computer keyboard in the packed app
