---
title: 'Users calculate and tell the time on a Casio CFX-400 in the browser'
type: feature
ticket: '6'
created: '2026-12-29'
status: built
baseline_revision: '791e802f0f39e70580454540b743b2ded518c819'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-behaviour.md', '_bmad-output/epic-casio-cfx400/cfx400-look.md', '_bmad-output/epic-casio-cfx400/tickets/story-users-calculate-and-tell-the-time-on-a-casio-cfx-400-in-the.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-23, REQ-24, REQ-25, INV-1, INV-2, INV-3, INV-4

**Problem:** The web version has no CFX-400; the watch exists only on the desktop.

**Approach:** Port the C# engine and the drawing of the plugin to `models/cfx-400` in the repository `calcseum-models`, with all five modes, the computer keyboard, and the state kept by the browser. In Calcseum, only `models.json` and documents change.

## Boundaries & Constraints

**Always:**
- INV-1: no scan, photo, or logo; "Calcseum" stands in the place of the logo.
- INV-2: each test case names its source, the same as in C#.
- INV-3: the engine knows no page, sound device, clock, or storage; it gets both times and reports its tones.
- INV-4: `web/src` gets no code for the CFX-400.
- Decisions 2026-12-29: storage name `cfx-400.state`; with two windows, the last change stays; a hidden page counts as not shown, and no alarm is made up; for a finger, B has an area of 42 × 38 units; a sleep of the computer is up to the browser and not tested.
- Same displays, own choices, colours, and measures as on the desktop.

**Never:**
- Any audible sound, the menu entry `Sound`, or `SoundOutput` (story 8).
- Changes to the desktop app, `tests/cases`, `shared/calcseum.js`, the messages, or other web models.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-25 | Shared cases | all of `cfx-400.json` | the listed displays and tones | the error names the case |
| REQ-25 | Copy | missing, or one display changed | the check fails | none |
| REQ-24 | Calculation | `10−7×[(]3+6[)]=` by mouse, touch, computer keyboard | `-53.` | none |
| REQ-24 | Modes | C five times from the time | `C1`, `C2`, `AL`, `ST`, the time | none |
| REQ-10 | Hold | B held 2 s, in each of the three ways | the seconds flash | menu opened meanwhile: B is up, no setting |
| REQ-14 | Clock set | back 1 h while the stopwatch runs 60 s | `0:01 00`, `00` | none |
| REQ-09, REQ-14 | Hidden page | 60 s, stopwatch running | the present time; 60 s more | none |
| REQ-24 | Alarm while hidden | the alarm minute begins while hidden for 3 s | no alarm in the engine: the next key acts as usual | none |
| REQ-16 | Light | L held and released in the time mode, in each of the three ways | lit while held | none |
| REQ-17 | Reload | alarm 7:30 on, 24 hours, memory 5, clock 5 min ahead | all as before | none |
| REQ-18 | Damaged state | `abc`; a value missing; memory of 13 digits | a new watch | no message |
| REQ-17 | Storage refused | throws on reading, on writing, on access | works, keeps its values until the page is closed | no message |
| REQ-20 | Window | 360 × 640; 1920 × 1080 | the whole watch; at most 600 high | none |
| REQ-24 | Area of B | the case at the edge of its area: finger; mouse | B is pressed; nothing | none |
| REQ-21 | Computer keyboard | each line of the table; Ctrl+C | its key; nothing | none |
| REQ-24 | Label | the watch in the showcase | `Casio CFX-400, 1985`, author, version, address | none |

</frozen-after-approval>

## Code Map

`C` = `src/Calcseum.CasioCfx400`, `P` = `src/Calcseum.CasioCfx400.Plugin`, `T` = `tests/Calcseum.CasioCfx400.Tests`, all in Calcseum and read only. `W` = `../calcseum-models`.

- `C/*.cs` -- the engine to port, one module for each class with the same name; `BigInteger` becomes `bigint` (as in `W/models/el-531th/el531th-functions.ts`). Mind: `bigint` division cuts toward zero as in C#; JavaScript `%` and `Math.round` differ from the C# rounding only for negative ties
- `T/Keys.cs` -- the notation of the steps, the tones, and the start states; `T/*Tests.cs` -- the engine cases beside the file
- `P/Cfx400View.cs` -- time, hold of B (2 s), end of the mode name (1 s), flashing (1 s, dark in the second half), when the state is written
- `P/KeyPlace.cs`, `P/ComputerKeyboard.cs`, `P/{CaseDrawing,CalculatorKey,KeyLabels,LabelPart,LiquidCrystalDisplay,SegmentCharacter,Paint}.cs` -- the drawing; `CaseDrawing.Origin` moves x by 22; `tests/Calcseum.CasioCfx400.Plugin.Tests/{LookTests,DisplayLookTests}.cs` -- its places and colours
- `W/models/hp-48gx/{label-part.ts,extract-glyphs.py,Label.svelte}` -- a port of the same label helpers with Arimo and Tinos: the starting point
- `W/models/mg-880/{Mg880.svelte,main.ts,index.html,high-score.ts,shared-cases.ts,page.ts,operation.e2e.ts}` -- held keys, frames, visibility, storage, test helpers (`setHidden`, `locate`, `sendKey`)
- `W/models/hp-35/operation.e2e.ts` -- `page.clock` in a frame; `W/models/hp-48gx/look.e2e.ts` -- held touches
- `W/shared/sound/tone.ts` -- `Tone`, `createSteadyTone`, `silence`: only types and data for the engine
- `W/tests/shared-cases.test.ts` -- compares the copies; its first list names those that must exist
- `web/public/models.json`, `README.md` (status, overview, table, CFX-400, web version, list of models), `BUILD.md` lines 53 and 138; `W/README.md` (table, tests, copies, list, fonts)

## Tasks & Acceptance

**Execution** (tasks 2 and 3 at the same time, by two agents, after task 1):
- [x] 1. `W/models/cfx-400/{key,display}.ts` -- keys (`Digit0`–`Digit9`, `Point`, `Add`, `Subtract`, `Multiply`, `Divide`, `Equals`, `B`, `C`, `L`, `A`) and the display records of `Cfx400Display.cs` -- what both parts share
- [x] 2. `W/models/cfx-400/` engine, `cases/cfx-400.json` (copy), `shared-cases.ts`, `display-text.ts`, `*.test.ts`; `W/tests/shared-cases.test.ts` (name the copy) -- the engine with all cases of `T`
- [x] 3. `W/models/cfx-400/` drawing: `extract-glyphs.py`, glyphs with licences, labels, places, segments, `*.svelte` for case, key, and LCD, `computer-keyboard.ts`, unit tests of places, colours, segments, and keys -- the look
- [x] 4. `W/models/cfx-400/{Cfx400.svelte,main.ts,index.html,state-store.ts,wall-clock.ts}` -- joins both, with the unit tests of the storage -- the model
- [x] 5. `web/public/models.json` -- name, year `1985`, address `…/cfx-400/`, width 384, height 425, startHeight 600 -- the list
- [x] 6. `W/models/cfx-400/{page.ts,operation.e2e.ts,look.e2e.ts}` -- the browser rows of the matrix -- proof
- [x] 7. READMEs of both repositories and of the model, `BUILD.md`, `cfx400-behaviour.md` (Web version: the own choices below) -- the web CFX-400, without sound for now -- documentation

**Acceptance Criteria:**
- REQ-25: Each engine case in the test code of `T` shall have a TypeScript test with the same source; only `EngineHasNoStateOfItsOwnBeyondEachCalculator`, which reads .NET types, may become a check of two watches side by side.
- REQ-20: The web CFX-400 shall show each label, segment, and mark at the place and in the colour that the plugin tests check.
- REQ-23: `licences.txt` of the built site shall contain the licences of Arimo and Tinos.
- INV-4: `git diff` of Calcseum shall show only `models.json` and documents.

## Implementation Notes

- Baseline of `calcseum-models`: 6d982dcee3bdcb4262ec4ec3b5ef60462c39af7d.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| Five tests in `operation.e2e.ts` and `state-store.test.ts` name no source | low | patch | Read: three have no comment, two only a requirement number. INV-2 asks for a source; the sources are in `cfx400-behaviour.md`. |
| `shows each day and each mode name differently` checks no geometry, unlike `DayAndModeNameStayInTheirFields` | low | patch | Read: it compares only segment names; `MO` is in no geometry check, and `adef` for the `C` is missing. The drawing itself equals the C# one. REQ-20. |
| `tests/guide.test.ts` does not check the links of the new README | low | patch | Read: the list names the README of each other calculator model. No link is broken today. |

## Design Notes

- **Interface:** `new Cfx400Watch(computerTime, kept, onTone)`, `setComputerTime(time, isShown = true)`, `setRunningTime(time)`, `press`, `hold`, `release`, `endModeName`, `display`, `kept`, `currentTone`. All times are numbers in milliseconds.
- **Computer time:** the local wall clock written as if it were UTC (`Date.UTC(date.getFullYear(), …)`), as the C# `DateTime` has no zone. So the difference is a whole number of milliseconds, far below 2⁵³, and a change to summer time is a jump as on the desktop.
- **Hidden page:** `isShown = false` makes any step a jump. The page passes it once at the return, so that an absence below 5 s starts no alarm. An alarm that began before runs on by its 20 s. When the page is hidden, all held keys go up, so B starts no setting meanwhile.
- **State:** the JSON of the desktop with the same names and limits, but `difference` in milliseconds; it must be a whole number. It is written after a key that changed it. A failed write goes unnoticed.
- **Frames:** `requestAnimationFrame` drives time, name, hold, and flashing; each key passes the time first, so that it counts at its press. `performance.now()` is the running time.
- **Area of B:** a transparent rectangle x −20 to 22, y 41 to 79 under the other keys, which takes only `pointerType === 'touch'`. The mouse keeps the 30 × 24 of the desktop.
- **Held finger:** the keys have `touch-action: none` and suppress `contextmenu`, because a long press or a small move would else cancel B or L.
- **`display-text.ts`** writes the display in the notation of the shared cases. It is the label for screen readers and what all tests compare.
- **Repetition:** the label helpers and glyphs are repeated in the folder, as in every model there; a model stands on its own. `shared` stays unchanged.
- Version `1.0.0`; story 8 raises it. The menu has no entries yet.

## Verification

**Commands:**
- in `../calcseum-models`: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/cfx-400 tests --project=chromium` -- expected: all pass
- in `web`: `npm test` -- expected: all pass, in three browsers
- by hand once: change a display in the copy, and remove the copy; `npx vitest run tests/shared-cases.test.ts` -- expected: fails both times
- no C# tests: no code there changes, and no C# test reads the documents

**Manual checks (a person):**
- Calculate, step through the modes, take a split time, set the clock and the alarm on a computer and a phone; reload; compare the drawing with the desktop app.
- Order: push Calcseum first, then `calcseum-models`, and watch its run on GitHub.
