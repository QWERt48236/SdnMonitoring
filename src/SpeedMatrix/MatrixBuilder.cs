namespace SpeedMatrix;

public static class MatrixBuilder
{
    public static SpeedMatrixMessage Build(StructureMessage structure, List<RateRecord> rates)
    {
        var txByDpidPort = rates.ToDictionary(r => (r.Dpid, r.Port), r => r.BitsPerSecondTx);

        var n = structure.N;
        var r = new long?[n + 1][];
        for (var i = 0; i <= n; i++)
        {
            r[i] = new long?[n + 1];
        }

        foreach (var edge in structure.EdgePorts)
        {
            if (txByDpidPort.TryGetValue((edge.ISwitch, edge.IPort), out var iToJ))
            {
                r[edge.I][edge.J] = iToJ;
            }

            if (txByDpidPort.TryGetValue((edge.JSwitch, edge.JPort), out var jToI))
            {
                r[edge.J][edge.I] = jToI;
            }
        }

        return new SpeedMatrixMessage
        {
            CycleId = structure.CycleId,
            ProducedAtUtc = DateTime.UtcNow,
            SwitchIndex = structure.SwitchIndex,
            N = n,
            R = r
        };
    }
}
