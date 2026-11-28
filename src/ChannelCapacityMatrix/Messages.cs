namespace ChannelCapacityMatrix;

public class ChannelCapacityInboundMessage
{
    public long CycleId { get; set; }
    public List<PortSpeedRecord> Ports { get; set; } = new();
}

public class PortSpeedRecord
{
    public string Dpid { get; set; } = string.Empty;
    public int Port { get; set; }
    public long CurrSpeedBps { get; set; }
    public long MaxSpeedBps { get; set; }
}

public class StructureMessage
{
    public long CycleId { get; set; }
    public Dictionary<string, string> SwitchIndex { get; set; } = new();
    public int N { get; set; }
    public int[][] Adjacency { get; set; } = Array.Empty<int[]>();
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

public class ChannelCapacityMatrixMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }
    public Dictionary<string, string> SwitchIndex { get; set; } = new();
    public int N { get; set; }

    public long?[][] V { get; set; } = Array.Empty<long?[]>();
}
