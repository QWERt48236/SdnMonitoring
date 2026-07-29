using System.Text.Json.Serialization;

namespace SdnMonitoring.Models;

public class SwitchInfo
{
    [JsonPropertyName("switchDPID")]
    public string SwitchDPID { get; set; } = string.Empty;
}
