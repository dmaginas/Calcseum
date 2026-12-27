---
id: 1
type: story
title: "Users calculate with the original program of the HP 48GX"
parent: epic-hp-48gx
covers: [REQ-01, REQ-03, REQ-04, REQ-05, REQ-06, REQ-08, REQ-09, REQ-29]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-processor.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [11]
refined: true
hitl: true
risk: high
---

# Users calculate with the original program of the HP 48GX

## Description

With a ROM file in its plugin folder, the HP 48GX starts its original program and calculates, in a plain drawing with a working display and 49 keys. Without the file, the display says that it is missing. A person supplies the ROM file and tries the calculator.

## Requirements

Sections with a number are those of hp48gx-hardware.md.

- **REQ-01 — Model:** The desktop app shall offer the plugin `hp-48gx` with the name `HP 48GX`.
- **REQ-03 — Memory:** The emulator shall map ROM, 128 KB of RAM, and registers as the sections 1 and 7 describe.
- **REQ-03 — Registers:** The emulator shall answer each access to the hardware registers as section 2 describes.
- **REQ-03 — Timers:** The emulator shall run both timers as section 2.6 describes, with the time that the caller supplies.
- **REQ-03 — Interrupts:** The emulator shall raise and end interrupts as section 5 describes.
- **REQ-04 — Picture:** The HP 48GX shall show the 131 × 64 pixels of both pictures as section 3 describes.
- **REQ-04 — Annunciators:** The HP 48GX shall show the six annunciators as section 2.1 describes.
- **REQ-05 — Keys:** WHILE the user holds a key by mouse or touch, the program shall find it in the matrix of section 4.1.
- **REQ-05 — Short press:** IF a key is down for a shorter time than the program needs, THEN the emulator shall hold it until the program finds it.
- **REQ-05 — Quick presses:** WHEN the user presses several keys quickly one after the other, the program shall receive all of them in their order.
- **REQ-06 — ROM found:** WHEN the HP 48GX appears and `rom/hp-48gx.rom` in its plugin folder is valid, the HP 48GX shall run this program.
- **REQ-06 — Valid file:** The plugin shall accept a file as section 9.3 recommends: its size, its text, and both checksums.
- **REQ-08 — No ROM:** WHILE no valid ROM file is there, the display shall say that a ROM file is missing.
- **REQ-09 — Reason:** IF the file is missing or invalid, THEN the line about the engine shall name the reason.
- **REQ-09 — Engine named:** WHILE the program runs, the line about the engine shall name the revision of the ROM.
- **REQ-29 — Shared cases:** The C# tests shall read their cases of keys and displays from a data file in `tests/cases`.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- Must not change: the app, the plugin interface, and the other models.
- Not in this story: the exact speed, the clock of the computer, the kept memory, the true look, the computer keyboard, sound, files, cards, and the package.

## Verification

Tests with a ROM read `roms/gxrom-k`, which Git ignores. If it is missing, they are reported as skipped. They compare the text of the display. The shapes of the letters come from the ROM of the user during the test, and are stored nowhere.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-03 | CONFIG, UNCNFG, RESET, and C=ID for each controller; overlaps; both values of DA19 | The answers of section 1 | Automated test without a ROM |
| REQ-03 | Each register: write, read, state after a reset | Section 2, with the two check values of the CRC | Automated test without a ROM |
| REQ-03 | Both timers with INT and WKE, one second | The event at the highest bit; 16 and 8192 steps | Automated test without a ROM |
| REQ-04 | Own pictures with an offset, a line offset, and a menu | The expected pixels | Automated test without a ROM |
| REQ-05 | Each of the 49 keys alone, and two at once | The bits of the matrix | Automated test without a ROM |
| REQ-05 | A press of 1 ms; ten digits pressed quickly | One digit; all ten in their order | Test with a ROM |
| REQ-06 | Start with an empty RAM, then NO | `Try To Recover Memory?`, then `Memory Clear`, then the empty stack | Test with a ROM |
| REQ-06 | The own test of the calculator: ON-D, then C | `IROM OK` | Test with a ROM |
| REQ-06, REQ-29 | The cases C01 to C12, C14, C42, and C43 of hp48gx-behaviour.md | The printed results | Test with a ROM |
| REQ-08, REQ-09 | No file; wrong size; no text of a version; a changed byte; a file that cannot be read | The notice in the display and the matching reason | Automated test without a ROM |
| INV-1 | The files of the story | No ROM, no part of its content, no emulator code | Review |

Verify: With the ROM file, press NO at the start, then `4.7 ENTER 2.1 yˣ`: the display shows `25.7872779682`. Without the file, the display says that it is missing.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md
- processor — _bmad-output/epic-hp-48gx/hp48gx-processor.md
- behaviour — _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, sections 1 to 4
- pattern — _bmad-output/epic-hp35-emulator/epic-hp35-emulator.md

## Notes

- Risk: high, because the original program uses nearly every rule of the hardware, and an error can show far from its cause.
- Check beyond the criteria: run the 29 other cases of hp48gx-behaviour.md once, and record which of them pass.
- Until story 2 keeps the memory, the program asks `Try To Recover Memory?` at each start, and the user presses NO.
- Assumption: Keys pressed while the program calculates wait in their order, as for the HP-35 (decision of 2026-12-23).
- The labels marked S in hp48gx-behaviour.md are not proved. The plain drawing may use them; story 3 compares them with photos.
- Checked on 2026-12-27: a small throwaway machine, written only from the documents, started the ROM file of the user, showed `Memory Clear`, and calculated. So the documents are enough for this story.
- Decision: 2026-12-27, The user approved this story, hp48gx-hardware.md, and hp48gx-behaviour.md.
