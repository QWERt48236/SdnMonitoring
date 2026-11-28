namespace RoutingMatrix;

public class StructureMessage
{
    public long CycleId { get; set; }
    public Dictionary<string, string> SwitchIndex { get; set; } = new();
    public int N { get; set; }
    public List<HostAttachmentRecord> Hosts { get; set; } = new();
}

public class HostAttachmentRecord
{
    public string Mac { get; set; } = string.Empty;
    public List<string> Ipv4 { get; set; } = new();
    public string AttachmentSwitch { get; set; } = string.Empty;
    public int AttachmentPort { get; set; }
    public int AttachmentIndex { get; set; }
}

public class ChannelCapacityMatrixMessage
{
    public long CycleId { get; set; }
    public int N { get; set; }
    public long?[][] V { get; set; } = Array.Empty<long?[]>();
}

public class SpeedMatrixMessage
{
    public long CycleId { get; set; }
    public int N { get; set; }
    public long?[][] R { get; set; } = Array.Empty<long?[]>();
}
