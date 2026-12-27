// Program.cs (.NET 8 console app)
var scenarios = new (string Name, Outcome[] Script)[]
{
    ("1 normal",      new[] { Outcome.Created }),
    ("2 lost answer", new[] { Outcome.CreatedThenTimeout, Outcome.Created }),
    ("3 busy twice",  new[] { Outcome.Unavailable, Outcome.Unavailable, Outcome.Created }),
    ("4 bad request", new[] { Outcome.BadRequest }),
    ("5 down",        new[] { Outcome.Unavailable, Outcome.Unavailable, Outcome.Unavailable,
                              Outcome.Unavailable, Outcome.Unavailable }),
};

foreach (var (name, script) in scenarios)
{
    var api = new FakeColdStore(script);
    var waits = new List<TimeSpan>();
    var client = new ReservationClient(api, w => { waits.Add(w); return Task.CompletedTask; });
    string result;
    try
    {
        var r = await client.ReserveAsync(new ReservationRequest("BK-0417", "WCS-2", 12));
        result = $"reserved {r.ReservationId} in {r.Attempts} attempt(s)";
    }
    catch (Exception e) { result = $"{e.GetType().Name}: {e.Message}"; }
    Console.WriteLine($"{name,-15} {result}; calls {api.Calls}, reservations {api.Created}, " +
                      $"waits [{string.Join(", ", waits.Select(w => w.TotalMilliseconds))}]");
}

public enum Outcome { Created, CreatedThenTimeout, Unavailable, BadRequest }
public sealed record ReservationRequest(string ShipmentRef, string Store, int Pallets);
public sealed record ApiResponse(int Status, string? ReservationId = null);
public sealed record ReservationResult(string ReservationId, int Attempts);

public interface IColdStoreApi
{
    Task<ApiResponse> PostReservationAsync(ReservationRequest req, string idempotencyKey, CancellationToken ct);
}

public sealed class ReservationClient(IColdStoreApi api, Func<TimeSpan, Task> wait)
{
    public const int MaxAttempts = 4;
    static readonly TimeSpan FirstWait = TimeSpan.FromMilliseconds(200);

    public async Task<ReservationResult> ReserveAsync(ReservationRequest req, CancellationToken ct = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            var key = Guid.NewGuid().ToString();   // TODO: one key per logical request, from the business rule
            try
            {
                var r = await api.PostReservationAsync(req, key, ct);
                if (r.Status is 200 or 201) return new(r.ReservationId!, attempt);
                // TODO: a 4xx is our mistake: do not retry; throw ReservationRejectedException
            }
            catch (TimeoutException) { }

            // TODO: after MaxAttempts, throw ColdStoreUnavailableException
            await wait(FirstWait);   // TODO: wait 200 ms, then 400, then 800
        }
    }
}

public sealed class ReservationRejectedException(string shipment, int status)
    : Exception($"{shipment}: the cold store answered {status}; not retried");

public sealed class ColdStoreUnavailableException(string shipment, int attempts)
    : Exception($"{shipment}: no answer after {attempts} attempts; hand to a person");

// The fake plays Wadi's API. It keeps the keys it has seen, as the real API promises to.
public sealed class FakeColdStore(Outcome[] script) : IColdStoreApi
{
    readonly Dictionary<string, string> _byKey = new();
    public int Calls { get; private set; }
    public int Created { get; private set; }

    public Task<ApiResponse> PostReservationAsync(ReservationRequest req, string key, CancellationToken ct)
    {
        Calls++;
        if (Calls > script.Length)
            throw new InvalidOperationException("the fake has no more answers");
        var outcome = script[Calls - 1];
        if (outcome == Outcome.Unavailable) return Task.FromResult(new ApiResponse(503));
        if (outcome == Outcome.BadRequest) return Task.FromResult(new ApiResponse(400));

        var replay = _byKey.TryGetValue(key, out var id);
        if (!replay) { id = $"R-{++Created}"; _byKey[key] = id; }
        if (outcome == Outcome.CreatedThenTimeout)
            throw new TimeoutException("the answer was lost on the way back");
        return Task.FromResult(new ApiResponse(replay ? 200 : 201, id));
    }
}
