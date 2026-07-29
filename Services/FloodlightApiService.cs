using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SdnMonitoring.Models;

namespace SdnMonitoring.Services;

public class FloodlightApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public FloodlightApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
    }

    public async Task<List<SwitchInfo>> GetSwitchesAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync("/wm/core/controller/switches/json", cancellationToken);
        response.EnsureSuccessStatusCode();

        var switches = await response.Content.ReadFromJsonAsync<List<SwitchInfo>>(_jsonOptions, cancellationToken);
        return switches ?? new List<SwitchInfo>();
    }

    public async Task<Dictionary<string, PortDescContainer>> GetAllPortDescriptionsAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync("/wm/core/switch/all/port-desc/json", cancellationToken);
        response.EnsureSuccessStatusCode();

        var portDescriptions = await response.Content.ReadFromJsonAsync<Dictionary<string, PortDescContainer>>(_jsonOptions, cancellationToken);
        return portDescriptions ?? new Dictionary<string, PortDescContainer>();
    }
}
