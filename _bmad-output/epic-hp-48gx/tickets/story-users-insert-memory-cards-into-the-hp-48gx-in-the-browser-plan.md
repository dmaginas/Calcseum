---
title: 'Users insert memory cards into the HP 48GX in the browser'
type: feature
ticket: '17'
created: '2026-12-28'
status: built
baseline_revision: '8be624bcef7d7d0971a450c0feeeea5ef432dede'
route: 'full'
route_source: 'auto'
risk: 'high'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/tickets/story-users-insert-memory-cards-into-the-hp-48gx-in-the-browser.md', '_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-23, REQ-24, REQ-25, REQ-33, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** Both slots of the web HP 48GX are always empty, and it does not read a kept state with a card. The desktop plugin has cards.

**Approach:** Port the slots, the latch of the bank switcher, and the card detection from C# to TypeScript, with the card part of the kept state. The menu gets a flat list of entries for each slot. Files and messages go the ways of stories 9 and 10.

## Boundaries & Constraints

**Always:**
- All requirement clauses of the story file apply as written; this plan does not repeat them.
- INV-1, INV-5: no ROM and no card file of another author in the repository, and no source of ROMs named. INV-2: each test names its source.
- INV-3: the engine takes and gives bytes or a reason; it knows no file, page, or clock.
- INV-4: nothing changes in the web app of Calcseum. INV-6: no request contains a file or a card.
- The reasons have the words of the C# engine. A file that the browser cannot read has the words of story 10.
- Tests with a ROM read `roms/gxrom-k` and are skipped without it.

**Never:**
- Write protection, changing a card while the calculator is on, submenus, a workaround for errors of revision K.
- A change of the form of the kept state, of `shared/calcseum.js`, of the objects as files, of the shared cases, or of C# code.
- Other times of the storing without asking the user, also if the measurement misses its limits.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-23 | Menu | Both slots empty; card in slot 1; in both; on and off | After `Save object…`, before `Sound`: slot 1, then slot 2, each with the sizes and `Card from file…`, or with `Save card…` and `Remove card` | No or invalid ROM: none |
| REQ-23 | Port 1 | New 128 KB in slot 1, ON, `1 :1:A STO`, off, remove, ON | `:1:A RCL` gives 1; then port 1 is gone | – |
| REQ-23 | Banks | New 512 KB in slot 2, a variable in each of ports 2 to 5, reload | Each recalls its value | – |
| REQ-23 | Refusals | Insert and remove while on; slot used or empty | Both slots unchanged | Reason in the message |
| REQ-24 | Card file | Each allowed size; 64 KB; over 4 MB; unreadable | Accepted, or slots unchanged | Allowed sizes, or the reason |
| REQ-24 | One time | Card file, then a reload | One card; the ROM runs without a selection | – |
| REQ-24 | Switched on | ON while the file is read | Not inserted | The reason for "on" |
| REQ-24 | Change of the ROM | Remove or choose a ROM file while a card file is read | Not inserted, no message | – |
| REQ-33 | Save | Card of slot 1, on and off; the file into slot 2 | `card-1.bin` at once, with the bytes of the card; the same content in slot 2 | – |
| REQ-25 | Kept | Insert or remove while off, reload without a key | The change is there | – |
| REQ-25 | Earlier state | Kept by version 1.3.0, with a variable | The variable is there; both slots are empty | – |
| REQ-25 | C# state | Two cards, read and written again | The same bytes | – |
| REQ-25 | Damaged | State with cards and a wrong hash | Empty memory, no cards | – |

</frozen-after-approval>

## Code Map

Paths beginning with `models/`, `shared/`, or `tests/` are in the repository `calcseum-models`, beside this one; `src/` and `tests/Calcseum.*` are here.

- `src/Calcseum.Hp48gx/CardSlots.cs`, `MemoryMap.cs` (`ReadData`, `FindCard`), `HardwareRegisters.cs` (`Cards`, `SeenCards`, 10F, SMP in the countdown), `Hp48gxMachine.cs` (`UpdateCards`, `SaveCards`, `LoadCards`), `Hp48gxEmulator.cs` (`CheckCardSize` to `ReadCard`) -- reference, do not change
- `src/Calcseum.Hp48gx.Plugin/CardFiles.cs`, `Hp48gxView.cs` (`CreateSlotMenu`) -- order of the checks and texts of the entries
- `tests/Calcseum.Hp48gx.Tests/CardTests.cs`, `CardProgramTests.cs`; `tests/Calcseum.Hp48gx.Plugin.Tests/CardTests.cs` -- the cases to port
- `models/hp-48gx/memory-map.ts` -- one `read` for code and data; its comment says what is missing. It is the hot path
- `models/hp-48gx/registers.ts` -- 10F always reads 0, SMP is never set
- `models/hp-48gx/machine.ts` -- `#latch`, `#seenCards`, `saveCards`, and `loadCards`, which refuses a card; `fetch` must not move the latch
- `models/hp-48gx/state-reader.ts` -- `bytes` gives a view of the whole state, so a card needs a copy
- `models/hp-48gx/Hp48gx.svelte` -- `loadObject` is the pattern for a file: `cancels` drops a file that is still read; `showMessage`; `keepTimes.noteWork` stores half a second later; `running`
- `models/hp-48gx/main.ts` -- `getContent`, `showProgram`, `receiveFile` (each other id is the ROM file), `choose`, version 1.3.0
- `models/hp-48gx/page.ts` -- `expectMenu` lists all entries; used in `rom.e2e.ts`, `objects.e2e.ts`, `state.e2e.ts`, `sound.e2e.ts`
- `models/hp-48gx/state.test.ts` -- `the card part keeps its values, but a card is not readable` changes; the hashes of C# states are the pattern for the kept hash
- `models/hp-48gx/objects.e2e.ts`, `own-rom.ts`, `original-program.ts`, `original-page.ts` -- patterns and helpers

## Tasks & Acceptance

**Execution:**
- [x] `models/hp-48gx/card-slots.ts`, `memory-map.ts`, `registers.ts`, `machine.ts`, `emulator.ts` -- port of the slots, the latch, 10F and SMP, the card part, and the members of Design Notes -- agent A
- [x] `models/hp-48gx/cards.test.ts`, `card-program.test.ts`, `state.test.ts`, `own-rom.ts` -- port of the engine cases without and with a ROM; a state as 1.3.0 wrote it; the kept hash of a C# state with two cards -- agent A
- [x] `models/hp-48gx/Hp48gx.svelte`, `main.ts` -- insert, remove, save, and the entries; version 1.4.0 -- agent B
- [x] `models/hp-48gx/cards.e2e.ts`, `page.ts`, present browser tests -- the matrix rows; with own ROMs where possible, so that GitHub checks them too -- agent B, the cases with the ROM after A
- [x] `models/hp-48gx/README.md`, `README.md` -- the cards, the kept memory with its size, the older versions -- agent B
- [x] Calcseum `README.md` (HP 48GX, Memory cards, Web version), `hp48gx-hardware.md` 12.7 -- the same; the latch, the seen bits, and the cards are no longer missing -- agent B

**Acceptance Criteria:**
- REQ-25: The TypeScript engine shall read a state with two cards of the C# engine and write the same bytes, compared once with a throwaway program.
- REQ-25: A state that version 1.3.0 itself wrote shall open with its variable, tried once with the commit before this story.
- REQ-25: WHILE cards of 128 KB and 4 MB are in the slots and the user types, the state shall be stored within 2 seconds, and no two frames shall be more than 100 ms apart, measured once in Chromium with the original program.
- REQ-10: The bare speed of the emulator without cards shall not fall noticeably, measured once before and after.
- INV-6: WHILE cards are inserted, saved, and removed, the page shall send no request.

## Implementation Notes

- Two repositories: the baseline of calcseum-models is `e310abecf5e8dbec4873a27b57e51cd5abfcccdb`; the frontmatter holds the one of Calcseum.
- Agents A and B work at the same time in the same working trees. Each changes only the files of its own tasks; `own-rom.ts` belongs to A, so B puts own ROMs that only browser tests need into `cards.e2e.ts`. Agent A adds the members of Design Notes to `emulator.ts` with their types first, before the rest of its work, so that B can build on them. Agent B runs its cases with cards when the engine of A works.
- Agent A does the comparison with C#, the state that 1.3.0 wrote, and the bare speed; agent B the measurement in Chromium. To compare with the commit before, use a worktree in the scratchpad, never a stash or a checkout in the working tree, and remove it afterwards. Throwaway programs also stay in the scratchpad.
- While building, run only the affected tests, browser tests only in Chromium. The full Verification runs once at the end, beside the review, and not by the implementers. Nobody commits.
- The browser tests need PHP, which is not in the `PATH`: set `PHP=C:/Users/dimos/.config/herd/bin/php85/php.exe` for the command.
- `original-program.ts` got a `continue`, as in C#, for the ported program tests. It is not in the tasks.
- C# and TypeScript, the same keys and times, with a throwaway program: the same states byte for byte with 128 KB and 512 KB, with 512 KB alone, and with `gxrom-k`, 128 KB, and 4 MB (4,456,859 bytes), also after TypeScript read the C# state and wrote it again. The hashes of the two states with an own ROM are kept in `state.test.ts`.
- A state that the engine of e310abe wrote with `gxrom-k` opened with its variable and two empty slots. This was tried in the engine, not with a memory in a browser; the user tries that before the upload.
- Bare speed without cards, new to old, 120 rounds twice: medians 1.026 and 1.009.
- Measured in Chromium with the original program, 12 rounds of 5 keys, from the last release to the finished transaction, and the longest time between two frames: without cards 589–740 ms and 40 ms; with 128 KB and 4 MB 557–789 ms and 64 ms. So the times of the storing stay. With the processor slowed down four times, 641–695 ms, but 273 ms between two frames with both slots full, and 67 ms without cards. A slow phone can show this; the user looks at it.
- With random bytes in both slots, K was busy for more than 170 s after ON. The C# engine gave the same states for 60 s, so this comes from the program and not from the port.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-28, lens quick: high 0, medium 1, low 1, false 0, maybe-false 0.

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `Hp48gx.svelte`, `finishCardChange`: an old refusal stays on the screen after a card change that worked | low | rejected | Real, but story 10 demands the message "until the user closes it", and this story takes over this message. Loading an object behaves the same |
| `card-program.test.ts`, `cards.e2e.ts`: "port 1 is gone" is checked only as "not `1: 1`" | medium | patch | Confirmed: any broken display passes. Now both check for `Port Not Available`, and the unit test also the card notes of hardware 7 |

The full unit run beside the review failed in two tests, both patched: `state-store.test.ts` took a state with a card of 32 KB as one that cannot be read, which it is no longer; `beeper.test.ts` ran over its limit of 60 s in the parallel run, although old and new code are equally fast alone (28 to 36 s).

## Design Notes

**Engine**, as in C#; both agents build on this:

```ts
static cardSizes(slot: number): readonly number[]; // In bytes, the smallest first.
checkCardSize(slot: number, size: number): string | undefined; // On, used, then size: the reason, or undefined.
insertCard(slot: number, content: Uint8Array | undefined, size: number): string | undefined; // undefined: a new card.
removeCard(slot: number): string | undefined;
readCard(slot: number): Uint8Array<ArrayBuffer> | undefined; // A copy.
hasCard(slot: number): boolean;
```

- **Card file:** `checkCardSize` with `file.size` before the read, so that a large file is never read; `insertCard` checks again after it, because the calculator can be on by then.
- **Menu:** `getContent` builds the entries of the slots from the running emulator, so nothing has to follow the slots. Each successful insert and remove, and each start, sends the content again.
- **Storing:** insert and remove count as work. The calculator is off then, so the program sleeps, and the state is stored half a second later. No new way to store.
- **Save:** independent of an object that waits, and at once.
- **Older Calcseum:** it treats `Card from file…` as a plain choice; the model ignores it.

## Verification

**Commands:**
- calcseum-models, with `PHP=C:/Users/dimos/.config/herd/bin/php85/php.exe`: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-48gx tests --project=chromium` -- expected: pass, none of the HP 48GX skipped here
- Calcseum `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass; only documents change

**Manual checks (if no CLI):**
- A person inserts, saves, and removes a card on a computer and a phone, also a card file from the desktop app, and types with both slots full on the phone.
- Before the upload, the user opens a memory kept by version 1.3.0 with the new version and finds the programs again.
- After the push, the run on GitHub is green in all three browsers.
