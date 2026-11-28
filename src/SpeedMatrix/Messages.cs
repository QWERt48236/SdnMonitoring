namespace SpeedMatrix;

public class TransmissionRateInboundMessage
{
    public long CycleId { get; set; }
    public List<RateRecord> Rates { get; set; } = new();
}

public class RateRecord
{
    public string Dpid { get; set; } = string.Empty;
    public int Port { get; set; }
    public long BitsPerSecondRx { get; set; }
    public long BitsPerSecondTx { get; set; }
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

public class SpeedMatrixMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }
    public Dictionary<string, string> SwitchIndex { get; set; } = new();
    public int N { get; set; }

    public long?[][] R { get; set; } = Array.Empty<long?[]>();
}
