---
title: 'Users run the original program of the HP 48GX in the browser'
type: feature
ticket: '7'
created: '2026-12-27'
status: ready-for-dev
baseline_revision: ''
route: 'full'
route_source: 'auto'
risk: 'high'
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md', '_bmad-output/epic-web-version/epic-web-version.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-03, REQ-04, REQ-05, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-29, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** The HP 48GX runs only on the desktop. In the browser there is no model yet, although its processor exists in `shared/saturn` (story 13).

**Approach:** Port the C# engine `src/Calcseum.Hp48gx` without cards, sound, objects, and kept state to `models/hp-48gx` of calcseum-models, on `shared/saturn`; a page in a plain drawing drives it in real time with a ROM file chosen in the menu; Calcseum lists the model.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, font file, scan, logo, or emulator code in either repository or the site. INV-2: each test case names its source; tests ported from C# keep its values and sources. INV-3: the engine has no DOM, clock, file access, or global state; only the page reads time and file. INV-4: Calcseum gets only the list entry and documents. INV-5: documents name no place to download ROMs and say that the user needs the right to use the file. INV-6: the file and the memory never leave the browser.
- The C# engine is the reference, its own choices of section 12 included. Where port and C# differ, the C# is right unless hp48gx-hardware.md says otherwise; then stop and report.
- Decision 2026-12-27 (story): while the page is hidden, the emulator stands still; at the return the clock gets the missed time.

**Never:**
- No change of the desktop plugin, the C# engines, the shared cases, `shared/saturn` (except a found error, with a test in both), or the other models.
- Not here: true look and computer keyboard (story 14), kept memory and sound (story 8), ROM kept between visits (story 12), objects and cards (story 10).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-03 | Engine without a ROM | The C# tests for memory map, registers, timers, interrupts, keys, clock, ported | The same values | – |
| REQ-04 | Pictures | Own pictures with offset, line offset, menu; display off | The expected pixels; empty when off | – |
| REQ-05 | Keys | Each of 49 keys; press of 1 ms; ten digits quickly | Matrix bits; one digit; all ten in order | – |
| REQ-07, REQ-29 | Shared cases | `models/hp-48gx/cases/hp-48gx.json` with `roms/gxrom-k` of Calcseum | The printed results, as in C# | Skipped without the file |
| REQ-07 | Self-test | ON-D, then C | `IROM OK` | Skipped without the file |
| REQ-08, REQ-09 | No or bad file | None; wrong size; no version text; a changed byte; unreadable | Display: notice; engine line: matching reason | – |
| REQ-09 | Valid file | gxrom-k | Engine line names revision K | – |
| REQ-10 | Speed | One second, display on and off | 7,083,000 and 7,868,000 quarter cycles | – |
| REQ-10 | Long step | Page falls behind by 2 s | At most 100 ms emulated, the rest moves the clock | – |
| REQ-11 | Clock | Start at a given local time, NO, DATE, TIME | This date and time | – |
| REQ-11 | Hidden page | Hidden 1 minute; an alarm due meanwhile | Stands still; then clock 1 minute further, alarm within 1 s | – |
| REQ-12 | Off and on | RS(ON), a digit, ON | Dark without annunciators, still dark, old stack | – |
| INV-6 | Network | Choose the file and calculate | No request, no change of storage | – |

</frozen-after-approval>

## Code Map

Calcseum (reference, read only unless named):
- `src/Calcseum.Hp48gx/` -- port: `Hp48gxEmulator` (Press, Release, Advance, ReadPicture, IsSwitchedOff, SetClock, AddTime), `Hp48gxMachine` (the bus; `UnitsPerSecond` = 7083·7868·1000), `MemoryMap`, `MemoryController`, `HardwareRegisters`, `HardwareTimer`, `ClockSetting`, `KeyMatrix`, `KeyQueue`, `Hp48gxKey`, `Hp48gxRomFile`, `Hp48gxRom`, `Checksum`, `Nibbles`, `Hp48gxPicture`, `Hp48gxAnnunciators`, `PictureReader`
- Cut, with a constant or no-op: `CardSlots` (MemoryMap: no card, ports 1/2 read 0, DA19 still shows the upper ROM; registers `Cards`, `SeenCards` = 0), `Beeper` (SetOutput no-op), `ObjectTransfer`, `StateFrame`, `ProcessorState`, all Save/Load, `Hp48gxRom.Hash`, the own keys of `KeyQueue` (Tap, `_ownChanges`)
- `src/Calcseum.Hp48gx.Plugin/` -- `Hp48gxView.Advance` (long step 100 ms, step back < 1 s waited, SetClock at appearance), engine lines (`Emulator: …, revision K`, `No program: …`), notice `ROM FILE MISSING`, `KeyPlace.cs` (49 places and labels, case 808 × 1797, start height 775), annunciator offsets
- `tests/Calcseum.Hp48gx.Tests/` -- in scope: `OwnRom`, `Machines`, `MemoryMapTests`, `HardwareRegistersTests`, `TimerTests`, `InterruptTests`, `KeyTests`, `PictureTests`, `SpeedTests` (`AdvanceLosesNoTime` compares machine time instead of `Save`), `ClockTests`, `Hp48gxRomFileTests`, `OriginalProgram`, `OriginalProgramTests`, `DisplayReader`, `SharedCases`; out: State, Card, CardProgram, Beeper, ObjectFile, ObjectTransfer, KeptProgram
- `tests/cases/hp-48gx.json` -- 42 cases; copy byte for byte
- `web/public/models.json` -- add `HP 48GX`, 1993, `…/hp-48gx/`, sizes of the drawing; `web/src/external-models.test.ts` checks the entry, the e2e tests derive from the list
- `README.md` (lines 345, 399) -- name the web HP 48GX; a test in `web` reads it

calcseum-models:
- `models/hp-35/` -- pattern: `main.ts` (connect, menu `choose-rom`/`remove-rom`, `choices` counter, `forgetFile`), `rom-file.ts`, `original-program.test.ts` (`describe.skipIf`), `shared-cases.ts`, `rom.e2e.ts` (`chooseFile`, `expectMenu`, request and storage check), `page.ts`
- `models/mg-880/` -- `Mg880.svelte` visibilitychange, `page.ts` `setHidden` for e2e
- `models/el-531th/page.ts` -- `open` of a model that is not first
- `tests/calcseum.ts` -- `calcseum` folder; `tests/servers.ts` serves the list of Calcseum; `tests/shared-cases.test.ts` picks up `models/hp-48gx/cases` by itself
- `licences.ts` -- a bundled font stops the build: labels in system fonts or as paths
- `tests/guide.test.ts` -- add `models/hp-48gx/README.md` to the checked documents; `README.md` -- table, cases, list sentence

## Tasks & Acceptance

**Execution:**
- [ ] `models/hp-48gx/` engine (`emulator.ts`, `machine.ts`, `memory-map.ts`, `controller.ts`, `registers.ts`, `timer.ts`, `clock-setting.ts`, `key-matrix.ts`, `key-queue.ts`, `key.ts`, `rom-file.ts`, `checksum.ts`, `picture.ts`, `picture-reader.ts`) and its tests without a ROM (`own-rom.ts`, `machines.ts`, `*.test.ts`) -- agent A
- [ ] `models/hp-48gx/` page (`index.html`, `main.ts`, `Hp48gx.svelte`, display and key components, `key-places.ts`, `page.ts`, `*.e2e.ts`) -- agent B, from the interface of Design Notes
- [ ] `models/hp-48gx/` tests with a ROM (`original-program.ts`, `display-reader.ts`, `shared-cases.ts`, `original-program.test.ts`, `cases/hp-48gx.json`) -- agent C
- [ ] `models/hp-48gx/README.md`, `README.md`, `tests/guide.test.ts` of calcseum-models -- agent B
- [ ] Calcseum: `web/public/models.json`, `README.md` -- agent B
- [ ] Scratch comparison outside both repositories: the same key sequence of a few minutes from the start with gxrom-k, in C# and TypeScript with the same steps of `Advance`; RAM and processor registers compared afterwards -- review

**Acceptance Criteria:**
- REQ-07: WHEN the user chooses gxrom-k, presses NO, then `4.7 ENTER 2.1 yˣ`, the display shall show `25.7872779682`, in a desktop browser and on a phone.
- REQ-11: WHILE the page is visible, the clock shall drift by at most 1 second an hour.
- REQ-29: IF the copy of `hp-48gx.json` differs from Calcseum, THEN the check of the shared cases shall fail.
- REQ-10: WHEN the person calculates on the phone, the phone shall keep up, or its speed shall be noted in README of the model.

## Implementation Notes

## Plan Change Log

## Review Triage Log

## Design Notes

**Interface for agents B and C** (A writes it first as stubs, then never changes a signature):

```ts
export class Hp48gxEmulator {           // emulator.ts; starts with empty RAM
  constructor(rom: Hp48gxRom);
  press(key: Hp48gxKey): void; release(key: Hp48gxKey): void;
  advance(milliseconds: number): void; readPicture(): Hp48gxPicture;
  get isSwitchedOff(): boolean; setClock(local: Date): void; addTime(milliseconds: number): void;
}
export type RomFileResult = { rom: Hp48gxRom; problem?: undefined } | { rom?: undefined; problem: string };
export function parseRomFile(bytes: Uint8Array): RomFileResult;   // rom.revision: 'K'
// Hp48gxPicture: width 131, height 64, isDark(x, y), annunciators (flags as in C#)
// Hp48gxKey: the 49 names of Hp48gxKey.cs as a const array and union type
```

**Time:** machine units as in C# (a quarter cycle = 7,868 units with DON = 1, 7,083 with DON = 0), but a JavaScript number is exact only to 2^53, about 45 hours of units: the emulator moves the origin of machine time and target back by whole seconds after each `advance`, so no count grows without end. `processor.time` of `shared/saturn` stays as it is.

**Page:** `requestAnimationFrame`; elapsed time from `Date.now()` (UTC, as 12.5); up to 100 ms to `advance`, the rest to `addTime`; a step back below 1 s is waited for. At the start of a ROM `setClock(new Date())`. On `visibilitychange` to hidden: stop and note `Date.now()`; to visible: `addTime(missed)`, go on. Engine line: `Emulator: <file name>, revision K` or `No program: <reason>`; without a file `No program: no ROM file chosen`. Notice in the display: `ROM FILE MISSING` and `Choose it in the menu`. Menu as the HP-35: `Choose ROM file…`, after a valid one `Remove ROM file`.

**Drawing:** rectangles and system fonts, places from `KeyPlace.cs`; display as a canvas of 131 × 64 cells, annunciators as simple shapes. No font file. Story 14 replaces it.

**Agents:** A, B, C work at the same time once A's stubs exist; each changes only its files and commits nothing. C ports `DisplayReader.cs` (the program draws its own fonts) and runs as soon as A's emulator works.

## Verification

**Commands:**
- calcseum-models: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-48gx tests --project=chromium` -- expected: pass; ROM tests run here with `roms/gxrom-k`
- Calcseum `web`: `npm test` (all three browsers) -- expected: pass with the new entry

**Manual checks (if no CLI):**
- Person, desktop browser and phone, with the ROM chosen: `4.7 ENTER 2.1 yˣ` gives `25.7872779682`; without a file the notice.
- Publication order: calcseum-models with `hp-48gx` is uploaded before the Calcseum site with the new list entry.
