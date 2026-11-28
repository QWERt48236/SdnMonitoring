using System.Text.Json.Serialization;

namespace SwitchIdentifier;

public class SwitchInfo
{
    [JsonPropertyName("switchDPID")]
    public string SwitchDPID { get; set; } = string.Empty;

    [JsonPropertyName("openFlowVersion")]
    public string OpenFlowVersion { get; set; } = string.Empty;
}
