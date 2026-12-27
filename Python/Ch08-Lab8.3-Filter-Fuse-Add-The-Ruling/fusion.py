CHUNKS = {
    "C1":  {"doc": "Indonesia destination rules", "version": "v4",   "status": "current",    "country": "ID",  "buyer": None,     "kind": "destination"},
    "C2":  {"doc": "Indonesia destination rules", "version": "v3",   "status": "superseded", "country": "ID",  "buyer": None,     "kind": "destination"},
    "C3":  {"doc": "PT Sari Kurma requirements",  "version": "v2",   "status": "current",    "country": "ID",  "buyer": "PTSK01", "kind": "buyer"},
    "C4":  {"doc": "Malaysia destination rules",  "version": "v2",   "status": "current",    "country": "MY",  "buyer": None,     "kind": "destination"},
    "C5":  {"doc": "Kurma Emas requirements",     "version": "v1",   "status": "current",    "country": "MY",  "buyer": "KEMS01", "kind": "buyer"},
    "C6":  {"doc": "Halal body A letter",         "version": "2027", "status": "current",    "country": "ALL", "buyer": None,     "kind": "halal"},
    "C7":  {"doc": "Halal body A letter",         "version": "2026", "status": "archived",   "country": "ALL", "buyer": None,     "kind": "halal"},
    "C8":  {"doc": "Desk procedure 1, s1.4",      "version": "v3",   "status": "current",    "country": "ALL", "buyer": None,     "kind": "procedure"},
    "C9":  {"doc": "Germany and EU rules",        "version": "v2",   "status": "current",    "country": "DE",  "buyer": None,     "kind": "destination"},
    "C10": {"doc": "Indonesia destination rules", "version": "v4",   "status": "current",    "country": "ID",  "buyer": None,     "kind": "destination"},
}
KEYWORD = ["C2", "C4", "C1", "C7", "C10", "C3", "C6", "C5"]   # best first
VECTOR  = ["C3", "C5", "C1", "C2", "C6", "C4", "C8", "C9"]
PRECEDENCE = "C8"

def allowed(cid: str, country: str, buyer: str | None) -> bool:
    # TODO: current only; this country or ALL; this buyer or no buyer
    ...

def rrf(lists: list[list[str]], k: int = 60) -> list[tuple[str, float]]:
    # TODO: score = sum of 1 / (k + rank), rank counted from 1; best first
    ...

def search(country: str, buyer: str | None, top: int = 3, use_filters: bool = True) -> list[str]:
    lists = [KEYWORD, VECTOR]
    if use_filters:
        lists = [[c for c in ranked if allowed(c, country, buyer)] for ranked in lists]
    fused = [cid for cid, _ in rrf(lists)][:top]
    # TODO: if fused holds a destination chunk and a buyer chunk, append PRECEDENCE (once)
    return fused

print(search("ID", "PTSK01"))
print(search("ID", "PTSK01", use_filters=False))
