import csv
from collections import Counter
from datetime import datetime

def t(text):
    fmt = "%Y-%m-%d %H:%M:%S" if text.count(":") == 2 else "%Y-%m-%d %H:%M"
    return datetime.strptime(text, fmt)

queue = list(csv.DictReader(open("house_queue.csv", encoding="utf-8")))
received = list(csv.DictReader(open("vm_received.csv", encoding="utf-8")))
queued = {r["idempotency_key"]: r for r in queue}
assert len(queued) == len(queue), "one key queued twice"

accepted = Counter(r["idempotency_key"] for r in received if r["result"] == "accepted")
# TODO 1: the repeats (already_have) and the rejections, with their reasons
# TODO 2: keys accepted twice (a real duplicate), keys queued but never received, keys the house never queued
# TODO 3: the longest wait from queued_at to the VM's first receipt, and its lot
