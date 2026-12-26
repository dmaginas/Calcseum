---
id: 3
type: story
title: "Users run the original program of the HP-35 in the browser"
parent: epic-web-version
covers: [REQ-11, REQ-14, REQ-15, REQ-16, REQ-17, REQ-25, REQ-44, REQ-49, REQ-50]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7]
context: [_bmad-output/epic-hp35-emulator/hp35-processor.md, _bmad-output/epic-hp35-simulator/hp35-behaviour.md]
after: [9, 11]
refined: true
hitl: true
risk: medium
---

# Users run the original program of the HP-35 in the browser

## Description

The user selects a ROM file in the menu, and the HP-35 in `calcseum-models` runs the original program at its original speed. Without a valid file, the simulator runs as before. A person checks it with a ROM v2 on a computer and a phone.

## Requirements

- **REQ-14 — Processor:** The web emulator shall execute the instructions as REQ-01 of epic-hp35-emulator demands.
- **REQ-14 — Start:** WHEN the user has selected a valid ROM file, the web HP-35 shall start this program at once, switched on.
- **REQ-14 — Switch:** WHEN the user moves the switch to ON while a ROM file is chosen, the program shall start anew.
- **REQ-14 — Speed, keys, display:** The web emulator shall behave as REQ-07 to REQ-11 of epic-hp35-emulator demand.
- **REQ-14 — Original digits and bugs:** WHERE a ROM v2 is chosen, the web HP-35 shall show the displays of REQ-12 and REQ-13 of epic-hp35-emulator.
- **REQ-15 — ROM stays local:** The web HP-35 shall read the ROM file in the browser, send it nowhere, and store it nowhere.
- **REQ-16 — Invalid ROM:** IF the selected file is no valid ROM file, THEN the web HP-35 shall start the simulator, switched on, and name the reason.
- **REQ-16 — Invalid file kept:** WHEN the user returns from another model after an invalid file, the line shall name the reason again.
- **REQ-16 — Reason stays:** WHILE no other file is chosen, the line shall keep the reason, also after OFF and ON.
- **REQ-17 — Engine shown:** WHEN the user opens the menu, the line about the engine shall name the engine of the last start and its file.
- **REQ-49 — File kept:** WHEN the user returns from another model while the page stays open, the web HP-35 shall run the chosen program again.
- **REQ-50 — Entry only with a ROM:** WHILE a valid ROM file is chosen, also with the switch at OFF, the menu shall offer an entry that removes it.
- **REQ-50 — Removed:** WHEN the user chooses this entry, the web HP-35 shall forget the file and start the simulator, switched on.
- **REQ-11 — Shared test cases:** The C# and the TypeScript tests with a ROM shall read their keys and expected displays from the same data file.
- **REQ-44 — Same cases in both repositories:** IF the data file with a ROM differs between the repositories, THEN an automated check shall fail.
- **REQ-25 — Documents:** The documents of both repositories shall describe the entries, the form of the file, and each line about the engine.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- INV-1 also means here: IF a file `*.rom` is in the folder `models` of `calcseum-models`, THEN the build shall stop with a message.
- INV-3 also means here: the emulator has no clock of its own; the caller says how much time passed.
- No document or text names a place to download ROMs, and each says that the user needs the right to use the file (INV-5 of epic-hp35-emulator).
- Must not change: the simulator, the look, the desktop app, the existing case files, and the code of the web app.
- Not in this story: other ROM formats, a selectable speed, and a choice between several versions.

## Verification

Tests with a ROM read `roms/hp-35-v2.rom` of Calcseum, which Git ignores. If the file is missing, as on GitHub, they are reported as skipped.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-14 | A small program of our own for each instruction and field, as in the C# tests | The registers, pointer, status bits, carry, and address of hp35-processor.md | Automated test without a ROM |
| REQ-14 | One second passes for the emulator | 3571 instructions are executed | Automated test |
| REQ-14 | A key held; quick keys, also during a calculation | It counts once; all count in their order | Test with a ROM |
| REQ-14 | A program of our own selected, with the switch at ON and at OFF | It runs at once, and the switch is at ON | Automated test in a browser |
| REQ-14 | OFF, then ON | The program starts anew, without a new selection | Automated test in a browser |
| REQ-14, REQ-11 | The shared cases with a ROM v2, among them `17 ENTER 1.05 x^y` and `2.02 ln e^x` | Each listed display, `2.292018319` and `2.` | Test with a ROM, in C# and TypeScript |
| REQ-15 | Network log and storage from the selection to the removal | No request with the file; no new entry | Automated test in a browser |
| REQ-16 | 767 and 769 words, a word above 1777, a digit 8, a line without a colon, an address that does not ascend, an empty file, a picture | The simulator with `0.` and the matching line of the table below | Automated test |
| REQ-16 | An invalid file while a ROM runs | The simulator runs, and the line names the reason | Automated test in a browser |
| REQ-16 | After an invalid file: OFF and ON; then the Datamath and back | The simulator runs, and the line keeps the reason both times | Automated test in a browser |
| REQ-17, REQ-50 | The menu without a file, with a valid file at ON and OFF, and after its removal | Line and entries of the table below | Automated test in a browser |
| REQ-49 | HP-35 with a program, Datamath, HP-35 | The program runs, switched on, without earlier numbers | Automated test in a browser |
| REQ-50 | The entry to remove the file chosen, then another model and back | The simulator both times; the entry is gone | Automated test in a browser |
| REQ-14 | All earlier tests of the web HP-35 without a file | They pass; only the expected version changes | Automated test |
| REQ-44 | The new data file changed in one repository | The check fails and names the file | Once by hand |
| INV-1 | An invented file `*.rom` in the folder `models` | Git ignores it; the build stops with a message | Automated test |
| REQ-25 | The documents of both repositories | Entries, form of the file, and each line are described; the right to use the file is named, and no place to download one | Review |
| REQ-14, REQ-16 | ROM v2 in the showcase on a computer and a phone | The file can be selected, also again after its removal; Cancel changes nothing; the speed is that of the desktop app | By a person |

Texts in the menu:

| State | Line about the engine | Entries |
| --- | --- | --- |
| No file | `Simulator` | `Choose ROM file…` |
| Valid file | `Emulator: hp-35-v2.rom`, with the name of the file | `Choose ROM file…`, `Remove ROM file` |
| Too few words | `Simulator: hp-35-v2.rom has 767 words instead of 768` | `Choose ROM file…` |
| Too many words | `Simulator: hp-35-v2.rom has more than 768 words` | `Choose ROM file…` |
| Invalid line | `Simulator: hp-35-v2.rom, line 5 is not valid` | `Choose ROM file…` |
| Unreadable file | `Simulator: hp-35-v2.rom cannot be read` | `Choose ROM file…` |

Verify: With a ROM v2, `2.02 ln e^x` shows `2.` and the network log shows no upload; after an invalid file, the simulator runs and the menu names the reason.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- emulator of the desktop app — _bmad-output/epic-hp35-emulator/epic-hp35-emulator.md, section Requirements
- processor — _bmad-output/epic-hp35-emulator/hp35-processor.md
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md, section Known deviations: modern mathematics

## Notes

- Decision: 2026-12-26, The user approved the texts in the menu.
- Decision: 2026-12-26, An invalid file is not dropped from the web app, so the reason is there again after a change of the model. This replaces the earlier requirement to forget it.
- Risk: medium, because an error in the processor shows wrong digits; the shared cases with a ROM find it only on a computer that has the file.
- Proposal: the C# rows with a ROM move into a new file in `tests/cases`, and `calcseum-models` gets the copy. The tests of the processor and of the time are ported by hand (decision of the epic).
- As on the desktop: keys pressed during a calculation wait, dark moments under 10 instructions are not shown, and after a standstill the emulator makes up at most 100 ms.
- The model raises its version, because its behaviour changes.
- Push Calcseum first, because of the shared cases. The order of the upload stays: first `calcseum-models`, then the site.
- With a web app from before story 11, the entry for the ROM file does nothing. So upload both sites together.
- From story 11: the message forget names no file and always drops the last one. So send it only when the user removes the ROM file, not because a file is invalid.
