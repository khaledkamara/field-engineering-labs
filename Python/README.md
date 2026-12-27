# Python labs

The labs the workbook writes in Python: counting a baseline, reading dates and clocks, search and evaluation,
measurement and reconciliation. Each folder is one lab and runs on its own.

## What you need

- Python 3.10 or later.
- Only Lab 6.2 needs a package: `pip install -r requirements.txt` installs pandas (and, on Windows, the time zone
  data that `zoneinfo` needs there). Everything else is the standard library.

```bash
python -m venv .venv && . .venv/bin/activate      # Windows: .venv\Scripts\activate
pip install -r requirements.txt
cd Ch02-Lab2.3-Script-The-Baseline
python baseline.py
```

Run each script from inside its own folder, because it reads its data files from there.

## The labs

| Folder | Workbook lab | Script |
|---|---|---|
| `Ch02-Lab2.3-Script-The-Baseline` | 2.3 Script the baseline | `baseline.py` |
| `Ch03-Lab3.2-Totals-In-Ranges` | 3.2 Totals in ranges, unknowns apart | `scope_totals.py` |
| `Ch04-Lab4.3-Clean-Data-Lies` | 4.3 Clean data lies, in numbers | `threshold.py` |
| `Ch06-Lab6.2-Read-It-Both-Ways` | 6.2 Read it both ways | `dates.py` |
| `Ch08-Lab8.2-Normalise-And-Expand` | 8.2 Normalise and expand | `normaliser.py` |
| `Ch08-Lab8.3-Filter-Fuse-Add-The-Ruling` | 8.3 Filter, fuse, add the ruling | `fusion.py` |
| `Ch09-Lab9.2-Check-Exactly-First` | 9.2 Check exactly first | `checks.py` |
| `Ch10-Lab10.3-Data-Not-Instructions` | 10.3 Data, not instructions | `flagger.py` |
| `Ch11-Lab11.3-Count-Adoption` | 11.3 Count adoption the way Abeer will | `adoption.py` |
| `Ch13-Lab13.2-From-Tracker-To-Outcomes` | 13.2 From tracker to outcomes | `status.py` |
| `Ch14-Lab14.3-Calibration` | 14.3 Calibration | `calibration.py` |
| `P1-LabP1.1-Measure-The-Pilot` | P1.1 The Nakhla engagement pack (step 4) | `measure.py` |
| `P2-LabP2.1-Check-Abeers-Sample` | P2.1 Nakhla's harm case (step 6) | `check_sample.py` |
| `F-LabF.3-Bahariyas-Queue` | F.3 Bahariya's queue after a drop | `reconcile.py` |

Where the workbook asks you to save a pack's table as a file, the file is already in the folder, as printed.
