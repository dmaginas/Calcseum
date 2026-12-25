---
title: 'Users calculate on a Datamath in the browser'
type: feature
ticket: '1'
created: '2026-12-25'
status: built
baseline_revision: 'e7b19e99f4c82a842f7def1ce1104ea99bdb433f'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-users-calculate-on-a-datamath-in-the-browser.md', '_bmad-output/epic-datamath-plugins/datamath-behaviour.md', '_bmad-output/epic-datamath-plugins/datamath-look.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-05, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-25, REQ-26, REQ-27, REQ-28, REQ-29, REQ-30, REQ-31, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** Calcseum runs only as a desktop app. A web version has no app, no model folders, and no shared test cases yet.

**Approach:** A static site in `web` (TypeScript, Svelte 5, Vite) shows the complete Datamath in a drawn museum showcase. Its engine is ported by hand from C#, and both engines are tested with the same case file.

## Boundaries & Constraints

**Always:**
- INV-1: no scan, photo, logo, ROM, or foreign emulator code in the repository or the site.
- INV-2: each shared case keeps the source that it has today.
- INV-3: the engine is plain TypeScript: no Svelte, page, or global state. Exact integers (`BigInt` where a product can exceed 2^53), never binary fractions.
- INV-4: `web/src` names no model except the start model `HP-35`.
- INV-5: both engines pass the same file; no case only for one of them.
- INV-6: static files only; no request to another server.
- The texts of the page are English. It works in the current Chrome, Edge, Firefox, and Safari, also on Android and iOS.

**Never:**
- Changes to the desktop app or its engines. Of its tests, only the place of the 99 Datamath cases changes.
- Message for a failed load, memory of the last model, line about the engine (story 2). Sound, ROM file.
- SvelteKit, a UI library, a web font, a picture file in the showcase, a publication.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01 | Second model folder | added, built; removed, built | the menu offers it; then no longer | none |
| REQ-02 | Site opened | network log | the model's code is a file of its own, requested after the app started | none |
| REQ-05 | Menu button | click or tap | `TI-Datamath`, marked as current, and `Licences` | none |
| REQ-26 | HP-35 missing | models `B`, `A`; built site | `A`; the Datamath | none |
| REQ-08, REQ-31 | Windows | 360×640, 1024×600; 1920×1080 | whole calculator, 830:1460, no scrolling; exactly 715 high | none |
| REQ-30 | Label | 360×640, 1920×1080 | `TI-Datamath`, `1974`; does not cover the calculator | none |
| REQ-09 | Mouse, touch | each of the 19 keys; two quick taps on 5 | counts once, when it goes down, and is drawn down; `55.` | right button: nothing |
| REQ-09 | Switch by touch | edge of its 44 pixels at 360×640 | the switch moves, no key is pressed | none |
| REQ-10 | Computer keyboard | each row of the table in datamath-behaviour.md | the calculator key of the desktop app | with Ctrl, Alt, Meta: nothing; the browser keeps its shortcut |
| REQ-10 | Held key | repeated keydown; the window loses the focus | counts once; goes up | none |
| REQ-10 | Menu opened by its button, closed, then Enter | — | = is pressed, the menu stays closed | none |
| REQ-11, REQ-12 | Shared file | all 99 cases, 3 of them with all nine positions | both engines show each display | a wrong display fails both |
| REQ-12 | Switch | start; `5+`, OFF, a digit, ON | `0.`; dark; dark; `0.` without the sum | none |
| REQ-29 | Built folder | served from the root and from a subfolder | the Datamath calculates | none |
| REQ-27 | Built folder | `licences.txt` | licence text of each library whose code is in the site | the build fails if one is missing |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Datamath/{DatamathCalculator,DatamathNumber,NumberEntry,DatamathKey}.cs` -- the engine to port one to one. C# and `BigInt` divide alike, toward zero
- `src/Calcseum.Datamath.Plugin/{CaseDrawing,KeyPlace,LineLabel,CalculatorKey,SevenSegmentDisplay,PowerSwitch}.cs` -- all paths, places, and colours; the path strings are valid SVG. Gradients run across the box of the shape. A glyph is one path, so that its glow does not add up
- `src/Calcseum.Datamath.Plugin/{DatamathView,ComputerKeyboard}.cs` -- held keys by the place of the key, not its character; OFF drops the engine
- `src/Calcseum.App/MainWindow.axaml.cs` -- opening the menu and losing the focus release the held keys
- `tests/Calcseum.Datamath.Tests/{DatamathCalculatorTests,Keys}.cs` -- 96 cases `source, steps` and 3 of `DisplayHasNinePositions`; `Keys` has the notation. `CalculatorsAreIndependent` stays
- `tests/Calcseum.Datamath.Plugin.Tests/{LookTests,OperationTests}.cs` -- pattern and measures for the browser tests
- `src/Calcseum.App/Assets/calcseum.png` -- own icon, usable as favicon; do not copy it
- `BUILD.md`, `README.md` (`package.ps1` reads two paragraphs at its end: keep them), `CLAUDE.md`, `.gitignore`

## Tasks & Acceptance

**Execution:**
- [x] `tests/cases/datamath.json`, `tests/Calcseum.Datamath.Tests/` -- move the 99 cases by script and compare them with the old ones; the C# tests read the file -- REQ-11
- [x] `web/` (`package.json` with lock file, `vite.config.ts`, `tsconfig.json`, `index.html`), `.gitignore` -- project with relative paths (`base: './'`) -- REQ-29
- [x] `web/models/datamath/{calculator,number,number-entry,key}.ts` with tests -- port of the engine, tested with the shared file -- REQ-12
- [x] `web/src/{main,models,model}.ts`, `web/src/App.svelte`, `web/models/datamath/{model.json,index.ts}` -- models found by the build, code loaded on demand, choice of the start model -- REQ-01, REQ-02, REQ-26
- [x] `web/models/datamath/` -- drawing, keys, switch, and computer keyboard -- REQ-07, REQ-09, REQ-10
- [x] `web/src/{Showcase,Menu}.svelte` -- showcase, label, size, menu -- REQ-05, REQ-08, REQ-28, REQ-30, REQ-31
- [x] `web/vite.config.ts` -- `licences.txt` in the build -- REQ-27
- [x] `web/tests/`, `web/models/datamath/*.e2e.ts`, `web/playwright.config.ts` -- browser tests of the matrix and the look on the built site -- all
- [x] `BUILD.md`, `README.md`, `CLAUDE.md` -- build, test, upload, use; the command for the web tests -- REQ-25

**Acceptance Criteria:**
- REQ-07: The web app shall draw the parts at the places, in the sizes, and in the colours of datamath-look.md, tested by pixels as in `LookTests`.
- REQ-28: The page shall show a light back wall, a white plinth, a soft shadow, and edges of glass, all drawn.
- REQ-25: BUILD.md shall contain each command from a fresh clone to a tested site that opens on a phone in the same network.
- INV-6: WHILE the user calculates, the page shall send no request; an automated test checks it.
- `dotnet test Calcseum.slnx` shall pass.

## Implementation Notes

- TypeScript 6, not 7: svelte-check supports 7 only as an experiment.
- `web/licences.ts` holds the build plugin, so that its rules have unit tests. It takes the two paragraphs about name and independence from the README, as `package.ps1` does.
- REQ-01 is tested on a copy of `web` in `web/.test-sites`, built once with `web/tests/second-model` and once after its removal.
- The reflection of the glass lies behind the calculator, so that it does not change its colours on a phone.
- The switch takes touches on 156 × 160 units (x 0–156, y 90–250), about 55 pixels wide at 360 × 640.

- The user relaxed the rule for the run of all desktop tests on 2026-12-25, for later web stories only; CLAUDE.md has the rule.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-25): high 0, medium 2, low 2, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| A tap beside the open menu may not close it on iOS | medium | patch | Svelte lists `click` as delegated, so `.outside` has no listener of its own. The behaviour of WebKit is known, but not tried on a device. Now `pointerdown`. |
| No test notices lost cases; C# accepts an empty source | medium | patch | Neither suite counted the cases, and the story asks for an automated test. Added on both sides. |
| CLAUDE.md relaxes the run of all tests more than planned | low | patch | The user asked for it in this session. The wording lacked the exceptions for project files and for documents that a test reads; both are in now. |
| Icon missing under `npm run dev`; `server.fs.allow` without effect | low | patch | Vite rewrites relative paths of `index.html` only if the page is not opened at `/`. The setting is deleted, BUILD.md names the gap. |

## Design Notes

- **Case file:** `{ "group": "Entry", "source": "M p. 2, T", "steps": "1.2.3[1.23]" }`. The three cases with nine positions have `"display": "       -5."` in place of brackets: the whole text at the end of `steps`.
- **Two parts of a model:** `model.json` (`name`, `year`) goes into the app, because the menu and the label need it. `index.ts` is loaded on demand and offers the component, the size of the drawing, and `startHeight` 715. The component offers `pressComputerKey`, `releaseComputerKey`, and `releaseHeldKeys`, as `CalculatorView` does. A click on another model in the menu shows it; REQ-02 needs that.
- **Everything of a model is in its folder**, also its tests, so that removing the folder is enough.
- **Computer keyboard:** the app listens on the window. The menu button gives up the focus when the menu closes. While the menu is open, the calculator gets no keys. `event.repeat` never presses. Releasing Meta releases all held keys, because macOS reports no keyup meanwhile.
- **Touch:** `pointerdown` presses; `touch-action: manipulation`, so that two taps do not zoom. The switch keeps its click area for the mouse (x 56–106) and gets a wider one for touch only.
- **Size:** three rows: menu button, calculator, plinth with the label. The calculator gets the smallest of 715, the free height, and the free width × 1460 / 830, by CSS alone. The label uses the fonts of the system, so the site ships none.
- **Licences:** Vite puts small helpers of its own into the site; its licence belongs into the file too, as does that of Calcseum with the sentence that it is independent of the manufacturers.
- **Place on the server (user, 2026-12-25):** the site goes into `/products/calcseum/` and exists only in English, unlike the other pages there. The subfolder test uses this path; the build itself stays free of it (`base: './'`).
- **Browsers in tests:** Playwright runs the tests in Chromium, Firefox, and WebKit (close to Safari), the look by pixels only in Chromium.

## Verification

**Commands:**
- `dotnet test tests/Calcseum.Datamath.Tests` -- expected: all pass, 99 shared cases
- `npm ci && npx playwright install chromium firefox webkit && npm test` in `web` -- expected: types, engine, build, and browser tests pass
- `dotnet test Calcseum.slnx` -- expected: all pass, once before the commit

**Manual checks:**
- One expected display made wrong: both test runs fail; then undone.
- By the user: side by side with the desktop app, on a phone, `/` in Firefox, manual pages 7 to 18.
