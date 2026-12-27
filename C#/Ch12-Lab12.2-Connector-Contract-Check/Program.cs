// Program.cs (.NET 8 console app): Edge's contract check for one connector.
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

var events = new List<DlEvent>
{
    new("ev-9001", "DLF-90112", 1, "2028-01-20 09:15", "BOOKED"),
    new("ev-9002", "DLF-90112", 2, "2028-01-20 13:40", "CUTOFF 2028-01-24 18:00"),
    new("ev-9003", "DLF-90131", 1, "2028-01-20 23:30", "BOOKED"),
    new("ev-9002", "DLF-90112", 2, "2028-01-20 13:40", "CUTOFF 2028-01-24 18:00"),  // Delta Line repeats it
    new("ev-9004", "DLF-90131", 2, "2028-01-21 08:05", "VESSEL CHANGED"),
};

// The same connector code under two configurations.
var configs = new[]
{
    new ConnectorConfig("nakhla", "Asia/Dubai"),        // served by Delta Line's Dubai office
    new ConnectorConfig("test-riyadh", "Asia/Riyadh"),  // a test account served from a Saudi office
};

var checks = new (string Name, Func<ConnectorConfig, Task<string?>> Run)[]
{
    ("1 key survives a redelivery", c => KeysSurviveRedelivery(c)),
    ("2 times carry the configured zone", c => TimesCarryZone(c)),
    ("3 count matches distinct items", c => CountMatches(c)),
};

foreach (var config in configs)
    foreach (var (name, run) in checks)
    {
        var failure = await run(config);
        Console.WriteLine($"{config.Customer,-16} {name,-34} {failure ?? "pass"}");
    }

// Rule 1: an item the source delivers again keeps its key.
async Task<string?> KeysSurviveRedelivery(ConnectorConfig config)
{
    var source = new FakeDeltaLine(events);
    var first = await ReadAll(new DeltaLineConnector(source, config));  // nothing is acknowledged,
    var again = await ReadAll(new DeltaLineConnector(source, config));  // so everything comes again
    // TODO: null if both reads give the same set of keys, else how many keys changed
    return "FAIL: not written";
}

// Rule 2: a time with no zone in the source is read in the configured zone, never the server's.
async Task<string?> TimesCarryZone(ConnectorConfig config)
{
    var zone = TimeZoneInfo.FindSystemTimeZoneById(config.SourceZone);
    var items = await ReadAll(new DeltaLineConnector(new FakeDeltaLine(events), config));
    // TODO: null if every ArrivedAt equals InZone(its event's Created, zone) exactly, else how many do not
    return "FAIL: not written";
}

// Rule 3: the source's own count for a day equals the distinct items the connector gives for it.
async Task<string?> CountMatches(ConnectorConfig config)
{
    var connector = new DeltaLineConnector(new FakeDeltaLine(events), config);
    var items = await ReadAll(connector);
    var day = new DateOnly(2028, 1, 20);
    var distinct = items.Where(i => DateOnly.FromDateTime(i.ArrivedAt.DateTime) == day)
                        .Select(i => i.StableKey).Distinct().Count();
    var counted = await connector.CountAsync(day, CancellationToken.None);
    return counted == distinct ? null : $"FAIL: source counts {counted}, connector yields {distinct} distinct";
}

static async Task<List<SourceItem>> ReadAll(ISourceConnector connector)
{
    var items = new List<SourceItem>();
    await foreach (var item in connector.ReadSinceAsync(new Checkpoint(""), CancellationToken.None))
        items.Add(item);
    return items;
}

static DateTimeOffset InZone(string text, TimeZoneInfo zone)
{
    var local = DateTime.ParseExact(text, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    return new DateTimeOffset(local, zone.GetUtcOffset(local));
}

// ---- Published by the Edge core: the contract from the book's Chapter 12 ----
public interface ISourceConnector
{
    string SourceName { get; }
    IAsyncEnumerable<SourceItem> ReadSinceAsync(Checkpoint since, CancellationToken ct);
    Task<int> CountAsync(DateOnly day, CancellationToken ct);
}

public sealed record Checkpoint(string Value);

public sealed record SourceItem(string StableKey, DateTimeOffset ArrivedAt, string ContentType,
    ReadOnlyMemory<byte> Content, Checkpoint Next);

// ---- Configuration: data, one file per customer ----
public sealed record ConnectorConfig(string Customer, string SourceZone);

// ---- A stand-in for Delta Line's pull subscription ----
public sealed record DlEvent(string EventId, string BookingNo, int Sequence, string Created, string Body);
public sealed record DlDelivery(string Receipt, DlEvent Event);

public sealed class FakeDeltaLine(IReadOnlyList<DlEvent> events)
{
    int round;

    // Each pull hands out every unacknowledged event again, with a new receipt.
    public IReadOnlyList<DlDelivery> Pull()
    {
        round++;
        return events.Select((e, i) => new DlDelivery($"r{round}-{i + 1}", e)).ToList();
    }

    // Delta Line's own count of distinct events created on a day.
    public int CountForDay(DateOnly day) => events
        .Where(e => DateOnly.FromDateTime(DateTime.ParseExact(e.Created, "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture)) == day)
        .Select(e => e.EventId).Distinct().Count();
}

// ---- Nakhla's Delta Line connector, as Fady wrote it in 2027 ----
public sealed class DeltaLineConnector(FakeDeltaLine source, ConnectorConfig config) : ISourceConnector
{
    public string SourceName => "delta-line-events";

    public async IAsyncEnumerable<SourceItem> ReadSinceAsync(Checkpoint since,
        [EnumeratorCancellation] CancellationToken ct)
    {
        foreach (var d in source.Pull())
        {
            ct.ThrowIfCancellationRequested();
            var local = DateTime.ParseExact(d.Event.Created, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            yield return new SourceItem(
                StableKey: d.Receipt,                                         // we need it to acknowledge anyway
                ArrivedAt: new DateTimeOffset(local, TimeSpan.FromHours(4)),  // Delta Line is in Dubai
                ContentType: "text/plain",
                Content: Encoding.UTF8.GetBytes($"{d.Event.BookingNo}|{d.Event.Sequence}|{d.Event.Body}"),
                Next: new Checkpoint(d.Receipt));
            await Task.Yield();
        }
    }

    public Task<int> CountAsync(DateOnly day, CancellationToken ct) =>
        Task.FromResult(source.CountForDay(day));
}
