# Lab F.2: The house file validator (C#)

Starter code for workbook Lab F.2: the check every house file must pass before a release. It exits with 1 if any
file fails, which stops the pipeline.

```bash
dotnet run --project HouseCheck      # run from this folder, so it finds houses/
```

| Path | What it is |
|---|---|
| `HouseCheck/Program.cs` | The validator. Yours: the three TODOs in `Validate`. |
| `houses/*.json` | The three files waiting for Wednesday's meeting |

1. Finish the three TODOs.
2. Run it on the three files and write down what it prints.
3. Fix the two failing files, then find in Lab F.1's house table the mistake no validator can catch.

The scenario, the full steps and the decision note are in the workbook, Lab F.2. The answers are there too.
