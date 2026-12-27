# Lab 5.2: Redact before it leaves (C#)

Starter code for workbook Lab 5.2: a redactor that swaps identifying details for placeholders, and restores them.
The six messages Abeer and Ragab wrote are already in `Program.cs`; the buyers and agents in them are invented.

```bash
dotnet run      # each message redacted, then "restore OK" or "RESTORE FAILED"
```

| Path | What it is |
|---|---|
| `Program.cs` | The messages, the known names, and the `Redactor`. Yours: the names list and the TODO rules in `BuildRules`. |

At the start only emails and the four known names are replaced.

1. Add every name in the six messages, in both scripts, to the known names.
2. Add the TODO rules, in an order where no rule eats another's match.
3. Run again. For each detail still visible, decide: a new rule, a value from the ERP, or a gap you log.
4. Decide what the system should do with message 6, besides redacting it.

The scenario, the full steps and the decision note are in the workbook, Lab 5.2. The answers are there too.
