---
title: 'Users hear the HP 48GX in the browser'
type: feature
ticket: '16'
created: '2026-12-28'
status: built
baseline_revision: '62f826bea8c2aeb7f0ee1815a4d66d23ae331fb7'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/tickets/story-users-hear-the-hp-48gx-in-the-browser.md', '_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-21, REQ-22, INV-1, INV-2, INV-3, INV-4

**Problem:** The web HP 48GX runs the original program silently: BEEP, the error beep, and the alarms are not heard.

**Approach:** The TypeScript engine reports the changes of the beeper with their time, as the C# engine does. The page turns them into tones and plays them through the sound output of the MG-880, which moves into `shared/sound` for both models. The menu gets the entry `Sound`.

## Boundaries & Constraints

**Always:**
- INV-1: tones are calculated, no recording. INV-2: each test case names its source. INV-3: the engine opens no sound output. INV-4: the web app gets no code for the model.
- A tone that goes on over several frames is one tone, without a click or a gap between the frames.
- The changes of the beeper are not part of the kept state; its form stays.
- The choice for the sound stays under `calcseum-models.sound` and counts for both models.

**Never:**
- No change of what the MG-880 plays, the messages, `shared/calcseum.js`, the web app, the desktop app, the C# engine, or the shared cases.
- Not here: a volume control, sound while the page is hidden, cards and object files (story 10).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-21 | BEEP | `440 1 BEEP` | One tone of 440 Hz for 1 s, each ± 2 % | – |
| REQ-21 | Error | `1 ENTER +`, flag −56 clear, then set | The error beep, then none | – |
| REQ-21 | Two tones | A pause between them | Silence in the pause, no low buzz | – |
| REQ-21 | First tone | The first key of a visit, also a short touch | Played completely | – |
| REQ-21 | Blocked | No action of the user yet | A tone that ended more than 1 s ago is dropped | – |
| REQ-21 | Hidden, ROM removed or replaced | A tone sounds | It ends; no rest is heard later | – |
| REQ-21 | Kept state | Stored during a tone, reload | No tone from before | – |
| REQ-22 | Sound off | Entry chosen during a tone | Silence at once; keys and display go on; on again: the next tone is heard | – |
| REQ-22 | Entry | With, without, and with an invalid ROM file | `Sound` with its check mark, beside the ROM entries | – |
| REQ-22 | No output | No Web Audio API, a refused output | Runs silently, no message | – |

</frozen-after-approval>

## Code Map

Paths beginning with `models/`, `shared/`, or `docs/` are in the repository `calcseum-models`, beside this one.

- `src/Calcseum.Hp48gx/Beeper.cs`, `Hp48gxEmulator.Time` and `TakeBeeperChanges`; `src/Calcseum.Hp48gx.Plugin/BeeperTones.cs` -- reference, do not change
- `tests/Calcseum.Hp48gx.Tests/BeeperTests.cs`, `tests/Calcseum.Hp48gx.Plugin.Tests/BeeperTonesTests.cs` -- the cases to port
- `models/hp-48gx/machine.ts` -- `setOutput()` is empty; `load` has to take the level without a change. `emulator.ts` -- the time of the machine moves back by whole seconds (`#movedSeconds`), so the changes count since the start
- `models/hp-48gx/Hp48gx.svelte` -- `start`, `stop`, `followVisibility`, `advance`, `changeHeld`; `main.ts` -- `getContent`, both menus
- `models/mg-880/sound-output.ts` (`Voice`, `SoundOutput`), `sound-choice.ts`, `tone.ts`, `fake-audio.ts`, and their tests -- move to `shared/sound`; `createFadingTone` stays in the MG-880
- `models/mg-880/main.ts`, `Mg880.svelte` -- pattern for the entry, `turnSound`, and `unlockSound`; `sound.e2e.ts`, `test-sound` stay there and only change their imports

## Tasks & Acceptance

**Execution:**
- [x] `shared/sound/` -- move the parts above with `git mv`, and change the imports of the MG-880; its tests keep their expectations
- [x] `shared/sound/sound-output.ts` -- a way to end an open tone after its whole length, see Design Notes; tests
- [x] `models/hp-48gx/beeper.ts`, `machine.ts`, `emulator.ts` -- port `Beeper.cs`: the changes with their time in seconds, at most 65,536; port `BeeperTests.cs`, also those with the ROM
- [x] `models/hp-48gx/beeper-tones.ts` -- port the rules of `BeeperTones.cs` with its tests, for an output that keeps an open tone
- [x] `models/hp-48gx/Hp48gx.svelte`, `main.ts` -- play in each frame, open the output at a key, unlock at its release, end the tone at the moments of the matrix; the entry `Sound`; version 1.2.0
- [x] `models/hp-48gx/own-rom.ts`, `sound.e2e.ts` -- an own program that makes a tone after a key; the browser cases of the matrix with `fake-audio.ts`; the choice counts for the MG-880 too; adapt the menus in the present tests
- [x] `models/hp-48gx/README.md`, `models/mg-880/README.md`, `README.md`, `docs/guide.md` -- the sound, the new places of the files, and the rule for a tone that comes after the key
- [x] Calcseum `README.md` (sections HP 48GX and web version), `hp48gx-hardware.md` 12 -- the same, and the own choices of the web model

**Acceptance Criteria:**
- REQ-21: WHEN the program runs `440 1 BEEP` in the browser, the page shall start exactly one tone.
- REQ-21: WHEN a key starts a tone, the page shall play it at most 100 ms after the emulator has run its instructions.
- REQ-22: WHILE the sound is off, the page shall open no sound output.

## Implementation Notes

- Baseline of calcseum-models: 034c2a9a38aba2a1ddcf0d34ee71de1576de81c2
- The browser tests need PHP, which is not in the `PATH`: set `PHP=C:/Users/dimos/.config/herd/bin/php85/php.exe` for the command.
- While building, run only the affected tests; the full Verification runs once at the end, beside the review, and not by the implementer. Nobody commits before that.

## Plan Change Log

- 2026-12-28, after the review (row 1): the output ended a tone at start + length "or at once if that has passed". The frame that sees the end usually comes after that moment, so a tone became up to about a frame longer. Amended: the tones of the beeper start with a delay that covers a frame, see Design Notes. Fixed in place without a new build, because it adds one value and changes no rule. KEEP: one oscillator for a tone, its length from the machine time, and the MG-880 without a delay.

## Review Triage Log

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | The played length depends on the frames | medium | patch | Start is T1 + lead, the earliest end T2 + lead, so the length is max(L, T2 - T1). T2 - T1 can be L + a frame + a half period: about 18 ms at 60 Hz, 35 ms at 30 Hz, beside a limit of 20 ms (REQ-21) |
| 2 | Hardware document 12.8 and a comment say that the length does not depend on the frames | low | patch | Same root cause as 1; true once the delay is there, with its limit named |
| 3 | `skip()` misses a tone of which only the first change is known | low | patch | `#open` and `#halfPeriod` are undefined after one change, so the rest is heard as a new tone. The state is the one that `isInTone` handles, so the fix is direct |

## Design Notes

- **One tone over many frames.** `BeeperTones.cs` gives a new tone in each step, and its generator keeps the wave going. `SoundOutput` starts a new oscillator with a ramp for each tone, so the same rule here would click 60 times a second. So an open part with the same pitch (within 1 %) is not played again, and at its end the page tells the output the whole length of the tone. The output ends it at start + length, or at once if that has passed. So that the end is known in time, a tone of the beeper starts 40 ms later than it could: more than a frame at 30 Hz and the two half periods after which the end is noticed. With a frame and the lead of the output, it still starts within 100 ms.
- **The first tone on a phone.** A phone allows sound only when a finger goes up. The program makes its tone later, in a frame, when no action of the user runs. So a key that goes down opens the output (`open`), and the release unlocks it (`unlock`), before the tone comes. With the sound off, nothing opens. The output still closes after 30 s of silence.
- **Shared part.** As on the desktop (`src/Calcseum.Sound`): two models need the same output, so no copy.

## Verification

**Commands:**
- calcseum-models: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-48gx models/mg-880 tests --project=chromium` -- expected: pass
- Calcseum `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass; only documents change

**Manual checks (if no CLI):**
- After the push, the run on GitHub is green in all three browsers.
- A person hears `440 1 BEEP` as the first tone after loading, an error beep, and an alarm, on a computer and on a phone.
