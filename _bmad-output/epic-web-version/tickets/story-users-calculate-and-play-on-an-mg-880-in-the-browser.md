---
id: 4
type: story
title: "Users calculate and play on an MG-880 in the browser"
parent: epic-web-version
covers: [REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-18, REQ-19, REQ-25, REQ-27, REQ-30, REQ-31, REQ-40, REQ-44]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7]
context: [_bmad-output/epic-casio-mg880/mg880-behaviour.md, _bmad-output/epic-casio-mg880/mg880-look.md, _bmad-output/epic-casio-mg880/epic-casio-mg880.md]
after: [9, 12]
refined: true
hitl: true
risk: medium
---

# Users calculate and play on an MG-880 in the browser

## Description

The MG-880 comes to the web version as an external model from `calcseum-models`. It calculates and runs the game Digital Invader, with the switch positions OFF and CAL and still without sound, and the browser keeps the high score. A person plays a game on a computer and on a phone and compares the drawing with the desktop app.

## Requirements

- **REQ-40 — Own folder:** The repository `calcseum-models` shall hold the MG-880 with its engine, drawing, and tests in the folder `models/mg-880`.
- **REQ-40 — Listed:** The file `models.json` of Calcseum shall list the MG-880 with the name `Casio MG-880` and the fields of the HP-35 entry.
- **REQ-30 — Label:** WHEN the MG-880 is shown, the label shall show `Casio MG-880, 1980`.
- **REQ-07 — Look:** The web MG-880 shall draw itself as SVG with the measures and colours of mg880-look.md.
- **REQ-08 — Size:** The web app shall show the whole MG-880, scaled in proportion, in windows from 360 × 640 CSS pixels.
- **REQ-31 — Largest size:** The web app shall draw the MG-880 at most as high as the desktop app does at its start.
- **REQ-09 — Mouse and touch:** WHEN the user presses a key by mouse or touch, the MG-880 shall press the matching key.
- **REQ-10 — Computer keyboard:** WHEN the user presses a computer key of the table in mg880-behaviour.md, section Computer keyboard, the MG-880 shall press its calculator key.
- **REQ-18 — Start position:** WHEN the MG-880 is shown, the MG-880 shall stand in the position CAL.
- **REQ-18 — Start display:** WHEN the MG-880 is shown, the MG-880 shall show `0.`.
- **REQ-18 — Switch:** WHEN the user clicks the OFF or CAL oval, or its third of the slot, the MG-880 shall change to this mode.
- **REQ-18 — Melody not yet:** WHEN the user clicks the oval or the middle third of the slot for melody, the MG-880 shall leave the switch and the display unchanged.
- **REQ-18 — Calculator:** WHILE the switch is on CAL, the web MG-880 shall calculate as REQ-02 to REQ-04 of epic-casio-mg880 demand.
- **REQ-18 — Game:** WHEN the user presses GAME in the position CAL, the web MG-880 shall run the game as REQ-05 to REQ-12 of epic-casio-mg880 demand.
- **REQ-18 — Hidden page:** WHILE the page is hidden, the web MG-880 shall stop the time of the game.
- **REQ-18 — Late frame:** IF the browser delivers no frame for more than 0.1 s, THEN the web MG-880 shall advance the game by 0.1 s only.
- **REQ-19 — High score kept:** WHEN a game ends with `GAME OVER` and a new high score, the web MG-880 shall store it in the browser.
- **REQ-19 — High score after a reload:** WHEN the user presses GAME after the page was closed and opened again, the web MG-880 shall show the stored high score.
- **REQ-19 — Unreadable high score:** IF the stored high score is missing, unreadable, or invalid, THEN the web MG-880 shall use 000000.
- **REQ-19 — Higher score stays:** IF the stored high score is higher than the new one, THEN the web MG-880 shall keep the stored one.
- **REQ-19 — Storage refused:** IF the browser refuses to store the high score, THEN the web MG-880 shall keep it until the page is closed.
- **REQ-19 — No message:** IF the browser refuses to read or store the high score, THEN the web MG-880 shall show no message.
- **REQ-11 — Shared test cases:** The tests in `calcseum-models` shall read the calculator cases of the MG-880 from a copy of `tests/cases/mg-880.json`.
- **REQ-11 — Game tests:** The TypeScript tests shall check each game case of the C# tests of the MG-880 with the same source.
- **REQ-44 — Same cases in both repositories:** IF the case file of the MG-880 is missing in `calcseum-models` or differs from the one in Calcseum, THEN the automated check shall fail.
- **REQ-27 — Licences:** The built site of `calcseum-models` shall contain the licence of each font and library that the MG-880 ships.
- **REQ-25 — Documents:** The documents of both repositories shall name the MG-880 as a web model of `calcseum-models`.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the web app of Calcseum except `models.json` and documents, the HP-35 and the examples in `calcseum-models`, the desktop app with its MG-880, and `tests/cases`.
- Not in this story: sound, the melody position, the song, and the menu entry for sound (story 5).

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11, REQ-18 | The cases of `mg-880.json` | The web engine shows each listed display | Automated test |
| REQ-11, REQ-18 | The game cases of the C# tests, among them the replays of videos A and B | The same displays and points, 220 in video B and 790 in round 2 of video A | Automated test |
| REQ-18 | The page hidden for 10 s during a round | The field is the same as before; no step came | Automated test |
| REQ-18 | No frame for 2 s during a round | The game advanced by 0.1 s | Automated test |
| REQ-19 | A game ends with 000220 at `GAME OVER`; reload; GAME | The display shows the high score `000220` | Browser test |
| REQ-19 | Stored value `abc`, or storage that throws | GAME shows `000000`; no message | Automated test |
| REQ-19 | Storage that refuses to write; a game ends with 000220; GAME | `000220`; no message | Automated test |
| REQ-19 | Stored 000500; a game ends with 000220 | The stored value stays 000500 | Automated test |
| REQ-18 | A click on the melody oval and on the middle third of the slot | Switch and display unchanged | Browser test |
| REQ-18 | A click on OFF, then on CAL | The LCD is empty, then shows `0.` | Browser test |
| REQ-18 | OFF during a game with a score above the high score, then CAL | `0.`; the high score is unchanged | Automated test |
| REQ-18 | Keys pressed in the position OFF | The LCD stays empty | Automated test |
| REQ-09, REQ-10 | `4-6=` by mouse, by touch, and by the computer keyboard | `-2.` each time | Browser test |
| REQ-10 | The computer key `5` held down until it repeats | One `5` | Browser test |
| REQ-08, REQ-31 | Windows of 360 × 640 and 1920 × 1080 CSS pixels | The whole MG-880; not higher than at the start of the desktop app | Browser test |
| REQ-30 | The MG-880 in the showcase | The label `Casio MG-880, 1980` with author, version, and address | Browser test |
| REQ-40 | The repository `calcseum-models` and `models.json` | The folder `models/mg-880`; an entry for the MG-880 | Review |
| REQ-44 | The copy of `mg-880.json` missing | The check fails | Automated test |
| REQ-44 | One expected display changed in the copy | The check fails | Once by hand |
| REQ-25 | The READMEs of both repositories and the guide | Each names the MG-880 | Review |
| REQ-27 | The built folder of `calcseum-models` | A licence for each font and library that the MG-880 ships | Automated test |
| REQ-07 | The web MG-880 beside the desktop app, on a computer and a phone | The drawing is true to the desktop app; a game runs to its end | By a person |

Verify: In the showcase, `12+3-45.6×89÷7=` shows `-389.0571`; a game runs to `GAME OVER`, and after a reload GAME shows its score as the high score.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- desktop epic — _bmad-output/epic-casio-mg880/epic-casio-mg880.md, section Requirements
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md, sections Computer keyboard, Game, Calculator
- look — _bmad-output/epic-casio-mg880/mg880-look.md
- messages and storage — https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md
- shared cases — story 12, _bmad-output/epic-web-version/tickets/story-the-tests-share-the-cases-of-the-mg-880-calculator.md

## Notes

- Built in the repository `calcseum-models`, as an external model; only `models.json` and the documents change in Calcseum.
- Risk: medium, because the game depends on the time in the browser, and the MG-880 is the first web model that stores something.
- Person: plays a game to its end on a computer and on a phone, and compares the drawing with the desktop app.
- Decision: 2026-12-26, The melody position is drawn, but a click on it changes nothing. Story 5 makes it work.
- The guide of `calcseum-models` lets a model keep data in the storage of its own origin, with a name that begins with its folder, for example `mg-880.high-score`. Each access can throw; the model has to work without it.
- The "game stands still while the model is not in the window" of mg880-behaviour.md becomes "while the page is hidden". Another model removes the frame; on the return, the MG-880 starts again with `0.`, as the desktop app does.
- The MG-880 draws its labels as lines and needs no font.
- Order of the upload: first `calcseum-models`, then `models.json` of Calcseum. Push Calcseum first, because the CI of `calcseum-models` reads its cases.
