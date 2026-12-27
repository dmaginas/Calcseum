---
title: 'Users load and save programs of the HP 48GX as files'
type: feature
ticket: '4'
created: '2026-12-27'
status: built
baseline_revision: 'f3f21e66961fbd57134d5c3c5ef3190c8ba59b01'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-objects.md', '_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-18, REQ-19, REQ-20, REQ-26, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** A person cannot bring programs of other authors into the HP 48GX, nor take one of their own out, and a desktop plugin has no way to offer menu entries.

**Approach:** `Calcseum.Plugins` gets an optional interface for menu entries that open or save a file; the app shows them, the file selections, and the messages. The engine pushes an object by RAM at the key wait of the stack (hp48gx-objects.md 3.7, 3.8), parses text with the ROM's own `palparse`, and reads level 1 for a save; the plugin reads and writes the files.

## Boundaries & Constraints

**Always:**
- All requirement clauses of the story file apply as written; this plan does not repeat them.
- INV-1: no object file of another author in the repository; tests type their objects or write them themselves.
- INV-2: each test names its source: a section of hp48gx-objects.md, a page of the User's Guide, or "own choice". A new measurement goes first into hp48gx-objects.md, marked M.
- INV-3: the engine gets bytes and gives bytes or a reason; it opens no file and has no UI.
- INV-4: the app knows only entries, file selections, and messages. Its tests use the test plugin.
- INV-5, INV-6: no ROM source named; nothing is sent anywhere.
- Revision K only: for another revision both entries are refused with a reason.
- Tests with a ROM read `roms/gxrom-k` and are skipped without it.
- Decision 2026-12-27: bytes after the object in a binary file are ignored, however many there are, so that files padded by other tools load (gap 2).

**Never:**
- Saving as text, the serial port, Kermit, memory cards (story 6), the browser (stories 9, 10).
- A change of the kept state format of story 2, of the shared cases, or of the menus of the other four plugins.
- Calling a ROM entry such as GETTEMP from outside RPL (3.5, danger).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-26 | Entries | Test view with open, save, and refusing entry | Shown after the separator below the engine line, before Sound; path reaches the view; cancel passes nothing | Reason shown in a message window that the user closes |
| REQ-26 | No entries | Any other view | Menu items exactly as before | — |
| REQ-18 | Round trip | real, string, `« 2 * »`, `{ 1 "A" }`, a directory with a variable, saved and loaded into an empty calculator | Equal nibble for nibble; `5`, EVAL gives 10; MEM works | — |
| REQ-18 | Text | `« 2 * »`; `1 2 +`; `{ 1 "A" }`; a stored program's name; `\<<`…`\>>` with T(3); F(,) with `3,5` | the bare program; `1 2 +` unevaluated; the list; the name, not run; the program; 3.5 | — |
| REQ-18 | Waiting | load during `4 WAIT`; at HALT | after the wait; at once at the halt, CONT goes on | — |
| REQ-19 | Save | `« 2 * »` on level 1 | `HPHP48-K` + object, pad nibble 0; stack and memory unchanged | — |
| REQ-20 | Refusals | no header, `HPHP49-`, cut object, unknown prologue, `{ 1 ]`, too large, empty text | a reason each; position as line and column for the text | stack and memory unchanged |
| REQ-20 | Not now | command line, off, MODES form, MatrixWriter, `0 WAIT`; empty stack or primitive code object on save; no ROM; revision other than K; a second transfer while one waits | a reason each | no file written |
| REQ-20 | Files | unreadable file; unwritable place | a reason | nothing changed |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Plugins/ISoundSource.cs` -- pattern for the new optional interface of a `CalculatorView`
- `src/Calcseum.App/MainWindow.axaml(.cs)` -- `ShowModel`, `ApplySound`, `EngineItem`; the entries are rebuilt per model
- `src/Calcseum.App/MessageWindow.axaml(.cs)` -- reuse as a modal dialog; its summary says the app ends on close, change it
- `src/Calcseum.App/StartWindow.cs` -- creates `MainWindow`; pass the file chooser
- `tests/Calcseum.Test.Plugin/TestModel.cs`, `tests/Calcseum.App.Tests/SoundTests.cs` -- pattern for app tests with the menu
- `src/Calcseum.Hp48gx/Hp48gxEmulator.cs` -- `Advance` loop: `_keys.Update(); _clock.Update(); _machine.Step();` — the transfer updates there too, like `ClockSetting`
- `src/Calcseum.Hp48gx/Hp48gxMachine.cs` -- `Fetch` (reads ROM or RAM without CRC), `Ram` (index = address − 80000), `Processor` (`IsAsleep`, `IsInInterrupt`, `Out`, `AreKeyInterruptsOn`, registers B, D), `IsSwitchedOff`
- `src/Calcseum.Hp48gx/KeyQueue.cs` -- the engine presses ON and EVAL through it; it needs a way to tell that no key is held or queued
- `src/Calcseum.Hp48gx/Nibbles.cs`, `Hp48gxRom.cs` (`Revision`) -- packing and the revision letter
- `src/Calcseum.Hp48gx.Plugin/Hp48gxView.cs` -- `Advance`, `OnDetachedFromVisualTree`, `ReadRom`; `StateFile.cs` -- pattern for file errors without exceptions
- `tests/Calcseum.Hp48gx.Tests/OriginalProgram.cs`, `DisplayReader.cs`, `OwnRom.cs` -- ROM tests, reading the display, own ROMs with another revision letter
- `docs/plugin-guide.md` (section "The members of the interface", `ISoundSource` at 440), `README.md` (HP 48GX section 254, line 11 "files … still missing")

## Tasks & Acceptance

**Execution:**
- [x] `_bmad-output/epic-hp-48gx/hp48gx-objects.md` -- measure on K the RAM place of system flag −51 (fraction mark) and add it to 3.1 as M; add a section 9 with the own choices of Design Notes -- INV-2
- [x] `src/Calcseum.Plugins/IMenuEntrySource.cs` -- the interface and `FileMenuEntry` of Design Notes -- REQ-26
- [x] `src/Calcseum.App/` -- `IFileChooser` with an Avalonia `StorageProvider` implementation; `MainWindow` shows the entries, awaits the view, shows a reason in `MessageWindow` -- REQ-26 (agent A)
- [x] `tests/Calcseum.Test.Plugin/`, `tests/Calcseum.App.Tests/MenuEntryTests.cs` -- test view with three entries, fake chooser; the REQ-26 rows -- agent A
- [x] `src/Calcseum.Hp48gx/ObjectFile.cs` -- header, size walk (1.3–1.5), packing, text translation (2.1–2.3) -- pure, no machine -- agent B
- [x] `src/Calcseum.Hp48gx/ObjectTransfer.cs`, `Hp48gxEmulator.cs`, `KeyQueue.cs` -- state check 3.8, push 3.7, drop, palparse phase, ON, save read -- agent B
- [x] `tests/Calcseum.Hp48gx.Tests/ObjectFileTests.cs` (without ROM, with the M nibble sequences of 1.3–1.5) and `ObjectTransferTests.cs` (with ROM, the REQ-18 to REQ-20 rows; other revision with an own ROM) -- agent B
- [x] `src/Calcseum.Hp48gx.Plugin/Hp48gxView.cs`, new `ObjectFiles.cs` -- the two entries, file reads and writes with reasons, polling in `Advance`, cancel on detach -- agent C after A's interface and B's API
- [x] `tests/Calcseum.Hp48gx.Plugin.Tests/ObjectFileTests.cs` -- unreadable file, unwritable place, no ROM, round trip through the entries -- agent C
- [x] `docs/plugin-guide.md`, `README.md` -- the interface; Load object… and Save object…, the two file kinds, revision K only -- agent C

**Acceptance Criteria:**
- REQ-18: WHEN a load has put its object on level 1, the engine shall press ON once, and the display shall show the new stack.
- REQ-18: WHILE a key is held or queued, a transfer shall wait.
- REQ-20: WHEN the view leaves the window with a transfer that has not yet changed the memory, the transfer shall end with a reason; a started text parse shall be finished first.
- INV-3: The engine tests without a ROM shall load and save through `Hp48gxEmulator` with bytes only.

## Implementation Notes

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-27, lens quick: high 1, medium 2, low 6, false 0, maybe-false 0; one more point deferred.

| Finding | Verdict | Route and evidence |
|---|---|---|
| EVAL is pressed while a shift or alpha is pending; alpha opens a command line, and EndParse then leaves the string and the helper on the stack without ON | high | patch: 3.8 counts a pending shift or alpha as the stack state, so `FindState` gives Ready; the non-Ready branch of `EndParse` neither drops nor presses ON, against Design Notes. Fix: tap ON before the push, and on a non-Ready end press ON, wait for the stack, drop to the old depth |
| USER mode can reassign EVAL | maybe-false, medium if true | defer: needs the place of flag −62 on K and a measurement |
| Room check of the text load misses one stack level, and the results of both pushes are ignored | medium | patch: confirmed in `StartParse`; the second push can fail, then EVAL runs on the bare string, which evaluates it |
| A cancel at the close completes the entry inline, so `RunEntry` can show a dialog on a closing window | medium | patch: the `TaskCompletionSource` runs its continuations inline; whether `Closed` comes before the detach was not settled, so the continuation is made asynchronous and `ShowDialog` is guarded |
| README says a refused text changes nothing, but the temporary area and LAST ARG change | low | patch: Design Notes accepted LAST ARG; the README and section 9 say that the stack stays, not the whole memory |
| Tests without a source (INV-2) | low | patch: four tests named |
| No engine test without a ROM loads or saves successfully (INV-3 criterion) | low | patch: an own ROM that sleeps at a prepared key wait |
| `OtherRevisionIsRefused` accepts any reason | low | patch: assert the text "revision K" |
| The menus of the other four plugins are not checked (REQ-26 row) | low | patch: one assertion per plugin test project that its view offers no entries |
| Comment on `LongestCancel` says the engine ends a parse after 2 s | low | patch: the comment is corrected |

## Design Notes

**Interface (Calcseum.Plugins)**

```csharp
public interface IMenuEntrySource { IReadOnlyList<FileMenuEntry> MenuEntries { get; } }
public enum FileMenuKind { Open, Save }
public sealed record FileMenuEntry(string Header, FileMenuKind Kind, Func<string, Task<string?>> Run);
// Run gets the local path; the task gives null for success or the reason to show.
```

**Engine**

```csharp
public Hp48gxTransfer LoadObject(byte[] file);   // done at once if refused
public Hp48gxTransfer SaveObject();
public void CancelTransfer();
public sealed class Hp48gxTransfer { bool IsDone; string? Reason; byte[]? File; }
```

At most one transfer waits; `Advance` checks it before each step. It starts when rule 1–3 of 3.8 hold, no key is held or queued, and the revision is K; asleep with OUT 000 → "off", other environment → refuse, command line → refuse, awake → wait. A transfer is not part of the kept state.

**Load binary:** walk the size on the bytes (bounded by their length), then 3.7 with the free memory check. **Load text:** strip the header, translate by T, swap `.` and `,` outside of strings when F differs from flag −51, push the string and `D9D20 4A832 B2130` by 3.7, press EVAL, wait for the key wait. TRUE → drop it; a secondary `:: 2349C program ;` → drop it and push a copy of the inner program by 3.7 (avoids gap 18); an empty secondary → drop, refuse "no object"; FALSE → drop to the old depth, refuse with the position mapped to line and column of the file; anything else (an error of the ROM) → drop to the old depth, refuse. Then ON.

**Own choices (for section 9):** header letter: any letter but `HPHP49-` is accepted, revision K is required of the calculator only; a missing T counts as 1, a missing F as the calculator's mark; A is ignored; a pointer inside a loaded composite to 80000 or higher is refused as damaged (P 2.5); after a text load, LAST ARG may hold the helper; files over 512 KB are refused before reading. Pad nibble on save: 0. Bytes after the object: ignored (decision of the user).

**Menu:** entries come after the separator below the engine line, before Sound; no new separator. The save dialog suggests no name.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warning
- `dotnet test Calcseum.slnx`, once at the end, because `src/Calcseum.App` and `src/Calcseum.Plugins` change -- expected: all pass, none of the HP 48GX skipped here
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass, because a test reads `README.md`

**Manual checks:**
- Save `« 2 * »`, clear the stack, load the file: `5` EVAL gives 10. Load programs of other authors from `hp48-progs/` as binary and text files and run them.
