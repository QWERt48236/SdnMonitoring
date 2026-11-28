using System.Text;
using Sdn.Shared;
using NetworkStructure;

const int ListenPort = 8506;
var downstreamUrls = new[]
{
    "http://127.0.0.1:8507/ingest/structure",
    "http://127.0.0.1:8508/ingest/structure",
    "http://127.0.0.1:8509/ingest/structure",
    "http://127.0.0.1:8500/ingest/structure"
};

using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

var gate = new CycleGate(new[] { "switches", "links", "hosts" });

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

async Task OnCompleteAsync(long cycleId, IReadOnlyDictionary<string, object> slot, CancellationToken ct)
{
    var switches = ((SwitchSnapshotMessage)slot["switches"]).Switches;
    var links = ((ChannelIdentificationMessage)slot["links"]).Links;
    var hosts = ((HostIdentifierMessage)slot["hosts"]).Hosts;

    var structure = StructureBuilder.Build(cycleId, switches, links, hosts);
    Console.WriteLine($"[цикл {cycleId}] структура: {structure.N} комутаторів, {structure.EdgePorts.Count} каналів, {structure.Hosts.Count} хостів -> розсилка");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {structure.CycleId}");
    report.AppendLine($"Час: {structure.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Комутаторів: {structure.N}, каналів: {structure.EdgePorts.Count}, хостів: {structure.Hosts.Count}");
    report.AppendLine();
    report.AppendLine("Індекс комутаторів:");
    foreach (var kv in structure.SwitchIndex)
    {
        report.AppendLine($"  {kv.Key} — {kv.Value}");
    }
    report.AppendLine();
    report.AppendLine("Матриця суміжності A:");
    report.Append(MatrixTextFormatter.Render(structure.N, (i, j) => structure.Adjacency[i][j] == 1 ? "1" : "0"));
    report.AppendLine();
    report.AppendLine("Канали (з портами):");
    foreach (var e in structure.EdgePorts)
    {
        report.AppendLine($"  {e.I} ({e.ISwitch}) порт {e.IPort}  <->  {e.J} ({e.JSwitch}) порт {e.JPort}");
    }
    report.AppendLine();
    report.AppendLine("Хости:");
    foreach (var h in structure.Hosts)
    {
        report.AppendLine($"  MAC {h.Mac}, IP {string.Join(", ", h.Ipv4)}, комутатор {h.AttachmentIndex} ({h.AttachmentSwitch}), порт {h.AttachmentPort}");
    }
    MonitoringSnapshotWriter.Write("NetworkStructure", report.ToString());

    await poster.PostUntilAcceptedAllAsync(downstreamUrls, structure, ct);
}

var listener = new ChoreographyListener(ListenPort)
    .MapFireAndForget<SwitchSnapshotMessage>("/ingest/switches", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "switches", msg);
        if (complete != null) await OnCompleteAsync(msg.CycleId, complete, cts.Token);
    })
    .MapFireAndForget<ChannelIdentificationMessage>("/ingest/links", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "links", msg);
        if (complete != null) await OnCompleteAsync(msg.CycleId, complete, cts.Token);
    })
    .MapFireAndForget<HostIdentifierMessage>("/ingest/hosts", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "hosts", msg);
        if (complete != null) await OnCompleteAsync(msg.CycleId, complete, cts.Token);
    });

Console.WriteLine($"=== Network Structure === слухає :{ListenPort}, чекає switches+links+hosts на cycleId");
await listener.RunAsync(cts.Token);
