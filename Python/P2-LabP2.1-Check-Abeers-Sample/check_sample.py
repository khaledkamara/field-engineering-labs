import csv
from datetime import datetime, timedelta
from zoneinfo import ZoneInfo

CAIRO = ZoneInfo("Africa/Cairo")
GULF = ZoneInfo("Asia/Dubai")

def parse(text, zone):
    return datetime.strptime(text, "%Y-%m-%d %H:%M").replace(tzinfo=zone)

rows = list(csv.DictReader(open("check_sample.csv", encoding="utf-8")))
# TODO: stop if the same shipment and booking appear twice
on_time = 0
for r in rows:
    done = parse(r["set_complete_cairo"], CAIRO)
    # TODO: read the cut-off in Gulf time unless cutoff_tz says Cairo
    # TODO: count the shipment if done is at least 48 hours before the cut-off
print(f"Shipments: {len(rows)}")
print(f"Complete two days before cut-off: {on_time} ({on_time / len(rows):.1%})")
