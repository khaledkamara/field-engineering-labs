// Nakhla documents board: STARTER for Lab 4.1. Every record is synthetic.
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;

var app = WebApplication.Create(args);
app.UseDefaultFiles();
app.UseStaticFiles();

const double Threshold = 0.7;   // TODO 2: below this, the item goes to Check

// Stand-in for the ERP's read-only shipments view (synthetic), soonest vessel cut-off first
var ships = new List<Shipment>
{
    new("NK-2405", "PT Sari Kurma",          "ID", "55-210",   "CMAU4471820", "sari-kurma",      "Wed 18 Nov", []),
    new("NK-2408", "Al Waha Trading",        "AE", "PO-7713",  "MSKU7730918", "alwaha",          "Thu 19 Nov", []),
    new("NK-2410", "Najd Fresh",             "SA", "NF/26/118","MSKU7731205", "najdfresh",       "Thu 19 Nov", []),
    new("NK-2419", "PT Sari Kurma",          "ID", "55-231",   "CMAU4471933", "sari-kurma",      "Fri 20 Nov", []),
    new("NK-2411", "Haven Dried Fruits",     "NL", "PO-3390",  "TGHU5512093", "haven-dried",     "Sun 22 Nov", ["HEALTH"]),
    new("NK-2414", "Dattelhaus Nord",        "DE", "NM-4410",  "HLXU2209381", "dattelhaus",      "Mon 23 Nov", ["HEALTH", "FORM"]),
    new("NK-2412", "Kurma Emas",             "MY", "TE-0912",  "OOLU8830147", "kurma-emas",      "Tue 24 Nov", []),
    new("NK-2416", "Al Sadu Stores",         "KW", "AS-77",    "MSCU6610042", "alsadu",          "Thu 26 Nov", []),
};

// Checklist rules: by destination, plus each buyer's extras
string[] Required(Shipment s) => s.Country switch
{
    "ID" or "MY" => ["INVPL", "CO", "PHYTO", "HALAL", .. s.Extra],
    _            => ["INVPL", "CO", "PHYTO", .. s.Extra],
};

var docs = new Dictionary<(string, string), string>();      // (ref, doc) -> received | amend
foreach (var s in ships.Where(s => s.Ref != "NK-2419"))
    docs[(s.Ref, "INVPL")] = "received";                       // invoices the ERP has issued
var items = new List<Item>();
var inbox = LoadCsv("messages.csv");

app.MapPost("/inbox/all", () => { while (inbox.Count > 0) Process(inbox.Dequeue()); return items; });
app.MapGet("/board", () => ships.Select(s => new
{
    s.Ref, s.Buyer, s.Country, s.Cutoff,
    Docs = Required(s).ToDictionary(d => d, d => docs.GetValueOrDefault((s.Ref, d), "missing")),
}));
app.MapGet("/items", () => items);
// TODO 2: POST /items/{id}/confirm   (a named clerk confirms or corrects the best guess)
// TODO 3: POST /items/{id}/send      (a named clerk approves a draft; nothing really leaves)
app.Run();

Item Process(Message m)
{
    var r = FakeReader.Read(m, ships);
    var it = new Item(m.Id, m.From, $"{m.Subject} | {m.Body} [{m.Attachment}]", r.Kind, r.Doc, r.Ref, r.Confidence, r.Note);
    items.Add(it);
    Apply(it);                  // TODO 2: only when the reader is sure; otherwise State = "check"
    return it;
}

void Apply(Item it)
{
    if (it.Ref is null) return;
    if (it.Kind == "doc" && it.Doc is not null) docs[(it.Ref, it.Doc)] = "received";
    if (it.Kind == "amendment") docs[(it.Ref, it.Doc ?? "INVPL")] = "amend";
    // TODO 3: for a status question, draft a reply under Abeer's four rules (State = "draft" or "person")
}

Queue<Message> LoadCsv(string path)
{
    using var p = new TextFieldParser(path) { HasFieldsEnclosedInQuotes = true };
    p.SetDelimiters(",");
    p.ReadFields();                                            // header
    var q = new Queue<Message>();
    while (!p.EndOfData && p.ReadFields() is { } f)
        q.Enqueue(new Message(f[0], f[1], f[2], f[3], f[4], f[5]));
    return q;
}

static class FakeReader   // stands in for Rasikh's extraction and classification service
{
    static readonly (string Doc, string Pattern)[] DocWords =
    [
        ("CO", "certificate of origin|شهادة المنشأ"), ("PHYTO", "phyto|الصحة النباتية"),
        ("HALAL", "halal|حلال"), ("HEALTH", "health cert|الشهادة الصحية"),
        ("INVPL", "invoice|packing list|الفاتورة"),
    ];

    public static Reading Read(Message m, List<Shipment> ships)
    {
        var text = $"{m.Subject} {m.Body}";
        var doc = DocWords.FirstOrDefault(d => Has(text, d.Pattern)).Doc;
        var issuer = Has(m.From, "chamber|quarantine|halal|vet");
        var kind =
            !issuer && Has(text, "amend|wrong|corrected") ? "amendment" :
            doc is not null && m.Attachment.EndsWith(".pdf") ? "doc" :
            Has(text, @"where|status|update|ready|\?|موقف|إفادتنا|lessa") ? "status" : "other";

        // Only our own reference, written exactly. TODO 1: other spellings, the buyer's PO
        // or container, the sender; a confidence for each; several matches; nothing readable.
        var hit = ships.FirstOrDefault(s => text.Contains(s.Ref));
        return hit is null ? new(kind, doc, null, 0, "no match") : new(kind, doc, hit.Ref, 0.9, "matched by our reference");
    }

    static bool Has(string s, string pattern) => Regex.IsMatch(s, pattern, RegexOptions.IgnoreCase);
}

record Shipment(string Ref, string Buyer, string Country, string Po, string Container, string Domain, string Cutoff, string[] Extra);
record Message(string Id, string Received, string From, string Subject, string Body, string Attachment);
record Reading(string Kind, string? Doc, string? Ref, double Confidence, string Note);

class Item(string msgId, string from, string text, string kind, string? doc, string? @ref, double confidence, string note)
{
    public string MsgId => msgId; public string From => from; public string Text => text; public string? Doc => doc;
    public string Kind { get; set; } = kind;
    public string? Ref { get; set; } = @ref;
    public double Confidence { get; set; } = confidence;
    public string Note { get; set; } = note;
    public string State { get; set; } = "auto";
    public string? Draft { get; set; }
    public string? DoneBy { get; set; }
}
