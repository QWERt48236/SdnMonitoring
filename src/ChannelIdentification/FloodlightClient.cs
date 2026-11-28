using System.Text.Json.Serialization;
using System.Text.Json;

namespace ChannelIdentification;

public static class FloodlightClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString };

    public static async Task<List<TopologyLink>> GetLinksAsync(HttpClient httpClient, CancellationToken cancellationToken)
    {
        var json = await httpClient.GetStringAsync("/wm/topology/links/json", cancellationToken);
        return JsonSerializer.Deserialize<List<TopologyLink>>(json, JsonOptions) ?? new List<TopologyLink>();
    }

    public static async Task<Dictionary<string, PortDescContainer>> GetAllPortDescriptionsAsync(HttpClient httpClient, CancellationToken cancellationToken)
    {
        var json = await httpClient.GetStringAsync("/wm/core/switch/all/port-desc/json", cancellationToken);
        return JsonSerializer.Deserialize<Dictionary<string, PortDescContainer>>(json, JsonOptions) ?? new Dictionary<string, PortDescContainer>();
    }

    public static string GetMacAddress(Dictionary<string, PortDescContainer> portDescByDpid, string dpid, int port)
    {
        if (!portDescByDpid.TryGetValue(dpid, out var container))
        {
            return "?";
        }

        var match = container.PortDesc.FirstOrDefault(p => p.PortNumber == port);
        return match?.HardwareAddress ?? "?";
    }
}
