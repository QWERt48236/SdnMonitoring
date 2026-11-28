using System.Text.Json.Serialization;

namespace RoutingRequestProcessing;

public class PacketInNotification
{
    [JsonPropertyName("dpid")]
    public string Dpid { get; set; } = string.Empty;

    [JsonPropertyName("inPort")]
    public int InPort { get; set; }

    [JsonPropertyName("ethSrc")]
    public string EthSrc { get; set; } = string.Empty;

    [JsonPropertyName("ethDst")]
    public string EthDst { get; set; } = string.Empty;

    [JsonPropertyName("ethType")]
    public int EthType { get; set; }

    [JsonPropertyName("ipv4Src")]
    public string? Ipv4Src { get; set; }

    [JsonPropertyName("ipv4Dst")]
    public string? Ipv4Dst { get; set; }
}
