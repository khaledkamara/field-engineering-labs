import csv, io

# Rehearsal results: the reader's confidence, and whether its guess was right (1) or wrong (0)
CLEAN = [(0.95, True)] * 10 + [(0.92, True)] * 9 + [(0.91, False)]   # 20 messages made from our categories
MESSY = """conf,correct
0.95,1
0.93,1
0.92,1
0.91,1
0.90,1
0.90,1
0.88,1
0.86,0
0.85,1
0.84,1
0.80,1
0.78,0
0.74,1
0.71,1
0.66,0
0.62,1
0.60,0
0.55,0
0.45,0
0.30,0"""

def load(text):
    return [(float(r["conf"]), r["correct"] == "1") for r in csv.DictReader(io.StringIO(text))]

messy = load(MESSY)

def at(rows, threshold):
    # TODO: return (how many go to Check, how many wrong guesses are acted on automatically)
    return 0, 0

for name, rows in (("clean", CLEAN), ("messy", messy)):
    right = sum(ok for _, ok in rows)
    print(f"{name}: {right}/{len(rows)} right ({right / len(rows):.0%})")

for t in (0.6, 0.7, 0.8, 0.9):
    check, slipped = at(messy, t)
    print(f"threshold {t:.1f}: to Check {check} ({check / len(messy):.0%}), wrong but automatic {slipped}")
