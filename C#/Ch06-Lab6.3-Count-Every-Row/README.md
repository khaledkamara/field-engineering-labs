# Lab 6.3: Count every row (C#)

Starter code for workbook Lab 6.3: the first steps of Edge's nightly job as a .NET 8 console program. Every Delta
Line row must be kept, set aside with a reason, or stop the run. The header and the 19 rows from Lab 6.1, item 6,
are already in `csv`.

```bash
dotnet run
```

| Path | What it is |
|---|---|
| `Program.cs` | The rows, the `Step` helper and three steps. Yours: the count check in `Step`, the latest-report step and the quality report. |

At the start it says 17 bookings to measure. Work out why that is wrong before you change anything.

1. Finish the count check in `Step`, so a row that is neither kept nor set aside stops the run.
2. Finish the latest-report step.
3. Print the data quality report: every step's counts, then the set-aside rows by step and reason.
4. Break it on purpose: give one row a ninth field, then a status of `ROLLED`, and see what the run does.

The scenario, the full steps and the decision note are in the workbook, Lab 6.3. The answers are there too.
