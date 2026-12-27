# Lab 8.4: A tool that only reads (C#)

Starter code for workbook Lab 8.4 (stretch): Fady's first tool for the model, to review and rewrite.

```bash
dotnet build
```

| Path | What it is |
|---|---|
| `Before/ShipmentTools.cs` | Fady's draft, as the workbook prints it, plus the `using` line it needs to build. Don't run it against anything. |

Put your `get_shipment_context` next to it, in a new file. It needs no database to build. The workbook asks for a
name, a description, an input schema, validation, a parameterised query, a minimal result and a log line.

1. List every problem in the draft, with the harm each could cause.
2. Write `get_shipment_context` as one tool that can only read.
3. Name the account it runs under and what that account can do.

The scenario, the full steps and the decision note are in the workbook, Lab 8.4. The answers are there too.
