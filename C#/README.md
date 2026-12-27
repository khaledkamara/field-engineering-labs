# C# labs

The labs the workbook writes in C#, on .NET 8, because that is what Rasikh Edge runs on inside Nakhla's building.
Each folder is one lab with its own project, so you can open and run it alone.

## What you need

- The [.NET 8 SDK](https://dotnet.microsoft.com/download) or later.
- Nothing else. Packages (SQLite, SSH.NET, SqlClient, xUnit) come from NuGet on the first build.

```bash
cd "Ch07-Lab7.2-Twice-Is-Once"
dotnet run
```

`FieldEngineeringLabs.sln` opens every lab at once in Visual Studio or Rider, and `dotnet build
FieldEngineeringLabs.sln` builds them all. The starters build with a few warnings: an unused variable or parameter
is often the TODO it belongs to.

## The labs

| Folder | Workbook lab | At the start |
|---|---|---|
| `Ch04-Lab4.1-Documents-Board` | 4.1 Nakhla's documents board in five days | Matches 3 of 20 messages |
| `Ch05-Lab5.2-Redact-Before-It-Leaves` | 5.2 Redact before it leaves | Only emails and four names are redacted |
| `Ch06-Lab6.3-Count-Every-Row` | 6.3 Count every row | Says 17 bookings to measure |
| `Ch07-Lab7.2-Twice-Is-Once` | 7.2 Twice is once | Stops at `Accept` |
| `Ch07-Lab7.3-Pace-It` | 7.3 Pace it | Stops until you set Delta Line's limiter |
| `Ch07-Lab7.4-Half-A-File` | 7.4 Half a file and a second send (stretch) | Builds; Fady's `Drop` to rewrite |
| `Ch08-Lab8.4-A-Tool-That-Only-Reads` | 8.4 A tool that only reads (stretch) | Builds; Fady's tool to review |
| `Ch10-Lab10.2-Rules-In-Code` | 10.2 Rules in code | Allows what it should refuse, releases nothing |
| `Ch11-Lab11.2-Watch-For-An-Absence` | 11.2 Watch for an absence | Two false alarms, one miss |
| `Ch12-Lab12.2-Connector-Contract-Check` | 12.2 The connector contract check | Rules 1 and 2 not written |
| `Ch14-Lab14.2-The-Coding-Stage` | 14.2 The coding stage | Reserves twice in scenario 2 |
| `P2-LabP2.2-The-Stale-Consignee` | P2.2 The stale consignee (Project 2) | 1 test passes; you write three |
| `F-LabF.2-House-File-Validator` | F.2 The house file validator (Final engagement) | One file fails; two should |

Each folder's README says which files are yours to change. Where a lab's code is printed in the workbook as a bare
method, it sits in a class here so the project builds; nothing else in the starters differs from the workbook.
