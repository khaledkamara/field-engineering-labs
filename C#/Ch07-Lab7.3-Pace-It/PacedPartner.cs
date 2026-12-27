// dotnet add package System.Threading.RateLimiting  (a console project needs it; ASP.NET Core has it already)
using System.Net;
using System.Threading.RateLimiting;

public sealed record Window(DayOfWeek DayUtc, TimeOnly StartUtc, TimeOnly EndUtc);

public sealed class PacedPartner(HttpClient http, RateLimiter limiter, params Window[] windows)
{
    private const int MaxRetries = 4;
    private double _budget = 10;          // retry tokens: +0.1 per call, -1 per retry, at most 10
    private int _failures;                // consecutive failures, for the breaker
    private DateTimeOffset _openUntil;    // breaker open until this time

    // Returns null when it chose not to call (window, breaker open, limiter full).
    public async Task<HttpResponseMessage?> SendAsync(Func<HttpRequestMessage> make, CancellationToken ct)
    {
        // TODO: no call inside a maintenance window, or while the breaker is open
        // TODO: add 0.1 to the budget for this call
        // TODO: loop: take a limiter lease; send; success or a non-retryable status ends the loop
        // TODO: on a retryable failure: count it for the breaker, stop if out of retries or budget,
        //       otherwise wait Retry-After if given, else Backoff(attempt)
        throw new NotImplementedException();
    }

    public static bool MayPass(HttpStatusCode status) => throw new NotImplementedException();   // TODO

    public static TimeSpan Backoff(int attempt) => throw new NotImplementedException();         // TODO: 5 s first, 2 min cap, full jitter
}
