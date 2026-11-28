namespace NetworkStructure;

public class SwitchSnapshotMessage
{
    public long CycleId { get; set; }
    public List<SwitchRecord> Switches { get; set; } = new();
}

public class SwitchRecord
{
    public string Dpid { get; set; } = string.Empty;
    public string OpenFlowVersion { get; set; } = string.Empty;
}

public class ChannelIdentificationMessage
{
    public long CycleId { get; set; }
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

public class HostIdentifierMessage
{
    public long CycleId { get; set; }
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

public class NetworkStructureMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }

    public Dictionary<string, string> SwitchIndex { get; set; } = new();
    public int N { get; set; }

    public int[][] Adjacency { get; set; } = Array.Empty<int[]>();

    public List<EdgePortRecord> EdgePorts { get; set; } = new();

    public List<HostAttachmentRecord> Hosts { get; set; } = new();
}

public class EdgePortRecord
{
    public int I { get; set; }
    public int J { get; set; }
    public string ISwitch { get; set; } = string.Empty;
    public int IPort { get; set; }
    public string JSwitch { get; set; } = string.Empty;
    public int JPort { get; set; }
}

public class HostAttachmentRecord
{
    public string Mac { get; set; } = string.Empty;
    public List<string> Ipv4 { get; set; } = new();
    public string AttachmentSwitch { get; set; } = string.Empty;
    public int AttachmentPort { get; set; }
    public int AttachmentIndex { get; set; }
}
