import pandas as pd

df = pd.read_csv("docs_tracker_sample.csv", dtype=str)
print("rows in file:", len(df))
# TODO 1: one row per shipment reference
# TODO 2: leave out cancelled shipments
# TODO 3: parse booked, docs_complete, dispatched (look: two formats)
# TODO 4: median days booked to docs_complete; count the open ones
# TODO 5: share of dispatched shipments amended (Y, yes, Y (2), n, blanks)
# TODO 6: missed cut-offs flagged in the tracker
