---
id: 1
type: story
title: "Users calculate on a Datamath in the browser"
parent: epic-web-version
covers: [REQ-01, REQ-02, REQ-05, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-25, REQ-26, REQ-27, REQ-28, REQ-29, REQ-30, REQ-31]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-datamath-plugins/datamath-behaviour.md, _bmad-output/epic-datamath-plugins/datamath-look.md]
after: []
refined: true
hitl: true
risk: medium
---

# Users calculate on a Datamath in the browser

## Description

The web app starts with its first model, the complete Datamath, in a bright museum showcase. The story proves the whole path for the models that follow: build, app, drawing, keys, and shared test cases. A person checks the result on a computer and on a phone.

## Requirements

- **REQ-01 — Models found by the build:** WHEN the site is built, the build shall find each model in its own folder below `web/models`, without a list in the app.
- **REQ-02 — Loaded on demand:** WHEN the user chooses a model, the web app shall load the code of this model only then.
- **REQ-05 — Menu without a right-click:** The web app shall offer its menu through a visible button.
- **REQ-26 — Start model missing:** IF the model to start with is missing, THEN the web app shall show the first model by name.
- **REQ-07 — Look:** The web app shall draw the Datamath as SVG with the measures and colours of datamath-look.md.
- **REQ-08 — Size:** The web app shall show the whole calculator, scaled in proportion, in windows from 360 × 640 CSS pixels.
- **REQ-31 — Largest size:** The web app shall draw the Datamath at most 715 CSS pixels high.
- **REQ-28 — Showcase:** The web app shall show the calculator in a drawn museum showcase as its background.
- **REQ-30 — Label:** The showcase shall show a label with the name and the year that the model supplies.
- **REQ-09 — Mouse and touch:** WHEN the user presses a key by mouse or touch, the calculator shall press the matching key.
- **REQ-09 — Mouse and touch (switch):** The power switch shall take touches on an area at least 44 CSS pixels wide.
- **REQ-10 — Computer keyboard:** WHEN the user presses a computer key, the calculator shall press the same key as in the desktop app.
- **REQ-11 — Shared test cases:** The C# and the TypeScript tests shall read the test cases made of keys and expected displays from the same data files.
- **REQ-12 — Datamath:** The web Datamath shall behave as REQ-10 to REQ-18 and REQ-22 of epic-datamath-plugins demand.
- **REQ-29 — Upload:** The build shall create a folder that works after a plain copy to any folder of a web server.
- **REQ-27 — Licences:** The built site shall contain the licence of each font and library that it ships.
- **REQ-25 — Documents:** BUILD.md and README.md shall describe how to build, test, upload, and use the web version.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site)
- Must not change: The desktop app and its engines. Of its tests, only the place of the Datamath cases changes.
- Not in this story: the message for a model that fails to load, the memory of the last model, and the line about the engine. They come with the second model.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01 | A second model folder is added, then removed, without another change | The menu offers it, then no longer | Automated test |
| REQ-02 | The site is opened | The code of the model is in a file of its own, requested after the start of the app | Automated test on the built site |
| REQ-05 | A click or tap on the button | The menu lists `TI-Datamath`, marked as the current model | Automated test |
| REQ-26 | No HP-35; the models `B` and `A` | `A` appears; in the built site, the Datamath | Automated test |
| REQ-07 | The drawing | Places, sizes, and colours of keys, display, switch, and case as in datamath-look.md | Automated test |
| REQ-07 | Desktop app and web version side by side | No visible difference in the drawing of the calculator | By a person |
| REQ-08 | Windows of 360 × 640 and 1024 × 600 | Whole calculator, proportions 830 : 1460, no scrolling | Automated test in a browser |
| REQ-31 | A window of 1920 × 1080 | The drawing is 715 high; the showcase fills the window | Automated test in a browser |
| REQ-28 | The page on a computer and on a phone | Light back wall, white plinth, soft shadow, edges of glass; no picture file | By a person; review |
| REQ-30 | Windows of 360 × 640 and 1920 × 1080 | The label shows `TI-Datamath` and `1974`, and does not cover the calculator | Automated test in a browser |
| REQ-09 | Each of the 19 keys, by mouse and by touch | The key counts once, when it goes down, and moves down in the drawing | Automated test |
| REQ-09 | Two quick taps on 5 | `55.`; the page does not zoom | Automated test; on a phone |
| REQ-09 | The right mouse button on a key | Nothing is entered | Automated test |
| REQ-09 | A touch at the edge of the 44 pixels, in a window of 360 × 640 | The switch moves; no key is pressed | Automated test in a browser |
| REQ-10 | Each row of the section Computer keyboard | The same key as in the desktop app | Automated test |
| REQ-10 | A key held down; the window loses the focus | It counts once; the calculator key goes up | Automated test |
| REQ-10 | A key together with Ctrl, Alt, or Meta | Nothing is entered; the browser keeps its shortcut | Automated test |
| REQ-10 | `/` in Firefox | ÷ is pressed; the search of the browser stays closed | By a person |
| REQ-10 | Menu opened by its button and closed, then Enter | = is pressed; the menu stays closed | Automated test |
| REQ-11 | An expected display in the shared file is made wrong | The C# and the TypeScript tests both fail | Once by hand |
| REQ-11, INV-2 | All 99 cases of keys and displays of the C# engine tests, 3 of them with the nine positions of the display | Each is in the shared file, with its source; none is lost | Automated test; review |
| REQ-12, INV-5 | The shared file | Both engines show each listed display | Automated test |
| REQ-12 | Start; `5+`, OFF, a digit, ON | `0.`; dark; dark; `0.` without the earlier sum | Automated test |
| REQ-29 | The built folder, served from the root and from a subfolder | The Datamath calculates in both | Automated test |
| REQ-27 | The built folder | The licence text of each library and font in it | Automated test; review |
| REQ-25 | The commands of BUILD.md, on a fresh clone | Site built and tested; it opens on a phone in the same network | By a person |
| INV-3, INV-4 | The engine; the app without its models | No Svelte, page access, or global state; no code for the Datamath | Review |
| INV-6 | Calculating with the network log open | No request to another server, and none that carries input | By a person |
| INV-1 | The files of the story and the built site | No scan, photo, logo, or foreign emulator code | Review |
| — | `dotnet test Calcseum.slnx` | All tests of the desktop app pass | Automated test |

Verify: On a computer and on a phone, the examples of manual pages 7 to 18 show the listed values in the built site.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- behaviour — _bmad-output/epic-datamath-plugins/datamath-behaviour.md
- look — _bmad-output/epic-datamath-plugins/datamath-look.md
- behaviour demanded by REQ-12 — _bmad-output/epic-datamath-plugins/epic-datamath-plugins.md, section Requirements

## Notes

- Risk: medium, because all later web stories build on this app, its model folders, and the form of the shared test cases.
- The user checks the site on a computer and on a phone; a publication is not needed for this.
- Decision: 2026-12-25, The drawing of the switch stays as it is; only its invisible touch area grows. On a phone it would be about 20 pixels wide, too narrow for a finger.
- Decision: 2026-12-25, The menu has the list of the models and an entry `Licences`, nothing else.
- Decision: 2026-12-25, The site has to work in the current versions of Chrome, Edge, Firefox, and Safari, also on Android and iOS.
- Decision: 2026-12-25, CLAUDE.md gets the command for the web tests, which then run before each commit that changes the web version.
