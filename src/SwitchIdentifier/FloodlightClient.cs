using System.Text.Json.Serialization;
using System.Text.Json;

namespace SwitchIdentifier;

public static class FloodlightClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString };

    public static async Task<List<SwitchInfo>> GetSwitchesAsync(HttpClient httpClient, CancellationToken cancellationToken)
    {
        var json = await httpClient.GetStringAsync("/wm/core/controller/switches/json", cancellationToken);
        return JsonSerializer.Deserialize<List<SwitchInfo>>(json, JsonOptions) ?? new List<SwitchInfo>();
    }
}
