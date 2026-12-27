// Program.cs (.NET 8 console app). All times are Cairo local time.
var desk = new DeskCalendar(new TimeOnly(8, 0), new TimeOnly(17, 0),
    [DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday]);
var mailCheck = new MailFlowCheck(desk, QuietLimitMinutes: 30);

MailCase[] cases =
[
    new("A", LastRead: new(2027, 12, 9, 14, 55, 0), MailboxCount: 12, StoredCount: 12, Now: new(2027, 12, 9, 15, 0, 0)),
    new("B", new(2027, 12, 9, 16, 50, 0), 4, 4, new(2027, 12, 9, 23, 0, 0)),
    new("C", new(2027, 12, 9, 16, 50, 0), 4, 4, new(2027, 12, 12, 8, 25, 0)),
    new("D", new(2027, 12, 12, 16, 40, 0), 6, 6, new(2027, 12, 13, 8, 5, 0)),
    new("E", new(2027, 12, 12, 16, 40, 0), 6, 6, new(2027, 12, 13, 8, 15, 0)),
    new("F", new(2027, 12, 13, 10, 58, 0), 9, 7, new(2027, 12, 13, 11, 0, 0)),
];
foreach (var c in cases)
    Console.WriteLine($"{c.Name} {c.Now:yyyy-MM-dd HH:mm}: {mailCheck.Check(c)}");

var today = new DateOnly(2027, 12, 19);
ExpiryItem[] register =
[
    new("Exports mailbox app secret (svc-edge)", new DateOnly(2028, 6, 12), "Hazem"),
    new("Board HTTPS certificate (Nakhla internal CA)", new DateOnly(2028, 1, 10), "Hazem"),
    new("Delta Line subscription token", new DateOnly(2028, 1, 17), "Wessam"),
    new("Quarantine booking site password", new DateOnly(2028, 1, 19), "Abeer"),
];
foreach (var line in new ExpiryCheck(WarnDays: 30).Check(register, today))
    Console.WriteLine(line);

public sealed record MailCase(string Name, DateTime LastRead, int MailboxCount, int StoredCount, DateTime Now);
public sealed record ExpiryItem(string Name, DateOnly Expires, string Owner);

public sealed record Health(string Status, string Message)
{
    public override string ToString() => $"{Status}: {Message}";
}

public sealed record DeskCalendar(TimeOnly Open, TimeOnly Close, DayOfWeek[] Days)
{
    // TODO: count only the minutes inside working hours on working days.
    public int WorkingMinutesBetween(DateTime from, DateTime to) => (int)(to - from).TotalMinutes;
}

public sealed class MailFlowCheck(DeskCalendar desk, int QuietLimitMinutes)
{
    public Health Check(MailCase c)
    {
        var quiet = desk.WorkingMinutesBetween(c.LastRead, c.Now);
        if (quiet > QuietLimitMinutes)
            return new("Unhealthy", $"no mail read for {quiet} working minutes");

        // TODO: mail the reconciliation counted in the mailbox but did not find in Edge's inbox

        return new("Healthy", "mail flowing");
    }
}

public sealed class ExpiryCheck(int WarnDays)
{
    public IEnumerable<string> Check(IEnumerable<ExpiryItem> register, DateOnly today)
    {
        // TODO: one line for every item that expires within WarnDays days, or has expired,
        // soonest first, with its owner; this line only if there is none.
        yield return $"nothing expires within {WarnDays} days";
    }
}
