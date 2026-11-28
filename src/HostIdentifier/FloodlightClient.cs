using System.Text.Json.Serialization;
using System.Text.Json;

namespace HostIdentifier;

public static class FloodlightClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString };

    public static async Task<List<Device>> GetDevicesAsync(HttpClient httpClient, CancellationToken cancellationToken)
    {
        var json = await httpClient.GetStringAsync("/wm/device/all/json", cancellationToken);
        return DeviceListJson.Unwrap(json, JsonOptions);
    }
}
