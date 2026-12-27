---
id: 3
type: story
title: "Users see an HP 48GX true to the device"
parent: epic-hp-48gx
covers: [REQ-15, REQ-16, REQ-17, REQ-30]
invariants: [INV-1, INV-4, INV-5]
context: [_bmad-output/epic-hp-48gx/hp48gx-look.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, _bmad-output/epic-hp-48gx/hp48gx-hardware.md]
after: [1]
refined: true
hitl: true
risk: medium
---

# Users see an HP 48GX true to the device

## Description

The HP 48GX is drawn true to scale with its display, its 49 keys, and all their labels, and takes the computer keyboard. A person compares the look, types with the computer keyboard, and starts the package.

## Requirements

- **REQ-15 — Measures:** The HP 48GX shall show case, display, keys, and labels with the places, sizes, and colours of hp48gx-look.md.
- **REQ-15 — No logo:** The front shall show "Calcseum" in place of the logo and the name of the manufacturer.
- **REQ-15 — Picture above 128K RAM:** The front shall leave out the small picture above the label 128K RAM.
- **REQ-15 — Annunciators:** The display shall show the six annunciators in the shapes and places of hp48gx-look.md.
- **REQ-15 — Sharp pixels:** WHILE the window has its size of the start, each pixel of the display shall cover 2 × 2 units of the screen.
- **REQ-15 — Pressed key:** WHILE a key is held by mouse, touch, or computer keyboard, the drawing shall show it pressed.
- **REQ-16 — Computer keyboard:** WHEN the user presses a computer key of section 6 of hp48gx-behaviour.md, the HP 48GX shall press its key.
- **REQ-16 — Held key:** WHILE the user holds this computer key, the HP 48GX shall hold its key.
- **REQ-16 — Several keys:** WHILE the user holds several computer keys, the HP 48GX shall hold all their keys.
- **REQ-16 — Other keys:** IF a computer key is not in section 6 or comes with Ctrl, Alt, or the Windows key, THEN the HP 48GX shall ignore it.
- **REQ-16 — Lost keyboard:** WHEN the window loses the keyboard or its menu opens, the HP 48GX shall release all held keys.
- **REQ-17 — Only the calculator:** The HP 48GX shall appear and be operated as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-08 — Notice kept:** WHILE no valid ROM file is there, the new display shall show the notice of story 1.
- **REQ-30 — Package:** The package script shall put the plugin `hp-48gx` into the zip file, without a ROM.
- **REQ-30 — README:** The README shall describe the operation, the computer keys, the ROM file, and the kept memory of the HP 48GX.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-5` (No source of ROMs)
- Must not change: the app, the plugin interface, the engine, the other models, and the file with the kept memory.
- Not in this story: the contrast that ON with + and − sets, the back, the card slots, sound, files, cards, and the browser.

## Verification

Tests with a ROM read `roms/gxrom-k` and are reported as skipped without it.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-15 | Case, display, and 49 keys | Places, sizes, and colours of hp48gx-look.md | Automated test without a ROM |
| REQ-15 | Labels on and beside the 49 keys | Each label of hp48gx-look.md, in its colour | Automated test without a ROM; review |
| REQ-15 | A click on each of the 49 keys; a click beside its round corner | The key goes down; nothing | Automated test without a ROM |
| REQ-15 | Own pictures in the size of the start; each annunciator alone | Each pixel is 2 × 2; one sign at its place | Automated test without a ROM |
| REQ-15 | The HP 48GX beside the scan | Same proportions, arrangement, and colours | A person compares the look |
| REQ-16 | Each line of section 6, letters in both cases, digits also on the number pad | The matching key goes down and up | Automated test without a ROM |
| REQ-16 | `4.7 Enter 2.1 W`, only from the computer keyboard | `25.7872779682` (UG 3-2) | Test with a ROM |
| REQ-16 | `' Home Home O P T I O N Enter`, only from the computer keyboard | `'OPTION'` on level 1 (UG 5-12) | Test with a ROM |
| REQ-16 | Esc held, C pressed, both released | The empty stack, variables unchanged (UG 5-16) | Test with a ROM |
| REQ-16 | An unknown key; Ctrl+C; Alt+A | Nothing | Automated test without a ROM |
| REQ-16 | A key is held, then the window loses the keyboard | The key is up | Automated test without a ROM |
| REQ-17 | Click beside the outline, drag, scale, reset, minimize, close | As with the HP-35 | Automated test; check of the real window |
| REQ-08 | No ROM file | The notice fits into the display | Automated test without a ROM |
| REQ-30 | The unpacked zip file, without an installed .NET | It contains `plugins/hp-48gx` and no ROM; `--model "HP 48GX"` starts the model | Package script; start of the package |
| INV-1 | The files of the story | No scan, photo, logo, or font without its licence | Review |

Verify: In the package, the HP 48GX lies on the desktop without a window, looks like the scan, and calculates `4.7 Enter 2.1 W` from the computer keyboard.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- look — _bmad-output/epic-hp-48gx/hp48gx-look.md
- keys and computer keyboard — _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, sections 1 and 6
- several keys and key times — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, section 4
- window — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md, REQ-19 and REQ-20
- scan of the front — https://commons.wikimedia.org/wiki/File:HP48GX_Calculator.jpg
- pattern — _bmad-output/epic-sharp-el531th/tickets/story-users-operate-a-calculator-that-looks-like-an-el-531th.md

## Notes

- Risk: medium, because errors are visible at once and lose no data, but many labels can be wrong.
- The scan is under CC BY-SA 4.0. Only measurements are taken from it; the file stays outside the repository.
- The scan and two photos prove all labels that hp48gx-behaviour.md marked S. No new research is needed.
- From the code: the package script takes each project `src/*.Plugin` by itself, and checks for ROMs and font licences. It probably needs no change.
- From the code: the MG-880 already remembers which computer key holds which key, so a release is found even if Shift went up first. The same way fits here.
- The README says what is still missing: sound, files, and memory cards.
- Decision: 2026-12-27, "128K RAM" and "48GX" stay as plain text; the small picture is left out, like "ADVANCED D.A.L." on the EL-531TH, because it could be a trademark.
- Decision: 2026-12-27, Each letter presses the key with this white letter. So E is the menu key E, and Z is EEX; on the other models, E is the exponent.
- Decision: 2026-12-27, Page Up, Page Down, and Home are the left shift, the right shift, and α.
- Decision: 2026-12-27, The user approved this story, hp48gx-look.md, and section 6 of hp48gx-behaviour.md.
