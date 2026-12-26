---
title: 'Users calculate and play on an MG-880 in the browser'
type: feature
ticket: '4'
created: '2026-12-26'
status: built
baseline_revision: 'd69431401bfbe0a4a06d098b2dacd772722336ea' # calcseum-models: 5776de8d007d0f76ff7fae2e1d4f2893cc4bbfd9
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context:
  - '_bmad-output/epic-web-version/tickets/story-users-calculate-and-play-on-an-mg-880-in-the-browser.md'
  - '_bmad-output/epic-web-version/epic-web-version.md'
  - '_bmad-output/epic-casio-mg880/mg880-behaviour.md'
  - '_bmad-output/epic-casio-mg880/mg880-look.md'
  - '_bmad-output/epic-casio-mg880/epic-casio-mg880.md'
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-18, REQ-19, REQ-25, REQ-27, REQ-30, REQ-31, REQ-40, REQ-44, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7

**Problem:** Calcseum has the Datamath and the HP-35 in the browser, but no MG-880. `calcseum-models` ships no model other than the HP-35.

**Approach:** Port the C# MG-880 engine and plugin to TypeScript and Svelte in `../calcseum-models/models/mg-880/`, with calculator and game only. The web app shows it as an external model after one entry in `web/public/models.json`. The high score lives in `localStorage`. The switch has three ovals; only OFF and CAL work.

## Boundaries & Constraints

**Always:**
- INV-1 no foreign material; INV-2 each ported game test cites a source from `mg880-behaviour.md`; INV-3 engine is plain TypeScript with `bigint` for safe products; INV-4 `web/src` does not name the MG-880; INV-5 the C# engine and the TypeScript engine pass the same `mg-880.json`; INV-6 both sites stay static; INV-7 the MG-880 runs in the sandboxed frame of `calcseum-models.emaginasion.com`.
- `tests/cases/mg-880.json` in Calcseum is the original; `calcseum-models` holds a copy, compared in a unit test.
- Labels are drawn as vector paths (the 61 letters of `LineLabel.cs`); no font file.
- Author `Dimos Maginas`, version `1.0.0`, engine line `Simulator`.
- Ask before each push, in both repositories; push Calcseum first.

**Never:**
- Change the desktop app, its plugins, their tests, or `tests/cases` except the already shared `mg-880.json`.
- Sound, tones heard, the song, the melody mode, and the `Sound` menu entry (story 5). The melody oval is drawn, but a click on it changes nothing. The engine has only `Off` and `Calculator`.
- Change `shared/calcseum.js`, the message protocol, or `web/src` of Calcseum; add a new library in either site.
- Font files or glyph extraction.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-18 | Start | first shown | position CAL, display `0.` | none |
| REQ-11 | Shared cases | all cases of `mg-880.json` | each listed display | message names group, source, steps |
| REQ-18 | Video B replay | injected digits; AIM/FIRE at the five hits | round 1 scores 220, then `GAME OVER` | none |
| REQ-18 | Video A round 2 | injected digits of the replay | 790 at the end of the round | none |
| REQ-18 | Hidden page | round running, hidden 10 s | no step came; field unchanged on return | none |
| REQ-18 | Late frame | no frame for 2 s | the game advanced by 0.1 s only | none |
| REQ-19 | High score kept | game ends with 220; reload; GAME | display `000220` | none |
| REQ-19 | Unreadable high score | stored `abc`, or read throws | `000000`; no message | silent catch |
| REQ-19 | Higher score stays | stored 000500; new 000220 | stored stays 000500 | none |
| REQ-19 | Storage refused | write throws; game ends with 220; GAME | `000220` until reload | silent catch |
| REQ-18 | Melody click | melody oval or middle slot third | switch and display unchanged | none |
| REQ-18 | OFF then CAL | OFF during a game above the stored high | `0.`; stored high unchanged | none |
| REQ-18 | Keys in OFF | digits and operators pressed in OFF | LCD stays empty | none |
| REQ-09, REQ-10 | `4-6=` | mouse, touch, computer keyboard | `-2.` each time | none |
| REQ-10 | Held key | `5` held until it repeats | one `5` | `event.repeat` ignored |
| REQ-08, REQ-31 | Windows | 360×640 and 1920×1080 | whole MG-880, at most 558 high | none |
| REQ-30 | Label | MG-880 shown | `Casio MG-880, 1980`, with author, version, and address | none |
| REQ-40 | Repository | `calcseum-models/models/mg-880/` | engine, drawing, tests, cases in one folder | none |
| REQ-44 | Cases differ | one display changed in the copy | unit test fails and names the case | missing Calcseum folder: fails with a hint |
| REQ-27 | Licences | built `calcseum-models` | earlier licences stay; no new library | build fails if a licence is missing |

</frozen-after-approval>

## Code Map

**To port (C# → TypeScript):**
- `src/Calcseum.CasioMg880/{Mg880Number,NumberEntry,Mg880Key,Mg880SwitchPosition,Mg880Calculator,Mg880Game,Mg880Melody,Mg880Simulator,Tone}.cs` -- the engine. `BigInteger` becomes `bigint`. Game constants: `StepTime = 1180 − 104·(round−1)` ms, shot-dark 100 ms, UFO-dark 500 ms, score cap 999999, UFO after sum % 10 == 0 (not after invader 16, not on 0, not on no-change). Only `Off` and `Calculator` in the enum; drop `Melody` with the melody engine.
- `src/Calcseum.CasioMg880.Plugin/{CaseDrawing,KeyPlace,CalculatorKey,KeyLabel,LineLabel,ModeSwitch,LiquidCrystalDisplay,ComputerKeyboard,Mg880View,HighScoreFile,Paint}.cs` -- the plugin. Drawing is 680 × 1140, start height 558. Key columns x 98/219/340/461/582; row y 609.5/720.5/831.5/942.5/1053. LCD first centre x 194, pitch 47.2, 8° right slant. Switch ovals centres x 67/156.5/246, y 496; slot x 109–205, y 577–641, slider x 132/157/182. `LineLabel.cs` has 61 letter geometries at height 10 with scale-X/Y and stroke/gap rules.
- `tests/Calcseum.CasioMg880.Tests/{Mg880CalculatorTests,Mg880GameTests}.cs`, `Player.cs`, `Keys.cs`, `SharedCase.cs` -- shared cases + the C# game replays (video A round 2, video B, lost life, stage 2 full field, dark periods, score cap) are ported by hand.

**Patterns to follow (unchanged):**
- `../calcseum-models/models/hp-35/` -- external-model template: `index.html` + `main.ts` calling `connect` from `shared/calcseum.js`, Svelte component, Playwright `look.e2e.ts`/`operation.e2e.ts`/`page.ts`, `cases/*.json` copies.
- `../calcseum-models/{shared/calcseum.js,vite.config.ts}` -- the Vite config discovers every `models/*/index.html`; `shared/calcseum.js` stays untouched.
- `../calcseum-models/tests/{shared-cases.test.ts,servers.ts}`, `playwright.config.ts` -- the shared-cases test globs `models/*/cases/*.json`; the test servers boot the real Calcseum app and rewrite `models.json` to the test port.
- `web/public/models.json`, `web/src/{external-models.ts,ExternalModel.svelte}` -- the host side; one new entry is the whole Calcseum change in the site.

**Must not change:** the desktop MG-880 and its tests (except the already shared `mg-880.json`), `shared/calcseum.js`, the HP-35 in `calcseum-models`, `web/src/*` in Calcseum.

## Tasks & Acceptance

**Execution (`../calcseum-models`):**
- [x] `models/mg-880/{number,number-entry,calculator,game,simulator,high-score,tone,key,switch-position}.ts` with `*.test.ts` -- port the C# engine one to one; game takes an injected `nextDigit` and an injected time source; the C# calculator tests become the shared-cases runner, the C# game and simulator tests are ported by hand; `high-score.ts` wraps `localStorage['mg-880.high-score']` under try/catch and falls back to in-memory on refused writes -- REQ-11, REQ-18, REQ-19, INV-3, INV-5
- [x] `models/mg-880/cases/mg-880.json` -- copy of `../Calcseum/tests/cases/mg-880.json`; `tests/shared-cases.test.ts` picks it up without a change -- REQ-11, REQ-44
- [x] `models/mg-880/{drawing,line-label,key-places,labels,segments,computer-keyboard}.ts`, `{CaseDrawing,CalculatorKey,ModeSwitch,LiquidCrystalDisplay,Mg880}.svelte` -- SVG drawing of 680×1140 units true to `mg880-look.md`; three switch ovals drawn, only OFF and CAL change the engine; LCD renders digits, `n`, bars, `-`, blank, `GAME OVER`, `M`, `K`; `Mg880.svelte` runs a `requestAnimationFrame` loop, caps late frames at 0.1 s, stops on `visibilitychange` to hidden -- REQ-07, REQ-08, REQ-09, REQ-10, REQ-18, REQ-31
- [x] `models/mg-880/index.html`, `main.ts` -- mount the component; `connect({ author: 'Dimos Maginas', version: '1.0.0', engineLine: 'Simulator' }, { pressKey, releaseKey, releaseAll })`; no menu; reads `?digits=` from `location.search` for browser tests -- REQ-30, REQ-34, REQ-36
- [x] `models/mg-880/{page,look.e2e,operation.e2e}.ts` -- Playwright tests of every browser-test row of the matrix; MG-880 beside the real showcase, label at both window sizes, switch, video B replay to `GAME OVER`, reload for the stored high score, `4-6=` by mouse/touch/keyboard, held key does not repeat -- REQ-07..REQ-10, REQ-18, REQ-19, REQ-30, REQ-31
- [x] `models/mg-880/README.md` -- sources and the vector-label approach (no font file); story limits -- REQ-25

**Execution (Calcseum):**
- [x] `web/public/models.json` -- `{ "name": "Casio MG-880", "year": "1980", "url": "https://calcseum-models.emaginasion.com/mg-880/", "width": 680, "height": 1140, "startHeight": 558 }` -- REQ-32, REQ-40
- [x] `BUILD.md` -- add `mg-880.json` to the case-files table -- REQ-25
- [x] `README.md`, `CLAUDE.md` -- name the MG-880 as a web model in `calcseum-models`; update the scope paragraph that today lists only the HP-35 there -- REQ-25

**Acceptance Criteria:**
- REQ-07: The web MG-880 shall draw every part at the place, size, and colour of `mg880-look.md`, tested by pixels in Chromium as `LookTests` does on the desktop.
- REQ-11, INV-5: The TypeScript engine shall pass every case of `mg-880.json`; the existing shared-cases test shall fail on any difference between the two copies.
- REQ-18: The TypeScript game shall reproduce the C# replays of video A (round 2) and video B with the same hit positions, scores, and lost-life moments.
- REQ-19: WHEN a round ends with a new high score, the web MG-880 shall write `localStorage['mg-880.high-score']`; WHEN the page loads and GAME is pressed, it shall read that value; IF the read throws or the value is not a non-negative integer with at most six digits, THEN it shall use `000000` and show no message.
- REQ-31: The drawing shall not exceed 558 CSS pixels in height at any window size.
- REQ-40: A search for `mg-880` in Calcseum shall find only the `models.json` entry and documents.
- `npm test` in `web` and `npm test` in `../calcseum-models` shall both pass.

## Implementation Notes

- Built by a subagent from this plan; tests run once at the end; one independent review; ask before each push in both repositories.

## Plan Change Log

- 2026-12-26: Removed the run of all C# tests at the request of the user. The story changes no C# code, and no C# test reads the files that it changes in Calcseum.
- 2026-12-26: Corrected the replays of video A to round 2 only. The C# tests have no replay of rounds 1 and 3, and `mg880-behaviour.md` gives no points by place that match their scores.

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `docs/guide.md` in `calcseum-models` does not name the MG-880 | low | patch | The Verification table of the story asks for it; a search in `docs` found nothing. Added to the paragraph about the storage. |
| `web/tests/models.e2e.ts`: the title "a site without the HP-35 starts with the Datamath" is wrong | low | patch | The test uses an empty list, and with the shipped list minus the HP-35 the MG-880 comes first by name. Renamed to "a site without external models". |
| This plan speaks of 61 letters in `LineLabel.cs` | false | reject | Only this plan is wrong: the C# file and `line-label.ts` both have 32 letters. No defect in the code. |

## Design Notes

- **Game time:** one `requestAnimationFrame` loop per instance calls `simulator.advance(min(dt, 100) ms)`. `document.visibilitychange` to hidden stops the loop; the return resumes without catching up (elapsed time dropped). Matches `mg880-behaviour.md` "stands still while the page is hidden" and the 0.1 s cap.
- **Random:** `simulator` takes `nextDigit: () => number` in its constructor. Production uses `() => Math.floor(Math.random() * 10)`; tests pass a queue returning `0` when empty, as C# `Player` does.
- **Browser-test digit source:** `main.ts` reads an optional `?digits=` string of decimal digits and passes them to the simulator as the queue. Playwright appends this to the model URL to replay video B deterministically.
- **High score:** `high-score.ts` wraps `localStorage` for `mg-880.high-score` under try/catch. Valid is six decimal digits; anything else returns `0`. On a write refusal the module keeps the value in memory, so the current session still shows the new high, but reload reverts.
- **Switch and engine state:** `SwitchPosition = Off | Calculator`. `ModeSwitch.svelte` reacts only on clicks in the OFF oval + its slot third and the CAL oval + its slot third. Melody oval and middle slot third have no listener.
- **Game tones (test fidelity only):** `Mg880Game` emits `Tone` events to an `onTone` callback. In production it is a no-op; in tests it records tones so the ported `Mg880GameTests` keeps its dark-period and tone-moment assertions. Story 5 will route this callback to Web Audio.
- **Vector labels:** `LineLabel.cs` is ported as `line-label.ts`: map `{ letter → { path, width } }` plus `renderText(text, bounds, stroke, gap)` that returns one `<path>` per letter with scale-X/Y as in C#.
- **LCD:** `segments.ts` holds the 7-segment paths (slanted 8°) and the character map (0–9, `E`, `n`, bar, `-`, blank). `GAME OVER`, `M`, `K` are separate paths. `LiquidCrystalDisplay.svelte` uses `{#each}` over the eight positions plus the signs.
- **Pointer and keyboard:** copy the HP-35 pattern (`identifyPointer`, `identifyKey`, `releaseHeldKeys` on blur), `touch-action: manipulation`, no `event.repeat`.
- **No sound in this story:** `tone.ts` and the callback exist only for test fidelity; nothing wires to Web Audio and no library is added.
- **Push order:** push Calcseum first (so `models.json` with the new entry exists for `calcseum-models` CI), then `calcseum-models`. Upload `calcseum-models` first, then the Calcseum site.

## Verification

**Commands:**
- `npm test` in `web` -- expected: all pass (behaviour unchanged for the host)
- `npm test` in `../calcseum-models` with `PHP` set -- expected: all pass, with `mg-880` tests added

**Manual checks:**
- Change one display in `models/mg-880/cases/mg-880.json`: the unit test fails and names the case. Take it back.
- Side by side with the desktop app at 360×640 and 1920×1080.
- By the user, after the upload: a game to its end, a reload, GAME shows the stored high score; checked on a computer and a phone.
