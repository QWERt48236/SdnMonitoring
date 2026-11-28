using System.Net.Http.Json;
using System.Text.Json;

namespace Sdn.Shared;

public class RetryPoster
{
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(1);

    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public RetryPoster(HttpClient http)
    {
        _http = http;
    }

    public async Task PostUntilAcceptedAsync(string url, object payload, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var response = await _http.PostAsJsonAsync(url, payload, _jsonOptions, cancellationToken);
                if ((int)response.StatusCode is >= 200 and < 300)
                {
                    return;
                }

                Console.WriteLine($"[retry] {url} -> {(int)response.StatusCode}, повтор через 1с");
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                Console.WriteLine($"[retry] {url} недоступний ({ex.Message}), повтор через 1с");
            }

            await Task.Delay(RetryInterval, cancellationToken);
        }
    }

    public Task PostUntilAcceptedAllAsync(IEnumerable<string> urls, object payload, CancellationToken cancellationToken) =>
        Task.WhenAll(urls.Select(url => PostUntilAcceptedAsync(url, payload, cancellationToken)));
}
