using System.Text.Json.Serialization;

namespace TransmissionRate;

public class SwitchPortBandwidth
{
    [JsonPropertyName("dpid")]
    public string Dpid { get; set; } = string.Empty;

    [JsonPropertyName("port")]
    public string PortRaw { get; set; } = string.Empty;

    [JsonIgnore]
    public int Port => int.TryParse(PortRaw, out var n) ? n : -1;

    [JsonPropertyName("bits-per-second-rx")]
    public long BitsPerSecondRx { get; set; }

    [JsonPropertyName("bits-per-second-tx")]
    public long BitsPerSecondTx { get; set; }
}
