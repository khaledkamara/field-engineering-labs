# Lab 7.2: Twice is once (C#)

Starter code for workbook Lab 7.2: an inbox that stores every chamber notice first and applies each status once.
SQLite stands in for Edge's database on the VM; the file `edge-lab.db` is made again on every run.

```bash
dotnet run      # throws NotImplementedException until you finish Accept
```

| Path | What it is |
|---|---|
| `Program.cs` | The tables, the ten deliveries from Lab 7.1's pack, `Accept` and `Process`. Yours: the two keys and both methods. |

1. Add the transport key to `inbox` and the business key to `coo_events`.
2. Finish `Accept` with a single `INSERT OR IGNORE`, using the number of rows it changed.
3. Finish `Process` as one transaction.
4. Run it, compare the counts with your Lab 7.1 answer, and print the `applications` table.

The scenario, the full steps and the decision note are in the workbook, Lab 7.2. The answers are there too.
