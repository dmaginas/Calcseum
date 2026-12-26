---
id: 9
type: story
title: "Users calculate on an HP-35 from the repository for models"
parent: epic-web-version
covers: [REQ-06, REQ-11, REQ-13, REQ-25, REQ-27, REQ-40, REQ-43, REQ-44]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7]
context: [_bmad-output/epic-hp35-simulator/hp35-behaviour.md, _bmad-output/epic-hp35-simulator/hp35-look.md]
after: [8, 10]
refined: true
hitl: true
risk: medium
---

# Users calculate on an HP-35 from the repository for models

## Description

The web HP-35 moves with engine, drawing, and tests from Calcseum to `calcseum-models` and runs as an external model. For the user nothing changes. A person uploads both sites and compares the result.

## Requirements

- **REQ-40 — Own folder:** The repository `calcseum-models` shall hold the HP-35 with its engine, drawing, and tests in one folder.
- **REQ-40 — Removed here:** The folder `web` of Calcseum shall contain no code of the HP-35 except its name as the start model.
- **REQ-43 — Same look:** The moved HP-35 shall have the same drawing, size, and label as before.
- **REQ-43 — Same operation:** The moved HP-35 shall react to mouse, touch, and computer keyboard as before.
- **REQ-13 — HP-35:** The moved HP-35 shall behave as REQ-01 to REQ-14 and REQ-17 of epic-hp35-simulator demand.
- **REQ-06 — First visit:** IF the browser holds no last model, THEN the web app shall start with the HP-35, without a notice.
- **REQ-06 — Last model kept:** WHEN a user whose last model was the built-in HP-35 returns, the web app shall show the moved HP-35.
- **REQ-11 — Shared test cases:** The tests in `calcseum-models` shall read the cases of the HP-35 from data files with the content of `tests/cases`.
- **REQ-44 — Same cases in both repositories:** IF a case file of the HP-35 differs between the repositories, THEN an automated check shall fail.
- **REQ-27 — Licences:** The built site of `calcseum-models` shall contain the licence of each font and library that it ships.
- **REQ-25 — Documents:** The documents of both repositories shall say where the web HP-35 is and in which order the sites are uploaded.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the desktop app, its HP-35 plugin with the emulator, their tests, and the case files in `tests/cases`.
- Not in this story: the ROM file (story 3), and any new behaviour of the HP-35.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-40 | A search in `web` of Calcseum | Only the name of the start model | Review |
| REQ-43 | The browser tests of story 2 for look and operation | They pass against the moved model in the showcase | Automated test |
| REQ-13, REQ-11 | The case files of the HP-35 | The moved engine shows each listed display | Automated test |
| REQ-06 | First visit; a stored last model `HP-35` | The HP-35 without a notice | Automated test |
| REQ-06 | First visit while the server of the models is stopped | The message; the Datamath can be chosen | Automated test |
| REQ-44 | One expected display changed in one repository | The check fails | Once by hand |
| REQ-27 | The built folder of `calcseum-models` | The licences of Arimo, Tinos, and each library | Automated test |
| REQ-43 | The old and the new version side by side, on a computer and a phone | No visible difference; no key is lost | By a person |
| — | `dotnet test Calcseum.slnx` | All tests of the desktop app pass | Automated test |

Verify: At the first visit of the real site, the HP-35 appears without a notice, and the examples of hp35-behaviour.md show the listed displays.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md
- look — _bmad-output/epic-hp35-simulator/hp35-look.md
- repository for models — https://github.com/dmaginas/calcseum-models

## Notes

- Risk: medium, because the HP-35 is the first thing that a visitor sees, and it then depends on a second server.
- Order of the upload: first `calcseum-models`, then `models.json` and the new site. Otherwise the HP-35 is missing in between.
- The labels of the HP-35 come from fonts of the desktop plugin through `scripts/extract-glyphs.py`. The builder decides whether the script moves.
- Proposal: `tests/cases` in Calcseum stays the original; `calcseum-models` has a copy and compares it with the original on GitHub.
- The history of the files stays in Calcseum; the new repository starts with a copy.
