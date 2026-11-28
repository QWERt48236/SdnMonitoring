using System.Text.Json.Serialization;
using System.Text.Json;

namespace ChannelCapacity;

public static class FloodlightClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString };

    public static async Task<Dictionary<string, PortDescContainer>> GetAllPortDescriptionsAsync(HttpClient httpClient, CancellationToken cancellationToken)
    {
        var json = await httpClient.GetStringAsync("/wm/core/switch/all/port-desc/json", cancellationToken);
        return JsonSerializer.Deserialize<Dictionary<string, PortDescContainer>>(json, JsonOptions) ?? new Dictionary<string, PortDescContainer>();
    }
}
