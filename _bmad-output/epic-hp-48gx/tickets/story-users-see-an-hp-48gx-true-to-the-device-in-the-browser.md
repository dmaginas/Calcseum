---
id: 14
type: story
title: "Users see an HP 48GX true to the device in the browser"
parent: epic-hp-48gx
covers: [REQ-15, REQ-16, REQ-30]
invariants: [INV-1, INV-4, INV-5]
context: [_bmad-output/epic-hp-48gx/hp48gx-look.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, _bmad-output/epic-web-version/epic-web-version.md]
after: [7, 3]
refined: true
hitl: true
risk: medium
---

# Users see an HP 48GX true to the device in the browser

## Description

The web HP 48GX of story 7 gets the drawing of the desktop plugin: true to scale, with all labels, and it takes the computer keyboard; the documents of both repositories describe it. A person plots a function in a desktop browser and on a phone and compares the look.

## Requirements

- **REQ-15 — Measures:** The web HP 48GX shall show case, display, keys, and labels with the places, sizes, and colours of hp48gx-look.md.
- **REQ-15 — No logo:** The front shall show "Calcseum" in place of the logo and the name of the manufacturer.
- **REQ-15 — Picture above 128K RAM:** The front shall leave out the small picture above the label 128K RAM.
- **REQ-15 — Annunciators:** The display shall show the six annunciators in the shapes and places of hp48gx-look.md.
- **REQ-15 — Pixels:** The display shall show each of its 131 × 64 pixels as a square of the same size.
- **REQ-15 — Pressed key:** WHILE a key is held by mouse, touch, or computer keyboard, the drawing shall show it pressed.
- **REQ-15 — Key area:** WHEN the user touches a key or its gap on a phone, the web HP 48GX shall press the nearest key, as on the HP-35.
- **REQ-16 — Computer keyboard:** WHEN the user presses a computer key of section 6 of hp48gx-behaviour.md, the web HP 48GX shall press its key.
- **REQ-16 — Held key:** WHILE the user holds this computer key, the web HP 48GX shall hold its key.
- **REQ-16 — Several keys:** WHILE the user holds several computer keys, the web HP 48GX shall hold all their keys.
- **REQ-16 — Other keys:** IF a computer key is not in section 6 or comes with Ctrl, Alt, or Meta, THEN the web HP 48GX shall ignore it.
- **REQ-16 — Lost keyboard:** WHEN the page loses the keyboard or the menu of the web app opens, the web HP 48GX shall release all held keys.
- **REQ-08 — Notice kept:** WHILE no valid ROM file is chosen, the new display shall show the notice of story 7.
- **REQ-30 — Model README:** The README of the model in calcseum-models shall describe the operation, the computer keys, and the ROM file.
- **REQ-30 — Repository READMEs:** The READMEs of calcseum-models and Calcseum shall name the web HP 48GX and what it can do so far.
- **REQ-30 — No ROM:** The check of calcseum-models for ROMs shall pass for the built site with the HP 48GX.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-5` (No source of ROMs)
- The drawing follows hp48gx-look.md and the desktop drawing of story 3; a difference between the two is a defect of one of them.
- Must not change: the engine of story 7, the web app beyond its texts, the desktop plugin, and the other web models.
- Not in this story: the contrast that ON with + and − sets, the back, the card slots, sound, the kept memory, files, and cards.

## Verification

Tests with a ROM read `roms/gxrom-k` of Calcseum and are reported as skipped without it.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-15 | Case, display, and 49 keys | Places, sizes, and colours of hp48gx-look.md | Automated test |
| REQ-15 | Labels on and beside the 49 keys | Each label of hp48gx-look.md, in its colour | Automated test; review |
| REQ-15 | A click on each of the 49 keys; a touch in a gap | The key goes down; the nearest key goes down | Browser test |
| REQ-15 | Own pictures; each annunciator alone | Square pixels; one sign at its place | Automated test |
| REQ-15 | The web HP 48GX beside the desktop plugin, at the same height | The same drawing | A person compares the look |
| REQ-16 | Each line of section 6, letters in both cases, digits also on the number pad | The matching key goes down and up | Browser test |
| REQ-16 | `4.7 Enter 2.1 W`, only from the computer keyboard | `25.7872779682` (UG 3-2) | Browser test with a ROM |
| REQ-16 | Esc held, C pressed, both released | The empty stack (UG 5-16) | Browser test with a ROM |
| REQ-16 | An unknown key; Ctrl+C; a key held, then the menu opens | Nothing; the key is up | Browser test |
| REQ-08 | No ROM file | The notice fits into the display | Browser test |
| REQ-30 | The built site | No ROM; the READMEs name the HP 48GX | `no-roms` check; review |
| Person | Plot `'SIN(X)'` in a desktop browser and on a phone | A drawing true to the device; keys hit at the first try | Person |
| INV-1 | The files of the story | No scan, photo, logo, or font without its licence | Review |

Verify: Choose the ROM file, plot `'SIN(X)'` on a phone, and find the drawing true to the device; type `4.7 Enter 2.1 W` on a computer keyboard and see `25.7872779682`.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Done when
- look — _bmad-output/epic-hp-48gx/hp48gx-look.md
- keys and computer keyboard — _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, sections 1 and 6
- sibling — _bmad-output/epic-hp-48gx/tickets/story-users-see-an-hp-48gx-true-to-the-device.md, the desktop drawing and its checks
- web app — _bmad-output/epic-web-version/epic-web-version.md, the computer keyboard and the menu
- pattern — calcseum-models, models/el-531th, the drawing, labels, and computer keyboard of a web model

## Notes

- Built in the repository calcseum-models; the README of Calcseum changes too.
- Risk: medium, because a wrong drawing is seen at once and harms nothing else, but the phone is the hardest place for small labels.
- From the code: the web app takes Esc only while its menu or a notice is open (`web/src/App.svelte`), so Esc can press ON as on the desktop.
