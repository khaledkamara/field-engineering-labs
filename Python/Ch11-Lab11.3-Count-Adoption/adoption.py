import csv
import io

DESK_DAYS = """clerk,sun,mon,tue,wed,thu
abeer,14,22,18,25,19
ragab,6,0,0,3,0
nesma,31,28,35,30,27
clerk4,12,15,0,11,14
clerk5,9,0,8,0,10
clerk6,17,20,16,0,0
clerk7,11,13,9,12,15
seasonal1,0,4,0,0,0
seasonal2,0,0,0,0,0
"""

ERP_BOOKINGS = """shipment_ref,booking_no,booked_on,status
NK-2861,DLF-89010,2027-12-12,booked
NK-2862,DLF-89011,2027-12-12,booked
NK-2863,DLF-89015,2027-12-12,rebooked
NK-2864,DLF-89018,2027-12-12,booked
NK-2865,DLF-89020,2027-12-12,booked
NK-2866,DLF-89024,2027-12-12,cancelled
NK-2867,DLF-89026,2027-12-12,booked
NK-2868,DLF-89029,2027-12-12,booked
NK-2863,DLF-89031,2027-12-13,booked
NK-2869,DLF-89033,2027-12-13,booked
NK-2870,DLF-89036,2027-12-13,booked
NK-2871,DLF-89038,2027-12-13,booked
NK-2872,DLF-89040,2027-12-13,booked
NK-2873,DLF-89041,2027-12-13,booked
NK-2874,DLF-89045,2027-12-13,booked
NK-2875,DLF-89047,2027-12-13,booked
"""

BOARD_REFS = """shipment_ref
NK-2858
NK-2861
NK-2863
NK-2864
NK-2865
NK-2866
nk-2868
NK-2869
NK-2871
NK-2872
"NK-2873 "
NK-2875
"""

desk = list(csv.DictReader(io.StringIO(DESK_DAYS)))
erp = list(csv.DictReader(io.StringIO(ERP_BOOKINGS)))
board = [r["shipment_ref"] for r in csv.DictReader(io.StringIO(BOARD_REFS))]

# The numbers as first written
active = sum(1 for r in desk if any(int(r[d]) > 0 for d in ("sun", "mon", "tue", "wed", "thu")))
share = len(board) / len(erp)
print(f"Active desk users: {active} of {len(desk)}")
print(f"Shipments on the board: {share:.0%}")

# TODO: active means board actions on at least 3 of the 5 working days
# TODO: count shipments from the ERP once each, leaving out those whose latest status is cancelled
# TODO: match board references to ERP references after normalising both
# TODO: list the ERP shipments that are not on the board, for Abeer
