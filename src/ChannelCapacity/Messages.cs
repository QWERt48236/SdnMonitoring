namespace ChannelCapacity;

public class ChannelCapacityMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }
    public List<PortSpeedRecord> Ports { get; set; } = new();
}

public class PortSpeedRecord
{
    public string Dpid { get; set; } = string.Empty;
    public int Port { get; set; }

    public long CurrSpeedBps { get; set; }
    public long MaxSpeedBps { get; set; }
}
