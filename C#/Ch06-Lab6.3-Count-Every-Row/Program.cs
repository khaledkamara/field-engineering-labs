using System.Globalization;

// The header and the 19 rows of Lab 6.1, item 6 (not the two "replaces" rows), as the workbook asks.
var csv = """
    report_date,booking_no,shipper_ref,consignee,vessel,cutoff,status,replaces
    2027-01-11,DLF-BK-76102,NK-2661,AL WAHA TRADING CO.,MV Gulf Pearl,2027-01-19 12:00,CONFIRMED,
    2027-01-11,DLF-BK-76110,NK-2663,PT. SARI KURMA,MV Java Star,2027-01-20 14:00,CONFIRMED,
    2027-01-11,DLF-BK-76114,NK-2665,Kurma Emas Sdn. Bhd.,MV Straits Line,2027-01-21 18:00 +02:00,CONFIRMED,
    2027-01-11,DLF-BK-76121,NK-2667,Dattelhaus Nord GmbH,MV Elbe Bridge,2027-01-21 10:00,CONFIRMED,
    2027-01-11,DLF-BK-76125,NK-2668,NAJD FRESH,MV Red Sea Trader,2027-01-20 16:00,CONFIRMED,
    2027-01-18,DLF-BK-76102,NK-2661,AL WAHA TRADING CO.,MV Gulf Pearl,2027-01-19 12:00,CONFIRMED,
    2027-01-18,DLF-BK-76110,NK-2663,PT. SARI KURMA,MV Java Star,2027-01-20 14:00,CONFIRMED,
    2027-01-18,DLF-BK-76114,NK-2665,Kurma Emas Sdn. Bhd.,MV Straits Line,2027-01-21 18:00 +02:00,CONFIRMED,
    2027-01-18,DLF-BK-76121,NK-2667,Dattelhaus Nord GmbH,MV Elbe Bridge,2027-01-21 10:00,CONFIRMED,
    2027-01-18,DLF-BK-76125,NK-2668,NAJD FRESH,MV Red Sea Trader,2027-01-19 16:00,AMENDED,
    2027-01-18,DLF-BK-76130,NK-2670,Haven Dried Fruits Ltd,MV Channel Star,2027-01-22 12:00,CONFIRMED,
    2027-01-18,DLF-BK-76133,NK-2671,PT Sari Kurma,MV Lombok Bay,2027-01-20 20:00,CONFIRMED,
    2027-01-18,DLF-BK-76137,NK-2672,Al Waha Trading,MV Desert Rose,2027-01-21 16:00,CONFIRMED,
    2027-01-18,DLF-BK-76141,NK-2671,PT Sari Kurma,MV Surabaya Express,2027-01-23 20:00,CONFIRMED,
    2027-01-18,DLF-BK-76144,NK-2674,KURMA EMAS SDN BHD,MV Klang Spirit,2027-01-22 09:00,CONFIRMED,
    2027-01-18,DLF-BK-76146,NK-2675,Dattelhaus Nord GmbH,MV Weser Trader,2027-01-23 14:00,CONFIRMED,
    2027-01-18,DLF-BK-76150,NK-2676,Najd Fresh Trading LLC,MV Hejaz Star,2027-01-21 16:00,CANCELLED,
    2027-01-18,DLF-BK-76152,NK-2678,Al Waha Trading,MV Dammam Bay,2027-01-23 11:00,CONFIRMED,
    2027-01-18,DLF-BK-76155,NK-2679,Maison Oasis SARL,TBA,TBA,CONFIRMED,
    """;

string[] allowedStatus = ["CONFIRMED", "AMENDED", "CANCELLED"];
var steps = new List<StepCount>();
var setAside = new List<SetAside>();

List<TOut> Step<TIn, TOut>(string name, List<TIn> rowsIn,
                           Func<List<TIn>, (List<TOut> Kept, List<SetAside> Aside)> fn)
{
    var (kept, aside) = fn(rowsIn);
    steps.Add(new StepCount(name, rowsIn.Count, kept.Count, aside.Count));
    // TODO: stop the run if any row is neither kept nor set aside
    setAside.AddRange(aside);
    return kept;
}

static DateTimeOffset ParseCutoff(string text)
{
    if (DateTimeOffset.TryParseExact(text, "yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture,
                                     DateTimeStyles.None, out var marked))
        return marked.ToUniversalTime();
    if (DateTime.TryParseExact(text, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture,
                               DateTimeStyles.None, out var gulf))
        return new DateTimeOffset(gulf, TimeSpan.FromHours(4)).ToUniversalTime();   // Gulf time
    throw new PipelineStopped($"contract: cut-off '{text}' is not a time");
}

try
{
    var raw = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                 .Skip(1).ToList();

    var staged = Step<string, Booking>("staged", raw, rows =>
    {
        var kept = new List<Booking>();
        var aside = new List<SetAside>();
        foreach (var row in rows)
        {
            var f = row.Split(',');
            if (f.Length != 8)
                throw new PipelineStopped($"contract: {f.Length} fields, expected 8: {row}");
            if (!allowedStatus.Contains(f[6]))
                throw new PipelineStopped($"contract: status '{f[6]}' is not allowed: {row}");
            if (f[5] == "TBA") { aside.Add(new SetAside("staged", "no cut-off yet (TBA)", row)); continue; }
            kept.Add(new Booking(DateOnly.ParseExact(f[0], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                                 f[1], f[2], ParseCutoff(f[5]), f[6], f[7]));
        }
        return (kept, aside);
    });

    // TODO: keep only each booking's row from the latest report; set the others aside with a reason
    var latest = Step<Booking, Booking>("latest report", staged, rows => (rows, new List<SetAside>()));

    var measured = Step<Booking, Booking>("measured", latest, rows =>
    {
        var kept = new List<Booking>();
        var aside = new List<SetAside>();
        foreach (var b in rows)
        {
            if (b.Status == "CANCELLED") aside.Add(new SetAside("measured", "booking cancelled", b.BookingNo));
            else if (b.Replaces != "") aside.Add(new SetAside("measured", $"rebooking: {b.Replaces} missed its cut-off", b.BookingNo));
            else kept.Add(b);
        }
        return (kept, aside);
    });

    Console.WriteLine($"Bookings to measure: {measured.Count}");
    // TODO: print the data quality report: every step's counts, then set-aside rows by step and reason
}
catch (PipelineStopped e)
{
    Console.WriteLine($"STOPPED, nothing written downstream. {e.Message}");
    return 1;
}
return 0;

public sealed record Booking(DateOnly ReportDate, string BookingNo, string ShipperRef,
                             DateTimeOffset CutoffUtc, string Status, string Replaces);
public sealed record SetAside(string Step, string Reason, string Row);
public sealed record StepCount(string Name, int In, int Out, int Aside);
public sealed class PipelineStopped(string message) : Exception(message) { }
