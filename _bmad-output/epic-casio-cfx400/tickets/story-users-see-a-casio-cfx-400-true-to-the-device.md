---
id: 5
type: story
title: "Users see a Casio CFX-400 true to the device"
parent: epic-casio-cfx400
covers: [REQ-20, REQ-21, REQ-22, REQ-23, REQ-27]
invariants: [INV-1, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-look.md, _bmad-output/epic-casio-cfx400/cfx400-behaviour.md]
after: [1]
refined: true
hitl: true
risk: low
---

# Users see a Casio CFX-400 true to the device

## Description

The plain drawing of stories 1 to 4 gives way to the watch head true to scale, after cfx400-look.md, and the computer keyboard presses its keys and buttons. The README and the package carry the model. A person compares the drawing with photo W and starts the packed app.

## Requirements

- **REQ-20 — Look:** The CFX-400 shall appear as a vector drawing of the watch head after cfx400-look.md, 34 × 42.5 mm, without the bracelet.
- **REQ-20 — Labels:** The drawing shall show the labels of all 16 keys and the 4 button names as cfx400-look.md lists them.
- **REQ-20 — No logo:** The drawing shall show "Calcseum" in place of the logo CASIO, and no JAPAN N.
- **REQ-20 — Display:** The LCD shall show every display of the engine with segments at the places of cfx400-look.md.
- **REQ-20 — Buttons:** WHEN the user clicks a button of the case, the CFX-400 shall press it, as before.
- **REQ-21 — Computer keyboard:** WHEN the user presses a computer key of the table in the Notes, the CFX-400 shall press its key or button.
- **REQ-21 — Held:** WHILE the user holds a computer key, the CFX-400 shall hold its key or button and count it once.
- **REQ-21 — Other keys:** IF the user presses another computer key, or one with Ctrl or Alt, THEN the CFX-400 shall change nothing.
- **REQ-22 — Only the watch:** The CFX-400 shall appear and be operated as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-23 — Documents:** The README of Calcseum shall describe the CFX-400: its modes, the setting, the computer keyboard, the kept state, and `--model "Casio CFX-400"`.
- **REQ-27 — Package:** The package script shall put the plugin `casio-cfx-400` into the zip file.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app)
- Must not change: the engine of the CFX-400, the other models, and the app.
- Not in this story: the web model and the README of calcseum-models (story 6); the bracelet; the thickness of the case.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-20 | Case, display window, LCD, key grid, and buttons | Their places, sizes, and colours follow cfx400-look.md | Automated test |
| REQ-20 | Labels of the front and of the keys | "Calcseum", CFX-400, SCIENTIFIC CALCULATOR, the button names, all key labels; no CASIO, no JAPAN N | Automated test; review |
| REQ-20 | Time, scientific, base-n, error, `C1` | The segments and signs at their places of cfx400-look.md | Automated test |
| REQ-20 | The drawing beside photo W | Same proportions, arrangement, and colours | A person compares the look |
| REQ-21 | Each computer key of the table, also on the number pad | The same display as a click on the key or button | Automated test |
| REQ-21 | B held 2 s on the computer keyboard in the time mode | The seconds flash | Automated test |
| REQ-21 | Another key, or a matching one with Ctrl or Alt | Nothing changes | Automated test |
| REQ-22 | Click beside the outline, drag, scale, minimize, close | As with the HP-35 | Automated test; check of the real window |
| REQ-23 | The README | A section on the CFX-400 with the keyboard table | Review |
| REQ-27 | The unpacked zip file, without an installed .NET | It contains `plugins/casio-cfx-400`, and `--model "Casio CFX-400"` starts it | Package script; start of the package |
| INV-1 | The files of the story | No photo, no scan, no logo | Review |
| INV-4 | The project of the app | Unchanged | Review |

Verify: In the package, the CFX-400 lies on the desktop without a window, looks like photo W, and is operated from the computer keyboard.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- look — _bmad-output/epic-casio-cfx400/cfx400-look.md
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, sections Buttons and keys, Display
- photo W — https://commons.wikimedia.org/wiki/File:Cfx400c.JPG (front, time mode, public domain)
- window rules — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md, REQ-19 and REQ-20
- pattern — _bmad-output/epic-casio-mg880/tickets/story-users-operate-a-calculator-that-looks-like-an-mg-880.md

## Notes

- The person's steps: compare the drawing with photo W; start the packed app and use the computer keyboard.
- The drawing must cover the displays of story 4 (AL, ST, alarm and signal marks, SPLIT); if story 4 is not built yet, they are drawn from cfx400-look.md without a test.
- If the labels need a font, its licence goes into the package.
- Decision: 2026-12-28, "Calcseum" replaces the logo CASIO; the dark key panel of photo W; JAPAN N is not drawn. The user approved it.
- Decision: 2026-12-28, The computer keyboard is our own choice; the build adds it to cfx400-behaviour.md. The user approved it.

  | Computer key | CFX-400 |
  |---|---|
  | 0 to 9, also on the number pad | the digit |
  | . or , | the point |
  | + − * / | + − × ÷ |
  | Enter or = | = |
  | B or Backspace | button B (C/ADJ) |
  | C or Delete | button C (MODE/AC) |
  | L | button L (LIGHT/F1) |
  | A | button A (F2/INV) |
