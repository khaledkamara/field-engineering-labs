# Lab 7.3: Pace it (C#)

Starter code for workbook Lab 7.3: Fady's retry helper as it ran, and the `PacedPartner` skeleton you finish.
`Program.cs` adds a fake Delta Line gateway, so you can watch your class at work without calling anyone: it allows
60 requests a minute, answers 429 with `Retry-After` above that, and sometimes answers 503.

```bash
dotnet run      # throws until you set the limiter and finish PacedPartner; then about 90 seconds
```

| Path | What it is |
|---|---|
| `Before/FadysHelper.cs` | Fady's helper and poller. Read it for step 2; don't fix it. |
| `PacedPartner.cs` | The skeleton. Yours: `SendAsync`, `MayPass` and `Backoff`. |
| `Program.cs` | The fake gateway and 90 pulls. Yours: Delta Line's limiter and window (step 3). |

The workbook prints Fady's helper as a bare method; here it sits in a class so the project builds. A console
project needs the `System.Threading.RateLimiting` package for `RateLimiter`; it is already referenced here.

1. Write the email to Mr. Khalil first.
2. List what is wrong with Fady's helper and poller.
3. Finish the skeleton and set Delta Line's limiter and window, in UTC.
4. Work out the most requests a minute your client can send, and the longest one call can wait.

The scenario, the full steps and the decision note are in the workbook, Lab 7.3. The answers are there too.
