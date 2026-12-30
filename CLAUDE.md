# Calcseum – Notes for AI assistants

Calcseum is an app that reproduces several real calculator models. Read [the forged idea](_bmad-output/forge-calculator-models/forge-calculator-models.md) first: it holds the decisions, the rejected options, and the open points.

## Language

- The project language is **English**: Markdown files, code, code comments, and commit messages. The concept paper in `docs/vision` is the exception: the German original stays, with an English translation beside it. A change goes into both files.
- The conversation with the user is in **German**.

## Way of working

- AI agents write all of the code. The user reviews it before it is pushed: commit locally, then ask before each push.
- Work with the **BMAD method** for new models and larger changes: first an epic with stories in `_bmad-output` (`bmad-agent-po`), then build story by story (`bmad-build`) with a plan, tests, and an independent review.
- Take the short way for small changes with a low risk: change, test, commit, without an epic, a story, or a plan. If in doubt whether a change is small, ask.
- Keep stories small. If a story has parts that work on their own, for example in two repositories, propose to split it before the plan.
- A subagent builds each story, so that the main conversation stays short. It gets the approved plan. For a large story, let several agents build separate parts at the same time, as soon as what connects the parts is settled.
- Always write unit tests for new and changed code, wherever it can be tested without a person.
- Do not run the tests again and again while building. Finish all changes first, then run them once at the end. If some fail, fix the cause and repeat only the failed tests. This also applies to subagents. Browser tests that are needed while building run only in Chromium (`npm run test:browser -- --project=chromium`); in `web`, all three browsers run once at the end, because GitHub does not test Calcseum.
- If a test is needed while building, run only the tests of the affected model or of the app. Before the commit, run once only the C# tests of what changed, not the whole solution: for an engine or its plugin, the engine tests and the plugin tests of this model; for a library, its own tests and those of the models that use it; for a new or removed plugin, also the tests of the app. Run all tests (`dotnet test Calcseum.slnx`) only if a commit changes something that all models use: `src/Calcseum.App`, `src/Calcseum.Plugins`, or the shared build files (`Directory.Build.*`). A new project in `Calcseum.slnx` is no reason for it. A change of documents only needs none, unless a test reads the document. A commit that changes only `web` and documents that no C# test reads needs only `npm test`.
- Before each commit that changes `web` or `tests/cases/datamath.json`, also run `npm test` in the folder `web`; the web version reads no other file of `tests/cases`. While building, `npm run check` and `npm run test:unit` there are enough. If, outside of `web`, a commit changes only `tests/cases`, the C# engine tests of the affected models, and documents that no test reads, then these engine tests are enough, without the plugin tests, for example `dotnet test tests/Calcseum.Datamath.Tests`.
- In `calcseum-models`, the browser tests run here only in Chromium, also at the end; GitHub runs them in all three browsers after each push. The end of a change there is `npm run check`, `npm run test:unit`, `npm run build`, and `npm run test:browser -- --project=chromium`. If only one model changes (its folder in `models`, and documents), only its browser tests and the shared ones run, for example `npm run test:browser -- models/el-531th tests --project=chromium`. After the push, watch the run on GitHub and tell the user the result; the user uploads only after it is green.
- No browser tests run, in both repositories, if a commit that needs tests changes only documents, unit tests, or the rules for the web server (`server/.htaccess`). Then `npm run check`, `npm run test:unit`, and `npm run build` are enough, in the folder whose tests read the changed files; for the `README.md` of Calcseum this is `web`.
- The independent review and the last test run of a story run at the same time.
- One independent review for each story is enough. A second check is only for steps that cannot be undone, for example a publication.

## Scope

- The HP-35 from 1972 is done. The second model, the Texas Instruments Datamath II (TI-2500 II), is done too, as a simulator. The third model, the Casio MG-880, is done too, a simulator with calculator, game, and melody mode. The fourth model, the Sharp EL-531TH, is done too, a simulator that calculates with whole equations. The fifth model, the HP 48GX, is done too, an emulator as a desktop plugin and as a web model; [its epic](_bmad-output/epic-hp-48gx/epic-hp-48gx.md) holds the decisions. The sixth model, the Casio CFX-400, is done too, a simulator as a desktop plugin and as a web model; [its epic](_bmad-output/epic-casio-cfx400/epic-casio-cfx400.md) holds the decisions. The seventh model, the TI-30X Plus MathPrint, is in work: story 1 of [its epic](_bmad-output/epic-ti30x-plus/epic-ti30x-plus.md) built the desktop plugin with the entry in MathPrint, fractions, powers, roots, and the history, in a plain drawing; story 2 added exact roots and multiples of π, the key π e i, and the toggle ◂▸≈; story 10 added the eight variables with sto→, the multi-tap key x, RECALL VAR, and CLEAR VAR; story 11 added the MODE menu with the angle unit (set and shown only, until story 9), SCI, ENG, and FIX; story 12 added CLASSIC, with entries and results in one line.
- Each model is a plugin: a .NET library in its own subfolder of `plugins` beside the app, for example `plugins/hp-35`, loaded in the same process. The app contains no code for a specific model. Do not build a protocol or worker processes.
- Each model has one engine. The HP-35 is the exception: an emulator runs the original program if the user supplies a ROM file, otherwise the simulator runs. The HP 48GX is only an emulator: without a ROM file of the user, it shows a notice.
- `docs/vision` is the long-term vision. Where it contradicts the forged idea, the forged idea applies.
- The stack is C#/.NET 10 with Avalonia. The web version is done too, in the folder `web`, with TypeScript, Svelte 5, and Vite, without SvelteKit; its engines are plain TypeScript without Svelte. The Datamath is built in; all other web models, also the HP-35 and the MG-880, belong into the public repository [calcseum-models](https://github.com/dmaginas/calcseum-models) (decided on 2026-12-26). Each future calculator gets both: a desktop plugin here and a web model there (decided on 2026-12-27). The cases of the HP-35 and the MG-880 there are copies of `tests/cases`: after a change here, copy them and run the tests there. Other authors may open pull requests there, not here. [Its epic](_bmad-output/epic-web-version/epic-web-version.md) holds the decisions. The desktop app stays. Only the user publishes the sites, by hand.
- Each test case for the behaviour of a model names its source: the manual, an emulator that runs the original ROM, or a further source that the behaviour document of the model names and ranks. Do not invent expected values.

## Legal

- No ROMs or firmware in the repository, and no code from GPL emulators.
- Only the user makes the repository public, or private again. Never change its visibility.
- The owner decided on 2026-12-24: the name Calcseum, the names of the four models, and their drawings stay. No drawing, icon, or package shows a logo of a manufacturer. A changed copy needs its own name and its own icon.
