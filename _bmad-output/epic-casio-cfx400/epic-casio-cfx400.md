---
type: epic
status: done
title: "Users calculate and tell the time on a Casio CFX-400"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4"]
sources: []
companions: []
after: []
refined: true
risk: medium
---

# Users calculate and tell the time on a Casio CFX-400

## Description

The sixth model is the Casio CFX-400 from 1985, a wristwatch with a scientific calculator (module 463). It is a simulator after its manual, as a desktop plugin here and as a web model in `calcseum-models`. It has two calculator modes, the time with a calendar, a daily alarm, an hourly signal, and a stopwatch.

## Outcome

The user calculates and tells the time on the CFX-400, on the desktop and in the browser, as its manual describes.

## Invariants

- **INV-1 — No foreign material:** Both repositories, the package, and the built sites shall contain no scan, photo, manual, ROM, or logo of the manufacturer.
- **INV-2 — Sourced tests:** Each test case for the behaviour of the CFX-400 shall name its source from cfx400-behaviour.md.
- **INV-3 — Engine without UI:** Each engine shall run without a user interface, a sound device, a clock of its own, and global state.
- **INV-4 — Neutral app:** The desktop app and the web app shall contain no code for the CFX-400.

## Requirements

<!-- The details go into cfx400-behaviour.md, written while story 1 is refined, and cfx400-look.md, written while story 5 is refined. -->

- **REQ-01 — Model:** The desktop app shall offer the CFX-400 as the plugin `casio-cfx-400` with the name `Casio CFX-400`.
- **REQ-02 — Calculation:** WHEN the user presses keys in the calculator mode, the CFX-400 shall calculate as the section Calculator of the behaviour document describes.
- **REQ-03 — Key functions:** WHEN the user presses L or A in a calculator mode, the CFX-400 shall switch the keys to F1 or F2 and show the indicator.
- **REQ-04 — Display:** The CFX-400 shall show numbers with a sign, at most 8 digits of mantissa, and an exponent of 2 digits with its sign.
- **REQ-05 — Error:** IF an argument or a result lies outside the ranges of the manual, THEN the CFX-400 shall show the error of the manual.
- **REQ-06 — Base-n:** WHEN the user presses keys in the base-n mode, the CFX-400 shall calculate in BIN, OCT, DEC, and HEX as the behaviour document describes.
- **REQ-07 — Modes:** WHEN the user presses C with a cleared display, the CFX-400 shall go to the next mode, in the order of the manual, or to the time if the user operated something in the mode (p. 2; changed 2026-12-29).
- **REQ-08 — Back to the time:** WHEN no key was pressed in a calculator or the alarm mode for the time of the manual, the CFX-400 shall show the time.
- **REQ-09 — Time:** The CFX-400 shall show the local time and date of the computer, with the day of the week, in 12 or 24 hours.
- **REQ-10 — Setting:** WHEN the user sets the time or the date with the buttons, the CFX-400 shall show the set value and keep its difference to the computer.
- **REQ-11 — Alarm:** WHEN the alarm time comes while the CFX-400 is shown and the alarm is on, it shall sound for 20 s.
- **REQ-12 — Hourly signal:** WHEN a full hour begins while the CFX-400 is shown and the signal is on, it shall sound the signal.
- **REQ-13 — Missed signal:** WHILE the CFX-400 is not shown, it shall sound no alarm and no signal, and make up none later.
- **REQ-14 — Stopwatch:** WHEN the user operates the stopwatch, the CFX-400 shall measure net, split, and two place times in 1/100 s.
- **REQ-15 — Beeps:** WHEN the stopwatch starts or stops, or the user holds A in the alarm mode, the CFX-400 shall beep.
- **REQ-16 — Light:** WHILE the user holds L in a watch mode, the CFX-400 shall light its display.
- **REQ-17 — Memory kept:** WHEN the user opens the CFX-400 again, it shall have the memory, the alarm, the settings, and the time difference of before.
- **REQ-18 — Memory not usable:** IF the kept state is damaged, THEN the CFX-400 shall start as from a new battery.
- **REQ-19 — Mute:** The CFX-400 shall offer the menu entry that turns its sound off and on.
- **REQ-26 — No sound output:** IF the computer cannot play sound, THEN the CFX-400 shall work silently.
- **REQ-20 — Look:** The CFX-400 shall appear as a vector drawing of its case true to scale, with the labels of all keys, without the logo of the manufacturer.
- **REQ-21 — Computer keyboard:** WHEN the user presses a matching computer key, the CFX-400 shall press its key.
- **REQ-22 — Only the watch:** On the desktop, the CFX-400 shall appear and be operated as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-23 — Documents:** The documents of both repositories shall describe the CFX-400.
- **REQ-27 — Package:** The package shall contain the plugin of the CFX-400.
- **REQ-24 — Web model:** WHEN the user chooses the CFX-400 in the web app, it shall run from `calcseum-models` with the same behaviour as on the desktop.
- **REQ-25 — Same cases:** The C# and the TypeScript engine shall pass the same shared cases, and a check shall fail if the copies differ.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | Desktop: the scientific calculator in a plain drawing | REQ-01, REQ-02, REQ-03, REQ-04, REQ-05 | INV-1, INV-2, INV-3, INV-4 | none |
| **S2** | Desktop: the base-n mode | REQ-06 | INV-1, INV-2, INV-3 | none |
| **S3** | Desktop: time, calendar, setting, modes, and the kept state | REQ-07, REQ-08, REQ-09, REQ-10, REQ-17, REQ-18 | INV-1, INV-2, INV-3, INV-4 | none |
| **S4** | Desktop: alarm, hourly signal, and sound | REQ-11, REQ-12, REQ-13, REQ-15, REQ-19, REQ-26 | INV-1, INV-2, INV-3, INV-4 | none |
| **S7** | Desktop: stopwatch, its beeps, and the light | REQ-14, REQ-15, REQ-16 | INV-1, INV-2, INV-3, INV-4 | none |
| **S5** | Desktop: look, computer keyboard, documents, and package | REQ-20, REQ-21, REQ-22, REQ-23, REQ-27 | INV-1, INV-4 | none |
| **S6** | Web: the CFX-400 in `calcseum-models` with all modes and the kept state, still silent | REQ-23, REQ-24, REQ-25, and in the browser REQ-02 to REQ-10, REQ-14, REQ-16 to REQ-18, REQ-20, and REQ-21 | INV-1, INV-2, INV-3, INV-4 | none |
| **S8** | Web: the sound | REQ-24, and in the browser REQ-11 to REQ-13, REQ-15, REQ-19, and REQ-26 | INV-1, INV-2, INV-3, INV-4 | none |

## Done when

- Every example of the manual in cfx400-behaviour.md passes as an automated test with its source, in C# and in TypeScript.
- The user calculates, switches through all modes, and sets the alarm, on the desktop and in the browser.
- The alarm sounds at its time while the CFX-400 is shown, and the stopwatch measures a minute within 1/100 s of the computer's clock.
- The alarm time and the memory are there after the app or the browser is opened again.
- All tests of the other models still pass, and no repository, package, or site contains a scan or a photo.

## Boundaries

- Non-goal: an emulator; no ROM of this model is known.
- Non-goal: the CFX-20, the CFX-200, and other calculator watches.
- Non-goal: dual time and a countdown timer; the manual of module 463 has neither.
- Non-goal: an alarm or signal while the CFX-400 is not shown, and the accuracy of ±15 s a month, the battery, and the strap.
- Touch point: sound and kept state of web models; owner: epic-web-version and calcseum-models.

## References

- manual — Casio, Module No. 463 User's Guide, scan: <https://www.digital-watch.com/images/casio_manuals/463-module.pdf>
- model — digital-watch.com, CFX-400 (module, year, case): <https://www.digital-watch.com/DWL/1work/casio-cfx-400>
- model — calculator.org, CFX-400 (year, size): <https://www.calculator.org/calculators/Casio_CFX-400.html>
- pattern — _bmad-output/epic-casio-mg880/epic-casio-mg880.md

## Notes

- Decision: 2026-12-27, The user wants the CFX-400 as a desktop plugin and as a web model, with the calculator, the base-n mode, the time with the calendar, the alarm, the hourly signal, and the stopwatch.
- Decision: 2026-12-27, The watch shows the time of the computer. Setting it on the watch keeps only a difference.
- Decision: 2026-12-27, The state is kept after the app or the browser is closed.
- Decision: 2026-12-27, Alarm and signal sound only while the CFX-400 is shown; a missed one is not made up.
- Decision: 2026-12-27, The name of the model is `Casio CFX-400`, as on the case, without the logo.
- Assumption: Module 463 is the CFX-400; digital-watch.com and a sales listing say so, the manual prints no model name. The user can check at <https://www.casio.com/intl/support/watches/manual/?module=463>.
- Decision: 2026-12-28, The manual names no internal digits, only "±1 in the 8th digit". The CFX-400 calculates with 12 digits and shows 8, cut; tests beyond the manual name this own choice.
- Assumption: The manual names 5 to 6 minutes for the return from the calculator and 2 to 3 from the alarm mode; the behaviour document fixes one value each as an own choice.
- Decision: 2026-12-29, The stopwatch starts at zero when the CFX-400 is opened; it does not run on while the app is closed.
- Decision: 2026-12-29, Story 4 keeps the alarm, the signal, and the sound; the stopwatch and the light are story 7.
- Decision: 2026-12-29, C goes to the time after an operation in a mode, as p. 2 of the manual says; the behaviour document names what counts as an operation. Built without a story, before the web model.
- Decision: 2026-12-29, Story 6 brings the whole web watch without sound; the sound is story 8.
- Decision: 2026-12-29, In the browser, a hidden page (another tab, a minimized window, a locked phone) counts as not shown: no alarm, no signal, and none made up. On the desktop, a minimized watch still sounds.
- Decision: 2026-12-29, The user heard the web CFX-400 on a laptop and, after the upload, on an iPhone 15 Pro Max, and found everything in order, also the alarm after a minute without a touch. The epic was closed. There was no retrospective.
- From the research: the scan is a single image, read in parts. Checked on 2026-12-28 while story 1 was refined: the table on p. 8 prints x! on 8 and x² on 9 clearly in both scans.
- The sound and the kept state of a web model come from epic-web-version and from story 8 of epic-hp-48gx; stories 6 and 8 use what they provide.
