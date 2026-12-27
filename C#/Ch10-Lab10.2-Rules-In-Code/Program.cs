// Program.cs (.NET 8 console app). All times are Cairo local time.
var now = new DateTime(2027, 9, 12, 9, 0, 0);
var flags = new Dictionary<string, bool> { ["inspection-agent"] = true };

var shipments = new Dictionary<string, Shipment>
{
    ["NK-2731"] = new("NK-2731", "SIWA-A", new DateTime(2027, 9, 24, 18, 0, 0), true),
    ["NK-2732"] = new("NK-2732", "SIWA-B", new DateTime(2027, 9, 20, 16, 0, 0), true),
    ["NK-2733"] = new("NK-2733", "SIWA-A", new DateTime(2027, 9, 27, 15, 0, 0), true),
    ["NK-2735"] = new("NK-2735", "SIWA-A", new DateTime(2027, 9, 28, 12, 0, 0), true),
};

var bookings = new List<Booking>
{
    new("B-101", "NK-2732", "SIWA-B", new DateTime(2027, 9, 14, 8, 0, 0),  ByAgent: true,  Confirmed: false),
    new("B-102", "NK-2721", "SIWA-A", new DateTime(2027, 9, 16, 8, 0, 0),  ByAgent: true,  Confirmed: true),
    new("B-103", "NK-2722", "SIWA-B", new DateTime(2027, 9, 16, 12, 0, 0), ByAgent: true,  Confirmed: false),
    new("B-104", "NK-2723", "SIWA-A", new DateTime(2027, 9, 16, 14, 0, 0), ByAgent: true,  Confirmed: false),
    new("B-105", "NK-2719", "SIWA-B", new DateTime(2027, 9, 16, 8, 0, 0),  ByAgent: false, Confirmed: true),
};

BookingRequest[] requests =
[
    new("NK-2731", "SIWA-A", new DateTime(2027, 9, 16, 10, 0, 0)),
    new("NK-2731", "SIWA-A", new DateTime(2027, 9, 16, 10, 0, 0)),   // the same request again
    new("NK-2732", "SIWA-B", new DateTime(2027, 9, 15, 10, 0, 0)),
    new("NK-2733", "SIWA-B", new DateTime(2027, 9, 19, 10, 0, 0)),
    new("NK-2733", "SIWA-A", new DateTime(2027, 9, 13, 10, 0, 0)),
    new("NK-2733", "SIWA-A", new DateTime(2027, 9, 25, 10, 0, 0)),
    new("NK-2735", "SIWA-A", new DateTime(2027, 9, 16, 12, 0, 0)),
    new("NK-2799", "SIWA-A", new DateTime(2027, 9, 17, 10, 0, 0)),
];

var guard = new InspectionGuard(shipments, bookings, flags);
var made = 0;
foreach (var r in requests)
{
    var result = guard.Check(r, now);
    if (result.Kind == "Allow")
        bookings.Add(new Booking($"A-{++made}", r.ShipmentRef, r.House, r.SlotStart, true, false));
    Console.WriteLine($"{r.ShipmentRef} {r.SlotStart:yyyy-MM-dd HH:mm} {r.House}: {result}");
}
foreach (var b in guard.DueForRelease(now))
    Console.WriteLine($"Release {b.Id} ({b.ShipmentRef}, {b.SlotStart:yyyy-MM-dd HH:mm}): " +
                      "not confirmed by a clerk 48 hours before the slot");

public sealed record Shipment(string Ref, string House, DateTime CutOff, bool IsOpen);
public sealed record Booking(string Id, string ShipmentRef, string House, DateTime SlotStart,
    bool ByAgent, bool Confirmed, bool Active = true);
public sealed record BookingRequest(string ShipmentRef, string House, DateTime SlotStart);

public sealed record GuardResult(string Kind, string Reason = "")
{
    public static GuardResult Allow() => new("Allow");
    public static GuardResult Existing(string id) => new("Existing", id);
    public static GuardResult Deny(string reason) => new("Deny", reason);
    public override string ToString() => Reason == "" ? Kind : $"{Kind}: {Reason}";
}

public sealed class InspectionGuard(
    IReadOnlyDictionary<string, Shipment> shipments,
    List<Booking> bookings,
    IReadOnlyDictionary<string, bool> flags)
{
    public const int AgentDailyLimit = 4;   // the authority allows 6 per exporter per day
    static readonly TimeSpan MinLead = TimeSpan.FromHours(72);
    static readonly TimeSpan CutOffMargin = TimeSpan.FromDays(3);
    static readonly TimeSpan ConfirmBy = TimeSpan.FromHours(48);

    public GuardResult Check(BookingRequest req, DateTime now)
    {
        if (!flags.GetValueOrDefault("inspection-agent"))
            return GuardResult.Deny("agent switched off");
        if (!shipments.TryGetValue(req.ShipmentRef, out var s) || !s.IsOpen)
            return GuardResult.Deny("shipment not found or not open");

        // One active booking per shipment: the shipment is the idempotency key.
        var active = bookings.FirstOrDefault(b => b.Active && b.ShipmentRef == req.ShipmentRef);
        if (active is not null)
            return active.SlotStart == req.SlotStart && active.House == req.House
                ? GuardResult.Existing(active.Id)
                : GuardResult.Deny($"shipment already has an active booking ({active.Id})");

        // TODO: the packing house must be the one in the ERP
        // TODO: the slot must start at least 72 hours from now
        // TODO: the inspection must be at least 3 days before the vessel cut-off
        // TODO: at most 4 active agent bookings at Siwa on the slot's day

        return GuardResult.Allow();
    }

    // TODO: agent bookings, still active and unconfirmed, whose slot starts within 48 hours
    public IEnumerable<Booking> DueForRelease(DateTime now) => Enumerable.Empty<Booking>();
}
