# Lab 7.4: Half a file and a second send (C#)

Starter code for workbook Lab 7.4 (stretch): the drop to Dattelhaus Nord's supplier portal as Fady wrote it, with
the SSH.NET package referenced, so your rewrite builds. Read Dattelhaus's spec in Lab 7.1, item 8, first.

```bash
dotnet build
```

| Path | What it is |
|---|---|
| `Drop.cs` | Fady's `Drop`, in a class so the project builds. Yours: the rewrite, with an outbox row for each document. |

There is no portal to upload to, and the lab doesn't need one: it is a design you write and build. If you want to
try it, run any SFTP server on your own machine and point a `SftpClient` at it.

1. Name the two faults behind the corrupt receipt and the second submission.
2. Rewrite `Drop` so a retry cannot make a second submission and the portal never sees a partial file.

The scenario, the full steps and the decision note are in the workbook, Lab 7.4. The answers are there too.
