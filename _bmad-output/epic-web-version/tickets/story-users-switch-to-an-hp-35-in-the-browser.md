---
id: 2
type: story
title: "Users switch to an HP-35 in the browser"
parent: epic-web-version
covers: [REQ-02, REQ-03, REQ-04, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-13, REQ-17, REQ-25, REQ-26, REQ-27, REQ-30, REQ-31]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp35-simulator/hp35-behaviour.md, _bmad-output/epic-hp35-simulator/hp35-look.md]
after: [1]
refined: true
hitl: true
risk: medium
---

# Users switch to an HP-35 in the browser

## Description

The HP-35 runs as a simulator and becomes the start model of the web app. The user switches between two models, and the site remembers the last one. A person checks the result on a computer and on a phone.

## Requirements

- **REQ-02 — Loaded on demand:** WHEN the user chooses a model, the web app shall load the code of this model only then.
- **REQ-03 — Failed load (message):** IF a model cannot be loaded, THEN the web app shall show in the empty showcase that this model could not be loaded.
- **REQ-03 — Failed load (advice):** The message shall advise the user to reload the page or to choose another model.
- **REQ-03 — Failed load (other models):** WHILE the message is shown, the menu shall offer all models.
- **REQ-04 — Choice of the model:** WHEN the user chooses another model in the menu, the web app shall show it, switched on and without earlier numbers.
- **REQ-06 — Last model:** WHEN the user opens the site again, the web app shall start with the model chosen last.
- **REQ-06 — First visit:** IF the browser holds no last model, THEN the web app shall start with the HP-35.
- **REQ-06 — No storage:** IF the browser refuses to store data, THEN the web app shall work without a message.
- **REQ-26 — Start model missing:** IF the last model and the HP-35 are missing, THEN the web app shall show the first model by name.
- **REQ-17 — Engine shown:** WHEN the user opens the menu, the web app shall show the line that the model supplies about its engine.
- **REQ-07 — Look:** The web app shall draw the HP-35 as SVG with the measures and colours of hp35-look.md.
- **REQ-08 — Size:** The web app shall show the whole HP-35, scaled in proportion, in windows from 360 × 640 CSS pixels.
- **REQ-31 — Largest size:** The web app shall draw the HP-35 at most 760 CSS pixels high.
- **REQ-30 — Label:** The showcase shall show a label with the name and the year that the model supplies.
- **REQ-09 — Mouse and touch:** WHEN the user presses a key by mouse or touch, the HP-35 shall press the matching key.
- **REQ-09 — Mouse and touch (gaps):** WHEN a finger touches the gap between two keys, the HP-35 shall press the nearer key.
- **REQ-09 — Mouse and touch (switch):** The power switch shall take touches on an area at least 44 CSS pixels wide.
- **REQ-10 — Computer keyboard:** WHEN the user presses a computer key, the HP-35 shall press the same key as in the desktop app.
- **REQ-11 — Shared test cases:** The C# and the TypeScript tests shall read the test cases made of keys and expected displays from the same data files.
- **REQ-13 — HP-35:** The web HP-35 shall behave as REQ-01 to REQ-14 and REQ-17 of epic-hp35-simulator demand.
- **REQ-13 — HP-35 (speed):** The web HP-35 shall calculate each result in less than 100 ms.
- **REQ-27 — Licences:** The built site shall contain the licence of each font and library that it ships.
- **REQ-25 — Documents:** README.md and BUILD.md shall describe the web version with two models.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site)
- Must not change: The desktop app and its engines. Of its tests, only the place of the HP-35 cases changes.
- Must not change: The web Datamath, except that it supplies its line about the engine.
- Not in this story: the ROM file, the emulator, and the reasons in the line about the engine. They come with story 3.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-02 | First visit; then the Datamath chosen | Only the code of the HP-35 is loaded; then that of the Datamath too | Automated test on the built site |
| REQ-02, REQ-06 | Datamath chosen, page reloaded | The Datamath appears; the code of the HP-35 is not loaded | Automated test on the built site |
| REQ-03 | The code of the chosen model is not reachable | `The HP-35 could not be loaded. Reload the page or choose another model.`, with the name of the model; no calculator | Automated test |
| REQ-03 | After the message, the other model chosen | It appears and calculates; the message is gone | Automated test |
| REQ-03 | The start model is not reachable | The message; the menu opens and offers both models | Automated test |
| REQ-03 | A slow load fails after another model was chosen | The other model stays; no message | Automated test |
| REQ-04 | HP-35 with numbers in stack and memory; Datamath; HP-35 | `0.`; RCL and R↓ show `0.` | Automated test |
| REQ-04 | HP-35 switched off; Datamath; HP-35 | The HP-35 is on and shows `0.` | Automated test |
| REQ-04 | The current model chosen again | Its numbers stay | Automated test |
| REQ-06 | First visit; stored name of a model that no longer exists | The HP-35 | Automated test |
| REQ-06 | Browser storage refused, for reading and for writing | The HP-35; switching works; no message | Automated test |
| REQ-26 | No HP-35 and no last model; the models `B` and `A` | `A` | Automated test |
| REQ-17 | Menu opened with each model | A grey line `Simulator` below the models that cannot be chosen | Automated test |
| REQ-07 | The drawing | Places, sizes, and colours of the 35 keys, display, switch, and case as in hp35-look.md | Automated test |
| REQ-07 | Each character at each of the 15 positions of the display | The segments that the desktop tests expect | Automated test |
| REQ-07 | Desktop app and web version side by side | No visible difference in the drawing, also in the labels | By a person |
| REQ-07, INV-1 | The name plate | `CALCSEUM 35`; no logo of the manufacturer | Review |
| REQ-08 | Windows of 360 × 640 and 1024 × 600 | Whole calculator, proportions 1490 : 2470, no scrolling | Automated test in a browser |
| REQ-31 | A window of 1920 × 1080 | The HP-35 is 760 high, the Datamath still 715 | Automated test in a browser |
| REQ-30 | Windows of 360 × 640 and 1920 × 1080 | The label shows `HP-35` and `1972`, and does not cover the calculator | Automated test in a browser |
| REQ-09 | Each of the 35 keys, by mouse and by touch | The key counts once, when it goes down, and moves down in the drawing | Automated test |
| REQ-09 | A touch beside each key, just before the middle of the gap, at 360 × 640 | This key is pressed | Automated test in a browser |
| REQ-09 | A mouse click in the same gap | Nothing is entered | Automated test |
| REQ-09 | A touch at each end of the 44 pixels of the switch, at 360 × 640 | The switch moves; no key is pressed | Automated test in a browser |
| REQ-09 | A person enters `2.02 ln e^x` on a phone | Each tap hits its key; `2.02` | By a person |
| REQ-10 | Each row of the section Computer keyboard, letters also with Shift | The same key as in the desktop app | Automated test |
| REQ-10 | A held key; the loss of the focus; a key with Ctrl, Alt, or Meta | It counts once; it goes up; nothing is entered | Automated test |
| REQ-11, INV-2 | All 265 rows of the C# calculator tests, 5 of them with all 15 positions, and the 35 keys after an error | Each is in the shared file, with its source; none is lost | Automated test; review |
| REQ-11 | An expected display in the shared file is made wrong | The C# and the TypeScript tests both fail | Once by hand |
| REQ-13, INV-5 | The shared file | Both engines show each listed display, also the blinking | Automated test |
| REQ-13 | The values of the C# function tests, calculated with mpmath | The TypeScript engine has the same results | Automated test |
| REQ-13 | The arguments of the C# speed test, in each tested browser | Each result in less than 100 ms | Automated test |
| REQ-13 | Any key | The display is dark for about 50 ms, then shows the result | Automated test |
| REQ-13 | `1 ↑ 0 ÷`, then CLx | `0.` blinks, about 200 ms on and 200 ms off; then it stays | Automated test |
| REQ-13 | The switch moved to OFF while the zero blinks; a key | The display stays dark | Automated test |
| REQ-13 | A number in the stack and memory; OFF, ON | `0.`; RCL and R↓ show `0.` | Automated test |
| REQ-27 | The built folder | The licence text of each font and library in it; the build fails if one is missing | Automated test; review |
| REQ-25 | README.md and BUILD.md | Both models, the choice, the last model, the line about the engine, and the fonts are described | Review |
| INV-3, INV-4 | The engine; the app without its models | No Svelte, page access, or global state; no model named except the start model | Review |
| INV-6 | Calculating and switching with the network log open | Requests only to the own server, none with input | Automated test |
| — | The folder of the HP-35 removed, then the site built | It starts with the Datamath | Automated test |
| — | `dotnet test Calcseum.slnx` | All tests of the desktop app pass | Automated test |

Verify: On a computer and on a phone, the examples of hp35-behaviour.md show the listed displays, and after a reload the model chosen last is back.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md
- look — _bmad-output/epic-hp35-simulator/hp35-look.md
- behaviour demanded by REQ-13 — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md, section Requirements

## Notes

- Risk: medium, because the choice, the failed load, and the line about the engine become the pattern for all later models.
- The browser tests of story 1 expect the Datamath as the start model and as the only one in the menu. They change here, because the HP-35 is now the start model.
- The two fonts of the HP-35 have about 1 MB together in the desktop app. The builder decides how the labels get into the site: as a reduced font or as drawn paths. Their licence texts name no reserved font name.
- Decision: 2026-12-25, The drawing of the keys stays as it is. Only for touch, the area of a key reaches to the middle of the gap to the next one, because a key is only about 23 × 21 pixels large at 360 × 640.
- Decision: 2026-12-25, After a failed load the showcase is empty and shows the message; the model before does not stay.
- Decision: 2026-12-25, The site remembers the model chosen last, also if its load failed, so that the advised reload tries it again.
- Decision: 2026-12-25, Until story 3, the line about the engine is `Simulator` for both models, as for the Datamath in the desktop app.
