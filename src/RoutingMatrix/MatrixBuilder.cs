namespace RoutingMatrix;

public static class MatrixBuilder
{
    public static double?[][] BuildC(int n, long?[][] v, long?[][]? r)
    {
        var c = new double?[n + 1][];
        for (var i = 0; i <= n; i++)
        {
            c[i] = new double?[n + 1];
        }

        for (var i = 1; i <= n; i++)
        {
            for (var j = 1; j <= n; j++)
            {
                if (i == j)
                {
                    continue;
                }

                var vij = v[i][j];
                if (vij is null || vij <= 0)
                {
                    continue;
                }

                var rij = r?[i][j] ?? 0;
                c[i][j] = (rij + 1.0) / vij.Value;
            }
        }

        return c;
    }
}
