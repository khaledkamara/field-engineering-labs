import csv, statistics
from datetime import datetime

def days(a, b):
    fmt = "%Y-%m-%d %H:%M"
    return (datetime.strptime(b, fmt) - datetime.strptime(a, fmt)).total_seconds() / 86400

rows = list(csv.DictReader(open("shipments_w7_w12.csv", encoding="utf-8")))
durations = [days(r["booked_at"], r["set_complete_at"]) for r in rows]
print(f"Shipments: {len(rows)}")
print(f"Median booking to complete set: {statistics.median(durations):.1f} days")
# TODO: share with amended_after_dispatch == "1"
# TODO: missed cut-offs, and scaled to 8 weeks
