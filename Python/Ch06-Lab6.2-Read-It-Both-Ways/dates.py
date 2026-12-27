import io
from datetime import date, datetime, timedelta, timezone
from zoneinfo import ZoneInfo
import pandas as pd

CAIRO = ZoneInfo("Africa/Cairo")             # includes Egypt's summer time
GULF = timezone(timedelta(hours=4))          # Delta Line's contract: UTC+4, no summer time
ARABIC_DIGITS = str.maketrans("٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹", "0123456789" * 2)

def erp_utc(text: str) -> datetime:
    """ERP view time: Cairo local, no offset."""
    return datetime.strptime(text.strip(), "%Y-%m-%d %H:%M").replace(tzinfo=CAIRO).astimezone(timezone.utc)

def cutoff_utc(text: str) -> datetime:
    """Delta Line cut-off: Gulf time unless an offset follows. Raises on anything else."""
    # TODO: try "%Y-%m-%d %H:%M %z" first, then "%Y-%m-%d %H:%M" in Gulf time
    # TODO: raise ValueError for anything else, TBA included
    raise NotImplementedError

def typed_date(text) -> tuple:
    """A date a clerk typed: (date or None, flag, every valid reading). Never chooses."""
    if not isinstance(text, str) or not text.strip():
        return None, "missing", set()
    t = text.strip().translate(ARABIC_DIGITS).split()[0].replace("-", "/").replace(".", "/")
    readings = set()
    for fmt in ("%Y/%m/%d", "%d/%m/%Y", "%m/%d/%Y"):
        try:
            readings.add(datetime.strptime(t, fmt).date())
        except ValueError:
            pass
    if len(readings) == 1:
        return next(iter(readings)), "ok", readings
    if len(readings) > 1:
        return None, "ambiguous", readings
    return None, "unreadable", readings

def settle(readings: set, booked: date, max_days: int = 30):
    """TODO: the one reading 0 to max_days after the ERP booking date, if exactly one fits."""
    raise NotImplementedError

ARCHIVE = """ship_ref,buyer_typed,docs_complete_typed,erp_book_dt,erp_cust
NK-2402,PT Sari Kurma,2026-11-19 10:00,2026-11-15,PTSK01
NK-2410,ساري كورما,21/11/2026 13:30,2026-11-16,PTSK01
NK-2415,Al Waha,11/23/2026 09:15,2026-11-17,AWT01
NK-2518,Kurma Emas,04/12/2026 11:00,2026-11-28,KEMS01
NK-2497,KURMA EMAS SDN BHD,12/01/2026 16:20,2026-11-26,KEMS01
NK-2530,Najd Fresh LLC,05/12/2026,2026-11-30,NJDF01
NK-2370,Al Waha Trading,11/12/2026 14:00,2026-11-11,AWT01
NK-2556,Haven,next Sun,2026-12-03,HVN01
NK-2606,PT. Sari Kurma,١٤/١٢/٢٠٢٦ ١٠:٠٠,2026-12-09,PTSK01
NK-2612,Najd Fresh,,2026-12-10,NJDF01
"""

df = pd.read_csv(io.StringIO(ARCHIVE), dtype=str, keep_default_na=False)
df["erp_book_dt"] = pd.to_datetime(df["erp_book_dt"]).dt.date
# TODO: add docs_complete and flag to every row, settling ambiguous ones with settle()
# TODO: print the count of each flag, and the median days from booking for usable rows
# TODO: the alias list: one row per (ERP buyer code, typed name), with a count
