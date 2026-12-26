---
title: 'Users hear an MG-880 in the browser'
type: feature
ticket: '5'
created: '2026-12-26'
status: built
baseline_revision: '24a5904b46fd9d72d51c8358d6ce4ec2c12b9a72' # calcseum-models: 22d7e28087b42b7feef8f9f45cb2798d440daff4
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context:
  - '_bmad-output/epic-web-version/tickets/story-users-hear-an-mg-880-in-the-browser.md'
  - '_bmad-output/epic-casio-mg880/mg880-behaviour.md'
  - '_bmad-output/epic-casio-mg880/mg880-look.md'
  - '_bmad-output/epic-casio-mg880/epic-casio-mg880.md'
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-18, REQ-20, REQ-21, REQ-22, REQ-25, REQ-38, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7

**Problem:** The web MG-880 is silent, and its melody position does nothing.

**Approach:** Port the melody engine of the desktop app to `../calcseum-models/models/mg-880/`, and play the tones that the engine reports with the Web Audio API. The model supplies the menu entry `Sound`. Calcseum only gives the frame of an external model the permission to play sound.

## Boundaries & Constraints

**Always:**
- INV-1 no recording, tones are calculated; INV-2 each ported test keeps its source; INV-3 the engine only reports tones; INV-4 the change in `web/src` names no model; INV-5 same behaviour as the C# engine; INV-6 both sites stay static; INV-7 the sandbox of the frame stays as it is.
- The own choices for sound and melody mode in `mg880-behaviour.md` apply, except those that the Notes of the story replace.
- The choice for the sound applies to all models of `calcseum-models`. An iPhone that is set to silent stays silent.
- Ask before each push, in both repositories; push Calcseum first.

**Never:**
- Change the calculator, the game, the high score, the other models, `shared/calcseum.js`, the messages, the desktop app, or `tests/cases`.
- Add a library, a volume control, or another song.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-18 | Melody position | oval or middle third, by mouse and touch | slider in the middle, number kept | none |
| REQ-18 | Calculation kept | `2` `+`, switch between melody and CAL, `3` `=` | `5.` in both directions | none |
| REQ-18 | Switch ends a game | melody during a game | `0.`, high score unchanged | none |
| REQ-20 | Ported cases | melody and sound cases of the C# engine tests | same tones, displays, moments | none |
| REQ-20 | Quality of a tone | the tones of the C# generator tests | pitch, length, 7 volume steps, sweep, no jump | none |
| REQ-20 | Held note | `1` by mouse, touch, computer key | its note until the release | none |
| REQ-20 | First touch is a note key | touch goes down and up | the note is heard, at the latest at the release | none |
| REQ-20 | Keyboard only | MG-880 chosen in the menu, no click into the model | the tones are heard | none |
| REQ-20 | Hidden page | song, 10 s hidden, visible | silence, then the song from the same beat | none |
| REQ-20 | Late frame | song, no frame for 2 s | the song advanced by 0.1 s | none |
| REQ-21 | Sound off and on | during the song | silence at once, then the current beat | none |
| REQ-21 | Sound off stays | reload; another model and back | no check mark, nothing heard | none |
| REQ-21 | Choice unusable | missing, `abc`, or the read throws | sound on | silent catch |
| REQ-21 | Storage refused | the write throws, sound off | off until the page is closed | silent catch |
| REQ-21 | Other models | menu of the HP-35 and the Datamath | no entry `Sound` | none |
| REQ-22 | No sound | `AudioContext` missing, throws, or stays suspended | display as with sound, no message | silent catch, the next tone tries again |

</frozen-after-approval>

## Code Map

**To port (C#):**
- `src/Calcseum.CasioMg880/Mg880Melody.cs` -- notes, blip, song. `Tone.cs` -- `Fading(frequency, stepTime, elapsed)` and a last part without a length. `Mg880Simulator.cs` -- `Release`, `SongTone`, `PressInMelodyMode`, `PressDuringSong`, `MoveSwitch`, `SongDisplay`.
- `src/Calcseum.CasioMg880.Plugin/Mg880View.cs` -- the opening tone at the switch to melody, `IsSoundOn`, release of a key by its last holder. `ModeSwitch.cs` -- the middle slider is at x 157.
- `src/Calcseum.CasioMg880.Plugin/Sound/{ToneGenerator,SoundOutput}.cs` -- loudness 0.2, ramps of 1.5 ms, shortest tone 0.05 s, closing after 30 s of silence. Take the rules, not the code.
- `tests/Calcseum.CasioMg880.Tests/{Mg880MelodyTests,Mg880SoundTests}.cs`, `tests/Calcseum.CasioMg880.Plugin.Tests/{ToneGeneratorTests,SoundOutputTests,SoundWindowTests}.cs` -- the cases.

**To change in `../calcseum-models/models/mg-880/`:**
- `simulator.ts`, `calculator.ts` (`#clearCalculation` becomes public), `tone.ts` (`seconds` optional), `switch-position.ts`, `player.ts` (`describeTone`) -- the engine and its helper.
- `Mg880.svelte` -- `hold`, `release`, `releaseHeldKeys`, `followVisibility`, `moveSwitch`; `ModeSwitch.svelte`; `main.ts` -- menu as in `models/hp-35/main.ts`.
- `high-score.ts` -- pattern for the stored choice. `game-clock.ts` already caps late frames.
- `operation.e2e.ts` -- its test "but those of the melody mode do nothing" and the version `1.0.0` change.

**In Calcseum:** `web/src/ExternalModel.svelte:166` -- the frame. `web/tests/external-models.e2e.ts` -- its tests.

## Tasks & Acceptance

**Execution (`../calcseum-models`):**
- [x] `models/mg-880/{melody,tone,simulator,calculator,switch-position,player}.ts`, `melody.test.ts`, `simulator.test.ts` -- port the melody mode and its C# cases by hand, each with its source -- REQ-18, REQ-20, INV-2, INV-3, INV-5
- [x] `models/mg-880/sound-output.ts` with a unit test on a fake context -- `play(tone)`, `open()`, `unlock()` as in Design Notes -- REQ-20, REQ-22
- [x] `models/mg-880/sound-choice.ts` with a unit test -- the stored choice -- REQ-21
- [x] `models/mg-880/{Mg880,ModeSwitch}.svelte`, `main.ts` -- connect engine, output, switch, hidden page, and menu; version `1.1.0` -- REQ-18, REQ-20, REQ-21
- [x] `models/mg-880/sound.e2e.ts`, `operation.e2e.ts`, `look.e2e.ts`, `page.ts` -- the browser rows of the matrix; the slider in the middle -- REQ-18, REQ-20, REQ-21, REQ-22
- [x] `docs/guide.md`, `README.md`, `models/mg-880/README.md` -- sound, the common choice, the silent iPhone; remove "still missing" -- REQ-25, REQ-38

**Execution (Calcseum):**
- [x] `web/src/ExternalModel.svelte`, `web/tests/external-models.e2e.ts` -- `allow="autoplay"` with a comment, and a test of the attribute -- REQ-20, INV-4, INV-7
- [x] `README.md` -- melody mode, sound, `Sound`, the silent iPhone; remove "still missing" -- REQ-25

**Acceptance Criteria:**
- REQ-20, INV-5: Each test of `Mg880MelodyTests` and `Mg880SoundTests` shall have its counterpart in TypeScript.
- REQ-20: WHEN the attribute `allow` is removed, the browser test "keyboard only" shall fail in Chromium.
- REQ-25: A search for "melody" and "sound" in the documents of both repositories shall find no text that calls them missing.
- `npm test` in `web` and `npm test` in `../calcseum-models` shall both pass.

## Implementation Notes

- The engine and the sound output can be built at the same time: `tone.ts` is what connects them, so settle it first.
- While building, run only the affected tests, in Chromium, with `--timeout=30000`. Run each `npm test` once at the end; after a fix, repeat only the failed tests.
- The tests need Node 24 and PHP. If the installed ones do not fit, use portable copies outside of both repositories. Start from `D:\` with a capital letter, else Vitest fails.

## Plan Change Log

## Review Triage Log

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | REQ-21: with a refused storage, the choice is lost when the user changes the model | low | patch, with 2 | Real: `App.svelte` removes the frame, and the choice is a variable in it. Keeping it longer needs a change of the app or the messages, which the boundaries exclude. So "the page" can only be the page of the model. |
| 2 | REQ-25: the documents disagree about this case | low | patch, with 1 | Real: the README of Calcseum names the change of the model, the README of the MG-880 does not. |
| 3 | REQ-21: the browser test does not show that the song resumes at its current beat | medium | patch | Real: the pattern 500, 632, or 672 also fits a song that starts again or stood still. The code is right. |
| 4 | REQ-20, REQ-21: no test that a tone of the game or a held note stays away after "Sound on" or a hidden page | medium | patch | Real: `ToneOfTheGameStaysAwayAfterSoundOff` and `HeldNoteStaysAwayAfterSoundOff` have no counterpart. The code is right. |
| 5 | REQ-18: the middle third is not tested by touch | low | patch | Real: the touch test taps only the oval. The matrix names both. |
| 6 | REQ-20: the first touch with the real sound output is tested in Chromium only (own finding) | low | patch | Real: the skip covers the whole group, but the Design Notes allow it only where `AudioContext` is missing. |

## Design Notes

- **Playing:** each tone gets an `OscillatorNode` of the type `square`, whose harmonics the browser limits, a gain for the volume steps, and a second gain for its end. A new tone or silence lets the second gain fall to 0 within 1.5 ms and then stops the oscillator. So nothing has to know the current volume, and nothing clicks. Changes of the volume are ramps of 1.5 ms. No `AudioWorklet`: the oscillator needs no code for each sample.
- **Unlocking:** the context is created at the first tone or at the switch to melody. A touch allows sound only when the finger goes up, and a refused `resume()` is not repeated by itself. So `unlock()` calls it again at each `pointerup` and key while the state is not `running`, after the release was handled.
- **Waiting tones:** while the context is suspended, its time stands still, so a tone waits. A new tone replaces it, and silence shortens it to 0.05 s. A tone that ended more than 1 s ago is dropped, so that no old tone comes late.
- **Closing:** after 30 s of silence the context is suspended; the next tone resumes it.
- **Hidden page:** the clock already stops. In addition, end the tone; on the return, play `simulator.songTone`, which is the rest of the current note.
- **Stored choice:** `localStorage['calcseum-models.sound']` is `on` or `off`; anything else means on. The guide names it as the exception to "begin with the name of your folder". The code stays in the folder of the MG-880 until a second model needs it.
- **Tried on 2026-12-26:** without `allow="autoplay"`, a frame of another origin stays suspended in Chromium, Chrome, and Edge after a key in the outer page; with it, it runs. In a test, `frame.evaluate` counts as an action of the user and hides this. Read the state through CDP, or let the model note it before.
- **Tests:** the WebKit of Playwright on Windows has no `AudioContext`. Skip only the tests that need a real one there, with this reason; it is also a real case for REQ-22. Check the quality of the tones with `OfflineAudioContext`, and what the model plays with a recording fake of the context.
- **Firefox and Safari** ignore `allow="autoplay"`. If one of them stays silent until the first click into the model, the README says so.

## Verification

**Commands:**
- `npm test` in `web` -- expected: all pass
- `npm test` in `../calcseum-models` with `PHP` set -- expected: all pass, with the new tests

**Manual checks:**
- By the user, after the upload: a game, the scale, and the song on a computer and on a phone; `Sound` off, reload, still off.
