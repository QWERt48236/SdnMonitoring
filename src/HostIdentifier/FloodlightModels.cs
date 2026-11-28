using System.Text.Json.Serialization;

namespace HostIdentifier;

public class Device
{
    [JsonPropertyName("mac")]
    public List<string> Mac { get; set; } = new();

    [JsonPropertyName("ipv4")]
    public List<string> Ipv4 { get; set; } = new();

    [JsonPropertyName("attachmentPoint")]
    public List<DeviceAttachmentPoint> AttachmentPoint { get; set; } = new();

    [JsonPropertyName("lastSeen")]
    public long LastSeen { get; set; }
}

public class DeviceAttachmentPoint
{
    [JsonPropertyName("switch")]
    public string Switch { get; set; } = string.Empty;

    [JsonPropertyName("port")]
    public int Port { get; set; }
}

file class DeviceListWrapper
{
    [JsonPropertyName("devices")]
    public List<Device> Devices { get; set; } = new();
}

public static class DeviceListJson
{
    public static List<Device> Unwrap(string json, System.Text.Json.JsonSerializerOptions options)
    {
        var wrapper = System.Text.Json.JsonSerializer.Deserialize<DeviceListWrapper>(json, options);
        return wrapper?.Devices ?? new List<Device>();
    }
}
