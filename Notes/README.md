# Notes for every lab

## Code labs and paper labs

The workbook has five labs for each chapter, each project and the Final engagement, 85 in all. Most
are done on paper: you read a customer pack, decide, estimate, draw and write decision notes. These are the labs
with code in this repository:

| Chapter | Lab | Folder | What you do in code |
|---|---|---|---|
| 2 | 2.3 Script the baseline | `Python/Ch02-Lab2.3-Script-The-Baseline` | Count a baseline that can be counted again |
| 3 | 3.2 Totals in ranges, unknowns apart | `Python/Ch03-Lab3.2-Totals-In-Ranges` | Total estimates as ranges |
| 4 | 4.1 Nakhla's documents board in five days | `C#/Ch04-Lab4.1-Documents-Board` | A thin prototype with a *Check* path |
| 4 | 4.3 Clean data lies, in numbers | `Python/Ch04-Lab4.3-Clean-Data-Lies` | Choose a threshold from messy results |
| 5 | 5.2 Redact before it leaves | `C#/Ch05-Lab5.2-Redact-Before-It-Leaves` | Redact and restore, and find the misses |
| 6 | 6.2 Read it both ways | `Python/Ch06-Lab6.2-Read-It-Both-Ways` | Clocks to UTC, typed dates without guessing |
| 6 | 6.3 Count every row | `C#/Ch06-Lab6.3-Count-Every-Row` | A pipeline step that loses nothing |
| 7 | 7.2 Twice is once | `C#/Ch07-Lab7.2-Twice-Is-Once` | Store first, apply once |
| 7 | 7.3 Pace it | `C#/Ch07-Lab7.3-Pace-It` | Limits, retries, a breaker, windows |
| 7 | 7.4 Half a file and a second send | `C#/Ch07-Lab7.4-Half-A-File` | A drop that is safe to retry |
| 8 | 8.2 Normalise and expand | `Python/Ch08-Lab8.2-Normalise-And-Expand` | Arabic folding and the desk's synonyms |
| 8 | 8.3 Filter, fuse, add the ruling | `Python/Ch08-Lab8.3-Filter-Fuse-Add-The-Ruling` | Filters, rank fusion, precedence |
| 8 | 8.4 A tool that only reads | `C#/Ch08-Lab8.4-A-Tool-That-Only-Reads` | Review and rewrite a model's tool |
| 9 | 9.2 Check exactly first | `Python/Ch09-Lab9.2-Check-Exactly-First` | Deterministic checks before any judge |
| 10 | 10.2 Rules in code | `C#/Ch10-Lab10.2-Rules-In-Code` | An agent's guard and its release job |
| 10 | 10.3 Data, not instructions | `Python/Ch10-Lab10.3-Data-Not-Instructions` | Flag instruction-like sentences |
| 11 | 11.2 Watch for an absence | `C#/Ch11-Lab11.2-Watch-For-An-Absence` | Health checks in working minutes |
| 11 | 11.3 Count adoption the way Abeer will | `Python/Ch11-Lab11.3-Count-Adoption` | Counts that cannot flatter |
| 12 | 12.2 The connector contract check | `C#/Ch12-Lab12.2-Connector-Contract-Check` | A contract check under two configurations |
| 13 | 13.2 From tracker to outcomes | `Python/Ch13-Lab13.2-From-Tracker-To-Outcomes` | Status by outcome, computed |
| 14 | 14.2 The coding stage | `C#/Ch14-Lab14.2-The-Coding-Stage` | The exercise you set candidates |
| 14 | 14.3 Calibration | `Python/Ch14-Lab14.3-Calibration` | Interviewer agreement |
| Project 1 | P1.1 The Nakhla engagement pack | `Python/P1-LabP1.1-Measure-The-Pilot` | The measurement script |
| Project 2 | P2.1 Nakhla's harm case | `Python/P2-LabP2.1-Check-Abeers-Sample` | Check a sample against a hand count |
| Project 2 | P2.2 The stale consignee | `C#/P2-LabP2.2-The-Stale-Consignee` | A guard and its tests |
| Final | F.2 The house file validator | `C#/F-LabF.2-House-File-Validator` | Validate configuration before release |
| Final | F.3 Bahariya's queue after a drop | `Python/F-LabF.3-Bahariyas-Queue` | Reconcile two records of one queue |

Every other lab, including every "Your turn: Souqly" lab and Chapter 14's "Your turn, your own career", is on
paper.

## Things that are the same in every lab

- **The pack is in the workbook.** Each lab's customer pack is printed there in full. Where a lab reads a table
  from the pack, the table is in the lab's folder too, as printed.
- **Nothing leaves your machine.** Fakes stand in for Rasikh's services, the ERP and every partner, and every
  address uses `.example`. That is a rule of the engagements as much as of the labs.
- **Times are a decision.** The ERP views are Cairo local time with no offset; Delta Line writes Gulf time unless an
  offset is given; the board stores UTC. Several labs are about exactly this.
- **A wrong number is worse than no number.** Many starters print a confident answer that is wrong. Find out why
  before you change the code.

## The engagement journal

Every lab ends with a decision note in your engagement journal: three lines in Part I (**Decision**, **Why**,
**Cost**), four from Part II on (add **Revisit when**). Keep them all in one file;
[`engagement-journal-template.md`](engagement-journal-template.md) is a start. In the projects you turn the best of
them into decision records.
