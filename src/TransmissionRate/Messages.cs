namespace TransmissionRate;

public class TransmissionRateMessage
{
    public long CycleId { get; set; }
    public DateTime ProducedAtUtc { get; set; }
    public List<RateRecord> Rates { get; set; } = new();
}

public class RateRecord
{
    public string Dpid { get; set; } = string.Empty;
    public int Port { get; set; }
    public long BitsPerSecondRx { get; set; }
    public long BitsPerSecondTx { get; set; }
}
