// dotnet new console; dotnet add package Microsoft.Data.Sqlite
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

File.Delete("edge-lab.db");
using var db = new SqliteConnection("Data Source=edge-lab.db");
db.Open();
SqliteTransaction? tx = null;
var counts = new SortedDictionary<string, int>();

Exec("""
    CREATE TABLE inbox (
        id INTEGER PRIMARY KEY, source TEXT NOT NULL, source_id TEXT NOT NULL,
        content_hash TEXT NOT NULL, raw TEXT NOT NULL, correlation_id TEXT NOT NULL,
        status TEXT NOT NULL DEFAULT 'received'
        -- TODO: the transport key
    );
    CREATE TABLE coo_events (
        application TEXT NOT NULL, status TEXT NOT NULL, status_time TEXT NOT NULL,
        inbox_id INTEGER NOT NULL
        -- TODO: the business key
    );
    CREATE TABLE applications (
        application TEXT PRIMARY KEY, shipment TEXT NOT NULL,
        status TEXT NOT NULL, status_time TEXT NOT NULL);
    INSERT INTO applications VALUES
        ('CO-27-118842','NK-2731','Submitted','2027-03-08 15:10'),
        ('CO-27-118855','NK-2735','Under review','2027-03-08 12:00'),
        ('CO-27-118790','NK-2722','Returned for correction','2027-03-07 11:20'),
        ('CO-27-118861','NK-2738','Under review','2027-03-08 10:00'),
        ('CO-27-118870','NK-2741','Submitted','2027-03-08 16:30');
    INSERT INTO coo_events VALUES ('CO-27-118790','Returned for correction','2027-03-07 11:20',0);
    """);

string[] deliveries =
[
    Notice("m-501", "CO-27-118842", "NK-2731", "Under review", "2027-03-09 08:58"),
    Notice("m-502", "CO-27-118842", "NK-2731", "Approved", "2027-03-09 09:37"),
    Notice("m-503", "CO-27-118842", "NK-2731", "Approved", "2027-03-09 09:37"),
    Notice("m-504", "CO-27-118855", "NK-2735", "Returned for correction", "2027-03-09 10:11"),
    Notice("m-504", "CO-27-118855", "NK-2735", "Returned for correction", "2027-03-09 10:11"),
    Notice("m-506", "CO-27-118790", "NK-2722", "Returned for correction", "2027-03-07 11:20", "Reminder: "),
    Notice("m-507", "CO-27-118861", "NK-2738", "Certificate issued", "2027-03-09 11:59"),
    Notice("m-508", "CO-27-118861", "NK-2738", "Approved", "2027-03-09 11:30"),
    Notice("m-509", "CO-27-118870", "", "Under review", "2027-03-09 13:41"),
    Notice("m-510", "CO-27-118893", "", "Under review", "2027-03-09 14:26"),
];

foreach (var raw in deliveries)
{
    Count("deliveries");
    Count(Accept("chamber-mail", Field(raw, "Message-ID"), raw) ? "stored" : "refused at the inbox");
}
foreach (var (id, raw) in Pending()) Process(id, raw);
foreach (var (what, n) in counts) Console.WriteLine($"{what}: {n}");

bool Accept(string source, string sourceId, string raw)
{
    var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
    // TODO: insert the row so that a second copy is refused by the database; return true if stored
    throw new NotImplementedException();
}

void Process(long inboxId, string raw)
{
    var app = Field(raw, "Application");
    var status = Field(raw, "Status");
    var time = Field(raw, "Status time");   // Cairo local here; the real Edge stores UTC (Africa/Cairo)
    // TODO: make the steps below one transaction
    // TODO: unknown application -> mark the inbox row 'dead letter', count it, stop
    // TODO: insert the business event; if it already existed, count a repeat
    // TODO: if new and later than the board's status_time, move the status (alert on a return)
    // TODO: if new but older, keep it as history only
    // TODO: mark the inbox row 'done'
}

List<(long, string)> Pending()
{
    using var cmd = db.CreateCommand();
    cmd.CommandText = "SELECT id, raw FROM inbox WHERE status = 'received' ORDER BY id";
    using var r = cmd.ExecuteReader();
    var rows = new List<(long, string)>();
    while (r.Read()) rows.Add((r.GetInt64(0), r.GetString(1)));
    return rows;
}

int Exec(string sql, params (string Name, object Value)[] ps)
{
    using var cmd = db.CreateCommand();
    cmd.CommandText = sql;
    cmd.Transaction = tx;
    foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
    return cmd.ExecuteNonQuery();
}

object? Scalar(string sql, params (string Name, object Value)[] ps)
{
    using var cmd = db.CreateCommand();
    cmd.CommandText = sql;
    cmd.Transaction = tx;
    foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v);
    return cmd.ExecuteScalar();
}

void Count(string what) => counts[what] = counts.GetValueOrDefault(what) + 1;

static string Field(string raw, string name) =>
    raw.Split('\n').Select(l => l.Trim()).First(l => l.StartsWith(name + ":"))[(name.Length + 1)..].Trim();

static string Notice(string id, string app, string reference, string status, string time, string prefix = "") =>
    $"""
    Message-ID: <{id}@notify.chamber-eservices.example>
    Subject: {prefix}{app}: {status}
    Application: {app}
    Your reference: {reference}
    Status: {status}
    Status time: {time}
    """;
