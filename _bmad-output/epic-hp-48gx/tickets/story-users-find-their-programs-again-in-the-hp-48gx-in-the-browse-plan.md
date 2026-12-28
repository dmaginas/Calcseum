---
title: 'Users find their programs again in the HP 48GX in the browser'
type: feature
ticket: '8'
created: '2026-12-28'
status: built
baseline_revision: '75ff420bf2b50c816010173839e244f7f712c737'
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/tickets/story-users-find-their-programs-again-in-the-hp-48gx-in-the-browse.md', '_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-13, REQ-14, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** The web HP 48GX starts with an empty memory at each visit and after each change of the model, so the programs, variables, and stack of the user are lost.

**Approach:** The TypeScript engine gives its state as bytes and takes it back, as the C# engine does. The page of the model keeps one state for each ROM in the IndexedDB of its own origin and goes on in it when the ROM file arrives.

## Boundaries & Constraints

**Always:**
- INV-1: the state holds no part of the ROM, only its SHA-256. INV-2: each test case names its source. INV-3: the engine reaches no storage and no clock. INV-5: no document names a place to get ROMs. INV-6: nothing is sent.
- A good stored state is never overwritten by an empty one: after a read that failed or came late, nothing is stored for this ROM until its file arrives again.
- The state has the form of version 2 in hp48gx-hardware.md 12.4, with empty slots. Version 1 opens too.
- Without storage, the calculator works as today, without a message.

**Never:**
- No change of the messages, `shared/calcseum.js`, the web app, the desktop app, the C# engine, the shared cases, or the other models.
- Not here: sound (story 16), cards and object files (story 10), an entry that clears the memory. A state with a card in it counts as an unknown version.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-13 | Work done | A key; the program sleeps again | Stored within 2 s | – |
| REQ-13 | Shown | No key, or a long calculation | Stored once a minute | – |
| REQ-13 | Hidden | Page becomes hidden | Stored at once | – |
| REQ-13 | ROM removed or another file | Emulator runs | State stored first, then the change; stored states stay | A store that hangs delays the change by at most 2 s |
| REQ-13 | Return | Valid ROM with a stored state | Goes on in it with the time of the device; off stays off | – |
| REQ-13 | Second ROM | ROM A, B, then A | B starts empty, A has its memory; the file name does not matter | – |
| REQ-13 | Read fails | Error, or no answer in 2 s | Empty memory; the stored state stays unchanged | Nothing is stored for this ROM |
| REQ-13 | No storage | Refused, or no `crypto.subtle` | Runs, no message | Nothing is stored |
| REQ-13 | Cut-off write | Page ends during the write | The state before it | – |
| REQ-14 | Damaged | Cut short, changed byte | Empty memory; the next state replaces it | – |
| REQ-14 | Unknown version | Valid hash, version 3 | Empty memory; the stored state stays | Nothing is stored for this ROM |

</frozen-after-approval>

## Code Map

Paths beginning with `models/` or `shared/` are in the repository `calcseum-models`, beside this one.

- `src/Calcseum.Hp48gx/` -- reference, do not change: `Hp48gxEmulator.Save/Restore/Load`, `StateFrame.cs`, `ProcessorState.cs`, and `Save`/`Load` in `Hp48gxMachine`, `HardwareRegisters`, `HardwareTimer`, `MemoryController`, `MemoryMap`, `ClockSetting`, `CardSlots`. They give the order and the width of each value; `BinaryWriter` is little-endian, a boolean is one byte
- `tests/Calcseum.Hp48gx.Tests/StateTests.cs`, `KeptProgramTests.cs` -- the cases to port
- `models/hp-48gx/emulator.ts` -- `Hp48gxEmulator`; the kept time is `#targetTime - machine.time`; `#movedSeconds` is only for tests
- `models/hp-48gx/machine.ts`, `registers.ts`, `timer.ts`, `controller.ts`, `memory-map.ts`, `clock-setting.ts` -- the parts with private state; after loading, `MemoryMap` has to select its pages
- `models/hp-48gx/key-queue.ts` -- `waitAfterRelease()` after a restore; held and waiting keys are not kept
- `models/hp-48gx/rom-file.ts` -- `Hp48gxRom`; the C# hash is the SHA-256 of the packed nibbles, after the register window was set to zero
- `shared/saturn/processor.ts` -- the public values that `ProcessorState.cs` keeps
- `models/hp-48gx/Hp48gx.svelte` -- `start`, `stop`, `followVisibility`, `advance`; `main.ts` -- `receiveFile`, `choose`, the counter `choices`
- `models/hp-48gx/own-rom.ts`, `machines.ts`, `page.ts`, `rom.e2e.ts` -- programs of our own and helpers; the key viewer never sleeps
- `tests/kept-files.ts` -- pattern for waiting on a store in the background; Calcseum `web/src/kept-file.ts` -- pattern for IndexedDB with a time limit, only to read

## Tasks & Acceptance

**Execution:**
- [x] `models/hp-48gx/state-writer.ts`, `state-reader.ts` (or one module) -- little-endian values as `BinaryWriter` and `BinaryReader`; the reader reports a missing end
- [x] `models/hp-48gx/processor-state.ts` and the parts with private state -- `save` and `load` in the C# order
- [x] `models/hp-48gx/state-frame.ts` -- mark, version, ROM hash, content, hash; tells a damaged state from an unknown version
- [x] `models/hp-48gx/emulator.ts` -- `save()` gives the content, `restore` takes it; the card part with empty slots
- [x] `models/hp-48gx/state-store.ts` -- the only way to IndexedDB: database `hp-48gx`, one state for each ROM hash, read and write with a limit of 2 s, never an exception; knows for which ROM it must not write
- [x] `models/hp-48gx/Hp48gx.svelte`, `main.ts` -- read before the start, store at the moments of the matrix; a file or a removal that comes while this waits still wins (`choices`); version 1.1.0
- [x] unit tests -- port `StateTests.cs`; the frame; the store rules with a substitute; with the ROM: a state opened 2 days later
- [x] `models/hp-48gx/own-rom.ts`, `rom.e2e.ts` or a new `state.e2e.ts` -- an own program that sleeps and keeps a value in RAM and shows it; the browser cases of the story; ON-A-F with the ROM; `stored nowhere` allows only the kept state, checked for no part of the ROM. Tests wait for the stored state before each reload
- [x] `models/hp-48gx/README.md`, `README.md`, `CONTRIBUTING.md`, `docs/guide.md` -- memory kept, what deletes it, ON-A-F with its computer keys; the rule for names covers IndexedDB too
- [x] Calcseum `README.md` (sections HP 48GX and web version), `hp48gx-hardware.md` 12 -- the same, and the own choices of the web model

**Acceptance Criteria:**
- REQ-13: WHEN the user stores a program, closes the browser, and opens the site again, the program shall run and TIME shall show the time of the device.
- REQ-13: The TypeScript engine shall read a state that the C# engine wrote, and write it again byte for byte the same.
- INV-6: WHILE the web HP 48GX works, the page shall send no request.

## Implementation Notes

- Baseline of calcseum-models: 1d232672e15d3993c5f8053045df9bea9189c6aa
- The browser tests need PHP, which is not in the `PATH`: set `PHP=C:/Users/dimos/.config/herd/bin/php85/php.exe` for the command.
- While building, run only the affected tests; the full Verification runs once at the end, beside the review, and not by the implementer. Nobody commits before that.
- A state that is whole but cannot be read stays, and nothing is stored for its ROM. This also holds for another mark, a card, or a wrong length of the content.
- `Remove ROM file` sends `forget` at once, but the display and the menu follow only when the state is stored; else a late `forget` could delete a file that was chosen meanwhile.
- Waiting keys are not in the state, as on the desktop, so a very fast burst of keys right before a removal can lose its last ones.
- Compared with the C# engine: states of revision K (on, a key just pressed, off) come back byte for byte the same; two hashes of our own program stay in `state.test.ts`.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): 1 medium, 2 low, all patched.

- medium, patch: a write that hangs delayed a change to another ROM by up to 4 s in place of 2 s. `stop` and `open` each waited 2 s. `open` now answers at once while a write hangs.
- low, patch: hardware 12.7 promised a state "byte for byte as the C# engine" also after the program has run. The latch of the bank switcher and the seen card bits do not follow yet; the text says so, and entry 10 has a note.
- low, patch: a comment line in `rom.e2e.ts` was not wrapped.
- Tests: in the first full run, `licences.test.ts` and `no-roms.test.ts` ran over the limit of 5 s, as the first one did in story 15. Both build the site or load its configuration, and now have 30 s.

## Design Notes

- **Same form as C#:** a state from the desktop then checks the port with one throwaway program instead of many single values, and story 10 needs no conversion.
- **IndexedDB, not `localStorage`:** 131 KB of bytes, atomic replacement, no block of the drawing. A transaction that does not finish leaves the state before it.
- **When work is done:** a key or a calculation marks the state as changed; it is stored once the program sleeps, no key is down, and a short pause has passed, so quick typing does not store at each key.
- **While the state is read,** the display keeps what it showed: the notice, or the last picture. This takes a few milliseconds, 2 s at worst.
- `crypto.subtle` exists only with HTTPS or on `localhost`. The site has HTTPS; elsewhere the memory is not kept.

## Verification

**Commands:**
- calcseum-models: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-48gx tests --project=chromium` -- expected: pass
- Calcseum `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass; only documents change

**Manual checks (if no CLI):**
- After the push, the run on GitHub is green in all three browsers.
- A person stores a program on a computer and on a phone, closes the browser, and finds it again.
