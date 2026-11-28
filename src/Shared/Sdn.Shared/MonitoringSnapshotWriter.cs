namespace Sdn.Shared;

public static class MonitoringSnapshotWriter
{
    private static readonly string RepoRoot = FindRepoRoot();

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "SdnMonitoring.sln")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? Directory.GetCurrentDirectory();
    }

    public static void Write(string serviceName, string content)
    {
        var dir = Path.Combine(RepoRoot, "src", "MonitoringData");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{serviceName}.txt");
        File.WriteAllText(path, content);
    }
}
