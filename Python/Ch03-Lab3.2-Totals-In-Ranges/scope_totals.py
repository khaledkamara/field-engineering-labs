# scope_totals.py  (starter)
import csv
from pathlib import Path

CAPACITY_WEEKS = 6.0

def weeks(value: str):
    """Return a float, or None when the estimate is '?'."""
    ...  # TODO

def summarise(rows, ids):
    """Return (best_total, realistic_total, unknown_ids)."""
    ...  # TODO: add what is known; collect ids with any '?'

rows = list(csv.DictReader(Path("requests.csv").open(encoding="utf-8")))
in_scope = {"R01", "R02"}  # TODO: your in list from Lab 3.1
