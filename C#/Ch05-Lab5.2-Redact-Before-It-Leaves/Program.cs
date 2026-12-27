using System.Text.RegularExpressions;

string[] knownNames = ["PT Sari Kurma", "Pak Budi", "Al Waha Trading", "Abeer"];   // TODO: the rest
string[] messages =
[
    "Dear Abeer, please send the phyto for NK-2412 (container QZXU 776543 2) before Thursday. Our agent Pak Budi is waiting, +62 812 3456 7890. Regards, PT Sari Kurma",
    "Hi, invoice total shows USD 18,400 but our PO says 18,040 USD. Which is right? Faisal, faisal.h@alwahafoods.example",
    "السلام عليكم يا أستاذ رجب، شهادة الحلال لشحنة NK-2398 لسه؟ الحاج سليمان 01001234567",
    "Booking BKG2611ALX0093: cut-off moved to Tuesday 14:00. Containers QZXU7712093 and QZXU7712101.",
    "Haven Dried Fruits here. Please amend the health certificate: consignee address is now Havenstraat 12, Rotterdam.",
    "From now on please pay to IBAN AE07 0331 2345 6789 0123 456 and confirm by return. Al Waha Trading accounts",
]; // the six messages from the workbook (invented buyers and agents)

var redactor = new Redactor(knownNames);
foreach (var message in messages)
{
    var result = redactor.Redact(message);
    Console.WriteLine(result.Text);
    var restored = Redactor.Restore(result.Text, result.Map);
    Console.WriteLine(restored == message ? "  restore OK" : "  RESTORE FAILED");
}

public sealed record Redaction(string Text, IReadOnlyDictionary<string, string> Map);

public sealed class Redactor(IEnumerable<string> knownNames)
{
    private readonly List<(string Kind, Regex Pattern)> _rules = BuildRules(knownNames);

    private static List<(string, Regex)> BuildRules(IEnumerable<string> names)
    {
        var rules = new List<(string, Regex)> { ("EMAIL", new Regex(@"[\w.+-]+@[\w-]+(?:\.[\w-]+)+")) };
        var parts = names.OrderByDescending(n => n.Length).Select(Regex.Escape).ToArray();
        if (parts.Length > 0)
            rules.Add(("NAME", new Regex(@"\b(?:" + string.Join("|", parts) + @")\b", RegexOptions.IgnoreCase)));
        rules.Add(("SHIPMENT", new Regex(@"\bNK-\d{4}-\d{4}\b")));
        // TODO: CONTAINER (four letters, the last U, J or Z, then seven digits, spaces allowed)
        // TODO: AMOUNT (a currency before or after the number)
        // TODO: PHONE (+62 or 0062 style, and Egyptian mobiles 010, 011, 012, 015)
        return rules;
    }

    public Redaction Redact(string text)
    {
        var map = new Dictionary<string, string>();   // placeholder -> real value
        var seen = new Dictionary<string, string>();  // real value -> placeholder
        var counts = new Dictionary<string, int>();
        string Swap(string kind, string value)
        {
            if (seen.TryGetValue(value, out var existing)) return existing;
            counts[kind] = counts.GetValueOrDefault(kind) + 1;
            var placeholder = $"[{kind}_{counts[kind]}]";
            seen[value] = placeholder;
            map[placeholder] = value;
            return placeholder;
        }
        foreach (var (kind, pattern) in _rules)
            text = pattern.Replace(text, m => Swap(kind, m.Value));
        return new Redaction(text, map);
    }

    public static string Restore(string text, IReadOnlyDictionary<string, string> map) =>
        Regex.Replace(text, @"\[[A-Z]+_\d+\]", m => map.TryGetValue(m.Value, out var v) ? v : m.Value);
}
