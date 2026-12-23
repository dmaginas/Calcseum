# Calcseum – Notes for AI assistants

Calcseum is an app that reproduces several real calculator models. Read [the forged idea](_bmad-output/forge-calculator-models/forge-calculator-models.md) first: it holds the decisions, the rejected options, and the open points.

## Language

- The project language is **English**: Markdown files, code, code comments, and commit messages. The concept paper in `docs/vision` is the exception: the German original stays, with an English translation beside it. A change goes into both files.
- The conversation with the user is in **German**.

## Way of working

- AI agents write all of the code. The user reviews it before it is pushed: commit locally, then ask before each push.
- Always work with the **BMAD method**: first an epic with stories in `_bmad-output` (`bmad-agent-po`), then build story by story (`bmad-build`) with a plan, tests, and an independent review.
- Always write unit tests for new and changed code, wherever it can be tested without a person.

## Scope

- Version 1 is only the HP-35 from 1972, as a simulator. Do not build a plugin system, a protocol, or worker processes for it.
- `docs/vision` is the long-term vision. Where it contradicts the forged idea, the forged idea applies.
- The stack is C#/.NET 10 with Avalonia. A web version in TypeScript comes later; do not build or prepare it in version 1.
- Each test case for the behaviour of a model names its source: the manual, or an emulator that runs the original ROM. Do not invent expected values.

## Legal

- No ROMs or firmware in the repository, and no code from GPL emulators.
- The repository is **private** until the user declares it public. Before that, the names, logos, and case designs of the manufacturers need to be checked.
