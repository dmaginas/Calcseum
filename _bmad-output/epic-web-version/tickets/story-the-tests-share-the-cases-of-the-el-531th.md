---
id: 13
type: story
title: "The tests share the cases of the EL-531TH"
parent: epic-web-version
covers: [REQ-11]
invariants: [INV-2, INV-5]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md]
after: []
refined: true
hitl: false
risk: low
---

# The tests share the cases of the EL-531TH

## Description

The cases of the EL-531TH that consist only of keys and displays move out of the C# test code into case files, and the C# tests read them from there. Stories 6 and 7 then test the web EL-531TH with copies of these files. Nothing changes for the user.

## Requirements

- **REQ-11 — Case files:** The folder `tests/cases` shall hold each case of the EL-531TH that consists only of a source, keys, and expected displays.
- **REQ-11 — Single tests too:** WHERE a `[Fact]` only checks one such case on a new calculator, the files shall hold this case too.
- **REQ-11 — Fixed source:** WHERE a test method names one source for all its cases, each of these cases in the file shall carry this source.
- **REQ-11 — Number bases apart:** The file `el-531th-bases.json` shall hold each other case that presses ▶BIN, ▶PEN, ▶OCT, ▶HEX, or ▶DEC.
- **REQ-11 — Statistics apart:** The file `el-531th-statistics.json` shall hold each case that chooses STAT in the menu MODE.
- **REQ-11 — All others:** The file `el-531th.json` shall hold all other cases.
- **REQ-11 — Format:** Each case in the files shall carry a group, a source, and steps, with the fields of `tests/cases/mg-880.json`.
- **REQ-11 — Notation:** The steps shall keep the notation of the C# tests for keys, both lines, cursor, hidden parts, and signs.
- **REQ-11 — C# reads the files:** The C# tests of the EL-531TH shall read these cases from the files, not from the test code.
- **REQ-11 — Nothing lost:** The C# tests shall check the same cases with the same sources and displays as before the move.
- **INV-2 — Source named:** IF a case in a file has no source, THEN the C# tests shall fail.
- **REQ-11 — Broken case:** IF a case in a file names an unknown key or no expected display, THEN the C# tests shall fail.
- **REQ-11 — Case named:** IF a case fails, THEN the failure message shall name this case.

## Invariants & Boundaries

- Binding invariants: `INV-2` (Sourced tests), `INV-5` (Same behaviour)
- Must not change: the EL-531TH engine, its plugin, the expected displays, and the other case files in `tests/cases`.
- Stays in the test code: cases that calculate their keys, repeat them in a loop, take other parameters, or check something other than a display, for example the limits of the functions and the length of an equation.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11 | `dotnet test tests/Calcseum.SharpEl531th.Tests` | Passes; the moved cases and those left in the code are together as many as before | Automated test, count compared by the reviewer |
| REQ-11 | Search for `[InlineData]` and `[Fact]` in the C# test code | No case of only source, keys, and displays is left | Review |
| REQ-11 | Search for keys of number bases and STAT in `el-531th.json` | No case presses ▶BIN, ▶PEN, ▶OCT, ▶HEX, or ▶DEC, or chooses STAT | Review |
| REQ-11 | One expected display in each file changed | The test fails and names the case | Once by hand |
| REQ-11 | A case with the unknown key `?`; a case without a display | The test fails and names the case | Once by hand |
| INV-2 | One case without a source | The test fails | Automated test |
| — | `dotnet test Calcseum.slnx` | All tests pass | Automated test |

Verify: `dotnet test tests/Calcseum.SharpEl531th.Tests` passes with as many cases as before, and the three files hold the moved cases, each with its source.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md
- format — tests/cases/mg-880.json
- pattern — _bmad-output/epic-web-version/tickets/story-the-tests-share-the-cases-of-the-mg-880-calculator.md

## Notes

- Split from story 6 on 2026-12-26, because it is in Calcseum and works on its own.
- Risk: low, because only tests change, and the count of cases shows whether one is lost.
- Three files, because story 6 builds neither number bases nor statistics and can then run `el-531th.json` whole.
- Statistics goes first: one case of the statistics tests presses ▶HEX and chooses STAT, so it belongs into `el-531th-statistics.json`.
- The case "Own choice: MODE 1" of the tests for the entry enters the menu of the statistics, so it belongs into `el-531th-statistics.json`.
- BUILD.md lists the case files; the three new ones belong into its table.
- The web version reads no file of `tests/cases` but `datamath.json` (CLAUDE.md), so `npm test` in `web` is not needed for this story.
