---
title: 'The processor of the HP 48GX executes its instructions in the browser'
type: feature
ticket: '13'
created: '2026-12-27'
status: built
baseline_revision: 'c01902044f0959744fb5c4c743ce2682a2ae8843' # calcseum-models; Calcseum: 234ae71ae767b866092fccda64caa9bdcf92505d
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-processor.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-02, INV-1, INV-2, INV-3

**Problem:** The web HP 48GX of story 7 needs the Saturn processor in TypeScript, with exactly the results of the C# library `src/Calcseum.Saturn` of story 11.

**Approach:** Port the C# library to `shared/saturn` in calcseum-models, run the same `saturn.json` against it through a copy that the shared check compares, and write the C# tests that live in code again in Vitest with the same values.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no emulator code, no text or table of HP's specification.
- INV-2: each case and test names its section of hp48gx-processor.md, as in C#; no expected value comes from running the TypeScript engine.
- INV-3: no UI, clock, DOM, or global state in the library; the caller calls each step.
- The C# library is the reference. Where it and hp48gx-processor.md differ, stop and report; a correction gets a test in both and changes `tests/cases/saturn.json` only through Calcseum.
- All times of instructions in one file (`times.ts`), apart from their effects.
- The library imports nothing from `models` and holds no address, key, or name of the HP 48GX.

**Never:**
- No memory map, ROM file, display, keys, timers, or web model (story 7); no look or documents of the model (story 14).
- No change of the models HP-35, MG-880, EL-531TH, and no change of the C# library except a found error.
- No other variant of the Saturn and no common layer with the HP-35 processor.
- No measurement page in the built site.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-02 | Same cases | Each case of `shared/saturn/cases/saturn.json`, with each carry and mode it leaves open | The state after it, or of each step; nothing else changed; only its own nibbles read in rising order | – |
| REQ-02 | Copy checked | The copy differs from `Calcseum/tests/cases/saturn.json` by one character | `tests/shared-cases.test.ts` fails and names `saturn.json` | – |
| REQ-02 | All codes | Every first part of a code up to 7 nibbles | Executed or reported with the length of the map, as `AllCodesTests` in C# | Undefined: nothing changes, 22 units, address reported |
| REQ-02 | Start | New processor; reset after a run | State of the section Start; the bus gets RESET | – |
| REQ-02 | Program | Own program adds 1 to 100 in DEC | A ends with 5050 | – |
| REQ-02 | Throughput | Loop of `ThroughputTests.cs`, one second in Chromium | ≥ 16 million GX units per second | Measured by hand, not in the test run |
| REQ-02 | Phone | Same loop on a phone of the user | The value in hp48gx-processor.md, section Cycles | Measured once by hand |

</frozen-after-approval>

## Code Map

Calcseum (reference, read only):
- `src/Calcseum.Saturn/*.cs` -- the library to port: `ISaturnBus`, `SaturnLines`, `KeyInterruptState`, `SaturnField`, `SaturnProcessor` (+ `.Instructions`, `.Arithmetic`), `SaturnTimes`
- `tests/Calcseum.Saturn.Tests/` -- `SaturnCase.cs` (format of `saturn.json`, runs a case up to four times for open carry and mode), `Expectation.cs`, `ProcessorState.cs`, `TestBus.cs`, `SaturnCaseTests.cs`, `AllCodesTests.cs` + `OpcodeMap.cs`, `StartTests.cs`, `ProgramTests.cs`, `ThroughputTests.cs` (loop program)
- `tests/cases/saturn.json` -- 2513 cases; copy byte for byte

calcseum-models (write here):
- `tests/shared-cases.test.ts` -- glob `models/*/cases/*.json` only; widen it to `shared/*/cases/*.json`; the third test works by folder name (`saturn{,-*}.json`)
- `vite.config.ts` -- Vitest already includes `shared/**/*.test.ts`; build input is only `models/*/index.html`, so nothing in `shared` reaches `dist`
- `tsconfig.json` -- strict, `noUncheckedIndexedAccess`, `erasableSyntaxOnly` (no `enum`, no parameter properties); `shared` is checked
- `models/hp-35/processor.ts` -- pattern for style and comments only
- `README.md` -- table of paths: add `shared/saturn`

## Tasks & Acceptance

**Execution:**
- [x] `shared/saturn/` (`bus.ts`, `lines.ts`, `field.ts`, `processor.ts` with partial files as needed, `times.ts`, `index.ts`) -- port the library with the interface of Design Notes
- [x] `shared/saturn/cases/saturn.json` -- copy of the original
- [x] `tests/shared-cases.test.ts` -- learn the copies in `shared/*/cases`; try once by hand with a changed character
- [x] `shared/saturn/*.test.ts` + test helpers -- runner of the cases with a test bus as `TestBus.cs`, test of all codes with the opcode map of `OpcodeMap.cs`, start, program 1 to 100: the same values and sources as C#
- [x] `shared/saturn/throughput/` (`index.html`, `main.ts`) and `shared/saturn/throughput.ts` -- the loop of `ThroughputTests.cs`, runs about one second after a warm-up and shows the units per second; a unit test runs the loop briefly and checks PC
- [x] `README.md` of calcseum-models -- add `shared/saturn` and how to open the measurement page
- [x] `_bmad-output/epic-hp-48gx/hp48gx-processor.md` (Calcseum), section Cycles -- the measured values of desktop Chromium and phone

**Acceptance Criteria:**
- REQ-02: WHEN `npm run test:unit` runs, all cases of `saturn.json` shall pass, and the program 1 to 100 shall end with 5050 in A.
- REQ-02: WHEN a case fails, its cause shall be settled with hp48gx-processor.md and the C# library, not by copying the value of the engine.
- REQ-02: WHEN the review runs a few thousand random own programs in C# and in TypeScript, each difference shall be reported.

## Implementation Notes

- Port by one agent; all 2513 cases passed. No error found in the C# library, so it and `tests/cases/saturn.json` stay unchanged.
- Inside, all registers are one `Uint8Array` of 16 nibbles each, plus a register that is always 0 and one for the constant; `bigint` only in the public accessors. A time is one number: units × 2, plus 1 if an odd address adds 5.
- Random comparison: 3000 own programs of 200 steps, one in four with active lines and keys, run with scratch runners outside both repositories (a copy of the C# sources, and the TypeScript library). Full state, time, and every bus call after each step: both outputs byte-identical.
- Counter-checks: a broken decimal carry made 16 cases fail; a changed character in the copy made `tests/shared-cases.test.ts` fail and name `saturn.json`.
- Throughput in desktop Chromium 161, page `shared/saturn/throughput` opened by Playwright: 573 to 615 million GX units per second in five runs (needed: 16).
- Phone: the user measured 40.7 million GX units per second on an iPhone with Safari, about five times the original; story 7 decides what follows from it.
- Two full runs of `npm run test:unit` reported one failed test each, which was not recorded; 30 later runs were green. The timeout of the case groups was raised to 60 s. Cause not proven.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-27, lens quick: medium 0, low 3, false 2, maybe-false 0; one finding about a manual step still open.

| Finding | Verdict | Route and evidence |
|---|---|---|
| The random comparison of C# and TypeScript was not run | false | The implementer ran it with scratch runners outside both repositories (scratchpad `fuzz/`: `cs/Program.cs`, `fuzz.ts`, `cs.txt`, `ts.txt`): 3000 programs of 200 steps, full state, time, and every bus call per step; both outputs byte-identical. The story makes it a check of the review, not code in a repository |
| The phone value is missing in hp48gx-processor.md | – | Not a defect of the code: a manual step for the user, open until the user measures it |
| The desktop value came from Playwright, not by hand | false | Playwright only opened the same page in Chromium 161; the page measures and computes the value itself, so it is the check of the plan. 573 million lies 36 times above the need; the C# library reached 804 million |
| `throughput.ts` holds the register window 00100–0013F of the HP 48GX | low | patch: `isRegisterMemory` returns false; the loop never reaches that window, so the times stay |
| `index.ts` calls the library "of the HP 48GX" | low | patch: named after the core 1LT8 only; the pointers to hp48gx-processor.md stay, because they name the source of the values (INV-2) |
| The content check accepts a case without `source`, `group`, `name`, or `code` | low | patch: all four must be non-empty strings, as the required parameters in C# |

## Design Notes

**Interface**, same names as C# in camelCase, so that story 7 and the random comparison can map one to one:

```ts
export interface SaturnBus {
  readonly lines: number;                 // SaturnLines flags: nint 1, nint2 2, wake 4
  read(address: number): number; fetch?(address: number): number; write(address: number, nibble: number): void;
  configure(a: number): void; unconfigure(a: number): void; identify(): number; reset(): void;
  requestService(): number; readInput(output: number): number; setOutput(output: number): void;
  isRegisterMemory(address: number): boolean;
}
export class SaturnProcessor {            // a b c d, r[5]: bigint; d0 d1 pc p st hst out: number; carry, isDecimal
  constructor(bus: SaturnBus);            // returnStack[8], time, isAsleep, isInInterrupt, areKeyInterruptsOn,
  onUndefinedCode?: (address: number) => void; // keyInterruptState, wasNintActive, wasOnActive
  reset(): void; step(): void;
}
```

- `KeyInterruptState` and `SaturnLines` as `const` objects with a union type, because `erasableSyntaxOnly` forbids `enum`.
- 64-bit registers: the accessors take and give `bigint` (state, tests, kept memory), but `step` must not use `bigint`, which is too slow for 16 million units. Inside, keep each register as 16 nibbles (for example one `Uint8Array` for A to D and R0 to R4) and work nibble by nibble, as the decimal mode does anyway.
- Port behaviour, not C# structure: a `switch` on the first nibbles is fine; times only through `times.ts`.
- `fetch` falls back to `read`, as the default method of the C# interface.
- Measurement page: started with `npx vite shared/saturn/throughput --host`, so that a phone in the same network can open it; it is not in `models` and so not built.

## Verification

**Commands:**
- in calcseum-models: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass; no browser test, because no model or page of the site changes
- `dotnet test tests/Calcseum.Saturn.Tests` in Calcseum -- only if the port finds an error in C#

**Manual checks (if no CLI):**
- Change one character of the copy, run `npx vitest run tests/shared-cases.test.ts`: fails and names `saturn.json`; then restore.
- Measurement page in desktop Chromium: at least 16 million units per second; the user opens it once on a phone; both values into hp48gx-processor.md.
- Review: no import from `models`, no `bigint` in the path of `step`, no time outside `times.ts`.
