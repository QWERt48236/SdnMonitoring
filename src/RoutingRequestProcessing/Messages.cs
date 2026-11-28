namespace RoutingRequestProcessing;

public class StructureMessage
{
    public long CycleId { get; set; }
    public List<EdgePortRecord> EdgePorts { get; set; } = new();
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

public class PathResponse
{
    public long CycleId { get; set; }
    public List<PathHop> Path { get; set; } = new();
    public AttachmentInfo? SrcAttachment { get; set; }
    public AttachmentInfo? DstAttachment { get; set; }
}

public class PathHop
{
    public string Dpid { get; set; } = string.Empty;
    public int Index { get; set; }
}

public class AttachmentInfo
{
    public string Dpid { get; set; } = string.Empty;
    public int Port { get; set; }
}
