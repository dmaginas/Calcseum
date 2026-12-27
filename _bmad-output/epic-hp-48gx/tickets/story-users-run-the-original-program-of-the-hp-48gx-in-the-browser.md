---
id: 7
type: story
title: "Users run the original program of the HP 48GX in the browser"
parent: epic-hp-48gx
covers: [REQ-03, REQ-04, REQ-05, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-29]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, _bmad-output/epic-web-version/epic-web-version.md]
after: [13, 2]
refined: true
hitl: true
risk: high
---

# Users run the original program of the HP 48GX in the browser

## Description

With a ROM file chosen in the menu, the web HP 48GX starts its original program on the processor of story 13 and calculates in a plain drawing, at its speed, with the clock of the device, and off and on. A person chooses their ROM file and calculates in a desktop browser and on a phone.

## Requirements

Sections with a number are those of hp48gx-hardware.md. The C# engine of the stories 1 and 2 is the reference; the TypeScript engine follows its rules, its own choices of section 12 included.

- **REQ-03 — Memory:** The web emulator shall map ROM, 128 KB of RAM, and registers as the sections 1 and 7 describe.
- **REQ-03 — Registers:** The web emulator shall answer each access to the hardware registers as section 2 describes.
- **REQ-03 — Timers:** The web emulator shall run both timers as section 2.6 describes, with the time that the page supplies.
- **REQ-03 — Interrupts:** The web emulator shall raise and end interrupts as section 5 describes.
- **REQ-04 — Picture:** The web HP 48GX shall show the 131 × 64 pixels of both pictures as section 3 describes.
- **REQ-04 — Annunciators:** The web HP 48GX shall show the six annunciators as section 2.1 describes.
- **REQ-05 — Keys:** WHILE the user holds a key by mouse or touch, the program shall find it in the matrix of section 4.1.
- **REQ-05 — Short and quick presses:** The web emulator shall pass keys through the key queue of section 12.1.
- **REQ-07 — ROM chosen:** WHEN the user chooses a valid ROM file in the menu, the web HP 48GX shall run this program.
- **REQ-07 — Valid file:** The web model shall accept a file as section 9.3 recommends: its size, its text, and both checksums.
- **REQ-08 — No ROM:** WHILE no valid ROM file is chosen, the display shall say that a ROM file is missing.
- **REQ-09 — Reason:** IF the chosen file is invalid or cannot be read, THEN the line about the engine shall name the reason.
- **REQ-09 — Engine named:** WHILE the program runs, the line about the engine shall name the revision of the ROM.
- **REQ-10 — Speed:** The web emulator shall execute the quarter cycles of section 6, for the display on and off.
- **REQ-10 — Long step:** IF the browser falls behind, THEN the web emulator shall follow the rule Long step of section 12.5.
- **REQ-11 — Clock at the start:** WHEN the program starts, the web emulator shall set its clock to the local date and time of the device, as section 6.1 describes.
- **REQ-11 — Real time:** WHILE the page is visible, the HP 48GX clock shall differ from the device clock by at most 1 second an hour.
- **REQ-11 — Hidden page:** WHILE the page is hidden, the web emulator shall stand still.
- **REQ-11 — Missed time:** WHEN the page is shown again, the web emulator shall add the missed time to its clock, as section 12.3 describes.
- **REQ-11 — Alarm after return:** WHEN the page is shown again and an alarm passed meanwhile, the program shall report it within 1 second.
- **REQ-12 — Off:** WHEN the program switches the calculator off, the display shall be dark, without annunciators.
- **REQ-12 — On:** WHEN the user presses ON while the calculator is off, the web HP 48GX shall show its stack again.
- **REQ-29 — Shared cases:** The TypeScript tests shall read the cases of keys and displays from a copy of `tests/cases/hp-48gx.json`.
- **REQ-29 — Copy checked:** IF the copy differs from the original in Calcseum, THEN the check of the shared cases shall fail.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- The engine is plain TypeScript in `models/hp-48gx` of calcseum-models, on `shared/saturn`; only the page reads the clock and the file.
- The web app of Calcseum gets only the entry of the model in its list; it learns nothing about the HP 48GX.
- Must not change: the desktop plugin, the C# engines, the shared cases, and the other web models.
- Not in this story: the true look and the computer keyboard (story 14), the kept memory and sound (story 8), the ROM file kept between visits (story 12), objects and cards (story 10), revisions other than K for anything but the start.

## Verification

Tests with a ROM read `roms/gxrom-k` of Calcseum and are reported as skipped without it, as those of the HP-35. They compare the text of the display, read from the pixels with the letters of the ROM during the test.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-03 | The cases without a ROM of the C# tests for controllers, registers, timers, and interrupts | The same values | Automated test (Vitest) |
| REQ-04 | Own pictures with an offset, a line offset, and a menu | The expected pixels | Automated test |
| REQ-05 | Each of the 49 keys; a press of 1 ms; ten digits quickly | The matrix bits; one digit; all ten in order | Automated test, with a ROM for the last two |
| REQ-07, REQ-29 | The shared cases of `hp-48gx.json` | The printed results, as in C# | Test with a ROM |
| REQ-07 | ON-D, then C | `IROM OK` | Test with a ROM |
| REQ-08, REQ-09 | No file; wrong size; no text of a version; a changed byte; a file that cannot be read | The notice and the matching reason | Automated test and browser test |
| REQ-10 | One second with the display on and off | 7,083,000 and 7,868,000 quarter cycles | Automated test |
| REQ-11 | Start at a given time, NO, then DATE and TIME | This date and time | Test with a ROM |
| REQ-11 | The page hidden for 1 minute, then shown; an alarm due while hidden | The clock 1 minute further; the alarm within 1 s of the return | Browser test |
| REQ-12 | RS(ON), a digit, then ON | Dark, still dark, the old stack | Test with a ROM |
| INV-6 | Choose the ROM file and calculate | No request carries the file or memory | Browser test of the network |
| Person | Choose the ROM file, `4.7 ENTER 2.1 yˣ`, in a desktop browser and on a phone | `25.7872779682`; the phone keeps up, or its speed is noted | Person |

Verify: Choose the ROM file in the menu, press NO, then `4.7 ENTER 2.1 yˣ`: the display shows `25.7872779682`. Without a file, the display says that it is missing.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, sections 1 to 7, 9, and 12
- behaviour — _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, the cases of `hp-48gx.json`
- siblings — _bmad-output/epic-hp-48gx/tickets/story-users-calculate-with-the-original-program-of-the-hp-48gx.md and story-users-find-their-programs-again-in-the-hp-48gx.md, the desktop checks
- web app — _bmad-output/epic-web-version/epic-web-version.md, external models and menu entries
- pattern — calcseum-models, models/hp-35, the ROM file chosen in the menu and the tests with a ROM

## Notes

- Built in the repository calcseum-models, as an external model; `web/public/models.json` of Calcseum gets its entry in this story.
- Risk: high, because the port can differ from the C# engine at any place, and a difference shows only deep in the original program.
- Check beyond the criteria: both engines run the same key sequence of a few minutes from the start, and the review compares their RAM and registers afterwards.
- From story 13: the speed of the processor on a phone, measured there, says whether a phone keeps real time. If not, the rule Long step keeps the clock right and the calculator only reacts more slowly.
- Decision: 2026-12-27, While the page is hidden, the HP 48GX stands still; at the return its clock gets the missed time, and an alarm that passed is reported then, as the MG-880 stands still.
- Decision: 2026-12-27, The menu of the site offers the HP 48GX already in this story, in its plain drawing; story 14 brings the true look.
