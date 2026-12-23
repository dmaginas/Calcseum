# Calcseum

One app for several real pocket calculators. Each model has its own display, its own keys, and its own way of calculating, and you switch between them.

> Status: early development. The HP-35 has all of its 35 keys and calculates with the stack, the functions, and the memory, in a simple window.

The first version contains one model: the HP-35 from 1972 as a simulator. It behaves like the original (stack, keys, display format, errors) but calculates with modern mathematics, so the last digits can differ. More models follow later, some of them as emulators that need a ROM of your own. This repository contains no ROMs.

| Path | Content |
|---|---|
| [src](src) | `Calcseum.Hp35`, the engine without a user interface, and `Calcseum.App`, the window |
| [tests](tests) | Tests of both; each behaviour names its source |
| [_bmad-output/forge-calculator-models](_bmad-output/forge-calculator-models/forge-calculator-models.md) | What is decided, what was rejected, and what is still open |
| [docs/vision](docs/vision/Technical_Concept_Universal_Calculator_CEP.md) | Long-term technical concept, with the [German original](docs/vision/Technisches_Konzept_Universal_Calculator_CEP.md); not the scope of the first version |

## Build and run

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet build Calcseum.slnx
dotnet test Calcseum.slnx
dotnet run --project src/Calcseum.App
```

## License

[MIT](LICENSE) © 2026 Dimos Maginas.

Calcseum is an independent project and is not connected with any calculator manufacturer. Product names belong to their owners.
