---
id: 6
type: story
title: "Users calculate and tell the time on a Casio CFX-400 in the browser"
parent: epic-casio-cfx400
covers: [REQ-23, REQ-24, REQ-25]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-behaviour.md, _bmad-output/epic-casio-cfx400/cfx400-look.md]
after: [2, 4, 5, 7]
refined: true
hitl: true
risk: medium
---

# Users calculate and tell the time on a Casio CFX-400 in the browser

## Description

The CFX-400 comes to the web version as an external model from `calcseum-models`, with all five modes, the drawing, the computer keyboard, and the kept state, still without sound. A person uses it on a computer and on a phone and compares the drawing with the desktop app.

## Requirements

- **REQ-24 — Own folder:** The repository `calcseum-models` shall hold the CFX-400 with its engine, drawing, and tests in the folder `models/cfx-400`.
- **REQ-24 — Listed:** The file `models.json` of Calcseum shall list the CFX-400 with the name `Casio CFX-400` and the year `1985`.
- **REQ-24 — Behaviour:** WHEN the user presses keys or buttons, the web CFX-400 shall show the displays of cfx400-behaviour.md, in all five modes.
- **REQ-24 — Start:** WHEN the web CFX-400 is shown, it shall show the time.
- **REQ-09 — Time:** The web CFX-400 shall show the local time and date of the computer or phone, plus the kept difference.
- **REQ-10 — Hold:** WHEN the user holds B for 2 s by mouse, touch, or computer keyboard in the time mode, the web CFX-400 shall start the setting.
- **REQ-14 — Clock set:** WHILE the stopwatch runs, a change of the computer's clock shall not change its time.
- **REQ-14 — Hidden page:** WHEN a hidden page is visible again, the web CFX-400 shall show the present time and a stopwatch that ran on.
- **REQ-16 — Light:** WHILE the user holds L in the time mode by mouse, touch, or computer keyboard, the web CFX-400 shall light its display.
- **REQ-17 — Kept:** WHEN the user opens the web CFX-400 again, it shall have the memory, angle unit, 12/24 choice, time difference, and alarm of before.
- **REQ-18 — Damaged state:** IF the kept state is damaged, THEN the web CFX-400 shall start as a new watch.
- **REQ-17 — Storage refused:** IF the browser refuses the storage, THEN the web CFX-400 shall work without a message and keep its values until the page is closed.
- **REQ-20 — Look:** The web CFX-400 shall draw itself as SVG with the measures, colours, and labels of cfx400-look.md.
- **REQ-20 — Size:** The web app shall show the whole CFX-400, scaled in proportion, in windows from 360 × 640 CSS pixels.
- **REQ-20 — Largest size:** The web app shall draw the CFX-400 at most as high as the desktop app does at its start.
- **REQ-20 — Pressed key:** WHILE a key or button is held, the web CFX-400 shall draw it pressed.
- **REQ-24 — Touch:** WHEN a finger touches B within 42 × 38 units around it, the web CFX-400 shall press B.
- **REQ-21 — Computer keyboard:** WHEN the user presses a computer key of cfx400-behaviour.md, section Computer keyboard, the web CFX-400 shall press its key or button.
- **REQ-21 — Lost keyboard:** WHEN the page loses the keyboard or the menu opens, the web CFX-400 shall release all held keys.
- **REQ-25 — Shared cases:** The TypeScript engine shall pass each case of a copy of `tests/cases/cfx-400.json`.
- **REQ-25 — Other engine tests:** The TypeScript tests shall check, with the same source, each engine case in the C# test code of the CFX-400.
- **REQ-25 — Copies compared:** IF the copy is missing or differs from Calcseum, THEN the automated check shall fail.
- **REQ-23 — Documents:** The documents of both repositories shall describe the web CFX-400 and say that it has no sound yet.
- **REQ-23 — Licences:** The built site of `calcseum-models` shall contain the licence of each font whose letters the CFX-400 shows.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the web app of Calcseum except `models.json` and documents, the desktop app with its CFX-400, `tests/cases`, the messages between app and model, and the other web models.
- Not in this story: every sound and the menu entry `Sound` (story 8).

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-25 | All cases of `cfx-400.json` | The listed displays and tones of the engine | Automated test, sources of the cases |
| REQ-25 | The engine cases in the C# test code | The same results | Automated test, same sources |
| REQ-25 | The copy missing; one display changed in the copy | The check fails | Existing check; once by hand |
| REQ-24 | `10−7×[(]3+6[)]=` by mouse, touch, and computer keyboard | `-53.` each time | Browser test, source manual p. 9 |
| REQ-24 | C five times from the time | `C1`, `C2`, `AL`, `ST`, the time | Browser test, source manual p. 2, 3 |
| REQ-10 | B held for 2 s by mouse, touch, and computer keyboard | The seconds flash | Browser test, source own choice |
| REQ-14 | Computer clock set back 1 h while the stopwatch runs for 60 s | `0:01 00` with `00` | Automated test, source own choice |
| REQ-09, REQ-14 | Page hidden for 60 s with a running stopwatch | The present time; 60 s more | Browser test, source own choice |
| REQ-16 | L held and released in the time mode, by mouse, touch, and computer key | Lit while held | Browser test, source manual |
| REQ-17 | Alarm 7:30 on, 24 hours, memory 5, clock 5 min ahead; reload | All as before | Browser test, source own choice |
| REQ-18 | Stored text `abc`; a value missing; memory of 13 digits | A new watch, no message | Automated test, source own choice |
| REQ-17 | Storage that throws on reading and on writing | Works, no message | Automated test, source own choice |
| REQ-20 | Case, panel, LCD, 16 keys, 4 buttons, labels, segments | Places and colours of cfx400-look.md | Automated and browser test |
| REQ-20 | Windows of 360 × 640 and 1920 × 1080 | The whole watch; at most 600 high | Browser test |
| REQ-24 | A touch on the case at the edge of the area of B; the same by mouse | B is pressed; nothing | Browser test, source own choice |
| REQ-21 | Each line of the table; Ctrl+C; B held, then the menu opens | Its key; nothing; B is up and no setting starts | Browser test |
| REQ-24 | The CFX-400 in the showcase | The label `Casio CFX-400, 1985` with author, version, and address | Browser test |
| REQ-23 | READMEs of both repositories; the built `licences.txt` | They name the web CFX-400 without sound; its font licences | Review; automated test |
| INV-1, INV-3, INV-4 | The files of the story | No scan, photo, or logo; no clock or page in the engine; no CFX-400 code in the web app | Review |

Verify: A person calculates, steps through all modes, takes a split time, and sets the clock and the alarm on a computer and a phone; after a reload, the alarm time is there, and the drawing looks like the desktop app.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, all sections, for the differences Web version
- look — _bmad-output/epic-casio-cfx400/cfx400-look.md
- manual — Casio, Module No. 463 User's Guide: <https://raredigitalwatches.com/manuals/cfx_40.pdf>
- messages, page, and storage — <https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md>
- pattern — _bmad-output/epic-web-version/tickets/story-users-calculate-and-play-on-an-mg-880-in-the-browser.md

## Notes

- Built in `calcseum-models`; in Calcseum, only `models.json` and documents change. Push Calcseum first, because the tests there read its cases and its list.
- The person's steps: use the watch on a computer and on a phone, and compare the drawing. On a phone, the small labels are about 6 CSS pixels high.
- Risk: medium, because it is a large port, and the state and the time depend on the browser.
- The folder is `cfx-400` and not `casio-cfx-400`, because the existing check finds the cases of a model by its folder name.
- The kept difference has up to 17 digits in the 100 ns steps of the desktop file, more than a JavaScript number holds exactly. The web state need not have the form of the desktop file.
- An alarm runs in the engine without being heard; a key then only ends it, as with the sound off on the desktop.
- For the plan: the engine and the drawing can be built at the same time, once the display and the key names are settled.
- Decision: 2026-12-29, The sound moves to story 8. The user decided it.
- Decision: 2026-12-29, A hidden page counts as not shown. The user decided it; it matters for the sound in story 8.
- Decision: 2026-12-29, The state has the name `cfx-400.state` in the storage of the browser; with two windows, the last change stays. The user approved it.
- Decision: 2026-12-29, For a finger, B gets an area as large as that of C, because its pusher would be about 9 CSS pixels wide on a phone. The user approved it.
- Decision: 2026-12-29, On a computer that sleeps, the browser decides whether the stopwatch counts the sleep; the README says so, and no test checks it. The user approved it.
