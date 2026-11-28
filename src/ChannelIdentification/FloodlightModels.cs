using System.Text.Json.Serialization;

namespace ChannelIdentification;

public class TopologyLink
{
    [JsonPropertyName("src-switch")]
    public string SrcSwitch { get; set; } = string.Empty;

    [JsonPropertyName("src-port")]
    public int SrcPort { get; set; }

    [JsonPropertyName("dst-switch")]
    public string DstSwitch { get; set; } = string.Empty;

    [JsonPropertyName("dst-port")]
    public int DstPort { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("direction")]
    public string Direction { get; set; } = string.Empty;
}

public class PortDescContainer
{
    [JsonPropertyName("port_desc")]
    public List<PortDetail> PortDesc { get; set; } = new();
}

public class PortDetail
{
    [JsonPropertyName("port_number")]
    public string PortNumberRaw { get; set; } = string.Empty;

    [JsonIgnore]
    public int PortNumber => int.TryParse(PortNumberRaw, out var n) ? n : -1;

    [JsonPropertyName("hardware_address")]
    public string HardwareAddress { get; set; } = string.Empty;
}
