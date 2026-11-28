namespace HostIdentifier;

public class HostIdentifierMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }
    public List<HostRecord> Hosts { get; set; } = new();
}

public class HostRecord
{
    public List<string> Mac { get; set; } = new();
    public List<string> Ipv4 { get; set; } = new();
    public string AttachmentSwitch { get; set; } = string.Empty;
    public int AttachmentPort { get; set; }
    public long LastSeen { get; set; }
}
