using System.Text.Json.Serialization;
using System.Text.Json;

namespace TransmissionRate;

public static class FloodlightClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString };

    public static async Task<bool> EnsureStatisticsCollectionAsync(HttpClient httpClient, int periodSeconds, CancellationToken cancellationToken)
    {
        var statusJson = await httpClient.GetStringAsync("/wm/statistics/config/enable/json", cancellationToken);
        using var statusDoc = JsonDocument.Parse(statusJson);
        if (statusDoc.RootElement.GetProperty("statistics-collection").GetBoolean())
        {
            return true;
        }

        await httpClient.PostAsync($"/wm/statistics/config/port/{periodSeconds}/json", null, cancellationToken);
        await httpClient.PostAsync("/wm/statistics/config/enable/json", null, cancellationToken);
        return false;
    }

    public static async Task<List<SwitchPortBandwidth>> GetBandwidthAsync(HttpClient httpClient, CancellationToken cancellationToken)
    {
        var json = await httpClient.GetStringAsync("/wm/statistics/bandwidth/all/all/json", cancellationToken);
        return JsonSerializer.Deserialize<List<SwitchPortBandwidth>>(json, JsonOptions) ?? new List<SwitchPortBandwidth>();
    }
}
