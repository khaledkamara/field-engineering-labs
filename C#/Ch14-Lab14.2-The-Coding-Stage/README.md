# Lab 14.2: The coding stage (C#)

Starter code for workbook Lab 14.2: the coding exercise you set candidates, a client for Wadi Cold Stores'
reservations API. A fake plays Wadi from a script per scenario and fails loudly when called too often. Waits are
recorded, not slept.

```bash
dotnet run      # five scenarios, one line each
```

| Path | What it is |
|---|---|
| `Program.cs` | The interface, the fake, the five scenarios and `ReserveAsync`. Yours: the three TODOs in `ReserveAsync`. |

At the start the client reserves twice in scenario 2, and only the fake stops it in scenarios 4 and 5. Give
yourself 25 minutes, as a candidate would get.

1. Run it and write down what is wrong in each of the five lines.
2. Finish `ReserveAsync`. Choose the key from the business rule, not from the request object.
3. Write the coding stage's scorecard.

The scenario, the full steps and the decision note are in the workbook, Lab 14.2. The answers are there too.
