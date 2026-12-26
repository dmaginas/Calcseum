---
id: 5
type: story
title: "Users hear an MG-880 in the browser"
parent: epic-web-version
covers: [REQ-18, REQ-20, REQ-21, REQ-22, REQ-25, REQ-38]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7]
context: [_bmad-output/epic-casio-mg880/mg880-behaviour.md, _bmad-output/epic-casio-mg880/mg880-look.md, _bmad-output/epic-casio-mg880/epic-casio-mg880.md]
after: [3, 4]
refined: true
hitl: true
risk: medium
---

# Users hear an MG-880 in the browser

## Description

The web MG-880 gets everything that it still lacks: the melody position of the switch, the notes, the built-in song, and the tones of the game. A menu entry turns the sound off and on. A person listens on a computer and on a phone.

## Requirements

- **REQ-18 — Switch:** WHEN the user clicks the melody oval, or its third of the slot, the MG-880 shall change to the melody mode.
- **REQ-18 — Number kept:** WHEN the user moves the switch between melody and CAL, the MG-880 shall keep the calculation and the memory.
- **REQ-20 — Game sound:** WHEN an event of the table in mg880-behaviour.md, section Sound, happens, the web MG-880 shall play its tone.
- **REQ-20 — Notes:** WHILE a note key is held in the melody mode, the web MG-880 shall play its note.
- **REQ-20 — Other keys:** WHEN the user presses a key that is neither a note key nor MELODY in the melody mode, the web MG-880 shall play the blip.
- **REQ-20 — Song:** WHEN the user presses MELODY in the melody mode, the web MG-880 shall play the built-in song.
- **REQ-20 — Own choices:** The web MG-880 shall follow the own choices for sound and melody mode in mg880-behaviour.md, except those that the Notes replace.
- **REQ-20 — Computer keyboard:** WHILE a computer key of a note is held in the melody mode, the web MG-880 shall play this note.
- **REQ-20 — No click into the model needed:** WHEN the user presses a computer key after a click only in the page of Calcseum, the web MG-880 shall be heard.
- **REQ-20 — Hidden page, tone:** WHEN the page is hidden, the web MG-880 shall end each tone at once.
- **REQ-20 — Hidden page, song:** WHEN a hidden page is visible again, the web MG-880 shall continue the song from the place where it stopped.
- **REQ-20 — Late frame:** IF the browser delivers no frame for more than 0.1 s, THEN the web MG-880 shall advance the song by 0.1 s only.
- **REQ-21 — Menu entry:** WHILE the MG-880 is shown, the menu shall offer the entry `Sound` with a check mark that shows its state.
- **REQ-21 — Sound off:** WHEN the user turns the sound off, the web MG-880 shall end the current tone at once.
- **REQ-21 — Sound on:** WHEN the user turns the sound on during the song, the web MG-880 shall play the song from its current beat.
- **REQ-21 — Choice kept:** WHEN the user opens the page again, the web MG-880 shall use the last choice for the sound.
- **REQ-21 — For all own models:** The choice for the sound shall apply to each model with sound from `calcseum-models`.
- **REQ-21 — Choice missing:** IF the stored choice is missing, unreadable, or invalid, THEN the web MG-880 shall turn the sound on.
- **REQ-21 — Storage refused:** IF the browser refuses to store the choice, THEN the web MG-880 shall keep it until the page is closed.
- **REQ-22 — No sound:** IF the browser cannot play sound, THEN the web MG-880 shall work without sound and without a message.
- **REQ-38 — Guide:** The guide of `calcseum-models` shall describe how a model plays sound and where it finds the common choice.
- **REQ-25 — Documents:** The documents of both repositories shall describe the melody mode and the sound of the web MG-880.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the calculator, the game, and the high score of the web MG-880, the other models, the messages between app and model, the desktop app, and `tests/cases`.
- In the web app of Calcseum, only the permission to play sound changes, which it gives to the frame of an external model.
- Not in this story: a volume control, other songs, a recording, and sound while an iPhone is set to silent.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-18 | Melody oval and middle third of the slot, by mouse and touch | The slider is in the middle; the display keeps its number | Browser test |
| REQ-18 | `2` `+` in one of the positions melody and CAL, then the other, `3` `=` | `5.` | Automated test |
| REQ-18 | The switch to melody during a game | `0.`; the high score is unchanged | Automated test |
| REQ-20 | The melody and sound cases of the C# engine tests | The same tones, displays, and moments, with the same sources | Automated test |
| REQ-20 | The cases of the C# tests for the generated tones | Pitch, length, volume steps, and the falling tone, without a jump at the end | Automated test on the calculated sound |
| REQ-20 | `1` held by mouse, by touch, and by the computer keyboard | Its note until the release | Browser test on the output that the model starts |
| REQ-20 | The first touch of a visit is a note key | The note is heard, at the latest when the finger goes up | Browser test; by the user on a phone |
| REQ-20 | The MG-880 chosen in the menu, then only the computer keyboard | The tones are heard | Browser test in Chromium; by the user |
| REQ-20 | The song, then the page hidden for 10 s, then visible | Silence while hidden, then the song from the same beat | Browser test |
| REQ-20 | The song, then no frame for 2 s | The song has advanced by 0.1 s | Automated test |
| REQ-21 | `Sound` off during the song, then on | Silence at once; then the song from its current beat | Browser test |
| REQ-21 | `Sound` off, then a reload; another model and back | The entry has no check mark, and nothing is heard | Browser test |
| REQ-21 | The stored choice is missing, is `abc`, or its reading fails | Sound on, no message | Automated test |
| REQ-21 | The storing fails; sound off | Off until the page is closed, no message | Automated test |
| REQ-21 | The menu of the HP-35 and of the Datamath | No entry `Sound` | Browser test |
| REQ-22 | The browser has no sound output, or refuses it | The display behaves as with sound; no message and no error | Browser test |
| INV-3 | The engine | No sound output, clock, or page; it only reports tones | Review |
| INV-4 | The change in Calcseum | Names no model | Review |
| REQ-25, REQ-38 | The documents of both repositories and the guide | They describe melody mode and sound, also the silent iPhone | Review |
| REQ-20 | A person plays a game, the scale, and the song on a computer and on a phone | It sounds like the desktop app, without clicks and without a delay that disturbs | By the user |

Verify: In the melody mode the keys `1` to `8` play a scale and the display shows `12345678.`; MELODY plays the song; `Sound` in the menu silences it, also after a reload.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md, sections Sound, Melody mode, and Own choices for sound and melody mode
- look — _bmad-output/epic-casio-mg880/mg880-look.md, section Switch
- desktop story, as a pattern — _bmad-output/epic-casio-mg880/tickets/story-users-hear-the-sounds-and-the-melody-of-an-mg-880.md
- messages, menu, and storage — https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md
- permission to play sound — https://developer.chrome.com/blog/autoplay

## Notes

- Built in the repository `calcseum-models`. In Calcseum, only the permission for the frame and the documents change. That is too small for a story of its own.
- Order: push Calcseum first, because the tests of `calcseum-models` use its web app. The user uploads both sites.
- Person: listens on a computer and on a phone, because no test can judge the sound.
- Risk: medium. It is the first sound of the web version, and browsers differ in when they allow it.
- A browser allows sound only after an action of the user. A touch counts when the finger goes up, not when it goes down. The own choice for a tone that ends while the output still opens (0.05 s) covers this.
- The common choice needs a storage name that does not begin with the folder of one model. The guide names it as the exception to its rule.
- Story 8 of epic-hp-48gx uses the same choice and the same way to play sound.
- Decision: 2026-12-26, The choice for the sound applies to all models of `calcseum-models`, as on the desktop. The user decided it.
- Decision: 2026-12-26, While the page is hidden, the song pauses, and then it goes on from the same place. For the web, this replaces the own choice in mg880-behaviour.md that minimizing ends no tone. The user decided it.
- Decision: 2026-12-26, An iPhone that is set to silent stays silent, as Safari does it by default. The documents explain it. The user decided it.
- For the web, the storage of the browser replaces the file in which the desktop app keeps "sound off".
