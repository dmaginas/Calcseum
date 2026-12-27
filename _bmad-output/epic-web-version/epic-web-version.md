---
type: epic
status: done
title: "Users calculate on all four models in the browser"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4", "INV-5", "INV-6", "INV-7"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md"]
companions: ["_bmad-output/epic-datamath-plugins/datamath-behaviour.md", "_bmad-output/epic-datamath-plugins/datamath-look.md", "_bmad-output/epic-hp35-simulator/hp35-behaviour.md", "_bmad-output/epic-hp35-simulator/hp35-look.md", "_bmad-output/epic-hp35-emulator/hp35-processor.md", "_bmad-output/epic-casio-mg880/mg880-behaviour.md", "_bmad-output/epic-casio-mg880/mg880-look.md", "_bmad-output/epic-sharp-el531th/el531th-behaviour.md", "_bmad-output/epic-sharp-el531th/el531th-look.md"]
after: []
refined: true
risk: medium
---

# Users calculate on all four models in the browser

## Description

Calcseum gets a web version in TypeScript, in the folder `web` of this repository. It offers the four models of the desktop app, each with its own drawing and engine. The Datamath is built in; the other three come from the public repository `calcseum-models` and run as external models. The desktop app stays and keeps its engines in C#.

## Outcome

The user opens a web page, on a computer or a phone, and calculates on the four models as in the desktop app, without an installation.

## Invariants

- **INV-1 — No foreign material:** Both repositories and their built sites shall contain no ROM, scan, photo, manual, logo of a manufacturer, or foreign emulator code.
- **INV-2 — Sourced tests:** Each test case for the behaviour of a model shall name its source, as the behaviour document of the model ranks it.
- **INV-3 — Engine without UI:** Each web engine shall be plain TypeScript without Svelte, without access to the page, and without global state.
- **INV-4 — Neutral app:** The web app shall contain no code for a specific model, except the name of the start model.
- **INV-5 — Same behaviour:** The web engine and the C# engine of a model shall pass the same shared test cases of REQ-11.
- **INV-6 — Static site:** The built site shall consist of static files and send no user input to a server. Only for an external model of its list shall it load content from another server.
- **INV-7 — Isolated foreign code:** Code of an external model shall run only in a sandboxed frame of another origin, without access to the page and the data of Calcseum.

## Requirements

<!-- The details of each model are in its behaviour and look documents, listed in companions. -->

- **REQ-01 — Models found by the build:** WHEN the site is built, the build shall find each built-in model in its own folder below `web/models`, without a list in the app.
- **REQ-02 — Loaded on demand:** WHEN the user chooses a model, the web app shall load the code of this model only then.
- **REQ-03 — Failed load:** IF a model cannot be loaded, THEN the web app shall show a message and keep offering the other models.
- **REQ-04 — Choice of the model:** WHEN the user chooses another model in the menu, the web app shall show it, switched on and without earlier numbers.
- **REQ-05 — Menu without a right-click:** The web app shall offer its menu through a visible button.
- **REQ-06 — Last model:** WHEN the user opens the site again, the web app shall show the model shown last, or the HP-35 at the first visit.
- **REQ-26 — Start model missing:** IF the model to start with is missing, THEN the web app shall show the first model by name.
- **REQ-07 — Look:** The web app shall draw each model as SVG with the measures and colours of its look document.
- **REQ-08 — Size:** The web app shall show the whole calculator, scaled in proportion, in windows from 360 × 640 CSS pixels.
- **REQ-09 — Mouse and touch:** WHEN the user presses a key by mouse or touch, the calculator shall press the matching key.
- **REQ-10 — Computer keyboard:** WHEN the user presses a computer key, the calculator shall press the same key as in the desktop app, except for 2ndF of the EL-531TH, which Z presses instead of Tab.
- **REQ-11 — Shared test cases:** The C# and the TypeScript tests shall read the test cases made of keys and expected displays from the same data files.
- **REQ-12 — Datamath:** The web Datamath shall behave as REQ-10 to REQ-18 and REQ-22 of epic-datamath-plugins demand.
- **REQ-13 — HP-35:** The web HP-35 shall behave as REQ-01 to REQ-14 and REQ-17 of epic-hp35-simulator demand.
- **REQ-14 — ROM file:** WHEN the user selects a valid ROM file in the menu, the web HP-35 shall run it as REQ-01 and REQ-07 to REQ-13 of epic-hp35-emulator demand.
- **REQ-15 — ROM stays local:** The web app shall read the ROM file in the browser only.
- **REQ-16 — Invalid ROM:** IF the selected ROM file is invalid, THEN the web HP-35 shall name the reason and run the simulator.
- **REQ-17 — Engine shown:** WHEN the user opens the menu, the web app shall show the line that the model supplies about its engine.
- **REQ-18 — MG-880 calculator and game:** The web MG-880 shall behave as REQ-02 to REQ-12 and REQ-19 of epic-casio-mg880 demand.
- **REQ-19 — High score:** WHEN a game ends with a new high score, the web MG-880 shall keep it in the browser, also after the page is closed.
- **REQ-20 — Sound:** The web MG-880 shall play the tones, notes, and song as REQ-14 to REQ-16 of epic-casio-mg880 demand.
- **REQ-21 — Mute:** WHERE a model has sound, the web app shall offer a menu entry that turns the sound off and on, and keep the choice.
- **REQ-22 — No sound:** IF the browser cannot play sound, THEN the web MG-880 shall work without sound and without a message.
- **REQ-23 — EL-531TH equations and functions:** The web EL-531TH shall behave as REQ-02 to REQ-19 and REQ-23 of epic-sharp-el531th demand.
- **REQ-24 — EL-531TH bases and statistics:** The web EL-531TH shall behave as REQ-20 to REQ-22 of epic-sharp-el531th demand.
- **REQ-28 — Showcase:** The web app shall show the calculator in a drawn museum showcase as its background.
- **REQ-30 — Label:** The showcase shall show a label with the name and the year or decade that the model supplies.
- **REQ-31 — Largest size:** The web app shall draw a calculator at most as high as the desktop app does at its start.
- **REQ-29 — Upload:** The build shall create a folder that works after a plain copy to any folder of a web server.
- **REQ-27 — Licences:** The built site shall contain the licence of each font and library that it ships.
- **REQ-25 — Documents:** BUILD.md and README.md shall describe how to build, test, upload, and use the web version.
- **REQ-32 — List of external models:** WHEN the site is opened, the web app shall read the external models from a file `models.json` beside the built site, so that a change of the list needs no new build.
- **REQ-33 — Invalid entry:** IF the list is missing or an entry is invalid, has no HTTPS address, or points to the own origin, THEN the web app shall leave it out and offer all other models.
- **REQ-34 — Author named:** WHERE an external model comes from another author, the menu and the label shall name this author.
- **REQ-35 — Notice before loading:** WHEN the user chooses a model on a server of another operator for the first time, the web app shall name this server, and load nothing from there before the user agrees.
- **REQ-36 — External model in the showcase:** WHEN an external model is shown, the web app shall give it size, keyboard, release of held keys, line about the engine, and menu entries as for a built-in model.
- **REQ-37 — External model does not answer:** IF an external model does not report within a set time that it is ready, THEN the web app shall act as REQ-03 demands.
- **REQ-38 — Guide for authors:** The repository `calcseum-models` shall contain a guide with the messages between app and model, the demands on the server of the author, the rules for the admission, and a complete example.
- **REQ-39 — Example with a PHP engine:** The repository `calcseum-models` shall contain a second example of an external model, a fictional calculator with the four basic operations, whose engine runs in PHP on the server of the author. WHILE the server answers late, the example shall lose no key press and keep their order.
- **REQ-40 — Repository for models:** The repository `calcseum-models` shall hold each external model of the owner with its engine, drawing, and tests in its own folder.
- **REQ-41 — Upload of the models:** The build of `calcseum-models` shall create a folder that works after a plain copy to a server of another origin.
- **REQ-42 — Contributions:** The repository `calcseum-models` shall accept pull requests of other authors and state the conditions for them.
- **REQ-43 — HP-35 moved:** The HP-35 from `calcseum-models` shall look and behave in the showcase as the built-in HP-35 did before.
- **REQ-44 — Same cases in both repositories:** IF a shared test case in `calcseum-models` differs from the one in Calcseum, THEN an automated check shall fail.
- **REQ-45 — No notice for the owner's server:** WHEN the user chooses a model on the server of the owner, the web app shall load it without a notice.
- **REQ-46 — Origin of a model:** WHEN a model is shown, the label shall show the author and the version that the model supplies, and the address from which it was loaded.
- **REQ-47 — Origin missing:** IF a model supplies no author or no version, THEN the web app shall not show it.
- **REQ-48 — File for a model:** WHEN the user chooses a menu entry for a file, the web app shall open the file selection and pass the file to this model.
- **REQ-49 — File kept:** WHEN the user returns to a model while the page stays open, the web app shall pass its last file again.
- **REQ-50 — Back to the simulator:** WHILE a valid ROM file is chosen, the web HP-35 shall offer a menu entry that removes the file and starts the simulator.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | The Datamath runs complete in the browser, with the app around it | REQ-01, REQ-02, REQ-05, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-25, REQ-26, REQ-27, REQ-28, REQ-29, REQ-30, REQ-31 | INV-1 to INV-6 | none |
| **S2** | The HP-35 as a simulator, and the choice between two models | REQ-02, REQ-03, REQ-04, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-13, REQ-17, REQ-25, REQ-26, REQ-27, REQ-30, REQ-31 | INV-1 to INV-6 | none |
| **S3** | The HP-35 with the ROM file of the user | REQ-11, REQ-14, REQ-15, REQ-16, REQ-17, REQ-25, REQ-44, REQ-49, REQ-50 | INV-1 to INV-7 | none |
| **S12** | The C# tests read the calculator cases of the MG-880 from a shared case file | REQ-11 | INV-2, INV-5 | none |
| **S4** | The MG-880 with calculator and game | REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-18, REQ-19, REQ-25, REQ-27, REQ-30, REQ-31, REQ-40, REQ-44 | INV-1 to INV-7 | none |
| **S5** | The MG-880 with sound and melody mode | REQ-18, REQ-20, REQ-21, REQ-22, REQ-25, REQ-38 | INV-1 to INV-7 | none |
| **S13** | The C# tests read the cases of the EL-531TH from shared case files | REQ-11 | INV-2, INV-5 | none |
| **S6** | The EL-531TH with equations, functions, fractions, and times | REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-23, REQ-25, REQ-27, REQ-30, REQ-31, REQ-40, REQ-44 | INV-1 to INV-7 | none |
| **S7** | The EL-531TH with number bases and statistics | REQ-10, REQ-11, REQ-24, REQ-25, REQ-44 | INV-1 to INV-7 | none |
| **S8** | External models in the showcase, and the repository `calcseum-models` with guide and examples | REQ-25, REQ-32, REQ-33, REQ-34, REQ-35, REQ-36, REQ-37, REQ-38, REQ-39, REQ-41, REQ-42, REQ-45 | INV-1, INV-3, INV-4, INV-6, INV-7 | none |
| **S9** | The HP-35 moves to `calcseum-models` | REQ-06, REQ-11, REQ-13, REQ-25, REQ-27, REQ-40, REQ-43, REQ-44 | INV-1 to INV-7 | none |
| **S10** | Author, version, and address of each model on the label | REQ-25, REQ-30, REQ-34, REQ-38, REQ-46, REQ-47 | INV-1, INV-4, INV-6, INV-7 | none |
| **S11** | A menu entry of an external model that opens the file selection | REQ-15, REQ-25, REQ-38, REQ-48, REQ-49 | INV-1, INV-4, INV-6, INV-7 | none |

Build order: S1, S2, S8, S10, S9, S11, S3, S12, S4, S5, S13, S6, S7.

## Done when

- The C# and the TypeScript tests read the same case files, and both pass for all four models.
- All tests of the desktop app still pass.
- After the entry of one external model is removed, the site offers the other three without a new build.
- The user calculates on each model in a desktop browser and on a phone, and finds each drawing true to the desktop app.
- With a ROM v2 chosen in the browser, `2.02 ln e^x` shows `2.`, and the network log of the browser shows no upload.
- An example model on another origin appears after an entry in `models.json` alone, and disappears after its removal.

## Boundaries

- Non-goal: a replacement for the desktop app, or C# code in the browser (WebAssembly).
- Non-goal: external models without an entry by the owner. Authors open a pull request in `calcseum-models` or ask the owner, who enters each model by hand; there is no upload, no registration, and no address that a visitor can type.
- Non-goal: a check or a guarantee of what an external model calculates or shows later; the owner can remove it from the list.
- Non-goal: a server, user accounts, and synchronization between devices.
- Non-goal: an automatic publication; the user copies both built sites to their servers by hand.
- Non-goal: a new model that the desktop app does not have.
- Non-goal: digits of `sin`, `ln`, and the like that are equal beyond what the shared test cases check.

## References

- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, sections Locked and Weak points
- first model — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md
- emulator — _bmad-output/epic-hp35-emulator/epic-hp35-emulator.md
- Datamath — _bmad-output/epic-datamath-plugins/epic-datamath-plugins.md
- MG-880 — _bmad-output/epic-casio-mg880/epic-casio-mg880.md
- EL-531TH — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md

## Notes

- Decision: 2026-12-25, The user wants the web version now, in TypeScript with Svelte 5 and Vite, without SvelteKit. The engines stay free of the framework, so it can be exchanged.
- Decision: 2026-12-25, The models are modular as on the desktop. The build finds them, because a browser cannot search a folder; loading foreign models at run time can follow later.
- Decision: 2026-12-25, Each model looks like the real device, without logos of the manufacturers.
- Decision: 2026-12-25, The Datamath comes first, because its engine is the smallest and it proves the whole path: app, drawing, keys, and shared test cases.
- Decision: 2026-12-25, Stories 4 and 5 and stories 6 and 7 follow each other, because each pair changes the same engine.
- Decision: 2026-12-25, The background is a museum showcase, drawn as vector graphics like the models.
- Decision: 2026-12-25, The user publishes the site by hand on emaginasion.com, when they choose. No story publishes it.
- Decision: 2026-12-25, CLAUDE.md and the forged idea now allow the web version.
- Decision: 2026-12-25, The texts of the web app are in English, as in the desktop app.
- Decision: 2026-12-25, The four models are the scope of the epic; a web version with fewer models counts as unfinished.
- Decision: 2026-12-25, Tests that depend on time (game, melody, processor) are ported to TypeScript by hand with the same sources, not shared as data.
- Decision: 2026-12-25, The ROM file is selected in the menu; the model supplies this entry, so the app stays neutral.
- Decision: 2026-12-25, The browser forgets the ROM file when the page is closed, so the user selects it again.
- Decision: 2026-12-25, The showcase is bright and modern: a light back wall, a white plinth, a soft shadow, and edges of glass.
- Decision: 2026-12-25, A small museum label stands in the showcase, also on a phone, for example "TI-Datamath, 1974". The model supplies its text, so the app stays neutral.
- Decision: 2026-12-25, A calculator grows only to the start size of the desktop app; in a larger window only the showcase grows.
- Decision: 2026-12-25, Models of other authors come at the end, as story 8. Their code stays on the server of the author and runs in a sandboxed frame, because it can change after the approval. This replaces the earlier decision that the build alone decides which models exist; it still does for the own models.
- Decision: 2026-12-25, The admission stays a manual process: the author asks, the owner enters the model in `models.json` and uploads this file.
- Decision: 2026-12-25, Story 8 also proves that an author with a PHP stack can supply a model. The example uses plain PHP without a framework, so that the repository needs no Composer packages; the guide explains the differences for Laravel. The example proves the way, not Laravel itself.
- Decision: 2026-12-26, External models get a public repository of their own, <https://github.com/dmaginas/calcseum-models>. Its built site is served from `calcseum-models.emaginasion.com`, because INV-7 demands another origin.
- Decision: 2026-12-26, Story 8 comes next, then the new story 9, then stories 3 to 7. This replaces the earlier decision that story 8 comes at the end.
- Decision: 2026-12-26, The web HP-35 moves to `calcseum-models` (story 9). The MG-880 and the EL-531TH are built there from the start. The Datamath stays built in. The desktop app, its engines, and its plugins stay in this repository.
- Decision: 2026-12-26, Future calculators are kept in `calcseum-models`, as web models. A desktop plugin for one is built only if the user asks for it.
- Decision: 2026-12-27, Each future calculator gets a desktop plugin in this repository and a web model in `calcseum-models`. This replaces the decision of 2026-12-26 that a desktop plugin is built only on request.
- Decision: 2026-12-26, Other authors may open pull requests in `calcseum-models`. This replaces, for that repository only, the rule that their models never enter a repository of the owner.
- Decision: 2026-12-26, A model on the server of the owner loads without a notice, because the HP-35 stays the model of the first visit.
- Decision: 2026-12-26, Authors may still keep a model on their own server instead of a pull request; the PHP example needs this way.
- Decision: 2026-12-26, Epics, stories, and behaviour documents stay in this repository, also for the models in `calcseum-models`.
- Decision: 2026-12-26, Each web model supplies its author and its version, and the label shows both with the address of the model. Without them, a model is not shown. This is story 10, before story 9.
- Decision: 2026-12-26, Story 3 is split. The file selection of the web app becomes story 11 and is built first, because it works on its own and concerns another repository than the emulator.
- Decision: 2026-12-26, The ROM file stays until the page is closed or loaded again, also after a change to another model and back.
- Decision: 2026-12-26, After the choice of a ROM file, the HP-35 starts anew at once, switched on, also if its switch was OFF.
- Decision: 2026-12-26, A menu entry removes the ROM file and brings the simulator back.
- Decision: 2026-12-26, Story 4 is split. The shared case file of the MG-880 calculator becomes story 12 and is built first, because it is in Calcseum and works on its own.
- Decision: 2026-12-26, In story 4 the melody position of the switch is drawn, but a click on it changes nothing. Story 5 makes it work.
- Decision: 2026-12-26, Story 6 is split. The shared case files of the EL-531TH become story 13 and are built first, because they are in Calcseum and work on their own. Story 13 also has the cases for story 7.
- Decision: 2026-12-26, In the browser, Tab keeps moving the focus, so that the menu stays reachable without a mouse. Z presses 2ndF of the web EL-531TH instead. The desktop app keeps Tab.
- Open: The privacy policy of the website needs an addition before the first model on a server of another operator is published, because that server sees the IP address of the visitor. This is for the owner, outside of this repository.
