namespace RoutingMatrix;

public class RoutingSnapshot
{
    public long CycleId { get; init; }
    public Dictionary<string, string> SwitchIndex { get; init; } = new();
    public Dictionary<string, int> DpidToIndex { get; init; } = new();
    public int N { get; init; }
    public double?[][] C { get; init; } = Array.Empty<double?[]>();

    public Graph Graph { get; init; } = new(0);
    public List<HostAttachmentRecord> Hosts { get; init; } = new();
}

public static class RoutingState
{
    private static readonly object Lock = new();
    private static RoutingSnapshot? _current;

    public static void Update(RoutingSnapshot snapshot)
    {
        lock (Lock)
        {
            _current = snapshot;
        }
    }

    public static RoutingSnapshot? Current
    {
        get
        {
            lock (Lock)
            {
                return _current;
            }
        }
    }

    public static void MergeHost(HostAttachmentRecord host)
    {
        lock (Lock)
        {
            if (_current == null)
            {
                return;
            }

            var hosts = new List<HostAttachmentRecord>(_current.Hosts) { host };
            _current = new RoutingSnapshot
            {
                CycleId = _current.CycleId,
                SwitchIndex = _current.SwitchIndex,
                DpidToIndex = _current.DpidToIndex,
                N = _current.N,
                C = _current.C,
                Graph = _current.Graph,
                Hosts = hosts
            };
        }
    }
}
