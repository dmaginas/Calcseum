---
title: 'Users operate a calculator that looks like an MG-880'
type: feature
ticket: '4'
created: '2026-12-23'
status: built
baseline_revision: '7b8d41cc883aaf54eb9399c7ba7efc313d6d0504'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-mg880/mg880-look.md', '_bmad-output/epic-casio-mg880/mg880-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-20, REQ-21, REQ-22, REQ-23, INV-1, INV-2, INV-4

**Problem:** The MG-880 calculates, plays, and sounds, but its drawing is a plain placeholder, and only AIM and FIRE work on the computer keyboard.

**Approach:** Draw it as vector graphics from the measurements in mg880-look.md, and extend its computer keyboard to all 23 keys.

## Boundaries & Constraints

**Always:**
- INV-1: no photo, video, scan, or logo of the original in the repository.
- INV-2: each test names its source: mg880-look.md, a section of mg880-behaviour.md, or "own choice".
- INV-4: the app contains no code for a specific model.
- Positions, sizes, and colours come from mg880-look.md. If the comparison with the photos shows an error there, correct the document first.
- Decided: "Calcseum" in place of the logo; the other plain labels as on the original; own simple drawings for the badge and the melody sign.
- All labels are drawn as lines, so the plugin needs no font.

**Never:**
- A change of the engine, the sound, the app, `Calcseum.Plugins`, the HP-35, or the Datamath.
- The switch on the computer keyboard; computer keys beyond the table in mg880-behaviour.md.
- Drawing or keyboard code shared between plugins.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-20 | Each key of the table | also number pad, `,`, `=`, Enter; letters in upper and lower case | the same as a click on the calculator key | none |
| REQ-20 | Game | G, then `.` and `+` | starts and can be played without the mouse | none |
| REQ-20 | Melody mode | a digit held, then released | its note until the key goes up | none |
| REQ-20 | Song | G twice in the melody mode | starts, then stops | none |
| REQ-20 | No assignment | Q, Space, Escape; G or 5 with Ctrl or Alt | nothing changes | ignored |
| REQ-20 | Key held down | the system repeats it; focus lost | counts once; goes up | repeats ignored |
| REQ-21 | Arrangement | the model appears | 23 keys, switch, and LCD at the measured places, inside the case, without overlap | none |
| REQ-21 | Characters | 0 to 9, `E`, `n`, `≡`, `=`, `-`, blank, point, at positions 1 and 8 | the measured slanted segments; 7 with four | none |
| REQ-21 | Signs | `GAME OVER`, M, K | each at its place, without touching the digits | none |
| REQ-21 | Switch | click on each oval and each third of the slot | slider and mode at this position | none |
| REQ-21 | Beside the switch | press between the ovals and the slot | the switch stays; the case can be dragged there | none |
| REQ-21 | Labels | the front | each label of mg880-look.md at its place; no manufacturer name | none |
| REQ-22 | Only the calculator | click beside the outline, drag, scale, minimize, close; to the HP-35 and back | as with the HP-35; each with its own outline | none |
| REQ-23 | Package | unpacked zip file | `plugins/casio-mg-880`; starts with `--model "Casio MG-880"` | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-casio-mg880/mg880-look.md` -- all measurements and colours
- `src/Calcseum.CasioMg880.Plugin/CaseDrawing.cs` -- plain case; `Case` is the outline of the window; the area 680 × 1140 and `StartHeight` 558 stay
- `src/Calcseum.CasioMg880.Plugin/KeyPlace.cs`, `CalculatorKey.cs` -- grid, labels, pressed look; keep `Content`, `Name`, `Released`, `IsHeld`: tests and notes use them
- `src/Calcseum.CasioMg880.Plugin/LiquidCrystalDisplay.cs` -- `Segments`, `LitSegments` (7 has no `f` yet), signs
- `src/Calcseum.CasioMg880.Plugin/ModeSwitch.cs` -- three equal areas; `FindArea` is used by `WindowDriver.ClickSwitch`
- `src/Calcseum.CasioMg880.Plugin/ComputerKeyboard.cs` -- only the point and +; `Mg880View` already handles held keys, repeats, and release for every key, so it needs no change for the keyboard
- `src/Calcseum.CasioMg880.Plugin/Paint.cs` -- `DrawLabel` uses a system font; goes away
- `src/Calcseum.Datamath.Plugin/{LineLabel,ComputerKeyboard,CaseDrawing}.cs` -- patterns; do not reference or change
- `tests/Calcseum.CasioMg880.Plugin.Tests/` -- `WindowDriver`, `TestedModel`, `Mg880WindowTests`, `SoundWindowTests`; keep their expectations
- `tests/Calcseum.Datamath.Plugin.Tests/{LookTests,OperationTests}.cs` -- patterns for tests of pixels and keyboard
- `scripts/package.ps1` -- already takes and checks each plugin; do not change
- Photos for the comparison: `C:/Users/dimos/AppData/Local/Temp/claude/s/467651609511/scratchpad/photos/` (`k002_r.png` = K, `w1_r.png` = W, both straightened to 1360 × 2280), `.../scratchpad/vid/b2.png` = B; never copy them into the repository. Rendered images go into `.../scratchpad/look/`

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioMg880.Plugin/ComputerKeyboard.cs` -- the whole table -- keyboard
- [x] `src/Calcseum.CasioMg880.Plugin/` line labels, `CaseDrawing.cs`, `KeyPlace.cs`, `CalculatorKey.cs`, `Paint.cs` -- case, labels, badge, frames, and keys as measured -- the look
- [x] `src/Calcseum.CasioMg880.Plugin/LiquidCrystalDisplay.cs` -- slanted digits, four segments for the 7, signs as lines -- the display
- [x] `src/Calcseum.CasioMg880.Plugin/ModeSwitch.cs` -- ovals, lines, slot, slider, and their click areas -- the switch
- [x] `tests/Calcseum.CasioMg880.Plugin.Tests/` -- each row of the matrix but the package -- proof
- [x] `README.md` -- the model is complete; keyboard table; the switch; "mouse is needed for most keys" and "plain" are wrong now -- documentation

**Acceptance Criteria:**
- REQ-21: The plugin shall contain no bitmap and no font file.
- REQ-21: WHEN a rendered image lies beside K and W, each key centre shall be within 7 units of both.
- INV-4: `src` outside of `Calcseum.CasioMg880.Plugin` shall have no change.
- REQ-20: All earlier tests shall pass with unchanged expectations of behaviour.
- REQ-23: WHEN `scripts/package.ps1` ends, the unpacked app shall start the MG-880.

## Implementation Notes

- mg880-look.md was corrected during the build: the bars of = are 13.5 apart instead of 15; widths of the labels, some radii, and the colours of the slider and of GAME beside CAL were added.
- The slider is lighter than in the photos, so that its position is visible at the normal size (own choice).
- Key centres in the rendered image: at most 2.5 units from K and 6.3 from W.
- The unpacked package starts the MG-880 with a window that is cut to its outline. Dragging and playing in it are left to the user.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): medium 0, low 4, false 0, maybe-false 0.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | The height of ÷ and its dots are not in mg880-look.md, but the test names it as the source | low | patch | True: the document had only the width; INV-2 needs the source. |
| 2 | The corner radii of the LCD frame, the slider, and the point are not in mg880-look.md | low | patch | True: they were only in the code. |
| 3 | No test clicks beside the outline or sees the window move | low | rejected | True for the MG-880, but both belong to the app, which is unchanged: `WindowTests` checks the outline for each model, and a window without a screen can be neither cut nor dragged. The plan has the check of the real window under Manual checks. |
| 4 | Several colours of the table are tested only by brightness or not at all | low | patch | True: a wrong label, segment, slider, or edge colour would pass. The constants in the code are correct. |

## Design Notes

- Small letters, key labels, and the signs of the LCD come from one small set of line shapes, scaled in width and height. The original has even strokes, so lines match it without a font and its licence.
- The keyboard repeats about 15 lines of the Datamath plugin. It stays repeated: sharing them would change the contract and two finished models.
- The control of the switch covers ovals and slot, but only these take a click; a transparent rectangle over all of it would block dragging.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package with all three plugins

**Manual checks:**
- Rendered image beside K, W, and B: same proportions, arrangement, and colours, also at the normal size.
- By a person at the end, in the package: compare the look, drag and scale, play a round from the computer keyboard.
