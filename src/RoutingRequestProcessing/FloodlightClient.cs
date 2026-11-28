using System.Text;
using System.Text.Json;

namespace RoutingRequestProcessing;

public static class FloodlightClient
{
    public static async Task PushStaticFlowAsync(
        HttpClient httpClient,
        string switchDpid,
        string name,
        string actions,
        string? ethSrc = null,
        string? ethDst = null,
        int? ethType = null,
        string? ipv4Src = null,
        string? ipv4Dst = null,
        int priority = 32768,
        int idleTimeout = 30,
        CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, string>
        {
            ["switch"] = switchDpid,
            ["name"] = name,
            ["cookie"] = "0",
            ["priority"] = priority.ToString(),
            ["idle_timeout"] = idleTimeout.ToString(),
            ["actions"] = actions,
            ["active"] = "true"
        };

        if (ethSrc != null) body["eth_src"] = ethSrc;
        if (ethDst != null) body["eth_dst"] = ethDst;
        if (ethType.HasValue) body["eth_type"] = "0x" + ethType.Value.ToString("x");
        if (ipv4Src != null) body["ipv4_src"] = ipv4Src;
        if (ipv4Dst != null) body["ipv4_dst"] = ipv4Dst;

        var json = JsonSerializer.Serialize(body);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync("/wm/staticflowpusher/json", content, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public static async Task DeleteStaticFlowAsync(HttpClient httpClient, string name, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, string> { ["name"] = name };
        var json = JsonSerializer.Serialize(body);
        var request = new HttpRequestMessage(HttpMethod.Delete, "/wm/staticflowpusher/json")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
