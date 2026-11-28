namespace RoutingRequestProcessing;

public static class StructureCache
{
    private static readonly object Lock = new();
    private static List<EdgePortRecord> _edgePorts = new();

    public static void Update(List<EdgePortRecord> edgePorts)
    {
        lock (Lock)
        {
            _edgePorts = edgePorts;
        }
    }

    public static int? EgressPort(string fromDpid, string toDpid)
    {
        lock (Lock)
        {
            foreach (var edge in _edgePorts)
            {
                if (edge.ISwitch == fromDpid && edge.JSwitch == toDpid) return edge.IPort;
                if (edge.JSwitch == fromDpid && edge.ISwitch == toDpid) return edge.JPort;
            }

            return null;
        }
    }
}
