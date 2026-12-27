---
id: 4
type: story
title: "Users load and save programs of the HP 48GX as files"
parent: epic-hp-48gx
covers: [REQ-18, REQ-19, REQ-20, REQ-26]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-objects.md, _bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [2]
refined: true
hitl: true
risk: medium
---

# Users load and save programs of the HP 48GX as files

## Description

Two menu entries of the HP 48GX load an object from a binary or a text file onto level 1 of the stack, and save the object on level 1 into a binary file. The desktop app gets an interface through which a plugin supplies such entries. A person loads programs of other authors from files and saves one of their own.

## Requirements

Sections with a number are those of hp48gx-objects.md.

- **REQ-26 — Entries shown:** WHERE the view of a plugin supplies menu entries, the desktop app shall show them in its menu, below the line about the engine.
- **REQ-26 — File to open:** WHEN the user chooses an entry to open a file, the desktop app shall pass the file from a file selection to the view.
- **REQ-26 — File to save:** WHEN the user chooses an entry to save a file, the desktop app shall pass the place from a file selection to the view.
- **REQ-26 — Cancel:** WHEN the user cancels a file selection, the desktop app shall pass nothing to the view.
- **REQ-26 — Message:** WHEN a view reports a reason for a refusal, the desktop app shall show it to the user in a message that the user closes.
- **REQ-26 — Other plugins:** WHERE a plugin supplies no menu entries, the desktop app shall show the same menu as before this story.
- **REQ-18 — Entries:** The HP 48GX shall offer the menu entries `Load object…` and `Save object…`.
- **REQ-18 — Binary file:** WHEN the user chooses a file with the header `HPHP48-`, the HP 48GX shall put its object on level 1, as section 3.7 describes.
- **REQ-18 — Text file:** WHEN the user chooses a file with the header `%%HP:`, the HP 48GX shall put the object parsed from its text on level 1.
- **REQ-18 — Not evaluated:** WHEN the parser of the program reads a text file, it shall evaluate none of its objects.
- **REQ-18 — Header:** WHEN the HP 48GX reads a text file, it shall apply the translation mode and the fraction mark of its header, as section 2 describes.
- **REQ-18 — One program:** WHEN the text holds exactly one program, the HP 48GX shall put this program itself on level 1.
- **REQ-18 — Several objects:** WHEN the text holds several objects, the HP 48GX shall put them on level 1 as one program-like object, as section 2.4 describes.
- **REQ-18 — Display:** WHEN an object was put on level 1, the HP 48GX shall show the new stack without any key of the user.
- **REQ-18 — Waiting:** WHILE the program calculates, the HP 48GX shall wait with the load or the save until the program waits for a key.
- **REQ-18 — Halted program:** WHILE a program is halted by HALT or PROMPT, the HP 48GX shall load and save as at the stack.
- **REQ-19 — Save:** WHEN the user saves, the HP 48GX shall write `HPHP48-`, the letter of the ROM revision, and the object on level 1 into the file.
- **REQ-19 — Unchanged:** WHEN the HP 48GX saves, the stack and the memory of the calculator shall stay unchanged.
- **REQ-20 — Unchanged:** WHEN the HP 48GX refuses a file or a save, the stack and the memory of the calculator shall stay unchanged.
- **REQ-20 — No object:** IF the file starts with neither header, THEN the HP 48GX shall refuse the file with the reason.
- **REQ-20 — Damaged object:** IF a binary object has an unknown prologue or is shorter than its size, THEN the HP 48GX shall refuse the file with the reason.
- **REQ-20 — Invalid text:** IF the parser refuses the text, THEN the HP 48GX shall refuse the file with the reason and the position in the text.
- **REQ-20 — Memory:** IF the object does not fit into the free memory, THEN the HP 48GX shall refuse the file with the reason.
- **REQ-20 — Not now:** IF a command line is open or the calculator is off, THEN the HP 48GX shall refuse the file with the reason.
- **REQ-20 — Other environment:** IF an input form or another environment of section 3.8 is active, THEN the HP 48GX shall refuse the file with the reason.
- **REQ-20 — Nothing to save:** IF the stack is empty or level 1 holds an object of unknown size, THEN the HP 48GX shall refuse the save with the reason.
- **REQ-20 — No ROM:** WHILE no valid ROM file is there, the HP 48GX shall refuse both entries with a reason.
- **REQ-20 — File error:** IF a file cannot be read or written, THEN the HP 48GX shall refuse the file with the reason.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- The engine gets the bytes of a file and gives the bytes to save, or a reason. Only the plugin reads and writes files, and only the app shows file selections and messages.
- The app knows only menu entries, file selections, and messages, nothing of objects of the HP 48GX.
- The check of the state in section 3.8 holds for revision K. For another revision, the HP 48GX refuses both entries with a reason.
- Must not change: the menus of the other plugins, the kept memory of story 2, the shared cases of story 1.
- Not in this story: saving as text, the serial port and Kermit, memory cards, and the browser.

## Verification

Tests with a ROM read `roms/gxrom-k` and are reported as skipped without it. Their objects are typed into the calculator or are written by the tests themselves; no file of another author is in the repository.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-26 | A test view with an entry to open, one to save, and one that reports a reason; a cancelled selection | The entries in the menu; the file and the place reach the view; nothing after cancel; the message shows the reason | Automated test of the app |
| REQ-26 | The other four plugins | The menu as before | Automated test of the app |
| REQ-18 | A real, a string, `« 2 * »`, `{ 1 "A" }`, a directory with a variable, each saved by the HP 48GX, then loaded into an empty one | Level 1 shows the object; it reads back equal nibble for nibble; `5` and EVAL of the program give 10; MEM then works | Test with a ROM |
| REQ-18 | Text files `« 2 * »`, `1 2 +`, `{ 1 "A" }`, a name of a stored program, one with `\<<` and T(3), one with F(,) and `3,5` | `« 2 * »` itself; `1 2 +` unevaluated; the list; the name, not run; the program; 3.5 | Test with a ROM |
| REQ-18 | A load while `4 WAIT` runs; at a HALT | The object after the wait; at the halt at once, and CONT goes on | Test with a ROM |
| REQ-19 | Level 1 `« 2 * »` saved | A file `HPHP48-K` and the object; stack and memory unchanged | Test with a ROM |
| REQ-20 | A file without a header, a cut binary object, an unknown prologue, `{ 1 ]` as text, an object larger than the free memory | A reason each, the position for the text; stack and memory unchanged | Test with a ROM |
| REQ-20 | Command line open, calculator off, MODES form, MatrixWriter; empty stack on save; no ROM; another revision | A reason each; nothing changed, no file written | Test with a ROM and automated test without |
| REQ-20 | A file that cannot be read; a place that cannot be written | A reason; nothing changed | Automated test without a ROM |
| INV-3 | The engine | Load and save run without a UI and a file system | Automated test |

Verify: Save `« 2 * »` from level 1 into a file, clear the stack, and load the file: `5` and EVAL give 10. A person also loads programs of other authors as binary and as text files and runs them.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- objects — _bmad-output/epic-hp-48gx/hp48gx-objects.md, sections 1, 2, 3.7, 3.8, and 4
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, sections 5.3 and 12.3
- transfer — HP 48G Series User's Guide, chapter 27 — <https://literature.hpcalc.org/community/hp48g-ug-en.pdf>

## Notes

- Risk: medium, because a wrong push can damage the memory of the user, but story 2 keeps it in a file and an unusable state leads to an empty memory.
- Decision: 2026-12-27, The HP 48GX loads binary and text files.
- Decision: 2026-12-27, It saves only binary files. Saving as text may come later.
- Decision: 2026-12-27, A load or save during a calculation waits until the program waits for a key; with an open command line or the calculator off it is refused with a reason.
- Decision: 2026-12-27, A halted program allows a load and a save, as an ENTER at the halt would.
- Decision: 2026-12-27, A text file with one program gives this program itself, not the wrapper of the parser.
- From the measurement: only ON redraws the stack after a push by RAM, and it changes nothing else; the plugin presses it itself. The text goes through `palparse`, not STR→, because STR→ evaluates.
- From the measurement: revision K compiles small integers as pointers into the ROM. A saved program can therefore depend on the revision; the header names it (section 1.6, gap 16).
- From the code: the engine offers no access to memory and processor state from outside today; section 8 of hp48gx-objects.md lists what the story adds.
- The person tests with programs of other authors from a folder that Git ignores (`hp48-progs/`).
- Decision: 2026-12-27, The user approved this story and the new document hp48gx-objects.md.
