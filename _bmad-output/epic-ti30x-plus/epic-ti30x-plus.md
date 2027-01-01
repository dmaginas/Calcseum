---
type: epic
status: done
title: "Users calculate on a TI-30X Plus MathPrint"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4"]
sources: []
companions: []
after: []
refined: true
risk: high
---

# Users calculate on a TI-30X Plus MathPrint

## Description

The seventh model is the Texas Instruments TI-30X Plus MathPrint from 2018, a school calculator with a display of four lines that shows fractions, roots, and powers as in a textbook. It is a simulator after its guidebook, as a desktop plugin here and as a web model in `calcseum-models`, with all functions of the guidebook.

## Outcome

The user calculates on the TI-30X Plus, in MathPrint and in Classic, with all functions of the guidebook and its results, on the desktop and in the browser.

## Invariants

- **INV-1 — No foreign material:** Both repositories, the package, and the built sites shall contain no scan, photo, guidebook, ROM, or logo of the manufacturer.
- **INV-2 — Sourced tests:** Each test case for the behaviour of the TI-30X Plus shall name its source from ti30x-behaviour.md.
- **INV-3 — Engine without UI:** Each engine shall run without a user interface, a clock of its own, and global state.
- **INV-4 — Neutral app:** The desktop app and the web app shall contain no code for the TI-30X Plus.

## Requirements

<!-- The details go into ti30x-behaviour.md, written while story 1 is refined and extended by each story, and ti30x-look.md, written while story 7 is refined. Sections named here are those of ti30x-behaviour.md. -->

- **REQ-01 — Model:** The desktop app shall offer the TI-30X Plus as the plugin `ti-30x-plus` with the name `TI-30X Plus MathPrint`.
- **REQ-02 — Entry:** WHEN the user types an expression, the TI-30X Plus shall show it in four lines as the section Entry describes.
- **REQ-03 — MathPrint:** WHILE MATHPRINT is set, the TI-30X Plus shall show fractions, roots, powers, and templates in textbook form, nested up to four levels.
- **REQ-04 — Classic:** WHILE CLASSIC is set, the TI-30X Plus shall show the entry and the result in one line each.
- **REQ-05 — Order:** WHEN the user presses enter, the TI-30X Plus shall evaluate the expression in the order of the section Order of operations.
- **REQ-06 — Digits:** The TI-30X Plus shall calculate with 13 digits and show at most 10.
- **REQ-07 — History:** WHEN the user moves up through the history and presses enter, the TI-30X Plus shall paste the chosen entry or result.
- **REQ-08 — Second and multi-tap:** WHEN the user presses 2nd or a multi-tap key, the TI-30X Plus shall choose the function as the section Keys describes.
- **REQ-09 — Functions:** WHEN the user uses a function of the sections Functions and Menus, the TI-30X Plus shall give its result.
- **REQ-10 — Errors:** IF an expression cannot be evaluated, THEN the TI-30X Plus shall show the message of the section Errors.
- **REQ-11 — Modes:** WHEN the user sets a mode in the MODE menu, the TI-30X Plus shall calculate and show results in this mode.
- **REQ-12 — Exact results:** WHEN a result is a fraction, a root, or a multiple of π, the TI-30X Plus shall show it exactly as the section Exact results describes.
- **REQ-13 — Toggle:** WHEN the user presses the toggle key, the TI-30X Plus shall switch the result between exact and decimal.
- **REQ-14 — Memory:** WHEN the user stores into a variable, the TI-30X Plus shall keep it and use it in later expressions.
- **REQ-15 — Statistics:** WHEN the user calculates statistics or a regression of the lists, the TI-30X Plus shall give the values of the section Statistics.
- **REQ-16 — Data editor:** WHEN the user edits a list or its formula, the TI-30X Plus shall keep up to 3 lists of 50 elements.
- **REQ-17 — Distributions:** WHEN the user calculates a distribution, the TI-30X Plus shall give the values of the section Distributions.
- **REQ-18 — Table:** WHEN the user defines a function and a table, the TI-30X Plus shall show its values for start and step or the asked x.
- **REQ-19 — Stored operation:** WHEN the user applies the stored operation, the TI-30X Plus shall apply it and count the iterations.
- **REQ-20 — Number bases:** WHILE a number base is set, the TI-30X Plus shall calculate and convert as the section Number bases describes.
- **REQ-21 — Complex numbers:** WHEN an expression holds a complex number, the TI-30X Plus shall calculate it in the set complex format.
- **REQ-22 — Constants and conversions:** WHEN the user chooses a constant or a conversion, the TI-30X Plus shall use the value of the guidebook.
- **REQ-23 — Power-off:** WHEN no key was pressed for the time of the guidebook, the TI-30X Plus shall switch off and keep its state.
- **REQ-24 — Memory kept:** WHEN the user opens the TI-30X Plus again, it shall have the variables, lists, modes, and history of before.
- **REQ-25 — Memory not usable:** IF the kept state is damaged, THEN the TI-30X Plus shall start as after a reset.
- **REQ-26 — Look:** The TI-30X Plus shall appear as a vector drawing true to scale, with the labels of all keys, without the logo of the manufacturer.
- **REQ-27 — Computer keyboard:** WHEN the user presses a matching computer key, the TI-30X Plus shall press its key.
- **REQ-28 — Only the calculator:** On the desktop, the TI-30X Plus shall appear and be operated as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-29 — Documents:** The documents of both repositories shall describe the TI-30X Plus.
- **REQ-30 — Package:** The package shall contain the plugin of the TI-30X Plus.
- **REQ-31 — Web model:** WHEN the user chooses the TI-30X Plus in the web app, it shall run from `calcseum-models` with the behaviour of the desktop.
- **REQ-32 — Same cases:** The C# and the TypeScript engine shall pass the same shared cases, and a check shall fail if the copies differ.
- **REQ-33 — Expression evaluation:** WHEN the user evaluates an expression with 2nd [expr-eval], the TI-30X Plus shall ask for its variables and store the typed values.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | Desktop: entry, MathPrint, order, history, fractions, powers, and roots, in a plain drawing | REQ-01, REQ-02, REQ-03, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-12 (fractions) | INV-1, INV-2, INV-3, INV-4 | none |
| **S2** | Desktop: exact roots and π, and the toggle key | REQ-08 (π e), REQ-12, REQ-13 | INV-1, INV-2, INV-3 | none |
| **S10** | Desktop: variables, sto→, recall, clear var, and the multi-tap x key | REQ-08 (x), REQ-14 | INV-1, INV-2, INV-3 | none |
| **S11** | Desktop: the MODE menu with angle unit, SCI, ENG, and FIX | REQ-11 | INV-1, INV-2, INV-3 | none |
| **S12** | Desktop: Classic | REQ-04, REQ-05 (Classic), REQ-11 (CLASSIC) | INV-1, INV-2, INV-3 | none |
| **S9** | Desktop: trigonometric and hyperbolic functions, DMS, and R◂▸P | REQ-03 (parentheses), REQ-08, REQ-09, REQ-10 | INV-1, INV-2, INV-3 | none |
| **S13** | Desktop: logarithms and powers of e and 10 | REQ-08, REQ-09, REQ-10 | INV-1, INV-2, INV-3 | none |
| **S14** | Desktop: the menus MATH and NUM | REQ-08, REQ-09, REQ-10 | INV-1, INV-2, INV-3 | none |
| **S15** | Desktop: probability | REQ-02 (place of the result), REQ-08, REQ-09, REQ-10 | INV-1, INV-2, INV-3 | none |
| **S3** | Desktop: the data editor with its three lists | REQ-08 (menu CLR), REQ-10, REQ-16 (lists) | INV-1, INV-2, INV-3 | none |
| **S16** | Desktop: statistics with one and two variables | REQ-15 (statistics) | INV-1, INV-2, INV-3 | none |
| **S17** | Desktop: regressions | REQ-15 (regressions) | INV-1, INV-2, INV-3 | none |
| **S18** | Desktop: list formulas | REQ-16 (formulas) | INV-1, INV-2, INV-3 | none |
| **S20** | Desktop: the menu OPS | REQ-16 (OPS) | INV-1, INV-2, INV-3 | none |
| **S19** | Desktop: distributions | REQ-17 | INV-1, INV-2, INV-3 | none |
| **S4** | Desktop: the function table, and regressions stored into f(x) and g(x) | REQ-15 (RegEQ→), REQ-18 | INV-1, INV-2, INV-3 | none |
| **S21** | Desktop: the stored operation | REQ-19 | INV-1, INV-2, INV-3 | none |
| **S22** | Desktop: constants and conversions | REQ-22 | INV-1, INV-2, INV-3 | none |
| **S23** | Desktop: expressions evaluated for asked values | REQ-33 | INV-1, INV-2, INV-3 | none |
| **S5** | Desktop: complex numbers | REQ-21 | INV-1, INV-2, INV-3 | none |
| **S24** | Desktop: number bases | REQ-20 | INV-1, INV-2, INV-3 | none |
| **S6** | Desktop: power-off and the kept state | REQ-23, REQ-24, REQ-25 | INV-1, INV-2, INV-3, INV-4 | none |
| **S7** | Desktop: look, computer keyboard, documents, and package | REQ-26, REQ-27, REQ-28, REQ-29, REQ-30 | INV-1, INV-4 | none |
| **S8** | Web: the TI-30X Plus in `calcseum-models` with the kept state | REQ-31, REQ-32, and in the browser REQ-02 to REQ-27 and REQ-33 | INV-1, INV-2, INV-3, INV-4 | none |

## Done when

- Every example of the guidebook in ti30x-behaviour.md passes as an automated test with its source, in C# and in TypeScript.
- The user types a fraction example of the guidebook in MathPrint, sees the stacked result that it prints, and the toggle key gives its printed decimal.
- The user enters two lists, gets a linear regression, and sees the table of its function, on the desktop and in the browser.
- The variables and the modes are there after the app or the browser is opened again.
- All tests of the other models still pass, and no repository, package, or site contains a scan or a photo.

## Boundaries

- Non-goal: an emulator, and any use of TI-SmartView or of software of TI.
- Non-goal: the TI-30X Pro MathPrint, the TI-30XS MultiView, and other models.
- Non-goal: the contrast setting, the solar cell, and the battery.
- Non-goal: functions that the guidebook does not describe.
- Touch point: kept state of web models; owner: epic-web-version and calcseum-models.

## References

- guidebook — Texas Instruments, *Wissenschaftlicher Schulrechner TI-30X Plus MathPrint™ Handbuch*, software 1.0, 2018 (German; a copy of the user, not in the repository); eGuide index, archived: <https://education.ti.com/html/eguides/scientifics/TI-30X-Plus-Mathprint/EN/EG_30XPlusMP.HTML>
- quick guide — Texas Instruments, MathPrint Quick Guide (AU): <https://education.ti.com/-/media/ti/files/aus-nz/downloads/pdf/MathPrint%20Quick%20Guide%20v3%20AUS4a61.pdf>
- product — Texas Instruments, product page (AU): <https://education.ti.com/en-au/products/calculators/scientific-calculators/ti-30x-plus-mp.html>
- pattern — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md

## Notes

- Decision: 2026-12-27, The user wants the TI-30X Plus as a desktop plugin and as a web model, with all functions of the guidebook.
- Decision: 2026-12-27, Both MATHPRINT and CLASSIC are built.
- Decision: 2026-12-27, The state is kept after the app or the browser is closed.
- Decision: 2026-12-27, The owner wants the model simulated under the rules of the other models, with the name `TI-30X Plus MathPrint`, although TI still sells it and sells its own emulator.
- Decision: 2026-12-29, Story 1 is split: the scientific functions, probability, and the MATH menus become story 9 after story 2, because their examples need variables and exact results.
- Decision: 2026-12-29, Story 2 is split in three: exact results and the toggle key (2), variables (10), the MODE menu and Classic (11). Story 9 waits for all three.
- Decision: 2026-12-30, Story 11 is split: the MODE menu stays story 11, Classic becomes story 12, because both work on their own. Story 9 waits for both.
- Decision: 2026-12-30, The owner takes no more readings of the device. Gaps of the guidebook are closed by own choices in ti30x-behaviour.md.
- Decision: 2026-12-30, Story 9 is split in four, because the parts work on their own: angles (9), logarithms (13), the menus MATH and NUM (14), and probability (15). Story 9 comes first, because the angle unit is set but has no effect yet.
- Decision: 2026-12-30, Story 3 is split in five, because the parts work on their own: the data editor (3), statistics (16), regressions (17), list formulas and OPS (18), and distributions (19). Storing a regression into f(x) moves to story 4, which adds f(x).
- Decision: 2026-12-31, Story 18 is split in two, because the parts work on their own: list formulas (18) and the menu OPS (20), which follows directly.
- Decision: 2026-12-31, Story 4 is split in three, because the parts work on their own: the function table (4), the stored operation (21), and constants and conversions (22).
- Decision: 2026-12-31, The evaluation of expressions with 2nd [expr-eval] (p. 54) had no requirement and no story; it becomes REQ-33 and story 23.
- Decision: 2026-12-31, The web version (story 8) stays the last story; the engine is ported once, when it is complete.
- Decision: 2026-12-31, Story 5 is split in two, because the parts work on their own: complex numbers (5) and number bases (24). Story 5 comes first, because complex numbers reach into variables, functions, and the evaluation.
- Decision: 2027-01-01, The user tested the web TI-30X Plus after story 8 and found everything in order. The epic was closed. There was no retrospective.
- The user owns a TI-30X Plus MathPrint (stated on 2026-12-29). Its readings are the second source after the guidebook.
- The guidebook shows the screen after most examples. Its pictures give a display of 192 × 72 dots. The keys come from a photo of the device, which stays out of the repository.
- Assumption: Digits that neither the guidebook nor the device shows are calculated, and the behaviour document names each such case as an own calculation.
- Assumption: The key labels are printed in a key font in the PDF; they are read from its rendered pages.
- The English guidebook PDF of TI gave 404 on 2026-12-27; the German one of the user is the main source, the archived English eGuide the second.
- Risk: high, because the display and the many menus are much larger than those of the other simulators; story 1 proves the display first.
