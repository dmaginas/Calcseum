---
title: 'Users see an HP 48GX true to the device in the browser'
type: feature
ticket: '14'
created: '2026-12-27'
status: built
baseline_revision: '8f02a54c724b41ff08de535f22709c67a7c15d50'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-look.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md', '_bmad-output/epic-web-version/epic-web-version.md', '_bmad-output/epic-hp-48gx/tickets/story-users-see-an-hp-48gx-true-to-the-device-in-the-browser.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-15, REQ-16, REQ-30, REQ-08, INV-1, INV-4, INV-5

**Problem:** The web HP 48GX of story 7 has a plain drawing with system fonts and no computer keyboard, so it neither looks like the device nor can be typed on.

**Approach:** Port the desktop drawing of story 3 (case, display, keys, labels, annunciators, pressed key) and its computer keyboard to `models/hp-48gx` in calcseum-models, with labels as font outlines, a touch area as on the HP-35, and update the documents of both repositories.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, scan, photo, logo, or font file; labels are outlines of Arimo and Tinos (SIL OFL) with their licence files. INV-4: no code for the HP 48GX in the web app of Calcseum; there only `README.md` changes. INV-5: documents name no place to get ROMs and say the user needs the right to use the file.
- The drawing follows hp48gx-look.md and the desktop drawing of story 3; a difference between the two is a defect of one of them, named in the report.
- "Calcseum" stands in place of the logo; the picture above 128K RAM is left out.
- Tests with a ROM read `roms/gxrom-k` of Calcseum and are skipped without it.

**Never:**
- No change of the engine of story 7, the menu entries, the notice text, the engine line, `shared/`, the desktop plugin, the other web models, or the web app beyond `README.md`.
- Not here: contrast by ON with + and −, the back, card slots, sound and kept memory (story 8), files and cards (stories 9, 10), `Remove ROM file` for an invalid file (story 15).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-15 | Measures | Case, display, 49 keys | Places, sizes, colours of hp48gx-look.md | – |
| REQ-15 | Labels | Labels on and beside the keys, front | Each label at its place, in its colour; "Calcseum", no picture above 128K RAM | – |
| REQ-15 | Click | Click on each of the 49 keys; click in a gap | The key goes down; a click in a gap presses nothing | – |
| REQ-15 | Touch | Touch in a gap | The nearest key goes down | – |
| REQ-15 | Pixels | Own pictures | Each of the 131 × 64 pixels is a square of the same size | – |
| REQ-15 | Annunciators | Each annunciator alone | Its sign at its place | – |
| REQ-15 | Pressed | A key held by mouse, touch, or computer key | Drawn pressed until released | – |
| REQ-16 | Keyboard | Each line of section 6; letters in both cases; digits also on the number pad | The matching key goes down and up | – |
| REQ-16 | Held and several | Esc held, C pressed, both released (ROM) | The empty stack (UG 5-16) | – |
| REQ-16 | Typed | `4.7 Enter 2.1 W` only from the keyboard (ROM) | `25.7872779682` (UG 3-2) | – |
| REQ-16 | Ignored | An unknown key; Ctrl+C; Alt or Meta with a key | Nothing goes down | Silent |
| REQ-16 | Lost keyboard | A key held, then the page loses focus or the menu opens | All keys are up | – |
| REQ-08 | No ROM | No valid ROM file | The notice fits into the new display | – |
| REQ-30 | Documents | READMEs of the model, of calcseum-models, of Calcseum; built site | Operation, computer keys, ROM file; what it can do so far; `no-roms` passes | – |

</frozen-after-approval>

## Code Map

calcseum-models (`d:/Develop/calcseum-models`), folder `models/hp-48gx`:
- `drawing.ts` -- measures of the plain drawing (808 × 1797, `displayArea`, `pixelSize`, `annunciatorTop`, `toPercent`); extend with the parts of look.md; places stay
- `key-places.ts` -- `KeyPlace {key, area, label, cap}`, `gap`, rows; add `touchArea` as `models/hp-35/key-places.ts:19-20,63-85` (opening plus half the gap to each neighbour)
- `CaseDrawing.svelte`, `CalculatorKey.svelte`, `LiquidCrystalDisplay.svelte` -- replace the plain look; keep `data-key`, `data-down`, `data-pixels`, `data-annunciators`, `data-annunciator`, `role=img "Display"`, group "HP 48GX", and the notice lines (`LiquidCrystalDisplay.svelte:17`)
- `Hp48gx.svelte` -- `held` map and `changeHeld` (102-119) stay; fill the stubs `pressComputerKey`/`releaseComputerKey` (44-47) as `models/el-531th/El531th.svelte:30-37` (ignore `repeat`, release all on Meta); `releaseHeldKeys` (49) stays
- `main.ts` -- `connect()` hooks already route keys and `releaseAll` (blur and the app's `release` message, `shared/calcseum.js:84-92`); keep
- `page.ts`, `rom.e2e.ts` -- test helpers and ROM skip (`rom.e2e.ts:156-157`)
- `README.md` (3-8 intro "plain drawing", 20 ROM file) -- add operation and computer keys
- Patterns, copied per model: `models/el-531th/{label-part.ts, Label.svelte, key-labels.ts, front-labels.ts, key-shapes.ts, computer-keyboard.ts, look.e2e.ts, operation.e2e.ts}`; `models/hp-35/{CalculatorKey.svelte:54-62 touch-area, operation.e2e.ts:135-153 gap touch via CDP, *.glyphs.ts, *.glyphs.licence.txt}`; `extract-glyphs.py` (uv + fontTools) makes `*.glyphs.ts` from fonts in a Calcseum plugin's `Assets/Fonts`
- `licences.ts` -- fails the build on any font file; reads each `*.glyphs.ts` with its `.glyphs.licence.txt`
- `no-roms.ts` -- runs in `buildStart`; unchanged
- root `README.md:13` -- table row of the HP 48GX

Calcseum (`d:/Develop/Calcseum`), the source to port, read only:
- `src/Calcseum.Hp48gx.Plugin/` -- `CaseDrawing.cs`, `KeyPlace.cs`, `CalculatorKey.cs` (radii 18/14, edge 3, travel 3, `ICustomHitTest`), `LiquidCrystalDisplay.cs` (area 87,175,638,357; origin 13,41; pixel 4.636; tolerance 0.01; annunciator at 230), `KeyLabels.cs`, `FrontLabels.cs`, `LabelPart.cs`, `ComputerKeyboard.cs`; fonts `Assets/Fonts/{Arimo,Tinos}*` with `Arimo-OFL.txt`, `Tinos-OFL.txt`
- `tests/Calcseum.Hp48gx.Plugin.Tests/{LookTests,DisplayTests,KeyboardTests}.cs` -- the checks and their sources to mirror
- `README.md:345,351` (web HP 48GX "plain drawing without the computer keyboard"), `:259` ("Still missing is the web version", outdated), `:425` (font licences of the web version)
- `web/src/App.svelte:132-149` -- the app passes keys to the model and takes Esc only while its menu or a notice is open; it prevents the default only for `isCalculatorKey` (`web/src/messages.ts:37-38`), so arrows, PageUp/PageDown, Home may keep their browser default; the page does not scroll (look tests), so this is accepted, no app change

## Tasks & Acceptance

Two parts can be built at the same time; they meet only in `Hp48gx.svelte` (part B owns the two keyboard functions, part A everything drawn).

**Execution:**
- [x] Part A `models/hp-48gx/{arimo,tinos}*.glyphs.ts` + licences -- extract the glyphs used by the labels from the plugin fonts -- outlines, no font file
- [x] Part A `models/hp-48gx/{drawing.ts, key-places.ts, key-labels.ts, front-labels.ts, label-part.ts, Label.svelte}` -- port measures, places, touch areas, and labels from the plugin
- [x] Part A `models/hp-48gx/{CaseDrawing,CalculatorKey,LiquidCrystalDisplay}.svelte` -- the true drawing, pressed key, touch area, whole-pixel display, annunciator shapes, notice in Arimo outlines
- [x] Part A `models/hp-48gx/look.e2e.ts` (+ `page.ts`) -- measures, colours, labels, front, pixels, annunciators, pressed key, clicks, gap touch, fit at 360×640, 1024×600, 1920×1080, notice fits
- [x] Part B `models/hp-48gx/computer-keyboard.ts` + `computer-keyboard.test.ts` -- port `ComputerKeyboard.cs`; unit-test each line of section 6, both cases, number pad, Ctrl/Alt/Meta, unknown keys
- [x] Part B `models/hp-48gx/Hp48gx.svelte` -- fill `pressComputerKey`/`releaseComputerKey`
- [x] Part B `models/hp-48gx/operation.e2e.ts` -- each key of section 6 down and up; held and several; Ctrl+C; blur and menu release; ROM: `4.7 Enter 2.1 W`, Esc+C
- [x] Part B `models/hp-48gx/README.md`, root `README.md` of calcseum-models, `README.md` of Calcseum (259, 345, 351, 425) -- operation, keys, ROM file, what it can do so far

**Acceptance Criteria:**
- REQ-15: WHEN the web HP 48GX and the desktop plugin are shown at the same height, a person shall see the same drawing.
- REQ-15: WHEN a person plots `'SIN(X)'` on a phone, the drawing shall be true to the device and each key hit at the first try.
- REQ-16: WHEN a person types `4.7 Enter 2.1 W` on a computer keyboard, the display shall show `25.7872779682`.
- INV-1: The files of the story shall hold no scan, photo, logo, or font without its licence.

## Implementation Notes

- Built in two parts at the same time. Differences of hp48gx-look.md to the desktop drawing, where the port follows the desktop: the right-shift field starts at y 1512.5 (look.md 1512); the recess is a strip 94,169,627 with a shadow of spread 12 (look.md 75–745 × 157–570). The recess blur is 5 with spread 12, because the strength of the Avalonia blur is not known exactly.

- Baseline of calcseum-models: `49806d4eb3f6e84be02df96c1045ad42324f2e1a` (the frontmatter holds the one of Calcseum).

## Plan Change Log

- 2026-12-27, while building: the first note on whole pixels (shrink the drawing to the largest whole scale) would halve the drawing at the start size (348 × 775) and on a 1920 × 1000 screen; the note now follows hp48gx-look.md and the desktop (a tolerance of 1 %).

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `computer-keyboard.ts`: 'ı' and 'ſ' press I and S | low | patch | `toUpperCase()` makes them Latin capitals; `ComputerKeyboard.cs` takes only a–z, A–Z. Fixed: only ASCII characters count |
| Whole pixels only within 1 % of a whole number (matrix row Pixels) | medium | owner decision | The first design note would halve the drawing at the start size; the code follows hp48gx-look.md L16 and the desktop. The change of the note was made while building, so the owner confirms it |
| Recess blur 5 is not the Avalonia blur 12 literally | low | rejected, manual check | Avalonia's blur strength is not a Gaussian sigma; no test can compare it; the person compares the recess edge beside the desktop |
| Execution boxes not ticked | – | rejected | Bookkeeping, no defect of the code; ticked now |
| Arimo licence says "Copyright 2026", the font says 2020 | medium | defer | Byte copy of the plugin's `Arimo-OFL.txt`; the font's name table (ID 0) says 2020; the plugin may not change in this story |
| README table: ⬅ instead of ⇐ for Backspace | low | rejected | Copies hp48gx-behaviour.md section 6 word for word; no user meets it |

## Design Notes

- Port numbers literally from the C# sources; keep their names, so that a difference to the desktop is easy to find. Copy per model as the other web models do; no shared drawing code.
- Whole pixels: as on the desktop (look.md L16, `LiquidCrystalDisplay.cs` tolerance), the drawing fills the frame; where `pixelSize × scale × devicePixelRatio` lies within 1 % of a whole number, a display pixel gets exactly that number of screen pixels and starts on a whole screen pixel, otherwise it is drawn as measured. Re-check on resize and on a change of `devicePixelRatio`. Draw the canvas at device pixels, without smoothing.
- Glyphs: only the characters the labels and the notice use; ∠, ↵, arrows, roots, signs drawn as paths as in `LabelPart.cs`.
- Mouse needs the key shape; touch also takes the touch area (HP-35 rule).
- Keyboard: Escape reaches the model while the app's menu is closed (Notes of the story), so Esc presses ON.

## Verification

**Commands:**
- calcseum-models: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-48gx tests --project=chromium` -- expected: pass; ROM tests pass with `../Calcseum/roms/gxrom-k`
- Calcseum `web`: `npm run check`, `npm run test:unit`, `npm run build` (README only) -- expected: pass

**Manual checks (if no CLI):**
- Person: web HP 48GX beside the desktop plugin at the same height; plot `'SIN(X)'` in a desktop browser and on a phone; type `4.7 Enter 2.1 W` on a computer keyboard.
