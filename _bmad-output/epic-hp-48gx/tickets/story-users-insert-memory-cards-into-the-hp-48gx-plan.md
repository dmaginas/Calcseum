---
title: 'Users insert memory cards into the HP 48GX'
type: feature
ticket: '6'
created: '2026-12-27'
status: built
baseline_revision: '431ffc9923bb9914e9a1915fff1c3379ee6c0754'
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-23, REQ-24, REQ-25, REQ-33, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** The HP 48GX has two empty slots: a user cannot add memory, bring a card with libraries, or keep a card's content.

**Approach:** The engine gets two slots: port 1 behind CE2, port 2 behind NCE3 with the latch of the bank switcher, and the card bits of 10F with SMP. Cards join the kept state as version 2; version 1 still opens without cards. `Calcseum.Plugins` learns entries without a file selection and submenus; the plugin offers one submenu per slot and reads and writes the card files.

## Boundaries & Constraints

**Always:**
- All requirement clauses of the story file apply as written; this plan does not repeat them.
- INV-1: no card file, ROM, or library of another author in the repository; tests build card content themselves. INV-2: each test names its source (a section of hp48gx-hardware.md, a page of the User's Guide, or "own choice"); a new measurement goes first into hp48gx-hardware.md, marked K. INV-3: the engine gets and gives bytes and reasons, opens no file. INV-4: the app knows only entries, submenus, file selections, and messages; its tests use the test plugin. INV-5, INV-6: no ROM source named, nothing sent.
- Tests with a ROM read `roms/gxrom-k` and are skipped without it.
- The refusals of REQ-23 (on, slot used, wrong size) come from the engine, so that story 10 reuses them; file errors come from the plugin.
- A state file of story 2 opens with its variables after the update (story note).

**Never:**
- The browser (story 10), write protection, changing a card while the calculator is on, merging cards into the main memory by the emulator.
- A change of the objects as files (story 4), of the sound (story 5), of the shared cases (story 1), or of the menus of the other four plugins.
- Working around an error of revision K with cards in the emulator; such an error is reported and documented.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-23 | Card bits, own ROM | each size in each slot, and empty | 10F and the controllers as hardware 2.4 and 7; SMP after a change while ECDT is set | — |
| REQ-23 | Port 1, ROM | new 128 KB in slot 1, ON, `1 :1:A STO` | `:1:A RCL` gives 1; port 1 free about 128 KB | — |
| REQ-23 | Port 2 banks, ROM | new 512 KB in slot 2, objects in ports 2 and 3 | each recalls its value, also after save and restore | — |
| REQ-23 | Refusals | calculator on; slot used; remove from an empty slot | a reason each | nothing changes |
| REQ-24 | Card file | each allowed size per slot; 64 KB; 8 MB; unreadable | accepted, or the allowed sizes named; unreadable: the reason | nothing changes |
| REQ-33 | Save card | card in slot 1, saved, inserted into slot 2 | the same bytes; empty slot: a reason | no file written |
| REQ-25 | Kept | cards in both slots, close and open the view | cards and content there | — |
| REQ-25 | Earlier state | a version-1 state with variables | runs with its variables, without cards | — |
| REQ-25 | Damaged | a version-2 state with a wrong hash | empty memory, no cards (REQ-14) | file set aside as in 12.5 |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Plugins/IMenuEntrySource.cs` -- `FileMenuEntry`, `FileMenuKind`; extend as in Design Notes
- `src/Calcseum.App/MainWindow.axaml.cs` -- `ShowMenuEntries` (185), `RunEntry` (210): builds items before Sound, guards the dialog with `_isClosed`; reuse for command entries and submenus
- `tests/Calcseum.Test.Plugin/TestModel.cs`, `tests/Calcseum.App.Tests/MenuEntryTests.cs` -- test view with entries and fake chooser; add a command entry and a submenu
- `src/Calcseum.Hp48gx/MemoryMap.cs` -- `Read`/`Write`: CE2 and NCE3 give 0 today; `_port1Controller`, `_port2Controller`, `_bankSwitcherController`; `Save`/`Load` of controllers and RAM
- `src/Calcseum.Hp48gx/HardwareRegisters.cs` -- `Read` returns 0 for `CardStatus` (10F) and `LowPower`; `IsNintActive` = 10E bits 0–1; `IsUpperRomVisible` = DA19
- `src/Calcseum.Hp48gx/Hp48gxMachine.cs` -- `IsSwitchedOff`, `Read` (CRC), `Fetch` (no CRC; must not move the latch), `Save`/`Load`
- `src/Calcseum.Hp48gx/StateFrame.cs` -- `Version = 1`; `Unwrap` accepts only it
- `src/Calcseum.Hp48gx/Hp48gxEmulator.cs` -- public API, `Save`/`Restore`/`Load`
- `src/Calcseum.Hp48gx.Plugin/Hp48gxView.cs` -- `MenuEntries` (92), `ReadState`, `KeepState`; `ObjectFiles.cs` -- pattern for file reasons, `Write` with a new file beside; `StateFile.cs` unchanged
- `tests/Calcseum.Hp48gx.Tests/OwnRom.cs`, `OriginalProgram.cs`, `DisplayReader.cs`, `StateTests.cs`, `KeptProgramTests.cs` -- own ROMs, ROM driving, reading the display, state tests
- `tests/Calcseum.Hp48gx.Plugin.Tests/ObjectFileTests.cs`, `MemoryTests.cs` -- pattern for entry and kept-state tests
- `docs/plugin-guide.md` 448–457, `tests/Calcseum.App.Tests/GuideTests.cs` (reads the guide; a type of an interface has no section of its own), `README.md` line 11 and section HP 48GX (257)

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Plugins/IMenuEntrySource.cs` -- `MenuEntry` base, `CommandMenuEntry`, `SubmenuEntry` -- REQ-23 (agent A)
- [x] `src/Calcseum.App/MainWindow.axaml.cs` -- submenus, command entries without a file selection, same reason handling -- agent A
- [x] `tests/Calcseum.Test.Plugin/TestModel.cs`, `tests/Calcseum.App.Tests/MenuEntryTests.cs` -- a command entry, a submenu with a file entry and a refusing command -- agent A
- [x] `src/Calcseum.Hp48gx/` new `CardSlots.cs`; `MemoryMap.cs`, `HardwareRegisters.cs`, `Hp48gxMachine.cs`, `StateFrame.cs`, `Hp48gxEmulator.cs` -- slots, latch, 10F/SMP, API, state version 2 with reading of 1 -- agent B
- [x] `tests/Calcseum.Hp48gx.Tests/CardTests.cs` (own ROM: card bits, controllers, latch, refusals, version 1 and 2) and `CardProgramTests.cs` (ROM: the REQ-23 and REQ-25 rows, the latch question) -- agent B
- [x] `_bmad-output/epic-hp-48gx/hp48gx-hardware.md` -- answer of section 11 (bank n or n+1) as K, 1.3 and 12.2 updated, 12.4 version 2, a section 12.6 for cards with the own choices of Design Notes -- agent B
- [x] `src/Calcseum.Hp48gx.Plugin/Hp48gxView.cs`, new `CardFiles.cs` -- two submenus, file reads up to 4 MB with reasons, save card -- agent C after A and B
- [x] `tests/Calcseum.Hp48gx.Plugin.Tests/CardTests.cs` -- entries and sizes, on/used refusals, each file size, unreadable, unwritable, save and insert into the other slot, kept cards, a version-1 file with variables -- agent C
- [x] `docs/plugin-guide.md`, `README.md` -- the new entry types; slots, sizes, files, only while off, revision K note -- agent C

**Acceptance Criteria:**
- REQ-23: WHEN a slot's content changes while 10E has ECDT and RUN of TIMER2 is set, the engine shall set SMP once.
- REQ-25: WHEN a state without cards is saved, it shall be version 2 and differ from version 1 only by the card part.
- REQ-23: WHILE the HP 48GX is shown, the menu shall offer the submenus `Slot 1` and `Slot 2` after Save object… and before Sound.
- INV-3: The engine tests without a ROM shall insert, read, and remove cards through `Hp48gxEmulator` with bytes only.

## Implementation Notes

- The card part of the kept state also holds the latch of the bank switcher and the card bits that the detection saw last, one byte each, before the two slots. Without them a state taken while port 2 is on, or before the program saw a change, would go on differently. Documented in hardware 12.4.
- The engine has one more public member, `CheckCardSize(slot, size)`, so that the plugin refuses a file of a wrong size before it reads it, with the same reason as `InsertCard`.
- Hardware 11, measured on K with 512 KB: the program reads 7F040 + 2n with two nibbles; with the latch of the last nibble read, port 2 + n lies in bank n, and the ports 2 to 5 keep their variables, also after a restore. Bank n stays. With 4 MB, K offers the ports 2 to 32, port 33 gives an error; not worked around.
- A new card of zeros gives no `Invalid Card Data` on K.
- Agent A (app, interface, app tests, plugin guide) ran as a subagent; the engine, the plugin, and their tests were built in the main agent.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-27, lens quick: high 0, medium 3, low 6, false 0, maybe-false 0; one low rejected, the measurement of port 33 deferred.

| Finding | Verdict | Route and evidence |
|---|---|---|
| Story row REQ-23 "values of hardware 2 and 7": no test checks the notes at 8052F–80535 | medium | patch: confirmed, `CardTests` checks only 10F, `CardProgramTests` no 8052F; add a ROM test for the unprotected rows of the table in 7 |
| While the calculator is on, a card file of a wrong size gets the size reason, and a 4 MB file is read in full before the refusal | medium | patch: confirmed, `InsertCardFile` calls `CardFiles.Read` (size check) before the engine; REQ-23 "Only while off" names another reason. `CheckCardSize` becomes an instance check of off, used, and size in the order of `InsertCard`, called before the read |
| Port 33 of a 4 MB card: hardware 11 says it works, 1.3 and README call its error an error of K, but with bank n the latch 3F reaches bank 31; the cause is not shown | medium | patch for the documents: the three places agree, and say that the cause (K or the latch rule) is open; defer the measurement |
| Plugin test for matrix row REQ-25 Damaged missing | low | patch: only the engine checks `Restore` = null; add a plugin test with a version-2 state with cards and a wrong hash: slots empty, file set aside |
| `CardsAreRefusedWhileTheCalculatorIsOn` does not check that nothing changed | low | patch: assert both slots still empty |
| Hardware 12.4 "10 zero bytes" too strong: the latch byte is not 0 after K read 7F040 | low | patch: confirmed by `ReadData`; wording to "the card part with empty slots" |
| 12.6 stands before 12.5 | low | patch: move it behind 12.5 |
| Several card tests name only a REQ, no source (INV-2) | low | patch: name the source (story, section, or own choice) |
| `CardFiles.FormatSize` repeats `CardSlots.FormatSize` | low | reject: used only for the sizes of `CardSizes`, which are whole KB or MB; a shared format needs new public surface |

## Design Notes

**Interface (Calcseum.Plugins).** One plugin uses it, and all plugins are delivered together, so a base type replaces the list type:

```csharp
public abstract record MenuEntry(string Header);
public sealed record FileMenuEntry(string Header, FileMenuKind Kind, Func<string, Task<string?>> Run) : MenuEntry(Header);
public sealed record CommandMenuEntry(string Header, Func<Task<string?>> Run) : MenuEntry(Header);
public sealed record SubmenuEntry(string Header, IReadOnlyList<MenuEntry> Entries) : MenuEntry(Header);
// IMenuEntrySource.MenuEntries : IReadOnlyList<MenuEntry>
```

**Engine.**

```csharp
public static IReadOnlyList<int> CardSizes(int slot);          // bytes: slot 1 32K,128K; slot 2 also 512K,1M,2M,4M
public string? InsertCard(int slot, byte[]? content, int size); // null content = new card; reason or null
public string? RemoveCard(int slot);
public byte[]? ReadCard(int slot);                              // packed, lower nibble first; null if empty
public bool IsSwitchedOff { get; }
```

Port 1: card nibble = address AND (size − 1) while CE2 selects it. Port 2: while NCE3 selects it, DA19 = 0, and BEN = 1, nibble = (bank · 40000 + (address AND 3FFFF)) AND (size − 1). The latch takes bits 6–1 of each data read (`Read`, not `Fetch`) in the window of CE1; which bank the program then reaches is measured with a 512 KB card and named in hardware 11. 10F: with ECDT set, the card and write bits of both slots (GX numbering of 2.4); else 0. A changed status sets SMP when the program next looks with ECDT set. A new card holds zeros, unless K shows that the program needs other content; then the measured one is used and documented. Messages name the slot and, for a wrong size, the allowed sizes in KB or MB.

**Kept state version 2:** the content of version 1, then per slot the size in bytes (0 = empty) and the packed content. `Unwrap` gives the version; version 1 loads without cards.

**Plugin:** `Slot 1` with `New RAM card 32 KB`, `New RAM card 128 KB`, `Card from file…`, `Save card…`, `Remove card`; `Slot 2` with six sizes. A file over 4 MB is refused before reading. The engine refuses while on; the plugin passes its reason.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warning
- `dotnet test Calcseum.slnx`, once at the end, because `src/Calcseum.App` and `src/Calcseum.Plugins` change -- expected: all pass, none of the HP 48GX skipped here
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass, because a test reads `README.md`

**Manual checks:**
- A person inserts a card file of their own with libraries into a slot, presses ON, and sees the libraries listed and attached (story, row Person).
