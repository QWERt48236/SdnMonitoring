using System.Text.Json.Serialization;

namespace SdnMonitoring.Models;

public class PortDescContainer
{
    [JsonPropertyName("port_desc")]
    public List<PortDetail> PortDesc { get; set; } = new();
}

public class PortDetail
{
    public const int LocalPortNumber = 65534;

    [JsonPropertyName("port_number")]
    public string PortNumberRaw { get; set; } = string.Empty;

    [JsonIgnore]
    public int PortNumber => int.TryParse(PortNumberRaw, out var n) ? n : -1;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("curr_speed")]
    public long CurrSpeed { get; set; }

    [JsonPropertyName("max_speed")]
    public long MaxSpeed { get; set; }

    public bool IsLocal => PortNumberRaw.Equals("local", StringComparison.OrdinalIgnoreCase)
        || PortNumber == LocalPortNumber
        || string.Equals(Name, "local", StringComparison.OrdinalIgnoreCase);
}
