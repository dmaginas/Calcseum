---
type: epic
status: done
title: "Users calculate with whole equations on a Sharp EL-531TH"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md"]
companions: ["_bmad-output/epic-sharp-el531th/el531th-behaviour.md"]
after: []
refined: true
risk: medium
---

# Users calculate with whole equations on a Sharp EL-531TH

## Description

Calcseum gets its fourth model, the Sharp EL-531TH, a scientific school calculator of the 2010s. The user enters the whole equation in the upper line and reads the result in the lower one. It is a simulator and a plugin like the others, and the first model with an equation editor, fractions, number bases, and statistics.

## Outcome

The user enters, corrects, and recalls equations on the EL-531TH and gets the displays that the manual of Sharp shows.

## Invariants

- **INV-1 — No foreign material:** The repository shall contain no ROM, no scan, no photo, no copy of a manual, and no code of another simulator.
- **INV-2 — Sourced tests:** Each test case for the behaviour of the EL-531TH shall name its source from el531th-behaviour.md.
- **INV-3 — Engine without UI:** The engine shall run without a user interface, a clock of its own, and global state, and shall take its random numbers from outside.
- **INV-4 — Neutral app:** The app shall contain no code for a specific model, except the name of the start model.

## Requirements

<!-- The details are in el531th-behaviour.md. [n] is the number of the examples in the manual. -->

- **REQ-01 — Model:** The app shall offer the EL-531TH as the plugin `sharp-el-531th` with the name `Sharp EL-531TH`.
- **REQ-02 — Two lines:** The EL-531TH shall show the equation in the upper line and the result with up to 10 digits and a 2-digit exponent below.
- **REQ-03 — Arithmetic:** WHEN the user completes an equation, the EL-531TH shall calculate it by the priority levels of the manual [2].
- **REQ-04 — Constant:** WHEN the user enters only a number after a result, the EL-531TH shall repeat the last operation with its constant [3].
- **REQ-05 — Editing:** WHEN the user moves the cursor, inserts, overwrites, or deletes, the EL-531TH shall change the equation at the cursor.
- **REQ-06 — Playback:** WHEN the user presses the up or down key in normal mode, the EL-531TH shall show the earlier equations and their answers [1].
- **REQ-07 — Notation:** WHEN the user selects FIX, SCI, ENG, NORM1, or NORM2 in SET UP, the EL-531TH shall show results in this notation.
- **REQ-08 — Precision:** The EL-531TH shall calculate internally with 14 digits of mantissa.
- **REQ-09 — Errors:** IF an equation breaks a rule or limit of the manual, THEN the EL-531TH shall show Error 1, 2, 3, or 4.
- **REQ-10 — Place of the error:** WHEN the user presses the left or right key after an error, the EL-531TH shall put the cursor on its place.
- **REQ-11 — Functions:** WHEN the user enters a function key, the EL-531TH shall calculate the function in the selected angular unit [4].
- **REQ-12 — Ranges:** IF an argument lies outside the range in the manual, THEN the EL-531TH shall show Error 2 [16].
- **REQ-13 — Angular units:** WHEN the user converts an angle or coordinates, the EL-531TH shall show the converted values [5], [11].
- **REQ-14 — Memories:** WHEN the user stores or recalls a value, the EL-531TH shall use the memories A to F, X, Y, M, and ANS [6].
- **REQ-15 — Chain:** WHEN the user continues after a result with an operator, the EL-531TH shall calculate with this result [7].
- **REQ-16 — Modify:** WHEN the user presses MDF, the EL-531TH shall calculate on with the value as displayed [12].
- **REQ-17 — Random:** WHEN the user presses RANDOM, the EL-531TH shall offer random numbers, dice, coin, and integers from 0 to 99.
- **REQ-18 — Fractions:** WHEN the user enters or converts fractions, the EL-531TH shall show them as mixed, improper, or decimal numbers [8].
- **REQ-19 — Time:** WHEN the user enters or converts sexagesimal numbers, the EL-531TH shall show degrees, minutes, and seconds [10].
- **REQ-20 — Number bases:** WHILE a base of 2, 5, 8, or 16 is selected, the EL-531TH shall calculate and apply logical operations in it [9].
- **REQ-21 — Statistics:** WHILE a statistics mode is on, the EL-531TH shall calculate the values and the six regressions of the manual [13], [15].
- **REQ-22 — Data:** WHEN the user browses, corrects, or deletes data, the EL-531TH shall keep the changed data for the statistics [14].
- **REQ-23 — Clearing:** WHEN the user clears, changes the mode, or resets, the EL-531TH shall clear what the table of the manual names.
- **REQ-24 — Computer keyboard:** WHEN the user presses a matching computer key, the app shall press the key of the EL-531TH.
- **REQ-25 — Look:** The app shall show the EL-531TH as a vector drawing true to scale, without the logo of the manufacturer.
- **REQ-26 — Only the calculator:** The EL-531TH shall appear and be moved, scaled, minimized, and closed as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-27 — Package:** The package script shall include the EL-531TH in the zip file.

## Done when

- Every example [1] to [14] of the manual passes as an automated test with its source.
- Tests check each range in table [16] of the manual on both sides of its limit.
- All tests of the other models still pass.
- The user calculates an equation, corrects it, and recalls it in the packaged app.

## Boundaries

- Non-goal: an emulator; no ROM of this model is used.
- Non-goal: the solar model EL-531TG and the WriteView models of the EL-W series.
- Non-goal: the battery, the hard case, and the automatic power-off after 10 minutes.
- Non-goal: memories that stay after the app is closed; the other models start empty too.

## References

- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, section Locked
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md
- manual — https://www.sharp-calculators.com/wp-content/uploads/manuals/1136-el531tg-el531th_om_en.pdf (Sharp, operation manual EL-531TG/TH, 4 large pages with the examples [1] to [16])
- guide — https://global.sharp/contents/calculator/support/guidebook/documents/OperationGuide_EL531TH.pdf (Sharp, operation guide, September 2017, 33 pages with drawings of keys and displays)
- window — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md

## Notes

- Decision: 2026-12-23, The fourth model is the Sharp EL-531TH, as a simulator. The user wanted a newer model of a company that Calcseum does not have yet.
- Decision: 2026-12-23, The user owns no EL-531TH. The manual ranks before the guide; what neither says is an own choice, marked as such in el531th-behaviour.md.
- Source conflict: The manual puts the RESET switch on the back, the drawing in the guide on the front. Photos decide it in the story for the look.
- Decision: 2026-12-23, RESET stands on the front. The photos of Sharp show it there, like the guide.
- Decision: 2026-12-23, The story with fractions, times, and number bases is split: fractions and times first, number bases in a story of their own.
- Decision: 2026-12-23, Statistics comes after the number bases, because both change the same engine code.
- Assumption: The drawing has no logo and the name in the menu is `Sharp EL-531TH`, as with the other models.
- Decision: 2026-12-23, The user checked the packaged app, found it in order, and the epic was closed. There was no retrospective.
