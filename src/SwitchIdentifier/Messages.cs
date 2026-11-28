namespace SwitchIdentifier;

public class SwitchSnapshotMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }
    public List<SwitchRecord> Switches { get; set; } = new();
}

public class SwitchRecord
{
    public string Dpid { get; set; } = string.Empty;
    public string OpenFlowVersion { get; set; } = string.Empty;
}
