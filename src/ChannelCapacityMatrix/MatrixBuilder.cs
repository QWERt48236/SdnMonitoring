namespace ChannelCapacityMatrix;

public static class MatrixBuilder
{
    public static ChannelCapacityMatrixMessage Build(StructureMessage structure, List<PortSpeedRecord> ports)
    {
        var speedByDpidPort = new Dictionary<(string Dpid, int Port), long>();
        foreach (var p in ports)
        {
            speedByDpidPort[(p.Dpid, p.Port)] = p.MaxSpeedBps > 0 ? p.MaxSpeedBps : p.CurrSpeedBps;
        }

        var n = structure.N;
        var v = new long?[n + 1][];
        for (var i = 0; i <= n; i++)
        {
            v[i] = new long?[n + 1];
        }

        foreach (var edge in structure.EdgePorts)
        {
            var haveISpeed = speedByDpidPort.TryGetValue((edge.ISwitch, edge.IPort), out var iSpeed);
            var haveJSpeed = speedByDpidPort.TryGetValue((edge.JSwitch, edge.JPort), out var jSpeed);

            if (!haveISpeed || !haveJSpeed)
            {
                Console.WriteLine($"[capacity-matrix] цикл {structure.CycleId}: немає даних швидкості порту для каналу {edge.ISwitch}:{edge.IPort}<->{edge.JSwitch}:{edge.JPort}");
                continue;
            }

            var capacity = Math.Min(iSpeed, jSpeed);
            v[edge.I][edge.J] = capacity;
            v[edge.J][edge.I] = capacity;
        }

        return new ChannelCapacityMatrixMessage
        {
            CycleId = structure.CycleId,
            ProducedAtUtc = DateTime.UtcNow,
            SwitchIndex = structure.SwitchIndex,
            N = n,
            V = v
        };
    }
}
