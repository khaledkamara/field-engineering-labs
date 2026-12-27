// Lab 7.3: try your PacedPartner against a fake Delta Line gateway.
// Nothing leaves this machine: FakeDeltaLine answers every request itself.
using System.Net;
using System.Threading.RateLimiting;

var gateway = new FakeDeltaLine(perMinute: 60);
var http = new HttpClient(gateway) { BaseAddress = new Uri("https://pull.deltaline.example/") };

var partner = new PacedPartner(http, DeltaLineLimiter(), DeltaLineWindows());
int sent = 0, skipped = 0;
var started = DateTimeOffset.UtcNow;
for (var i = 0; i < 90; i++)   // 90 pulls, as fast as the poller asks for them
{
    var res = await partner.SendAsync(() => new HttpRequestMessage(HttpMethod.Post, "events:pull"), CancellationToken.None);
    if (res is null) skipped++; else sent++;
}
Console.WriteLine($"{sent} pulls answered, {skipped} not sent, in {(DateTimeOffset.UtcNow - started).TotalSeconds:0} s");
Console.WriteLine($"The gateway saw {gateway.Requests} requests and answered 429 to {gateway.TooMany} of them.");

// TODO (step 3): Delta Line's limiter
static RateLimiter DeltaLineLimiter() => throw new NotImplementedException("Set Delta Line's limiter (step 3)");

// TODO (step 3): Delta Line's maintenance window, in UTC
static Window[] DeltaLineWindows() => throw new NotImplementedException("Set Delta Line's window (step 3)");

// Plays Delta Line's gateway: 60 requests a minute per client, then 429 with Retry-After;
// now and then a 503, as a busy gateway does.
sealed class FakeDeltaLine(int perMinute) : HttpMessageHandler
{
    private readonly Queue<DateTimeOffset> _lastMinute = new();
    public int Requests { get; private set; }
    public int TooMany { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        Requests++;
        while (_lastMinute.Count > 0 && now - _lastMinute.Peek() > TimeSpan.FromMinutes(1)) _lastMinute.Dequeue();
        _lastMinute.Enqueue(now);
        if (_lastMinute.Count > perMinute)
        {
            TooMany++;
            var limited = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            limited.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromSeconds(10));
            return Task.FromResult(limited);
        }
        if (Requests % 17 == 0) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"events":[]}""") });
    }
}
