// Fady's helper, as it ran
// (The workbook prints this as a bare method. Here it sits in a class so the project builds.)
public static class FadysHelper
{
    public static async Task<HttpResponseMessage> SendWithRetry(HttpClient http, Func<HttpRequestMessage> make)
    {
        for (var i = 0; ; i++)
        {
            try
            {
                var res = await http.SendAsync(make());
                if (res.IsSuccessStatusCode || i == 4) return res;
            }
            catch (Exception) when (i < 4) { }
        }
    }
    // the poller: while (true) { await PullAsync(); await Task.Delay(1000); }
}
