# Lab P2.2: The stale consignee (C#)

Starter code for workbook Lab P2.2: the guard that compares a certificate draft with the ERP's live consignee
before a clerk submits it. There is a test project for your three test cases.

```bash
dotnet test     # 1 test passes; add yours
```

| Path | What it is |
|---|---|
| `src/ConsigneeGuard/ConsigneeGuard.cs` | The records and `SubmitGuard`. Yours: the three TODOs in `Check`. |
| `tests/ConsigneeGuard.Tests/SubmitGuardTests.cs` | One example test, and the three cases the workbook asks for, as TODOs |

1. Finish the three TODOs in `Check`.
2. Write the three test cases: the incident, a harmless spelling difference, and a consignee changed 20 hours ago.
3. Say which hazard the change touches and what evidence must be produced again.

The scenario, the full steps and the decision note are in the workbook, Lab P2.2. The answers are there too.
