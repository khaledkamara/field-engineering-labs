# Lab 10.2: Rules in code (C#)

Starter code for workbook Lab 10.2: the guard every inspection booking passes before it reaches the quarantine
authority, and the job that releases unconfirmed agent bookings. It is 09:00 on Sunday 12 September 2027, and all
times are Cairo local time, like the ERP views.

```bash
dotnet run      # one line per booking request, then any releases
```

| Path | What it is |
|---|---|
| `Program.cs` | The eight requests, the bookings, `Check` and `DueForRelease`. Yours: the four TODO checks and `DueForRelease`. |

At the start the guard allows bookings it should refuse, refuses two for the wrong reason, and releases nothing.

1. Run it and note which requests the starter allows.
2. Finish the four TODO checks in `Check`, in the order shown, each with a clear reason.
3. Finish `DueForRelease`, then run it again.
4. Set the `inspection-agent` flag to `false`, run once more, and say what still happens and what must.

The scenario, the full steps and the decision note are in the workbook, Lab 10.2. The answers are there too.
