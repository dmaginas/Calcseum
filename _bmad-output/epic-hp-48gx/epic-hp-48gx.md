---
type: epic
status: done
title: "Users run the original program of the HP 48GX"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4", "INV-5", "INV-6"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md", "_bmad-output/epic-web-version/epic-web-version.md"]
companions: ["_bmad-output/epic-hp-48gx/hp48gx-processor.md", "_bmad-output/epic-hp-48gx/hp48gx-hardware.md", "_bmad-output/epic-hp-48gx/hp48gx-behaviour.md", "_bmad-output/epic-hp-48gx/hp48gx-look.md", "_bmad-output/epic-hp-48gx/hp48gx-objects.md"]
after: []
refined: true
risk: high
---

# Users run the original program of the HP 48GX

## Description

The fifth model is the HP 48GX from 1993, a graphing calculator that the user can program. An emulator runs its original program from a ROM file of the user, as a plugin of the desktop app and as a web model in `calcseum-models`. There is no simulator: the calculator is too large for one.

## Outcome

The user supplies a ROM file and calculates, plots, and programs on the HP 48GX, on the desktop and in the browser, with the results of the original.

## Invariants

- **INV-1 — No foreign material:** Both repositories, the package, and the built sites shall contain no ROM, scan, photo, manual, logo of a manufacturer, or code of another emulator.
- **INV-2 — Sourced tests:** Each test case for the behaviour of the HP 48GX shall name its source from the hardware document of this epic or from a manual.
- **INV-3 — Engine without UI:** Each engine shall run without a user interface, a sound device, a clock of its own, and global state.
- **INV-4 — Neutral app:** The desktop app and the web app shall contain no code for the HP 48GX.
- **INV-5 — No source of ROMs:** The apps and all documents shall name no place to download ROMs, and shall say that the user needs the right to use the file.
- **INV-6 — Files stay local:** The HP 48GX shall send no file and no memory content to a server. The browser may keep the ROM file only on the device of the user.

## Requirements

- **REQ-01 — Model:** The desktop app shall offer the HP 48GX as the plugin `hp-48gx` with the name `HP 48GX`.
- **REQ-02 — Processor:** The emulator shall execute the instructions of the Saturn processor as the hardware document describes.
- **REQ-03 — Memory:** The emulator shall map the ROM, 128 KB of RAM, and the hardware registers as the hardware document describes.
- **REQ-04 — Display:** The HP 48GX shall show the 131 × 64 pixels of its display memory, its menu line, and its six annunciators.
- **REQ-05 — Keys:** WHEN the user presses or releases a key, the program shall find it in the key matrix, also several keys at once.
- **REQ-06 — ROM on the desktop:** WHEN the plugin starts and `rom/hp-48gx.rom` in its folder is valid, the HP 48GX shall run this program.
- **REQ-07 — ROM in the browser:** WHEN the user chooses a valid ROM file in the menu, the web HP 48GX shall run this program.
- **REQ-08 — No ROM:** WHILE no valid ROM file is there, the HP 48GX shall show a notice in its display that a ROM file is missing.
- **REQ-09 — Reason:** IF the ROM file is missing or invalid, THEN the line about the engine shall name the reason.
- **REQ-10 — Speed:** The emulator shall run at the speed of the original, as the hardware document states it.
- **REQ-11 — Clock:** The HP 48GX shall show the date and time of the computer after its start, and its timers and alarms shall run in real time.
- **REQ-12 — Off and on:** WHEN the program switches the calculator off, the display shall be dark until the user presses ON.
- **REQ-13 — Memory kept:** WHEN the user opens the HP 48GX again, it shall have the variables, programs, stack, and settings of the last time.
- **REQ-14 — Memory not usable:** IF the kept memory is damaged or belongs to another ROM file, THEN the HP 48GX shall start with empty memory.
- **REQ-15 — Look:** The HP 48GX shall appear as a vector drawing true to scale, with the labels of all 49 keys, without the logo of the manufacturer.
- **REQ-16 — Computer keyboard:** WHEN the user presses a matching computer key, the HP 48GX shall press its key.
- **REQ-17 — Only the calculator:** On the desktop, the HP 48GX shall appear and be operated as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-18 — Load a file:** WHEN the user chooses a file with an HP 48 object in the menu, the HP 48GX shall put this object on level 1 of the stack.
- **REQ-19 — Save a file:** WHEN the user chooses to save, the HP 48GX shall write the object on level 1 of the stack into a file.
- **REQ-20 — Invalid object:** IF a chosen file holds no HP 48 object or too much for the free memory, THEN the HP 48GX shall name the reason and change nothing.
- **REQ-21 — Sound:** WHEN the program makes a tone, the HP 48GX shall play it with its frequency and length.
- **REQ-22 — Mute and no sound:** The HP 48GX shall offer the entry that turns the sound off, and work silently if there is no sound output.
- **REQ-23 — RAM cards:** The user shall be able to insert and remove a RAM card in each of the two slots through the menu.
- **REQ-24 — Card files:** WHEN the user inserts a card from a file, the HP 48GX shall use its content, and refuse a file of the wrong size with a reason.
- **REQ-25 — Cards kept:** The HP 48GX shall keep the inserted cards and their content as REQ-13 demands for its memory.
- **REQ-26 — Menu entries of a plugin:** WHERE a desktop plugin supplies menu entries, the desktop app shall show them and open a file selection for an entry that needs one.
- **REQ-27 — File for once:** WHERE a menu entry of a web model asks for a file only once, the web app shall pass it one time and leave the kept file unchanged.
- **REQ-28 — File from a web model:** WHEN a web model supplies a file to save, the web app shall offer it to the user as a download.
- **REQ-29 — Same cases:** The C# and the TypeScript engine shall pass the same shared cases of keys and displays, and a check shall fail if the copies differ.
- **REQ-30 — Documents and package:** The documents of both repositories shall describe the HP 48GX, and the package shall contain the plugin without a ROM.
- **REQ-31 — File kept between visits:** WHEN the user opens the web app again, it shall pass the last file of a model on the server of the owner to this model.
- **REQ-32 — File removed:** WHEN the user removes the file of a model, the web app shall delete it from the browser.
- **REQ-33 — Save a card:** WHEN the user chooses to save the card of a slot, the HP 48GX shall write its content into a file that REQ-24 can read.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S11** | Desktop: the processor executes its instructions, without a picture | REQ-02 | INV-1, INV-2, INV-3 | none |
| **S1** | Desktop: the original program starts and calculates, in a plain drawing | REQ-01, REQ-03, REQ-04, REQ-05, REQ-06, REQ-08, REQ-09, REQ-29 | INV-1 to INV-6 | none |
| **S2** | Desktop: speed, clock, off and on, and the kept memory | REQ-10, REQ-11, REQ-12, REQ-13, REQ-14 | INV-1 to INV-6 | none |
| **S3** | Desktop: look, computer keyboard, and package | REQ-15, REQ-16, REQ-17, REQ-30 | INV-1, INV-4, INV-5 | none |
| **S4** | Desktop: menu entries of a plugin, objects as files | REQ-18, REQ-19, REQ-20, REQ-26 | INV-1 to INV-6 | none |
| **S5** | Desktop: sound | REQ-21, REQ-22 | INV-1, INV-2, INV-3, INV-4 | none |
| **S6** | Desktop: memory cards | REQ-23, REQ-24, REQ-25, REQ-33 | INV-1 to INV-6 | none |
| **S13** | Web: the processor executes its instructions, without a picture | REQ-02 | INV-1, INV-2, INV-3 | none |
| **S7** | Web: the original program calculates, in a plain drawing, with speed, clock, and off and on | REQ-03, REQ-04, REQ-05, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-29 | INV-1 to INV-6 | none |
| **S12** | Web app: the ROM file stays between two visits, for the HP-35 and the HP 48GX | REQ-31, REQ-32 | INV-1, INV-4, INV-5, INV-6 | none |
| **S15** | Web models: `Remove ROM file` also for an invalid file, HP-35 and HP 48GX | REQ-31, REQ-32 | INV-1, INV-4, INV-5, INV-6 | none |
| **S14** | Web: look, computer keyboard, and documents | REQ-15, REQ-16, REQ-30 | INV-1, INV-4, INV-5 | none |
| **S8** | Web: the kept memory, one for each ROM | REQ-13, REQ-14 | INV-1 to INV-6 | none |
| **S16** | Web: sound | REQ-21, REQ-22 | INV-1, INV-2, INV-3, INV-4 | none |
| **S9** | Web app: a file for once beside the kept file, and a file to save | REQ-27, REQ-28 | INV-1, INV-4, INV-6 | none |
| **S10** | Web: objects as files | REQ-18, REQ-19, REQ-20 | INV-1 to INV-6 | none |
| **S17** | Web: memory cards | REQ-23, REQ-24, REQ-25, REQ-33 | INV-1 to INV-6 | none |

## Done when

- With ROM revision K, the examples that the behaviour cases take from the User's Guide show the printed results, in C# and in TypeScript.
- Each instruction has a test with a small program of our own that needs no ROM; without a ROM, the other tests are reported as skipped.
- The user writes a program, closes the calculator, opens it again, and runs the program, on the desktop and in the browser.
- The user loads an HP 48 program from a file, runs it, and saves its result, on the desktop and in the browser.
- The user plots a function and finds the drawing true to the device, on the desktop, in a desktop browser, and on a phone.
- The network log of the browser shows no upload, and no repository, package, or site contains a ROM.

## Boundaries

- Non-goal: a simulator, also a small one for the time without a ROM.
- Non-goal: the serial port, the infrared port, and the connection between two calculators.
- Non-goal: other models of the family, such as HP 48SX, HP 48G, and HP 49G, and a guarantee for other ROM revisions than K.
- Non-goal: a selectable speed, a debugger, and a ROM file in another form than 524288 bytes with the lower nibble first.
- Touch point: menu, sound entry, and file messages of the web app; owner: epic-web-version.

## References

- User's Guide of the HP 48G series — <https://literature.hpcalc.org/community/hp48g-ug-en.pdf>
- Advanced User's Reference — <https://literature.hpcalc.org/items/370>
- processor and hardware, to be compared — <https://grack.com/writing/saturn/>, <https://www.hpcalc.org/details/1753>, <https://literature.hpcalc.org/community/clarke-spec.pdf>
- hardware registers, written for the HP 48SX — <https://www.hpcalc.org/hp48/docs/programming/hdwreg.txt>
- pattern — _bmad-output/epic-hp35-emulator/epic-hp35-emulator.md

## Notes

- Decision: 2026-12-26, The user wants the HP 48GX as a desktop plugin and as a web model, in several stories.
- Decision: 2026-12-26, Without a ROM file, case and keys are visible, and the display says that the file is missing. There is no second engine.
- Decision: 2026-12-26, The memory of the calculator is kept on the desktop and in the browser. The ROM file is not stored in the browser, so the user chooses it again at each visit, as for the HP-35.
- Decision: 2026-12-26, Sound, objects as files, and memory cards are in; serial port and infrared are out.
- The user has a ROM file, `roms/gxrom-k`, which Git ignores. Checked on 2026-12-26: 524288 bytes, lower nibble first, with the text `Version HP48-K` and `Copyright HP 1993`. Checked on 2026-12-27: both checksums inside the file are right, so it is a complete revision K.
- No permission of HP for the ROM was found on 2026-12-26, so the rules of the HP-35 apply: the user supplies the file.
- The hardware document of this epic has four parts: `hp48gx-processor.md`, written while story 11 is refined, `hp48gx-hardware.md`, written while story 1 is refined, `hp48gx-look.md` while story 3 is refined, and `hp48gx-objects.md` while story 4 is refined. All of them name and rank their sources.
- The engine is written twice, in C# and in TypeScript, as for the other models. The desktop comes first, so that errors of the processor are found and corrected once before the port.
- From the code: a desktop plugin has no menu entries of its own so far (`src/Calcseum.Plugins`), so story 4 adds an optional interface like `ISoundSource`.
- From the code: the web app keeps only one file for each model (`web/src/kept-file.ts`), so an object file would replace the ROM file. The sandbox of its frame also does not allow downloads. Story 9 changes both.
- Decision: 2026-12-26, The user approved the ten stories. Stories 4 to 7 of epic-web-version are built first, then this epic.
- Decision: 2026-12-26, Two keys at once, for example ON and C, need the computer keyboard or two fingers; with the mouse alone it is not possible.
- Decision: 2026-12-26, The kept memory of the browser stays with the server of the model, on the device of the user, and the browser can delete it.
- Decision: 2026-12-27, Story 1 is split. The processor becomes story 11 and is built first, because its errors are easier to find before the original program runs on it.
- Decision: 2026-12-27, The web app keeps the ROM file in the browser between two visits, for the HP 48GX and the HP-35. This replaces the decisions of 2026-12-25 and 2026-12-26 that the user chooses it again at each visit. It is story 12, small and without prerequisites.
- Found on 2026-12-27: HP sold revision K only in the HP 48G, which has no slots for cards; the HP 48GX came with L or later. The program supports both. Its known errors with cards can therefore appear in the stories 6 and 17, without being errors of the emulator.
- Decision: 2026-12-27, The user wants the Saturn processor to serve several calculators, in C# and on the web. It is a library of its own: `src/Calcseum.Saturn` here, and `shared/saturn` in `calcseum-models`, which story 7 builds. The HP 48GX supplies memory, keys, and devices through its interface.
- Limits of this decision: only the variant of the HP 48GX is built until another model needs one, and there is no common layer with the processor of the HP-35.
- From the code: the app loads all plugins into one process with `Assembly.LoadFrom` (`src/Calcseum.App/PluginFolder.cs`). Two plugins with different versions of the Saturn library could disturb each other, so all plugins are built and delivered together.
- Decision: 2026-12-27, The user wants the desktop finished first. Story 12 moves behind the stories 4, 5, and 6 and is built before story 7.
- Decision: 2026-12-27, The HP 48GX loads objects from binary and text files and saves them as binary files (story 4). This replaces the plan that story 4 refuses text files.
- Checked on 2026-12-27: files of the revisions L, M, P, and R pass the checksum of hardware 9.3 once the 64 nibbles behind the hardware registers count as zeros. Files read out of a calculator hold register values there.
- Decision: 2026-12-27, Memory cards (story 6): slot 1 takes 32 KB and 128 KB, slot 2 also 512 KB, 1 MB, 2 MB, and 4 MB with the bank switcher. Cards have no write protection. Cards go in and out only while the calculator is off. A card can be saved as a file (REQ-33).
- Decision: 2026-12-28, The browser also saves a card as a file (REQ-33 in story 17).
- Decision: 2026-12-27, Story 7 is split in three, as on the desktop: story 13 brings the processor to `shared/saturn` in `calcseum-models`, story 7 the original program in a plain drawing with speed, clock, and off and on, story 14 the look, the computer keyboard, and the documents. Declined: a split in two, which would leave thirteen requirements in story 7.
- Decision: 2026-12-27, The user wants the stories 13, 7, and 14 built before story 12. This replaces the order of the decision that story 12 is built before story 7.
- Decision: 2026-12-27, After story 7, the user wants story 12 built before story 14, so that the ROM file stays in the browser also after a restart. This replaces the order of the decision that story 14 comes before story 12.
- Decision: 2026-12-27, Story 12 is split in two: story 12 keeps the ROM file in the web app of Calcseum, story 15 brings `Remove ROM file` for an invalid file to the web HP-35 and the web HP 48GX, in calcseum-models. The HP 48GX is included at the wish of the user. Story 15 comes after story 12, because its checks after a reload and its documents need the kept file. Order: 12, 15, 14.
- Decision: 2026-12-28, Story 8 is split in two: story 8 brings the kept memory to the browser, story 16 the sound. Memory comes first, because story 10 needs it.
- Decision: 2026-12-28, In the browser, each ROM has a memory of its own, and `Remove ROM file` keeps it. With the same ROM, the user finds the programs again.
- Decision: 2026-12-28, REQ-27 changes: the web app still keeps one file for each model, and passes a file for once beside it. Before, it asked for the last file of each entry. No model needs that: an object must not be loaded again at each visit, and the cards are in the kept memory.
- Decision: 2026-12-28, Story 10 is split in two: story 10 brings objects as files to the browser, story 17 the memory cards. Objects come first, because the cards change the kept state and have the higher risk.
- Decision: 2026-12-28, The web HP 48GX shows the reason of a refusal in a message over the calculator, inside its own page. The web app gets no message for models. Declined: the line about the engine, which is seen only in the open menu.
- Decision: 2026-12-28, The menu of the web HP 48GX shows the card slots as a flat list with only the entries that fit. Declined: submenus in the web app.
- Decision: 2027-01-01, The epic is closed; this was forgotten after story 17, the last one, which the user had tested on a computer and a phone on 2026-12-28. There was no retrospective. The open points in `_bmad-output/deferred-work.md` stay.
