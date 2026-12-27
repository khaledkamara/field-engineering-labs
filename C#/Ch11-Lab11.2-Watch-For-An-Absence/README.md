# Lab 11.2: Watch for an absence (C#)

Starter code for workbook Lab 11.2: Fady's two health checks as a console program, mail flow counted in the desk's
working minutes and expiry. All times are Cairo local time.

```bash
dotnet run      # cases A to F, then the expiry list
```

| Path | What it is |
|---|---|
| `Program.cs` | The six cases, the register and both checks. Yours: `WorkingMinutesBetween`, the reconciliation check and `ExpiryCheck`. |

At the start it calls four cases unhealthy, two of them false alarms, and misses one.

1. Finish `WorkingMinutesBetween`: 08:00 to 17:00, Sunday to Thursday.
2. Finish the reconciliation check in `MailFlowCheck`.
3. Finish `ExpiryCheck`, including the line for an item that has already expired.
4. Work out when the finished checks would first have paged and warned on Thursday 9 December.

The scenario, the full steps and the decision note are in the workbook, Lab 11.2. The answers are there too.
