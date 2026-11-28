namespace ChannelIdentification;

public class ChannelIdentificationMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }
    public List<LinkRecord> Links { get; set; } = new();
}

public class LinkRecord
{
    public string SrcDpid { get; set; } = string.Empty;
    public int SrcPort { get; set; }
    public string SrcMac { get; set; } = string.Empty;
    public string DstDpid { get; set; } = string.Empty;
    public int DstPort { get; set; }
    public string DstMac { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
}
