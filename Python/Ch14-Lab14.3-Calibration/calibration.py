import csv, io
from collections import defaultdict

DATA = """candidate,stage,attribute,you,kamal
S1,decomposition,real problem,3,3
S1,decomposition,people,3,3
S1,decomposition,parts and order,2,2
S1,decomposition,risks said aloud,3,2
S1,coding,idempotency key,4,4
S1,coding,what is retried,3,3
S1,coding,giving up,3,3
S1,coding,decisions aloud,3,3
S2,decomposition,real problem,2,3
S2,decomposition,people,4,4
S2,decomposition,parts and order,3,3
S2,decomposition,risks said aloud,4,2
S2,coding,idempotency key,2,2
S2,coding,what is retried,3,3
S2,coding,giving up,2,2
S2,coding,decisions aloud,3,4
"""
LEVELS = {1: "poor", 2: "borderline", 3: "solid", 4: "outstanding"}
rows = list(csv.DictReader(io.StringIO(DATA)))

exact = within_one = largest = total_diff = 0
by_attribute = defaultdict(int)
for r in rows:
    you, kamal = int(r["you"]), int(r["kamal"])
    # TODO: count exact agreements, agreements within one level, the largest difference,
    #       and the sum of (you - kamal); count each disagreeing (stage, attribute)
    # TODO: print each disagreement with both levels in words

share = exact / len(rows)
print(f"Exact agreement: {exact} of {len(rows)} ({share:.0%}); within one level: {within_one}; largest difference: {largest}")
print(f"Your levels minus Kamal's, on average: {total_diff / len(rows):+.2f}")
# TODO: list the attributes to rewrite, most disagreements first
# TODO: the verdict, by the field lead's test
