---
id: 8
type: story
title: "Users calculate on a TI-30X Plus in the browser"
parent: epic-ti30x-plus
covers: [REQ-29, REQ-31, REQ-32]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md, _bmad-output/epic-ti30x-plus/ti30x-look.md]
after: [4, 5, 6, 7, 9, 13, 14, 15, 17, 18, 19, 20, 21, 22, 23, 24]
refined: true
hitl: true
risk: medium
---

# Users calculate on a TI-30X Plus in the browser

## Description

The TI-30X Plus comes to the web version as an external model from `calcseum-models`, with all functions, the drawing, the computer keyboard, and the kept state of the desktop plugin. A person uses it on a computer and on a phone and compares the drawing with the desktop app.

## Requirements

- **REQ-31 — Own folder:** The repository `calcseum-models` shall hold the TI-30X Plus with its engine, drawing, and tests in the folder `models/ti-30x-plus`.
- **REQ-31 — Listed:** The file `models.json` of Calcseum shall list the TI-30X Plus with the name `TI-30X Plus MathPrint` and the year `2018`.
- **REQ-31 — Behaviour:** WHEN the user presses keys, the web TI-30X Plus shall show the displays of ti30x-behaviour.md.
- **REQ-32 — Shared cases:** The TypeScript engine shall pass each case of a copy of `tests/cases/ti-30x-plus.json`.
- **REQ-32 — Other engine tests:** The TypeScript tests shall check, with the same source, each engine case in the C# test code of the TI-30X Plus.
- **REQ-32 — Copies compared:** IF the copy is missing or differs from Calcseum, THEN the automated check shall fail.
- **REQ-31 — Long calculation:** The web TI-30X Plus shall show the result of the longest sum that gives no Break within 5 seconds on the owner's computer.
- **REQ-23 — Three minutes:** WHEN 3 minutes have passed since the last key, also on a hidden page, the web TI-30X Plus shall be off.
- **REQ-24 — Kept:** WHEN the user opens the web TI-30X Plus again, it shall have all that the desktop plugin keeps.
- **REQ-25 — Damaged state:** IF the kept state is damaged, THEN the web TI-30X Plus shall start as after a reset.
- **REQ-24 — Storage refused:** IF the browser refuses the storage, THEN the web TI-30X Plus shall work without a message and keep its values until the page is closed.
- **REQ-26 — Look:** The web TI-30X Plus shall draw itself as SVG with the measures, colours, labels, and dots of ti30x-look.md.
- **REQ-26 — No lines between dots:** The web TI-30X Plus shall show no light lines between neighbouring dots at any size of the window.
- **REQ-26 — Size:** The web app shall show the whole TI-30X Plus, scaled in proportion, in windows from 360 × 640 CSS pixels.
- **REQ-26 — Largest size:** The web app shall draw the TI-30X Plus at most 790 CSS pixels high.
- **REQ-26 — Pressed key:** WHILE a key is held by mouse, touch, or computer keyboard, the web TI-30X Plus shall draw it pressed.
- **REQ-31 — Touch:** WHEN a finger touches the gap beside a key, the web TI-30X Plus shall press the nearest key.
- **REQ-27 — Computer keyboard:** WHEN the user presses a computer key of ti30x-behaviour.md, section Computer keyboard, except Tab, the web TI-30X Plus shall press its key.
- **REQ-27 — 2nd:** WHEN the user presses Z, the web TI-30X Plus shall press 2nd.
- **REQ-27 — Lost keyboard:** WHEN the page loses the keyboard or the menu opens, the web TI-30X Plus shall release all held keys.
- **REQ-29 — Documents:** The documents of both repositories shall describe the TI-30X Plus as complete on the desktop and in the browser.
- **REQ-29 — Licences:** The built site of `calcseum-models` shall contain the licence of each font whose letters the TI-30X Plus shows.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the web app of Calcseum except `models.json` and documents, the desktop app with its TI-30X Plus, `tests/cases`, the messages between app and model, and the other web models.
- Not in this story: an exchange of the kept state between desktop and browser, the upload of the sites, and a new release for Windows.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-32 | All 987 cases of `ti-30x-plus.json` | The listed displays | Automated test, sources of the cases |
| REQ-32 | The engine cases in the C# test code | The same results | Automated test, same sources |
| REQ-32 | The copy missing; one display changed in the copy | The check fails | Existing check; once by hand |
| REQ-31 | `1/2 + 1/3` with n/d, by mouse, touch, and computer keyboard | `5/6` as a stacked fraction each time | Browser test, own calculation |
| REQ-31 | The regression of p. 39: L1 1 to 5, L2 5 8 11 14 17 | `a=3`, `b=2`, `r²=1` | Browser test, source guidebook p. 39 |
| REQ-31 | The longest sums of the C# tests, in Chromium | The result, or Break, within 5 s | Measured once in the build; owner's computer |
| REQ-23 | `12 +`, then 3 minutes, page visible and hidden; then on | Off; then `12+` again | Browser test with a set clock, source guidebook p. 1 |
| REQ-24 | Modes, a variable, a list with its formula, f(x), and the history; reload | All as before, the home screen empty | Browser test, source own choices of story 6 |
| REQ-25 | Stored text `abc`; a value missing; a list of 51 elements | A reset calculator, no message | Automated test, source own choices of story 6 |
| REQ-24 | Storage that throws on reading and on writing | Works, no message | Automated test, source own choice |
| REQ-26 | Case, solar cell, display, 45 keys, labels, and signs of the status line | Places and colours of ti30x-look.md | Automated and browser test |
| REQ-26 | A full row of dots in windows of 360 × 640 and 1920 × 1080 | No light line between the dots; the whole calculator, at most 790 high | Browser test |
| REQ-31 | A finger in the gap beside a key, and at the edge of the arrow pad; the same by mouse | The nearest key; nothing | Browser test, source own choice |
| REQ-26 | A click and a touch into each quarter of the arrow pad | The arrow key of this quarter | Browser test |
| REQ-27 | Each line of the table; Z; Tab; Ctrl+C; X held, then the menu opens | Its key; 2nd; the focus moves; nothing; no key is drawn as pressed | Browser test |
| REQ-31 | The TI-30X Plus in the showcase | The label `TI-30X Plus MathPrint, 2018` with author, version, and address | Browser test |
| REQ-29 | READMEs of both repositories; the built `licences.txt` | They name the web TI-30X Plus; its font licences | Review; automated test |
| INV-1, INV-3, INV-4 | The files of the story | No scan, photo, or logo; no clock or page in the engine; no TI-30X Plus code in the web app | Review |

Verify: A person calculates a fraction and a regression on a computer and a phone, finds a variable again after a reload, and sees the same drawing as in the desktop app.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, all sections
- look — _bmad-output/epic-ti30x-plus/ti30x-look.md
- messages, page, and storage — <https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md>
- pattern — _bmad-output/epic-casio-cfx400/tickets/story-users-calculate-and-tell-the-time-on-a-casio-cfx-400-in-the.md

## Notes

- Built in `calcseum-models`; in Calcseum, only `models.json` and documents change. Push Calcseum first, because the tests there read its cases and its list.
- The person's steps: use the calculator on a computer and on a phone, and compare the drawing.
- Risk: medium, because it is the largest port so far, about 12,000 lines of the C# engine; the 987 shared cases check it.
- The TI-30X Plus has no sound, so the menu gets no entry `Sound`.
- At the smallest window, a key is about 20 CSS pixels high, and the small labels are hard to read.
- For the plan: the parts of the engine and the drawing can be built at the same time, once the numbers, the screen, and the key names are settled.
- Decision: 2027-01-01, The story is not split. An engine without its drawing shows the user nothing, and the change in Calcseum is only the list and documents. The owner approved it.
- Decision: 2027-01-01, Z presses 2nd in place of Tab, as on the web EL-531TH, because Tab moves the focus to the menu. The owner approved it.
- Decision: 2027-01-01, A finger in a gap presses the nearest key, as on the web HP-35 and the web HP 48GX. The mouse presses nothing there. The owner approved it.
- Decision: 2027-01-01, The state has the name `ti-30x-plus.state` in the storage of the browser; with two windows, the last change stays, as with the CFX-400. The owner approved it.
- Decision: 2027-01-01, 5 seconds for the longest sum is an own choice; nothing was measured yet. Without a change of its limits, the desktop needs about 2 seconds. If the build misses it, the owner decides. The owner approved it.
