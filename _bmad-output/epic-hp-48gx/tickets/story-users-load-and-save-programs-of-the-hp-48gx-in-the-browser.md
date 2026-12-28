---
id: 10
type: story
title: "Users load and save programs of the HP 48GX in the browser"
parent: epic-hp-48gx
covers: [REQ-18, REQ-19, REQ-20]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-objects.md, _bmad-output/epic-hp-48gx/hp48gx-hardware.md]
after: [4, 8, 9]
refined: true
hitl: true
risk: medium
---

# Users load and save programs of the HP 48GX in the browser

## Description

Two menu entries of the web HP 48GX load an object from a file onto level 1 of the stack, and save the object on level 1 as a file, with the rules of the desktop plugin. If a file is refused, the calculator shows the reason in a message. A person loads and saves programs on a computer and a phone.

## Requirements

"As on the desktop" means the rules of story 4 and of hp48gx-objects.md, sections 1 to 4 and 9.

- **REQ-18 — Entries:** WHILE a ROM runs, the menu of the web HP 48GX shall offer `Load object…` and `Save object…`.
- **REQ-18 — Load:** WHEN the user selects a binary or a text file, the web HP 48GX shall put its object on level 1, as on the desktop.
- **REQ-18 — ROM file stays:** WHEN the user selects an object file, the browser shall still keep the ROM file for the next visit.
- **REQ-18 — One time:** WHEN the user returns or loads the page again, the web HP 48GX shall not load the object file again.
- **REQ-18 — Kept:** WHEN an object was loaded, the kept memory shall contain it without a further key of the user.
- **REQ-18 — Waiting load:** WHILE the program calculates, the web HP 48GX shall wait with a load until the program waits for a key.
- **REQ-19 — Save:** WHEN the user chooses to save, the browser shall save the object on level 1 as the file `object.hp`.
- **REQ-19 — Same file:** For the same object, the web HP 48GX shall supply the same bytes as the desktop plugin.
- **REQ-19 — Unchanged:** WHEN the web HP 48GX saves, the stack and the memory of the calculator shall stay unchanged.
- **REQ-19 — Waiting save:** WHILE the program calculates, the web HP 48GX shall wait with a save for at most 4 seconds.
- **REQ-20 — Still busy:** IF the program calculates longer than these 4 seconds, THEN the web HP 48GX shall save nothing and name the reason.
- **REQ-20 — Refusals:** IF the desktop plugin would refuse the file or the save, THEN the web HP 48GX shall refuse it with the same reason.
- **REQ-20 — Unchanged:** WHEN the web HP 48GX refuses a file or a save, it shall leave the stack as it was.
- **REQ-20 — Message:** WHEN the web HP 48GX refuses, it shall show the reason in a message over the calculator until the user closes it.
- **REQ-20 — Closing:** The user shall be able to close the message with its button, Enter, or Esc.
- **REQ-20 — Keys:** WHILE the message is shown, the computer keyboard shall press no key of the calculator.
- **REQ-20 — Change of the ROM:** WHEN the user removes or changes the ROM file during a waiting load or save, the web HP 48GX shall end it without a change.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- The engine gets the bytes of a file and gives the bytes to save, or a reason. Only the page reads files and shows messages.
- Must not change: the web app of Calcseum, the messages between it and a model, the form of the kept state, the entries for the ROM file and the sound, and the desktop plugin.
- Not in this story: memory cards (story 17), saving as text, several files at once, and a name for the file that the user types in the calculator.

## Verification

Tests with a ROM read `roms/gxrom-k` of Calcseum and are reported as skipped without it. No file of another author is in the repository.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-18, REQ-19, REQ-20 | The cases of the desktop engine for object files and for the exchange with the program | The same objects, bytes, and reasons in TypeScript | Automated tests, partly with a ROM |
| REQ-19 | `« 2 * »` on level 1, saved | A download `object.hp` with `HPHP48-K` and the bytes that the C# engine writes | Browser test with a ROM |
| REQ-18 | This file, loaded with an empty stack | Level 1 shows `« 2 * »`; `5`, SWAP, EVAL give 10 | Browser test with a ROM |
| REQ-18 | Then a reload without a key | The object is on level 1 one time; the ROM runs without a selection | Browser test with a ROM |
| REQ-18 | A load during `4 WAIT` | The object comes after the wait | Test with a ROM |
| REQ-19 | A save during `2 WAIT`, and during `10 WAIT` | A download after the wait; no download and a reason | Test with a ROM |
| REQ-20 | A file without a header, a cut object, a file over 512 KB, the calculator off, an empty stack, another revision | The reason in the message; the stack is unchanged; no download | Automated tests, partly with a ROM |
| REQ-20 | The message, closed by button, Enter, and Esc; a digit key while it is shown | It closes; the digit and Esc do not reach the calculator | Browser test |
| REQ-20 | Remove ROM file during a waiting load | The kept memory has no new object | Test with a ROM |
| INV-6 | All browser cases | No request contains a file | Browser test |
| All | A person saves and loads a program on a computer and a phone, also one from the desktop app | The program runs on each | Person |

Verify: A program saved on the desktop runs in the browser and the other way round, also on a phone.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- pattern — _bmad-output/epic-hp-48gx/tickets/story-users-load-and-save-programs-of-the-hp-48gx-as-files.md, Requirements
- objects — _bmad-output/epic-hp-48gx/hp48gx-objects.md, sections 1 to 4 and 9
- kept memory — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, section 12.7
- file for once and file to save — ../calcseum-models/docs/guide.md, sections "A file for once" and "A file for the user"

## Notes

- Risk: medium, because a wrong push can damage the kept memory of the user; the rules are proven on the desktop.
- Decision: 2026-12-28, The reason of a refusal is shown in a message over the calculator, see the Notes of the epic.
- Why 4 seconds: the web app takes a file to save only within 5 seconds after the choice (story 9). Later it would ignore the file without a word.
- Decision: 2026-12-28, The file is always named `object.hp`; the browser adds a number if the name exists. On the desktop, the user types the name.
- Decision: 2026-12-28, Without a ROM, both entries are missing in the menu. On the desktop, they are there and give a reason.
- Built in calcseum-models; the documents in Calcseum that describe the web HP 48GX change too.
- Order of the upload: the web app with story 9 comes first.
- Decision: 2026-12-28, The user approved this story.
