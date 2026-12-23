---
title: 'Users operate a calculator that looks like an EL-531TH'
type: feature
ticket: '5'
created: '2026-12-23'
status: built
baseline_revision: '85ad0ae902f59c2365517443cf4cb5e87e0e405c'
route: 'full'
route_source: 'auto'
risk: 'low'
review: quick
review_source: pinned
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-sharp-el531th/el531th-look.md', '_bmad-output/epic-sharp-el531th/el531th-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-24, REQ-25, REQ-26, REQ-27, INV-1, INV-2, INV-4

**Problem:** The EL-531TH calculates, but its drawing is a plain placeholder with other proportions, and the computer keyboard does nothing. While arc hyp waits, the sign 2ndF is missing.

**Approach:** Draw it from the measurements in el531th-look.md, add the computer keyboard of el531th-behaviour.md, and correct the sign.

## Boundaries & Constraints

**Always:**
- INV-1: no photo, scan, logo, or path data of the PDF files in the repository; fonts only with their licence.
- INV-2: each test names its source: a section of el531th-look.md or el531th-behaviour.md, or "own choice".
- INV-4: the app contains no code for a specific model.
- Places, sizes, and colours come from el531th-look.md. If the comparison with the photo shows an error there, correct the document first.
- White case; "Calcseum" in place of the logo; nothing in place of "ADVANCED D.A.L."; RESET on the front.
- Fonts: Source Sans 3 (Regular, Semibold) and Source Serif 4 (Semibold Italic), unchanged, SIL Open Font License.
- GRAD is shown as the G of DEG with RAD.

**Never:**
- A change of the engine except the sign for arc hyp; of the app, `Calcseum.Plugins`, `scripts/package.ps1`, or the other models.
- Drawing or keyboard code shared between plugins; the other colours, the hard case, the back; computer keys beyond the table.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-24 | Each key of the table | also number pad, `,`, `=`, Enter; letters in both cases | the same display as a click on the calculator key | none |
| REQ-24 | E | after 1.5; after ALPHA, STO, RCL; in HEX | Exp; memory E; digit E | none |
| REQ-24 | Manual [4], only typed | ( hyp cos 1.5 + hyp sin 1.5 ) x² = | `20.08553692` | none |
| REQ-24 | Key held down | the system repeats it; focus lost | counts once; goes up | repeats ignored |
| REQ-24 | No assignment | Q, Escape; a matching key with Ctrl or Alt | nothing changes | ignored |
| REQ-25 | Arrangement | the model appears | case, LCD, 48 keys, RESET at the measured places, inside the case, without overlap | none |
| REQ-25 | Click | each of the 48 keys and RESET | does what it did before | none |
| REQ-25 | Labels | the front | each label of the document at its place in its colour; no manufacturer name, no D.A.L. | none |
| REQ-25 | Signs | each sign alone, and all | at the place of the document; no touching, except DEG, RAD, and GRAD | none |
| REQ-25 | Digits | 0 to 9, letters, marks, first and last place | slanted segments; 7 with four | none |
| REQ-26 | Only the calculator | beside the outline, drag, scale, minimize, close; to the HP-35 and back | as with the HP-35; each with its own outline | none |
| REQ-27 | Package | unpacked zip file | `plugins/sharp-el-531th`; starts with `--model "Sharp EL-531TH"` | none |
| REQ-25 | Sign for arc hyp | 2ndF arc hyp, tan; hyp, tan | 2ndF and HYP, then neither; only HYP, then neither | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.SharpEl531th/El531thCalculator.cs:139-145` -- `SettingSigns`: `ArcHyperbolic` shares the arm of `Hyperbolic`; give it `SecondFunction | Hyperbolic`
- `src/Calcseum.SharpEl531th.Plugin/`
  - `CaseDrawing.cs` -- `DrawingWidth`, `DrawingHeight`, `Case` (outline of the window), `DisplayWindow`; becomes 800 × 1610; `El531thModel.StartHeight` 760 → 790
  - `KeyPlace.cs` -- grid of rows; `Second`, `Alpha`, `Below` are read by `KeysHaveTheirSecondLabels`; the order of `All` must stay
  - `CalculatorKey.cs` -- keep `Name`, `Content`, `ClickMode.Press`, `Focusable = false`; add `IsHeld` and `IsDown`
  - `LiquidCrystalDisplay.cs` -- `Signs`, `BaseSigns`, `Segments`, `LitSegments` (7 has no `f` yet), marks, cursor; `DotMatrix.cs` stays
  - `El531thView.cs` -- empty keyboard methods; `_calculator.Display.Signs` tells ALPHA and HEX
- Patterns, neither referenced nor changed:
  - `src/Calcseum.CasioMg880.Plugin/` -- `ComputerKeyboard.cs`, `Mg880View.cs` (`_heldKeys`, `IdentifyKey`), `CalculatorKey.cs` (`IsHeld`), `LineLabel.cs` (label stretched to a box)
  - `src/Calcseum.Hp35.Plugin/KeyLabel.cs` and its project file -- fonts as `AvaloniaResource` in `Assets/Fonts`
  - `tests/Calcseum.CasioMg880.Plugin.Tests/{LookTests,KeyboardTests}.cs`
- `src/Calcseum.App/MainWindow.axaml.cs:120-129` -- passes key down and up to the view; Tab, Space, and the arrow keys arrive there too, if nothing has the focus
- `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- `KeysAreAtTheirPlaces` and `SignsDoNotOverlap` describe the old drawing; all other expectations stay
- `tests/Calcseum.SharpEl531th.Tests/Keys.cs:215` -- names of the signs in engine tests
- `scripts/package.ps1` -- already takes each plugin and all `Assets/Fonts/*.txt`
- Scratchpad `C:/Users/dimos/AppData/Local/Temp/claude/s/896697362665/scratchpad/`, never copied into the repository except the fonts: `fonts/` (three TTF, two OFL texts), `work/ph.png` (photo, 373 × 750), `work/ph_*.png` (details), `work/keys1.png`, `keys2.png` (labels of G), `work/lcd.png` (D). Rendered images go into `look/`

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.SharpEl531th/El531thCalculator.cs` and engine tests -- the sign for arc hyp -- correction of story 2
- [x] `src/Calcseum.SharpEl531th.Plugin/ComputerKeyboard.cs`, `El531thView.cs`, `CalculatorKey.cs` -- the whole table, held keys -- REQ-24
- [x] `src/Calcseum.SharpEl531th.Plugin/Assets/Fonts/`, project file, label drawing -- fonts with licences; labels stretched to their box -- REQ-25
- [x] `CaseDrawing.cs`, `KeyPlace.cs`, `CalculatorKey.cs`, `Paint.cs`, `El531thModel.cs` -- case, keys, arrow cross, labels -- REQ-25
- [x] `LiquidCrystalDisplay.cs` -- signs, dots, slanted digits, cursor -- REQ-25
- [x] `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- `KeyboardTests`, `LookTests`; each row of the matrix but the package -- proof
- [x] `README.md`, `el531th-behaviour.md` -- model complete, computer keys, fonts and their licence; the note "Signs of the display" is outdated -- documentation

**Acceptance Criteria:**
- REQ-25: WHEN a rendered image lies beside the photo, each key edge shall be within 7 units of it.
- REQ-25: The plugin shall contain no bitmap, and each font shall have its licence beside it.
- REQ-24: WHEN Tab, Space, or an arrow key is pressed, the app shall press only the calculator key and move no focus.
- INV-4: `src` outside of the two EL-531TH projects shall have no change.
- REQ-27: WHEN `scripts/package.ps1` ends, the unpacked app shall start the EL-531TH.

## Implementation Notes

- `el531th-look.md` was corrected first where the comparison with the photo showed a difference: the places of = and of the row of 0, the width of the dark field around the arrow keys, the 1 without a foot.
- The digit 1 is drawn as our own shape, because the one in the font has a foot.
- The keys do not use the layout rounding of Avalonia; it moved their edges by up to 0.7 units.
- The tests find labels, signs, and segments in the rendered pixels, so they do not repeat the drawing code.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Evidence | Route |
|---|---|---|---|
| The triangle of the cursor runs into the high strokes and time marks of the lower line | medium | `LiquidCrystalDisplay.cs`: the triangle ends at y 102, the high stroke begins at y 101 and the ring of ° at y 100.5. With `100+1234567` both stand at x 243–248, and the engine shows the cursor and the grouped number together during an entry. | patch: the triangle ends above the marks; `el531th-look.md` first |
| `CLAUDE.md` still says that the EL-531TH is in progress | low | True, and the README now says that it is complete. The fix edits an agent-context file. | defer |

## Design Notes

- Fonts instead of lines: about 110 labels, many in a serif italic, which even strokes cannot match. The outline of a text is scaled to the measured box, so the metrics of the font do not matter. Avalonia ignores the weight axis of variable fonts for shapes, so the files are static.
- E is the only key that depends on the state: log if the signs contain ALPHA or HEX, otherwise Exp.
- The keyboard repeats about 15 lines of the MG-880. It stays repeated: sharing them would change the contract and finished models.
- An arrow key's control is its bounding box; only the drawn shape should take a click, so the case can be dragged beside it.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package with all four plugins

**Manual checks:**
- Rendered image beside the photo and D, also at the normal size: same proportions, arrangement, and colours; small labels are readable.
- By a person at the end, in the package: compare the look, drag and scale, calculate from the computer keyboard.
