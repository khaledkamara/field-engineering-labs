import re
import unicodedata

DIACRITICS = re.compile(r"[\u064B-\u0652\u0670]")   # short vowels, tanween, shadda, sukun, dagger alef
TATWEEL = "\u0640"
LETTERS = str.maketrans({
    "أ": "ا", "إ": "ا", "آ": "ا", "ٱ": "ا",
    # TODO: alef maqsura, ta marbuta, hamza on waw and on ya
})
# TODO: DIGITS, mapping Arabic-Indic and Persian digits to 0 to 9
PUNCT = re.compile(r"[؟?،,؛;:!()\[\]\"'/\-]")

def normalise(text: str) -> str:
    text = unicodedata.normalize("NFKC", text)
    text = DIACRITICS.sub("", text).replace(TATWEEL, "")
    text = text.translate(LETTERS)          # TODO: and the digits
    text = PUNCT.sub(" ", text)
    return re.sub(r"\s+", " ", text).strip().lower()

SYNONYMS = {                                 # the desk's word -> the documents' words
    "فيتو": ["شهادة الصحة النباتية", "phytosanitary certificate"],
    "phyto": ["phytosanitary certificate", "شهادة الصحة النباتية"],
    # TODO: the rest, from the twelve questions in Lab 8.1
}

def _pattern(key: str) -> re.Pattern:
    k = re.escape(normalise(key))
    # TODO: an Arabic key should also match with the article ال in front
    return re.compile(r"(?<!\S)" + k + r"(?!\S)")

PATTERNS = [(_pattern(k), v) for k, v in SYNONYMS.items()]

def expand(question: str) -> tuple[str, list[str]]:
    q = normalise(question)
    added: list[str] = []
    for pattern, terms in PATTERNS:
        if pattern.search(q):
            added += [normalise(t) for t in terms if normalise(t) not in added]
    return (q + " " + " ".join(added)).strip(), added

assert normalise("الإحالَة") == normalise("الاحاله")
assert normalise("منشور رقم ١٤ لسنة ٢٠٢٥") == "منشور رقم 14 لسنه 2025"
for q in ["الأوريجين محتاج الفاتورة مختومة ولا لأ؟",
          "الفيتو بتاع ماليزيا لازم يتعمل قبل التحميل بكام يوم؟",
          "الكت اوف بتاع Delta Line يوم الخميس بيبقى الساعة كام؟",
          "الكونسايني في الهيلث لازم زي الفاتورة؟"]:
    print(expand(q)[1])
