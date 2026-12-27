---
title: 'The processor of the HP 48GX executes its instructions'
type: feature
ticket: '11'
created: '2026-12-27'
status: built
baseline_revision: 'b1ca7d96897b3a8b502c297e802560a9b052acf7'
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

**Problem:** The original program of the HP 48GX needs a Saturn processor. One wrong carry can stop it at any place, and such an error is hard to find once the program runs.

**Approach:** A C# library of its own, `src/Calcseum.Saturn`, executes the Saturn instructions one by one and reaches everything else through an interface. Its shared test cases are derived from hp48gx-processor.md by an agent that does not see the code.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no emulator code, no text or table copied from the specification of HP.
- INV-2: each case names its section of hp48gx-processor.md. An own choice is marked there first, then tested.
- INV-3: no user interface, clock, or global state. The caller calls each step.
- All times of instructions are in one file, apart from their effects.
- The library has no reference to a model, a plugin, or the app, and no address or key of the HP 48GX.

**Never:**
- No change of the app, the plugins, and the other engines.
- No memory map, ROM file, display, keys, timers, or plugin (story 1), no real speed (story 2), no TypeScript (story 7).
- No other variant of the Saturn, and no common layer with the processor of the HP-35.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-02 | Instructions | Each row of the opcode map, other registers filled | The effect, length, carry, and time; everything else unchanged | – |
| REQ-02 | All codes | Every combination of the first five nibbles; no later nibble decides the instruction | Executed with the length of the map | Undefined: skipped with its length, 22 units, address reported |
| REQ-02 | Fields | Each field; WP with P = 0 and 15; LC and LA beyond nibble 15 | Only the named nibbles change | – |
| REQ-02 | Decimal mode | 999 + 1, 0 − 1, −r, −r−1, in HEX and DEC | Result and carry of the rules | A to F in DEC: own choice of the document |
| REQ-02 | Flags | Right shifts that lose 0 and not 0; each `HS=0` bit | SB and HST as described | – |
| REQ-02 | Return stack | Nine pushes; nine pops | The oldest is lost; the ninth pop gives 0 | – |
| REQ-02 | Known error | `r=r±CON` on a field of one nibble | Both examples of the table; time with d = 17 | – |
| REQ-02 | Jumps | Each kind, forward, backward, across 00000 and FFFFF | Address and pushed address | – |
| REQ-02 | Bus | A transfer across the end of a device | The bus is asked for each nibble | – |
| REQ-02 | Interrupts | A key with interrupts on, off, and in the routine; a held key; RSI; RTI with an active line | 0000F and the return address, or no interrupt | – |
| REQ-02 | Sleep | SHUTDN; each source active before and after it | Goes on with the next instruction; ON only by its edge; NINTX never | – |
| REQ-02 | Time | Each group of the cycle tables, even and odd address, taken and not | The units of the tables | – |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Hp35/Calcseum.Hp35.csproj` -- pattern of an engine project: one line, settings come from `Directory.Build.props` (warnings are errors)
- `src/Calcseum.Hp35/Emulator/Hp35Processor.cs` -- pattern for style and comments only; do not reuse or change it
- `tests/Calcseum.Hp35.Tests/Calcseum.Hp35.Tests.csproj` -- pattern of a test project (xunit v3) that copies files of `tests/cases`
- `tests/Calcseum.Hp35.Tests/SharedCases.cs` -- pattern of the strict JSON reader `CaseFile`
- `_bmad-output/epic-hp-48gx/hp48gx-hardware.md`, sections 5.1 to 5.3 -- key logic in more detail; what the model of story 1 needs

## Tasks & Acceptance

**Execution:**
- [x] `_bmad-output/epic-hp-48gx/hp48gx-processor.md` -- add the four choices of Design Notes, "Gaps", marked as own choice -- INV-2
- [x] `src/Calcseum.Saturn/` (`Calcseum.Saturn.csproj`, `ISaturnBus.cs`, `SaturnLines.cs`, `KeyInterruptState.cs`, `SaturnProcessor.cs`, `SaturnTimes.cs`), `Calcseum.slnx` -- build the library with the interface of Design Notes; split `SaturnProcessor` into partial files if it gets long
- [x] `tests/cases/saturn.json` -- write the cases of the matrix -- a second agent, at the same time, which does not see `src/Calcseum.Saturn`
- [x] `tests/Calcseum.Saturn.Tests/`, `Calcseum.slnx` -- the same second agent: runner for the cases, test of all codes, and the program that adds 1 to 100
- [x] `tests/Calcseum.Saturn.Tests/ThroughputTests.cs` -- loop with memory, arithmetic, and jumps, `[Fact(Explicit = true)]` -- not in the normal run
- [x] `README.md`, `BUILD.md` -- add the library, its tests, and `saturn.json` to the tables

**Acceptance Criteria:**
- REQ-02: WHEN the own program adds the numbers 1 to 100 in DEC, register A shall end with 5050.
- REQ-02: WHEN the throughput loop runs once by hand in a Release build, the processor shall execute at least 40 million GX units per second.
- REQ-02: WHEN a case fails, its cause shall be settled with hp48gx-processor.md, not by copying the value of the engine.
- REQ-02: At least 60 cases shall come from the agent that has not seen the code.

## Implementation Notes

- The cases and the tests come from a second agent that did not open `src/Calcseum.Saturn`: 2511 cases, all derived from hp48gx-processor.md and checked by a second script that reads the tables of that document. All passed at the first run against the library. After the review there are 2513.
- Counter-check: 13 errors planted one by one in a copy of the library; the tests found each of them.
- Throughput on 2026-12-27, Release build, computer of the user: 804 million GX units per second (needed: 40).
- `WasNintActive` and `WasOnActive` were added to the interface: MP and the wake-up by ON need the lines of the last step, so story 2 has to keep them too.
- The short codes `C` to `F` for the field A cost no more at an odd address: both agents read `19, 11 + 2d!` this way.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-27, lens quick: medium 3, low 4, false 0, maybe-false 0; one finding about the plan. No error in the library.

| Finding | Verdict | Route and evidence |
|---|---|---|
| `800` never shows a change of OUT | medium | patch: both cases start with another OUT now |
| IN bits 9 to 14 are not tested | medium | patch: the bus answers FF25 in one case each for `802` and `803` |
| Requested back to Waiting is not in the processor document | medium | patch: rule added with its source |
| The first address decides about I/O: not marked as own choice | low | patch: own choice added, two cases across the border |
| `Reset` of `Time`, `WasNintActive`, `WasOnActive` is not tested | low | patch: test extended |
| Cases with the same name cannot be told apart in a failure | low | patch: the failure text shows `before` |
| A wrong section name in `source` is not noticed | low | rejected: all names are right today, and a check would tie the test to the headings of the document |
| No throughput value, open boxes, origin of the cases | – | about the plan only; recorded above |

## Design Notes

**Interface between the two agents.** Registers are `ulong`, addresses `int`; all state can be set, for tests and for the kept memory of story 2.

```csharp
public interface ISaturnBus {
    int Read(int address);  void Write(int address, int nibble);   // one nibble
    void Configure(int address);  void Unconfigure(int address);  int Identify();  void Reset();
    int RequestService();               // SREQ?
    int ReadInput(int output);          // IN for this OUT; bits 0-8 keys, 15 ON
    void SetOutput(int output);         // after OUT=C and OUT=CS
    bool IsRegisterMemory(int address); // only for the time, column I/O
    SaturnLines Lines { get; }          // flags, set = active: Nint, Nint2, Wake (NCD)
}
public sealed class SaturnProcessor(ISaturnBus bus) {
    // A B C D, R (5), D0 D1 PC, P, ST, HST, Carry, IsDecimal, Out, ReturnStack (8, 0 = newest), Time (long)
    // IsAsleep, IsInInterrupt, AreKeyInterruptsOn, KeyInterruptState (Waiting, Requested, Served)
    public event Action<int>? UndefinedCodeFound;
    public void Reset();  public void Step();
}
```

- A new processor has the state of the section Start; `Reset` restores it and resets the devices.
- One `Step` samples the lines, then takes an interrupt that is due or executes one instruction. Asleep without a wake-up, it does nothing and `Time` stands still.
- An instruction reads exactly its own nibbles, in rising order, so the test of all codes counts the reads.

**Case file.** An object with `start`, the filled state for all cases, and `cases`. Everything not named in `after` must be unchanged; `PC` and `time` are always named. Interrupts and sleep use `steps`, a list of inputs with the expected changes.

```json
{ "group": "Decimal mode", "source": "Decimal mode", "name": "A=A+1 X in DEC", "code": "B34",
  "before": { "A": "0000000000000999", "mode": "DEC" }, "after": { "A": "0000000000000000", "carry": 1, "PC": "01003", "time": 17 } }
```

**Gaps** that the document leaves open:
1. ON also moves the key state machine (hp48gx-hardware.md, 5.2); as a wake-up it counts only by its edge.
2. Requested becomes Served only if the key or ON itself could interrupt. So a timer interrupt after INTOFF loses no key.
3. Taking an interrupt costs no time, because no source names one.
4. MP is set at the moment NINTX becomes active, not again while it stays active.

The extra 5 units at address 00138 belong to the HP 48GX, so its model adds them (story 2).

## Verification

**Commands:**
- `dotnet test tests/Calcseum.Saturn.Tests` -- expected: all pass, the throughput test is not run
- `dotnet build Calcseum.slnx` -- expected: no warning; no other C# tests run, because nothing uses the library yet (rule of the user, 2026-12-27)
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass, because a test there reads `README.md`

**Manual checks (if no CLI):**
- Run the throughput test once in Release and record the value in Implementation Notes.
- Review: no reference or name of a model in the library, and no time outside `SaturnTimes.cs`.
