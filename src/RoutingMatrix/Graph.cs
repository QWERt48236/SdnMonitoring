namespace RoutingMatrix;

public class Graph
{
    public int N { get; }
    private readonly List<(int To, double Weight)>[] _adjacency;

    public Graph(int n)
    {
        N = n;
        _adjacency = new List<(int, double)>[n + 1];
        for (var i = 1; i <= n; i++)
        {
            _adjacency[i] = new List<(int, double)>();
        }
    }

    public void AddEdge(int from, int to, double weight) => _adjacency[from].Add((to, weight));

    public IReadOnlyList<(int To, double Weight)> Neighbors(int node) => _adjacency[node];

    public static Graph FromMatrix(double?[][] c, int n)
    {
        var graph = new Graph(n);
        for (var i = 1; i <= n; i++)
        {
            for (var j = 1; j <= n; j++)
            {
                if (i == j) continue;
                var weight = c[i][j];
                if (weight is null) continue;
                graph.AddEdge(i, j, weight.Value);
            }
        }
        return graph;
    }
}
