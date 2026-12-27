import csv, io
from datetime import date

TASKS = """id,workstream,outcomes,task,hours,done,finish,waits_on,waits_by
T01,Portal build,O1,Buyer sign-in,60,yes,,,
T02,Portal build,O1,Shipment list and status page,90,yes,,,
T03,Portal build,O2,Final copy download,30,yes,,,
T04,Edge push,O1,Status summary every 15 minutes,70,yes,,,
T05,Edge push,O2,Final PDFs after Abeer's approval,30,yes,,,
T06,Testing,O1;O2,Ownership check on every route (finding S-1),24,no,2028-05-14,Wessam's retest,2028-05-11
T07,Certificate reading,O1,Read the new halal layout,40,no,2028-05-17,,
T08,Certificate reading,O1,Abeer signs the reading on the new layout,8,no,2028-05-24,Abeer's sign-off,2028-05-24
T09,Vessel tracking,O3,Switch to Delta Line API v3,16,no,2028-06-01,Delta Line v3 (Mr. Khalil),2028-06-01
T10,Vessel tracking,O3,Arrival times on the shipment page,30,yes,,,
T11,Onboarding,O1,Accounts for 30 buyers,10,yes,,,
T12,Onboarding,O1,Welcome email with sign-in steps,6,no,2028-05-14,Mr. Hamed approves the wording,2028-05-11
T13,Onboarding,O4,Desk replies to status questions with a portal link,8,no,2028-05-31,,
T14,Measurement,O4,Weekly count of status questions,12,yes,,,
T15,Testing,O1;O2,End-to-end test with two preview buyers,20,yes,,,
T16,Testing,O2,Download test at 30 buyers,8,yes,,,
"""

OUTCOMES = [  # id, the sponsor's words, owner, promised in public?, promised date
    ("O1", "All 30 buyers see their own shipments' document status", "Mr. Hamed", True, date(2028, 5, 15)),
    ("O2", "Buyers download final copies", "Mr. Hamed", True, date(2028, 5, 15)),
    ("O3", "Vessel arrival times from Delta Line", "Mr. Hamed", True, date(2028, 5, 15)),
    ("O4", "Status questions to the desk halved by the end of June", "Eng. Sara", False, date(2028, 6, 30)),
]

RANK = {"GREEN": 0, "AMBER": 1, "RED": 2}

tasks = list(csv.DictReader(io.StringIO(TASKS)))
for t in tasks:
    t["hours"] = int(t["hours"])
    t["done"] = t["done"] == "yes"
    t["finish"] = date.fromisoformat(t["finish"]) if t["finish"] else None
    t["outcomes"] = t["outcomes"].split(";")

# The activity view: the report that went out last Thursday.
print("Activity view")
streams = {}
for t in tasks:
    s = streams.setdefault(t["workstream"], [0, 0])
    s[1] += t["hours"]
    if t["done"]:
        s[0] += t["hours"]
for name, (done, total) in streams.items():
    print(f"  {name:20} {done:4}/{total:<4} hours  {round(done * 100 / total):3}%")
done_all = sum(s[0] for s in streams.values())
total_all = sum(s[1] for s in streams.values())
print(f"  {'All':20} {done_all:4}/{total_all:<4} hours  {round(done_all * 100 / total_all):3}%")

def status(oid, promised):
    open_tasks = [t for t in tasks if oid in t["outcomes"] and not t["done"]]
    late = []    # TODO: open tasks that finish after the promised date
    waits = []   # TODO: open tasks, not late, that wait on a named decision or event
    colour = "GREEN"
    # TODO: RED if any task is late; AMBER if none is late but some task waits; else GREEN
    return colour, late, waits

print("\nOutcome view")
overall = "GREEN"
for oid, words, owner, public, promised in OUTCOMES:
    colour, late, waits = status(oid, promised)
    print(f"  {oid} {colour:5} {words} ({owner}, {promised})")
    if late:
        print("           late: " + "; ".join(f"{t['id']} {t['task']} ({t['finish']})" for t in late))
    if waits:
        print("        only if: " + "; ".join(f"{t['waits_on']} by {t['waits_by']}" for t in waits))
    # TODO: the overall colour is the worst colour of any outcome promised in public
print(f"  Overall: {overall} (worst outcome promised in public)")
