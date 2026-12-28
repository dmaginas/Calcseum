---
title: 'Users load and save programs of the HP 48GX in the browser'
type: feature
ticket: '10'
created: '2026-12-28'
status: built
baseline_revision: '6cc5d6e860acfdcc455d42a00bdf20c52a71e73a'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/tickets/story-users-load-and-save-programs-of-the-hp-48gx-in-the-browser.md', '_bmad-output/epic-hp-48gx/hp48gx-objects.md', '_bmad-output/epic-hp-48gx/hp48gx-hardware.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-18, REQ-19, REQ-20, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** The web HP 48GX cannot take programs from files, nor give one of its own to the user. The desktop plugin can.

**Approach:** Port the object files and the exchange with the program from C# to TypeScript. Two menu entries use the file for once and the file to save of story 9. A message over the calculator shows the reason of a refusal.

## Boundaries & Constraints

**Always:**
- All requirement clauses of the story file apply as written; this plan does not repeat them.
- INV-1, INV-5: no ROM and no object file of another author in the repository, and no source of ROMs named. INV-2: each test names its source.
- INV-3: the engine takes and gives bytes or a reason; it knows no file, page, or clock.
- INV-4: nothing changes in the web app of Calcseum. INV-6: no request contains a file.
- The reasons have the words of the C# engine and of `ObjectFiles.cs`. Only what the desktop does not have gets words of its own: a file that the browser cannot read, and the end of the 4 seconds.
- Tests with a ROM read `roms/gxrom-k` and are skipped without it.

**Never:**
- Memory cards (story 17), saving as text, several files at once, a name for the file.
- A change of the form of the kept state, of `shared/calcseum.js`, of the entries for the ROM file and the sound, or of C# code.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-18 | Entries | ROM runs; no or invalid ROM | Both entries after those of the ROM file, before `Sound`; none | – |
| REQ-18 | Load | `« 2 * »` as binary file; as text file | On level 1; `5`, SWAP, EVAL give 10 | – |
| REQ-18 | Kept | Load, then reload without a key | One time on level 1; the ROM runs | – |
| REQ-18 | Waiting | Load during `4 WAIT` | Comes after the wait | – |
| REQ-18 | Hidden page | Hidden while the engine exchanges an object | The exchange is finished, then the state is stored | – |
| REQ-19 | Save | `« 2 * »` on level 1 | `object.hp`: `HPHP48-K` and `D9D20E1632ED2A2EEDA193632B2130`; memory unchanged | – |
| REQ-19 | Waiting | Save during `2 WAIT` | Download after the wait | – |
| REQ-20 | Still busy | Save during `10 WAIT` | No download, also not later | Message after 4 s |
| REQ-20 | Refusals | No header, cut, over 512 KB, off, empty stack, other revision, second transfer | Stack unchanged, no download | Reason in the message |
| REQ-20 | Message | Button, Enter, Esc; digit | Closes; the digit does nothing. No key reaches the calculator | – |
| REQ-20 | Change of the ROM | Remove or choose a ROM file while a transfer waits or a file is read | Ends without a change and without a message | – |

</frozen-after-approval>

## Code Map

Paths beginning with `models/`, `shared/`, or `tests/` are in the repository `calcseum-models`, beside this one; `src/` and `tests/Calcseum.*` are here.

- `src/Calcseum.Hp48gx/ObjectFile.cs`, `ObjectTransfer.cs`, `KeyQueue.cs` (own keys), `Hp48gxEmulator.cs` (`Advance` calls `_transfer.Update()` before each step; check its place) -- reference, do not change
- `src/Calcseum.Hp48gx.Plugin/ObjectFiles.cs`, `Hp48gxView.cs` (`CancelTransfer`) -- reasons, limit of the size, and the end of a started parse
- `tests/Calcseum.Hp48gx.Tests/ObjectFileTests.cs`, `ObjectTransferTests.cs` -- the cases to port
- `models/hp-48gx/key-queue.ts` -- has no own keys yet; `isWaiting` feeds `emulator.isIdle`
- `models/hp-48gx/emulator.ts` -- `advance` moves the origin of the time back by whole seconds and calls `keys.moveTime`. C# does not do this
- `models/hp-48gx/machine.ts` -- `fetch`, `ram`, `processor`, `isSwitchedOff`; `shared/saturn/processor.ts` -- check the form of the registers B and D
- `models/hp-48gx/Hp48gx.svelte` -- `start`, `stop`, `followVisibility`, `advance`, `changeHeld`, `pressComputerKey`
- `models/hp-48gx/main.ts` -- `receiveFile` ignores the id today; `choices` belongs to the ROM file only
- `shared/calcseum.js` -- `file: 'once'`, `saveFile`; keys come from Calcseum or directly from the frame, with `preventDefault` for Enter
- `models/hp-48gx/own-rom.ts` (`toFile`), `original-program.ts`, `page.ts` (`expectMenu` lists all entries), `rom.e2e.ts`, `state.e2e.ts`, `operation.e2e.ts`, `tests/kept-files.ts` -- helpers and patterns

## Tasks & Acceptance

**Execution:**
- [x] `models/hp-48gx/object-file.ts`, `object-file.test.ts` -- port of `ObjectFile.cs` and its cases -- agent A
- [x] `models/hp-48gx/key-queue.ts`, `object-transfer.ts`, `emulator.ts` -- the own keys, the exchange, and the members of Design Notes -- agent A
- [x] `models/hp-48gx/object-transfer.test.ts`, `own-rom.ts` -- port of the cases with and without a ROM; the letter K for an own ROM; a parse during which the origin of the time moves -- agent A
- [x] `models/hp-48gx/Message.svelte`, `Hp48gx.svelte`, `main.ts` -- message, entries, load, save, limit, end at a change of the ROM; version 1.3.0 -- agent B
- [x] `models/hp-48gx/objects.e2e.ts`, `page.ts`, present browser tests -- the matrix rows; message, busy save, and other revision with own ROMs, so that GitHub checks them too -- agent B, the cases with the ROM after A
- [x] `models/hp-48gx/README.md`, `README.md` (if it lists what is missing) -- both entries, the message, the limits -- agent B
- [x] Calcseum `README.md` (Objects as files, Web version), `hp48gx-objects.md` (new section 10), `hp48gx-hardware.md` 12.7 -- the same, and the own choices of the web model -- agent B

**Acceptance Criteria:**
- REQ-19: For each object of the ported round trip, the TypeScript engine shall supply the bytes that the C# engine supplies, compared once with a throwaway program.
- REQ-18: WHILE the engine exchanges an object, the page shall store no state.
- REQ-20: WHEN the message appears, all held keys shall go up.
- INV-6: WHILE objects are loaded and saved, the page shall send no request.

## Implementation Notes

- Two repositories: the baseline of calcseum-models is `fcc13547d4ecb515c302328cbe7261252f8055b8`; the frontmatter holds the one of Calcseum.
- Agents A and B work at the same time in the same working trees. Each changes only the files of its own tasks. Agent A adds the members of Design Notes to `emulator.ts` with their types first, before the rest of its work, so that B can build on them. Agent B runs its cases with the ROM when the engine of A works; until then it waits with these cases only.
- While building, run only the affected tests, browser tests only in Chromium. The full Verification runs once at the end, beside the review, and not by the implementers. Nobody commits before that.
- The browser tests need PHP, which is not in the `PATH`: set `PHP=C:/Users/dimos/.config/herd/bin/php85/php.exe` for the command.
- New files that the tasks do not name: `own-objects.ts` (helpers of the unit tests) and `original-page.ts` (helpers of the browser tests with the ROM, from `state.e2e.ts`), both in `models/hp-48gx/`.
- 25 results (the five objects of the round trip typed, loaded, and saved again; five text files) were the same in C# and TypeScript, with a throwaway program that is not kept.
- When the engine runs on for a hidden page, the page takes this time off the clock of the calculator again. The desktop does not do this.
- A message that is open stays when the user changes the ROM file, because it stays until the user closes it.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-28, lens quick: high 0, medium 2, low 2, false 0, maybe-false 0.

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `Hp48gx.svelte`, `finishExchange`: a parse longer than 5 s is stored half done | medium | patch | Confirmed: `stop` and `followVisibility` store without a check of `isExchanging`. The acceptance criterion goes before the "and stores" of Design Notes: nothing is stored then, and the last good state stays |
| `Hp48gx.svelte`, `giveUpSave`: the end of the 4 seconds also drops a load whose file is still being read, without a word | medium | patch | Confirmed: `cancelExchange` raises `cancels`, which `loadObject` compares after the read |
| `main.ts`, `loadObject`: an object file that arrives while the ROM is still being opened is lost | low | rejected | Real, but only if the frame alone loads its page again while the file selection is open; the entries exist only while a ROM runs. The user can select the file again, and a fix needs a new state. Story 9 rejected a similar case |
| `Message.svelte`: Space does not press the focused `OK` button | low | patch | Confirmed: `isCalculatorKey` of `shared/calcseum.js` counts Space, so its default is prevented |

## Design Notes

**Engine**, as in C#; both agents build on this:

```ts
interface ObjectExchange { readonly isDone: boolean; readonly reason?: string; readonly file?: Uint8Array<ArrayBuffer> }
loadObject(file: Uint8Array): ObjectExchange; // Done at once if refused.
saveObject(): ObjectExchange;
cancelExchange(): void;
/** The memory is between two states: a text is parsed, or the engine still presses its own keys. */
get isExchanging(): boolean;
```

- **Time:** the start of a parse is a time of the machine, so it moves with the origin, like the times of the key queue.
- **Storing:** a state from the middle of a parse would keep the text and the helper on the stack. So the page skips the storing while `isExchanging`. If the page is hidden then, it lets the engine run on until that is over, for at most 5 s of its time, and stores. A change of the ROM cancels first, then does the same. A load that is done counts as work, so the state is stored half a second later.
- **4 seconds:** from the choice, in the time of the device, with a timer and a check in each frame, so that a frame after a pause cannot save late.
- **Message:** a `<dialog>` with `showModal` in the frame of the model, role `alertdialog`, with the reason as plain text and the button `OK`. It also covers the keys against the mouse, as a window of the desktop app does. The calculator runs on behind it. Keys arrive in two ways, so `pressComputerKey` closes it too; a repeated Enter or Esc does not count. A new reason replaces the one before.
- **Older Calcseum:** it treats `Load object…` as a plain choice; the model ignores it.

## Verification

**Commands:**
- calcseum-models, with `PHP=C:/Users/dimos/.config/herd/bin/php85/php.exe`: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-48gx tests --project=chromium` -- expected: pass, none of the HP 48GX skipped here
- Calcseum `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass; only documents change

**Manual checks (if no CLI):**
- A person loads and saves a program on a computer and a phone, also one from the desktop app, and it runs on each.
- After the push, the run on GitHub is green in all three browsers.
