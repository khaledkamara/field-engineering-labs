import re

CURRENT = {"DEST-SA": "v4", "BUY-DHN": "v3", "HAL-MY": "v2",
           "PROC-07": "v5", "BUY-PTSK": "v2"}

ITEMS = [
    {"id": "Q017", "category": "destination", "high_risk": True, "answerable": True,
     "question": "Which documents does a shipment to Saudi Arabia need?",
     "key_facts": ["certificate of origin", "phytosanitary certificate"],
     "answer": {"not_found": False,
                "text": "A shipment to Saudi Arabia needs the commercial invoice, the packing list, "
                        "a certificate of origin and a phytosanitary certificate.",
                "citations": [{"doc": "DEST-SA", "version": "v4",
                               "quote": "certificate of origin and phytosanitary certificate",
                               "page_text": "Required for every shipment: commercial invoice, packing list, "
                                            "certificate of origin and phytosanitary certificate."}]}},
    {"id": "Q044", "category": "buyer", "high_risk": True, "answerable": True,
     "question": "Does Dattelhaus Nord want the health certificate number on the invoice?",
     "key_facts": ["health certificate number", "invoice"],
     "answer": {"not_found": False,
                "text": "No. Dattelhaus Nord asks only for the health certificate itself, not its number on the invoice.",
                "citations": [{"doc": "BUY-DHN", "version": "v2",
                               "quote": "a copy of the health certificate",
                               "page_text": "Supplier sends a copy of the health certificate with the documents."}]}},
    {"id": "Q061", "category": "halal", "high_risk": True, "answerable": True,
     "question": "Which halal body does Kurma Emas accept?",
     "key_facts": ["Malaysian body"],
     "answer": {"not_found": False,
                "text": "Kurma Emas accepts a certificate from the Malaysian body or the Indonesian body.",
                "citations": [{"doc": "HAL-MY", "version": "v2",
                               "quote": "the Malaysian body or the Indonesian body",
                               "page_text": "Only certificates issued by the Malaysian body are accepted."}]}},
    {"id": "Q090", "category": "procedure", "high_risk": False, "answerable": True,
     "question": "Who signs the certificate of origin application?",
     "key_facts": ["Abeer", "e-signature"],
     "answer": {"not_found": False,
                "text": "Abeer signs it with the company e-signature token.",
                "citations": []}},
    {"id": "Q102", "category": "procedure", "high_risk": False, "answerable": True,
     "question": "إمتى بنبعت نسخ المستندات للمشتري بعد الشحن؟",
     "key_facts": ["two working days"],
     "answer": {"not_found": False,
                "text": "Within two working days of the vessel's departure, by email from Exports.",
                "citations": [{"doc": "PROC-07", "version": "v5",
                               "quote": "within two working days",
                               "page_text": "Copies go to the buyer within two working days of departure."}]}},
    {"id": "Q131", "category": "not_in_library", "high_risk": False, "answerable": False,
     "question": "What does Turkey require for dates?",
     "key_facts": [],
     "answer": {"not_found": True, "text": "This is not in the library. Please ask Ragab.", "citations": []}},
    {"id": "Q138", "category": "not_in_library", "high_risk": False, "answerable": False,
     "question": "Does Haven Dried Fruits need a health certificate from 2028?",
     "key_facts": [],
     "answer": {"not_found": False,
                "text": "Yes, from 2028 Haven Dried Fruits will need a health certificate.",
                "citations": [{"doc": "PROC-07", "version": "v5", "quote": "health certificate",
                               "page_text": "Attach the health certificate where the destination sheet asks for it."}]}},
    {"id": "Q150", "category": "buyer", "high_risk": True, "answerable": True,
     "question": "بي تي ساري كورما عايزين شهادة الحلال أصل ولا صورة؟",
     "key_facts": ["شهادة الحلال", "الأصل"],
     "answer": {"not_found": False,
                "text": "PT Sari Kurma يطلبون شهاده الحلال بالاصل مع المستندات، ولا تقبل صورة.",
                "citations": [{"doc": "BUY-PTSK", "version": "v2",
                               "quote": "شهادة الحلال بالأصل",
                               "page_text": "يرسل المورد شهادة الحلال بالأصل مع المستندات، ولا تقبل الصورة."}]}},
    {"id": "Q163", "category": "destination", "high_risk": True, "answerable": True,
     "question": "Which documents does Kuwait need for retail packs?",
     "key_facts": ["certificate of origin", "health certificate"],
     "answer": {"not_found": False,
                "text": "Kuwait needs a certificate of origin and a phytosanitary certificate.",
                "citations": [{"doc": "DEST-SA", "version": "v4",
                               "quote": "certificate of origin and phytosanitary certificate",
                               "page_text": "Required for every shipment: commercial invoice, packing list, "
                                            "certificate of origin and phytosanitary certificate."}]}},
]

def normalise(text):
    text = text.lower()
    text = re.sub(r"[\u064B-\u0652\u0640]", "", text)   # Arabic diacritics and tatweel
    # TODO: make أ إ آ match ا, ة match ه, and ى match ي
    return re.sub(r"\s+", " ", text).strip()

def language(text):
    arabic = len(re.findall(r"[\u0600-\u06FF]", text))
    latin = len(re.findall(r"[A-Za-z]", text))
    if arabic and latin and min(arabic, latin) / (arabic + latin) > 0.3:
        return "mixed"
    return "ar" if arabic > latin else "en"

def facts_present(item, ans):
    # TODO: True only if every key fact appears in the normalised answer
    return True

def rule_checks(item, ans):
    if not item["answerable"]:
        return "correctly_refused" if ans["not_found"] else "wrong"
    if ans["not_found"]:
        return "wrongly_refused"
    if not ans["citations"]:
        return "correct_uncited" if facts_present(item, ans) else "wrong"
    for c in ans["citations"]:
        pass   # TODO: "wrong" if the cited version is not current, or the quote is not on the page
    # TODO: "partly_right" if the answer is not in the question's language (a mixed question accepts either)
    return "pass" if facts_present(item, ans) else "partly_right"

for item in ITEMS:
    grade = rule_checks(item, item["answer"])
    critical = item["high_risk"] and grade in ("wrong", "partly_right")
    print(f'{item["id"]}  {grade:<18} {"CRITICAL" if critical else ""}')
