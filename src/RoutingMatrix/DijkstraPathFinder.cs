namespace RoutingMatrix;

public static class DijkstraPathFinder
{
    public static List<int>? FindPath(Graph graph, int srcIndex, int dstIndex)
    {
        var n = graph.N;
        if (srcIndex == dstIndex)
        {
            return new List<int> { srcIndex };
        }

        var dist = new double[n + 1];
        var prev = new int[n + 1];
        var visited = new bool[n + 1];
        Array.Fill(dist, double.PositiveInfinity);
        Array.Fill(prev, -1);
        dist[srcIndex] = 0;

        for (var iter = 0; iter < n; iter++)
        {
            var u = -1;
            var best = double.PositiveInfinity;
            for (var k = 1; k <= n; k++)
            {
                if (!visited[k] && dist[k] < best)
                {
                    best = dist[k];
                    u = k;
                }
            }

            if (u == -1)
            {
                break;
            }

            visited[u] = true;
            if (u == dstIndex)
            {
                break;
            }

            foreach (var (v, weight) in graph.Neighbors(u))
            {
                if (visited[v])
                {
                    continue;
                }

                var alt = dist[u] + weight;
                if (alt < dist[v])
                {
                    dist[v] = alt;
                    prev[v] = u;
                }
            }
        }

        if (double.IsPositiveInfinity(dist[dstIndex]))
        {
            return null;
        }

        var path = new List<int>();
        for (var at = dstIndex; at != -1; at = prev[at])
        {
            path.Insert(0, at);
        }

        return path;
    }
}
