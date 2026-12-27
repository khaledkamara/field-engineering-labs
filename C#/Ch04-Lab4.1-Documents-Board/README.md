# Lab 4.1: Nakhla's documents board in five days (C#)

Starter code for workbook Lab 4.1: the day-10 prototype of Nakhla's documents board, a small ASP.NET Core app on
your laptop. Every shipment and message in it is synthetic, written by the desk, and every address uses the
reserved `.example` domain.

```bash
dotnet run
# open the address it prints, then press "All messages"
```

| Path | What it is |
|---|---|
| `Program.cs` | The board, the checklist rules and `FakeReader`, which stands in for Rasikh's extraction service. Yours: TODO 1 to 3. |
| `messages.csv` | The morning's twenty messages from the workbook's pack |
| `wwwroot/index.html` | The page. It is finished; its buttons fail until you add the two endpoints. |

At the start the reader matches only 3 of the 20 messages, and the other 17 sit as "auto" with no shipment. The
build warns that `Threshold` is unused: that is TODO 2.

1. Write the prototype's question in one sentence first.
2. TODO 1: match in order of trust, with a confidence for each match.
3. TODO 2: send unsure items to *Check*, and add `POST /items/{id}/confirm`.
4. TODO 3: draft replies under Abeer's four rules, and add `POST /items/{id}/send`, refused unless a clerk is named.
5. Load everything again and count what flows, what waits and what is wrong. Then write the demo script.

The scenario, the full steps and the decision note are in the workbook, Lab 4.1. The answers are there too.
